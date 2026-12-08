using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Domain.Overlaps;

/// <summary>
/// Combines lines that lie on the same infinite line and overlap, like the
/// "combine co-linear objects that partially overlap" option of OVERKILL.
/// </summary>
/// <remarks>
/// Lines only touching end to end are not combined. Exact duplicates and
/// lines contained in another line are a special case of overlap and are
/// removed as well. Lines shorter than the tolerance are left alone.
/// </remarks>
public static class CollinearLineMerger
{
    /// <summary>Finds the groups of overlapping collinear lines.</summary>
    /// <param name="lines">The lines of one block definition.</param>
    /// <param name="tolerance">The largest distance at which points count as equal, in block units.</param>
    /// <returns>One entry per group of two or more lines.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="lines"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tolerance"/> is not positive.</exception>
    public static IReadOnlyList<MergedLine> Merge(IReadOnlyList<LineItem> lines, double tolerance)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tolerance);

        var carriers = new List<Carrier>();

        foreach (LineItem line in lines)
        {
            Vector3D along = line.End - line.Start;

            if (along.Length <= tolerance)
            {
                continue;
            }

            Carrier? carrier = carriers.Find(c => c.PropertyKey == line.PropertyKey && c.Contains(line, tolerance));

            if (carrier is null)
            {
                carrier = new Carrier(line.PropertyKey, line.Start, along * (1 / along.Length));
                carriers.Add(carrier);
            }

            carrier.Add(line);
        }

        return carriers.SelectMany(c => c.MergeOverlaps(tolerance)).ToList();
    }

    private sealed class Carrier(string propertyKey, Point3D origin, Vector3D direction)
    {
        private readonly List<Span> _spans = [];

        public string PropertyKey { get; } = propertyKey;

        public bool Contains(LineItem line, double tolerance) =>
            Distance(line.Start) <= tolerance && Distance(line.End) <= tolerance;

        public void Add(LineItem line)
        {
            double start = Parameter(line.Start);
            double end = Parameter(line.End);

            _spans.Add(start <= end
                ? new Span(line, start, line.Start, end, line.End, Reversed: false)
                : new Span(line, end, line.End, start, line.Start, Reversed: true));
        }

        public IEnumerable<MergedLine> MergeOverlaps(double tolerance)
        {
            var group = new List<Span>();
            double groupMax = double.NegativeInfinity;
            Point3D groupMaxPoint = default;

            foreach (Span span in _spans.OrderBy(s => s.Min).ThenBy(s => s.Line.Index))
            {
                if (group.Count > 0 && span.Min < groupMax - tolerance)
                {
                    group.Add(span);
                }
                else
                {
                    if (ToMerged(group, groupMaxPoint) is { } merged)
                    {
                        yield return merged;
                    }

                    group = [span];
                    groupMax = double.NegativeInfinity;
                }

                if (span.Max > groupMax)
                {
                    groupMax = span.Max;
                    groupMaxPoint = span.MaxPoint;
                }
            }

            if (ToMerged(group, groupMaxPoint) is { } last)
            {
                yield return last;
            }
        }

        private static MergedLine? ToMerged(List<Span> group, Point3D maxPoint)
        {
            if (group.Count < 2)
            {
                return null;
            }

            Span kept = group.MinBy(s => s.Line.Index)!;
            Point3D minPoint = group[0].MinPoint;

            return new MergedLine(
                kept.Line.Index,
                kept.Reversed ? maxPoint : minPoint,
                kept.Reversed ? minPoint : maxPoint,
                group.Where(s => s != kept).Select(s => s.Line.Index).Order().ToList());
        }

        private double Parameter(Point3D point) => (point - origin).Dot(direction);

        private double Distance(Point3D point) => (point - origin).Cross(direction).Length;
    }

    private sealed record Span(LineItem Line, double Min, Point3D MinPoint, double Max, Point3D MaxPoint, bool Reversed);
}

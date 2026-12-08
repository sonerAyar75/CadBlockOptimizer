namespace CadBlockOptimizer.Domain.Overlaps;

/// <summary>
/// Finds objects that are exact copies of another object within a tolerance.
/// </summary>
public static class DuplicateFinder
{
    /// <summary>Finds the duplicates; of each set of copies, the one with the lowest index is kept.</summary>
    /// <param name="items">The objects of one block definition.</param>
    /// <param name="tolerance">The largest difference at which two numbers count as equal.</param>
    /// <returns>The indices of the objects to delete, in ascending order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tolerance"/> is not positive.</exception>
    public static IReadOnlyList<int> FindDuplicates(IReadOnlyList<ShapeItem> items, double tolerance)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tolerance);

        var removed = new SortedSet<int>();

        foreach (var group in items.Where(i => i.Signature.Count > 0).GroupBy(i => (i.Kind, i.PropertyKey, i.Signature.Count)))
        {
            // Sorted on the first number, a copy can only be within the tolerance window that follows.
            List<ShapeItem> sorted = group.OrderBy(i => i.Signature[0]).ThenBy(i => i.Index).ToList();

            for (int i = 0; i < sorted.Count; i++)
            {
                if (removed.Contains(sorted[i].Index))
                {
                    continue;
                }

                for (int j = i + 1; j < sorted.Count && sorted[j].Signature[0] - sorted[i].Signature[0] <= tolerance; j++)
                {
                    if (removed.Contains(sorted[j].Index) || !AreEqual(sorted[i].Signature, sorted[j].Signature, tolerance))
                    {
                        continue;
                    }

                    if (sorted[j].Index > sorted[i].Index)
                    {
                        removed.Add(sorted[j].Index);
                    }
                    else
                    {
                        removed.Add(sorted[i].Index);
                        break;
                    }
                }
            }
        }

        return removed.ToList();
    }

    /// <summary>
    /// Picks the lexicographically smaller of two signatures, so a shape that
    /// can be described in two directions (a reversed polyline) gets one signature.
    /// </summary>
    /// <param name="first">One description.</param>
    /// <param name="second">The other description.</param>
    /// <returns>The smaller of the two.</returns>
    public static IReadOnlyList<double> Canonical(IReadOnlyList<double> first, IReadOnlyList<double> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        for (int i = 0; i < Math.Min(first.Count, second.Count); i++)
        {
            if (first[i] != second[i])
            {
                return first[i] < second[i] ? first : second;
            }
        }

        return first.Count <= second.Count ? first : second;
    }

    private static bool AreEqual(IReadOnlyList<double> a, IReadOnlyList<double> b, double tolerance)
    {
        for (int k = 0; k < a.Count; k++)
        {
            if (Math.Abs(a[k] - b[k]) > tolerance)
            {
                return false;
            }
        }

        return true;
    }
}

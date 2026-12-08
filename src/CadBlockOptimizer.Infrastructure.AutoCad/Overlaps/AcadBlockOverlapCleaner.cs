using System.Globalization;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.Geometry;
using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Overlaps;
using CadBlockOptimizer.Infrastructure.AutoCad.Conversion;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Overlaps;

/// <summary>
/// Deletes duplicate objects and combines overlapping collinear lines in a
/// static block definition.
/// </summary>
/// <remarks>
/// The geometry is reduced to numbers and compared by
/// <see cref="DuplicateFinder"/> and <see cref="CollinearLineMerger"/>.
/// Supported: lines, arcs, circles, ellipses, lightweight polylines, points
/// and nested block references. Other objects (text, hatches, dimensions,
/// attribute definitions, ...) are never touched. Objects are only combined
/// when layer, color, linetype, linetype scale, lineweight, transparency and
/// thickness are equal.
/// </remarks>
public sealed class AcadBlockOverlapCleaner : IBlockOverlapCleaner
{
    private readonly Database _database;

    /// <summary>Initializes the cleaner.</summary>
    /// <param name="database">The drawing database.</param>
    /// <exception cref="ArgumentNullException"><paramref name="database"/> is <see langword="null"/>.</exception>
    public AcadBlockOverlapCleaner(Database database)
    {
        ArgumentNullException.ThrowIfNull(database);
        _database = database;
    }

    /// <inheritdoc />
    public OverlapCleanupResult Clean(BlockDefinitionInfo definition, double tolerance)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tolerance);

        if (definition.IsDynamic)
        {
            throw new BlockEditException($"Block '{definition.Name}' is a dynamic block; its objects are referenced by actions and cannot be combined.");
        }

        using Transaction transaction = _database.TransactionManager.StartTransaction();
        var record = (BlockTableRecord)transaction.GetObject(AcadObjectIdMapper.ToAcad(_database, definition.Id), OpenMode.ForRead);

        var ids = new List<ObjectId>();
        var lines = new List<LineItem>();
        var shapes = new List<ShapeItem>();

        foreach (ObjectId id in record)
        {
            if (transaction.GetObject(id, OpenMode.ForRead) is not Entity entity)
            {
                continue;
            }

            int index = ids.Count;
            ids.Add(id);

            if (entity is Line line)
            {
                lines.Add(new LineItem(
                    index,
                    AcadGeometryConverter.ToDomain(line.StartPoint),
                    AcadGeometryConverter.ToDomain(line.EndPoint),
                    PropertyKey(entity, line.Thickness, line.Normal)));
            }
            else if (Describe(entity) is { } shape)
            {
                shapes.Add(new ShapeItem(index, shape.Kind, PropertyKey(entity, shape.Thickness, normal: null), shape.Signature));
            }
        }

        IReadOnlyList<int> duplicates = DuplicateFinder.FindDuplicates(shapes, tolerance);
        IReadOnlyList<MergedLine> merged = CollinearLineMerger.Merge(lines, tolerance);

        foreach (int index in duplicates.Concat(merged.SelectMany(m => m.RemovedIndices)))
        {
            OpenForWrite(transaction, ids[index]).Erase();
        }

        foreach (MergedLine group in merged)
        {
            var line = (Line)OpenForWrite(transaction, ids[group.KeptIndex]);
            line.StartPoint = new Point3d(group.Start.X, group.Start.Y, group.Start.Z);
            line.EndPoint = new Point3d(group.End.X, group.End.Y, group.End.Z);
        }

        transaction.Commit();
        return new OverlapCleanupResult(duplicates.Count, merged.Sum(m => m.RemovedIndices.Count));
    }

    private static Entity OpenForWrite(Transaction transaction, ObjectId id) =>
        (Entity)transaction.GetObject(id, OpenMode.ForWrite, openErased: false, forceOpenOnLockedLayer: true);

    private static Shape? Describe(Entity entity) => entity switch
    {
        Circle c => new Shape("Circle", c.Thickness, [.. Xyz(c.Center), c.Radius, .. Xyz(c.Normal)]),
        Arc a => new Shape("Arc", a.Thickness, [.. Xyz(a.Center), a.Radius, a.StartAngle, a.EndAngle, .. Xyz(a.Normal)]),
        Ellipse e => new Shape("Ellipse", 0, [.. Xyz(e.Center), .. Xyz(e.MajorAxis), e.RadiusRatio, e.StartParam, e.EndParam, .. Xyz(e.Normal)]),
        DBPoint p => new Shape("Point", p.Thickness, [.. Xyz(p.Position), .. Xyz(p.Normal)]),
        Polyline p => new Shape("Polyline", p.Thickness, PolylineSignature(p)),
        BlockReference r => new Shape("Insert:" + r.BlockTableRecord.Handle, 0, Matrix(r.BlockTransform)),
        _ => null,
    };

    private static double[] PolylineSignature(Polyline polyline)
    {
        int count = polyline.NumberOfVertices;
        var forward = new List<double>(count * 5 + 6);
        var reverse = new List<double>(count * 5 + 6);

        for (int k = 0; k < count; k++)
        {
            Point2d point = polyline.GetPoint2dAt(k);
            forward.AddRange([point.X, point.Y, polyline.GetBulgeAt(k), polyline.GetStartWidthAt(k), polyline.GetEndWidthAt(k)]);
        }

        // Read backwards, segment k runs from vertex n-1-k to n-2-k: its bulge
        // changes sign and its widths swap. A closed polyline would also change
        // its start vertex, so it is only compared in its own direction.
        for (int k = 0; k < count && !polyline.Closed; k++)
        {
            Point2d point = polyline.GetPoint2dAt(count - 1 - k);
            int segment = count - 2 - k;

            reverse.AddRange(segment >= 0
                ? [point.X, point.Y, -polyline.GetBulgeAt(segment), polyline.GetEndWidthAt(segment), polyline.GetStartWidthAt(segment)]
                : [point.X, point.Y, 0, 0, 0]);
        }

        double[] header = [polyline.Closed ? 1 : 0, polyline.Elevation, .. Xyz(polyline.Normal)];
        IReadOnlyList<double> body = polyline.Closed ? forward : DuplicateFinder.Canonical(NormalizeLastVertex(forward), reverse);

        return [.. body, .. header];
    }

    // The bulge and widths stored on the last vertex of an open polyline have
    // no segment, so they are zeroed to compare equal with the reversed reading.
    private static List<double> NormalizeLastVertex(List<double> forward)
    {
        if (forward.Count >= 5)
        {
            forward[^3] = 0;
            forward[^2] = 0;
            forward[^1] = 0;
        }

        return forward;
    }

    private static double[] Xyz(Point3d point) => [point.X, point.Y, point.Z];

    private static double[] Xyz(Vector3d vector) => [vector.X, vector.Y, vector.Z];

    private static double[] Matrix(Matrix3d matrix)
    {
        double[] values = matrix.ToArray();
        return values[..12];
    }

    private static string PropertyKey(Entity entity, double thickness, Vector3d? normal)
    {
        Transparency transparency = entity.Transparency;
        string transparencyKey = transparency.IsByLayer ? "L" : transparency.IsByBlock ? "B" : transparency.Alpha.ToString(CultureInfo.InvariantCulture);

        // A line's normal only matters when it has a thickness (it is extruded along it).
        string normalKey = normal is { } n && thickness != 0
            ? string.Create(CultureInfo.InvariantCulture, $"{n.X:R},{n.Y:R},{n.Z:R}")
            : string.Empty;

        return string.Create(
            CultureInfo.InvariantCulture,
            $"{entity.LayerId.Handle}|{entity.Color}|{entity.LinetypeId.Handle}|{entity.LinetypeScale:R}|{(int)entity.LineWeight}|{transparencyKey}|{thickness:R}|{normalKey}|{entity.Visible}");
    }

    private sealed record Shape(string Kind, double Thickness, IReadOnlyList<double> Signature);
}

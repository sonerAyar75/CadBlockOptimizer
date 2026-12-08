using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Blocks;

public sealed class BlockDefinition
{
    private readonly BlockGeometryCollection _geometry = new();

    public string Id { get; }

    public string Name { get; }

    public Point3D BasePoint { get; private set; }

    public IReadOnlyList<IGeometry3D> Geometries =>
        _geometry.GetAll();

    public int GeometryCount =>
        _geometry.Count;

    public BlockDefinition(
        string id,
        string name,
        Point3D basePoint)
        : this(
            id,
            name,
            basePoint,
            new BlockGeometryCollection())
    {
    }

    public BlockDefinition(
        string id,
        string name,
        Point3D basePoint,
        BlockGeometryCollection geometry)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException(
                "Block definition ID cannot be empty.",
                nameof(id));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Block definition name cannot be empty.",
                nameof(name));
        }

        ArgumentNullException.ThrowIfNull(geometry);

        Id = id;
        Name = name;
        BasePoint = basePoint;
        _geometry = geometry.Copy();
    }

    public void AddGeometry(IGeometry3D geometry)
    {
        _geometry.Add(geometry);
    }

    public void TranslateGeometry(Vector3D offset)
    {
        _geometry.Translate(offset);
    }

    /// <summary>
    /// Makes <paramref name="newBasePoint"/> (given in current local
    /// coordinates) the insertion point of the block. The geometry is
    /// shifted so that this point lands on <see cref="BasePoint"/>;
    /// <see cref="BasePoint"/> itself does not change.
    /// </summary>
    public void ChangeBasePoint(Point3D newBasePoint)
    {
        _geometry.Translate(
            BlockBasePointCalculator.CalculateDefinitionShift(
                BasePoint,
                newBasePoint));
    }
}
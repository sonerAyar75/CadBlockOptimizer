
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Blocks;

public sealed class BlockGeometryCollection
{
    private readonly List<IGeometry3D> _geometries = [];

    public int Count => _geometries.Count;

    public void Add(IGeometry3D geometry)
    {
        ArgumentNullException.ThrowIfNull(geometry);

        _geometries.Add(geometry);
    }

    public IReadOnlyList<IGeometry3D> GetAll()
    {
        return _geometries.AsReadOnly();
    }

    public BlockGeometryCollection Copy()
    {
        var copy = new BlockGeometryCollection();

        foreach (var geometry in _geometries)
        {
            copy.Add(geometry);
        }

        return copy;
    }

    public void Translate(Vector3D offset)
    {
        for (int i = 0; i < _geometries.Count; i++)
        {
            _geometries[i] = _geometries[i].Translate(offset);
        }
    }
}

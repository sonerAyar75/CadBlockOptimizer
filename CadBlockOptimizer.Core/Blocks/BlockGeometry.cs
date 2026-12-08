
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Blocks;

public sealed class BlockGeometry
{
    private readonly List<LineSegment3D> _lines = new();
    private readonly List<Circle3D> _circles = new();
    private readonly List<Arc3D> _arcs = new();

    public int LineCount => _lines.Count;

    public int CircleCount => _circles.Count;

    public int ArcCount => _arcs.Count;

    public IReadOnlyList<LineSegment3D> Lines =>
        _lines.AsReadOnly();

    public IReadOnlyList<Circle3D> Circles =>
        _circles.AsReadOnly();

    public IReadOnlyList<Arc3D> Arcs =>
        _arcs.AsReadOnly();

    public void AddLine(LineSegment3D line)
    {
        _lines.Add(line);
    }

    public void AddCircle(Circle3D circle)
    {
        _circles.Add(circle);
    }

    public void AddArc(Arc3D arc)
    {
        _arcs.Add(arc);
    }
}


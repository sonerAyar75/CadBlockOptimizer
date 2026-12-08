
using CadBlockOptimizer.Core.Blocks;
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Tests.Blocks;

public class BlockGeometryTests
{
    [Fact]
    public void NewBlockGeometry_HasEmptyCollections()
    {
        var geometry = new BlockGeometry();

        Assert.Equal(0, geometry.LineCount);
        Assert.Equal(0, geometry.CircleCount);
        Assert.Equal(0, geometry.ArcCount);
    }

    [Fact]
    public void AddLine_AddsLineToCollection()
    {
        var geometry = new BlockGeometry();

        var line = new LineSegment3D(
            new Point3D(0, 0, 0),
            new Point3D(10, 0, 0));

        geometry.AddLine(line);

        Assert.Equal(1, geometry.LineCount);
        Assert.Equal(line, geometry.Lines[0]);
    }

    [Fact]
    public void AddCircle_AddsCircleToCollection()
    {
        var geometry = new BlockGeometry();

        var circle = new Circle3D(
            new Point3D(10, 20, 0),
            5,
            new Vector3D(0, 0, 1));

        geometry.AddCircle(circle);

        Assert.Equal(1, geometry.CircleCount);
        Assert.Equal(circle, geometry.Circles[0]);
    }

    [Fact]
    public void AddArc_AddsArcToCollection()
    {
        var geometry = new BlockGeometry();

        var arc = new Arc3D(
            new Point3D(10, 20, 0),
            5,
            new Vector3D(0, 0, 1),
            0,
            Math.PI / 2);

        geometry.AddArc(arc);

        Assert.Equal(1, geometry.ArcCount);
        Assert.Equal(arc, geometry.Arcs[0]);
    }

    [Fact]
    public void Collections_CannotBeModifiedExternally()
    {
        var geometry = new BlockGeometry();

        var line = new LineSegment3D(
            new Point3D(0, 0, 0),
            new Point3D(10, 0, 0));

        geometry.AddLine(line);

        var lines = Assert.IsAssignableFrom<IList<LineSegment3D>>(
            geometry.Lines);

        Assert.Throws<NotSupportedException>(() =>
            lines.Add(line));

        Assert.Equal(1, geometry.LineCount);
    }
}


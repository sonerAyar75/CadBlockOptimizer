
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Tests.Geometry;

public class LineSegment3DTests
{
    [Fact]
    public void Constructor_StoresStartAndEndPoints()
    {
        var start = new Point3D(0, 0, 0);
        var end = new Point3D(10, 0, 0);

        var line = new LineSegment3D(start, end);

        Assert.Equal(start, line.StartPoint);
        Assert.Equal(end, line.EndPoint);
    }

    [Fact]
    public void Length_ReturnsCorrectDistance()
    {
        var line = new LineSegment3D(
            new Point3D(0, 0, 0),
            new Point3D(3, 4, 0));

        Assert.Equal(5, line.Length);
    }

    [Fact]
    public void Translate_MovesBothEndpoints()
    {
        var line = new LineSegment3D(
            new Point3D(0, 0, 0),
            new Point3D(10, 0, 0));

        var result = line.Translate(
            new Vector3D(5, 10, 15));

        Assert.Equal(
            new Point3D(5, 10, 15),
            result.StartPoint);

        Assert.Equal(
            new Point3D(15, 10, 15),
            result.EndPoint);
    }

    [Fact]
    public void Translate_PreservesLength()
    {
        var line = new LineSegment3D(
            new Point3D(0, 0, 0),
            new Point3D(3, 4, 0));

        var result = line.Translate(
            new Vector3D(100, 200, 300));

        Assert.Equal(line.Length, result.Length);
    }
}


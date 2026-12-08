
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Tests.Geometry;

public class Arc3DTests
{
    [Fact]
    public void Constructor_StoresAllProperties()
    {
        var center = new Point3D(10, 20, 30);
        var normal = new Vector3D(0, 0, 1);

        var arc = new Arc3D(
            center,
            25,
            normal,
            0,
            Math.PI / 2);

        Assert.Equal(center, arc.Center);
        Assert.Equal(25, arc.Radius);
        Assert.Equal(normal, arc.Normal);
        Assert.Equal(0, arc.StartAngleRadians);
        Assert.Equal(Math.PI / 2, arc.EndAngleRadians);
    }

    [Fact]
    public void Arc3D_IsValueType()
    {
        Assert.True(typeof(Arc3D).IsValueType);
    }


    [Fact]
    public void Translate_MovesCenterAndPreservesArcProperties()
    {
        var arc = new Arc3D(
            new Point3D(10, 20, 30),
            25,
            new Vector3D(0, 0, 1),
            0,
            Math.PI / 2);

        var result = arc.Translate(
            new Vector3D(5, 10, 15));

        Assert.Equal(
            new Point3D(15, 30, 45),
            result.Center);

        Assert.Equal(25, result.Radius);

        Assert.Equal(
            new Vector3D(0, 0, 1),
            result.Normal);

        Assert.Equal(0, result.StartAngleRadians);
        Assert.Equal(Math.PI / 2, result.EndAngleRadians);
    }

}


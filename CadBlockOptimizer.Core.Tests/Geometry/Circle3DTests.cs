
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Tests.Geometry;

public class Circle3DTests
{
    [Fact]
    public void Constructor_StoresCenterRadiusAndNormal()
    {
        var center = new Point3D(10, 20, 30);
        var normal = new Vector3D(0, 0, 1);

        var circle = new Circle3D(
            center,
            25,
            normal);

        Assert.Equal(center, circle.Center);
        Assert.Equal(25, circle.Radius);
        Assert.Equal(normal, circle.Normal);
    }

    [Fact]
    public void Circle3D_IsValueType()
    {
        Assert.True(typeof(Circle3D).IsValueType);
    }


    [Fact]
    public void Translate_MovesCenterAndPreservesRadiusAndNormal()
    {
        var circle = new Circle3D(
            new Point3D(10, 20, 30),
            25,
            new Vector3D(0, 0, 1));

        var result = circle.Translate(
            new Vector3D(5, 10, 15));

        Assert.Equal(
            new Point3D(15, 30, 45),
            result.Center);

        Assert.Equal(25, result.Radius);

        Assert.Equal(
            new Vector3D(0, 0, 1),
            result.Normal);
    }

}


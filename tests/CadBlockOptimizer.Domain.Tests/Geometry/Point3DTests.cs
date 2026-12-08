using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Domain.Tests.Geometry;

public class Point3DTests
{
    [Fact]
    public void WithZ_ReplacesOnlyZ()
    {
        Assert.Equal(new Point3D(1, 2, 9), new Point3D(1, 2, 3).WithZ(9));
    }

    [Fact]
    public void DistanceTo_Should_Return_Correct_Distance()
    {
        var a = new Point3D(0, 0, 0);
        var b = new Point3D(3, 4, 12);

        var result = a.DistanceTo(b);

        Assert.Equal(13d, result, 10);
    }

    [Fact]
    public void Subtracting_Two_Points_Should_Return_Vector()
    {
        var a = new Point3D(10, 20, 30);
        var b = new Point3D(2, 5, 10);

        Vector3D result = a - b;

        Assert.Equal(new Vector3D(8, 15, 20), result);
    }

    [Theory]
    [InlineData(0.0009, true)]
    [InlineData(0.0011, false)]
    public void IsEqualTo_Should_Use_Tolerance(double dx, bool expected)
    {
        var a = new Point3D(1, 2, 3);

        Assert.Equal(expected, a.IsEqualTo(new Point3D(1 + dx, 2, 3), 0.001));
    }

    [Fact]
    public void IsEqualTo_Should_Reject_Negative_Tolerance()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Point3D.Origin.IsEqualTo(Point3D.Origin, -1));
    }

    [Fact]
    public void Adding_Vector_To_Point_Should_Return_New_Point()
    {
        var point = new Point3D(10, 20, 30);
        var vector = new Vector3D(5, -5, 10);

        var result = point + vector;

        Assert.Equal(new Point3D(15, 15, 40), result);
    }
}


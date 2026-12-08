
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Tests.Geometry;

public class GeometryComparerTests
{
    private readonly GeometryTolerance _tolerance =
        GeometryTolerance.Default;

    [Fact]
    public void ArePointsEqual_Should_Return_True_Within_Tolerance()
    {
        var first = new Point3D(100, 100, 0);
        var second = new Point3D(100.0005, 100.0005, 0);

        var result = GeometryComparer.ArePointsEqual(
            first, second, _tolerance);

        Assert.True(result);
    }

    [Fact]
    public void ArePointsEqual_Should_Return_False_Outside_Tolerance()
    {
        var first = new Point3D(100, 100, 0);
        var second = new Point3D(100.002, 100, 0);

        var result = GeometryComparer.ArePointsEqual(
            first, second, _tolerance);

        Assert.False(result);
    }

    [Fact]
    public void ArePointsEqual_Should_Include_Z_Distance()
    {
        var first = new Point3D(0, 0, 0);
        var second = new Point3D(0, 0, 0.002);

        var result = GeometryComparer.ArePointsEqual(
            first, second, _tolerance);

        Assert.False(result);
    }

    [Fact]
    public void ArePointsEqual_Should_Accept_Tolerance_Boundary()
    {
        var first = new Point3D(0, 0, 0);
        var second = new Point3D(0.001, 0, 0);

        var result = GeometryComparer.ArePointsEqual(
            first, second, _tolerance);

        Assert.True(result);
    }

    [Fact]
    public void AreVectorsEqual_Should_Return_True_Within_Tolerance()
    {
        var first = new Vector3D(10, 20, 30);
        var second = new Vector3D(10.0005, 20, 30);

        var result = GeometryComparer.AreVectorsEqual(
            first, second, _tolerance);

        Assert.True(result);
    }

    [Fact]
    public void AreVectorsEqual_Should_Return_False_Outside_Tolerance()
    {
        var first = new Vector3D(10, 20, 30);
        var second = new Vector3D(10.002, 20, 30);

        var result = GeometryComparer.AreVectorsEqual(
            first, second, _tolerance);

        Assert.False(result);
    }

    [Fact]
    public void IsZeroLength_Should_Return_True_Within_Tolerance()
    {
        var vector = new Vector3D(0.0005, 0, 0);

        var result = GeometryComparer.IsZeroLength(
            vector, _tolerance);

        Assert.True(result);
    }

    [Fact]
    public void IsZeroLength_Should_Return_False_Outside_Tolerance()
    {
        var vector = new Vector3D(0.002, 0, 0);

        var result = GeometryComparer.IsZeroLength(
            vector, _tolerance);

        Assert.False(result);
    }

    [Fact]
    public void Comparer_Should_Reject_Null_Tolerance()
    {
        var point = new Point3D(0, 0, 0);

        Assert.Throws<ArgumentNullException>(() =>
            GeometryComparer.ArePointsEqual(
                point, point, null!));
    }
}


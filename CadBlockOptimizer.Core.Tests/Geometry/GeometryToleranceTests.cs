
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Tests.Geometry;

public class GeometryToleranceTests
{
    [Fact]
    public void Default_Should_Return_Standard_Tolerances()
    {
        var tolerance = GeometryTolerance.Default;

        Assert.Equal(0.001, tolerance.PointDistance);
        Assert.Equal(0.001, tolerance.LinearDistance);
        Assert.Equal(0.001, tolerance.ZeroLength);
        Assert.Equal(0.0001, tolerance.AngleDegrees);
    }

    [Fact]
    public void Constructor_Should_Accept_Custom_Values()
    {
        var tolerance = new GeometryTolerance(
            pointDistance: 0.01,
            linearDistance: 0.02,
            zeroLength: 0.005,
            angleDegrees: 0.001);

        Assert.Equal(0.01, tolerance.PointDistance);
        Assert.Equal(0.02, tolerance.LinearDistance);
        Assert.Equal(0.005, tolerance.ZeroLength);
        Assert.Equal(0.001, tolerance.AngleDegrees);
    }

    [Fact]
    public void Constructor_Should_Allow_Zero_Tolerance()
    {
        var tolerance = new GeometryTolerance(0, 0, 0, 0);

        Assert.Equal(0, tolerance.PointDistance);
        Assert.Equal(0, tolerance.AngleDegrees);
    }

    [Theory]
    [InlineData(-0.001)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Constructor_Should_Reject_Invalid_Linear_Tolerance(
        double value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new GeometryTolerance(value, 0.001, 0.001, 0.0001));
    }

    [Theory]
    [InlineData(-0.001)]
    [InlineData(180.001)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Constructor_Should_Reject_Invalid_Angle_Tolerance(
        double value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new GeometryTolerance(0.001, 0.001, 0.001, value));
    }

    [Fact]
    public void Default_Should_Be_Immutable()
    {
        var first = GeometryTolerance.Default;
        var second = GeometryTolerance.Default;

        Assert.Same(first, second);
    }
}


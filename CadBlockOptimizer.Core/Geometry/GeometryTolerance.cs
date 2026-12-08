
namespace CadBlockOptimizer.Core.Geometry;

public sealed record GeometryTolerance
{
    public double PointDistance { get; }
    public double LinearDistance { get; }
    public double ZeroLength { get; }
    public double AngleDegrees { get; }

    public static GeometryTolerance Default { get; } =
        new(
            pointDistance: 0.001,
            linearDistance: 0.001,
            zeroLength: 0.001,
            angleDegrees: 0.0001);

    public GeometryTolerance(
        double pointDistance,
        double linearDistance,
        double zeroLength,
        double angleDegrees)
    {
        ValidateLength(nameof(pointDistance), pointDistance);
        ValidateLength(nameof(linearDistance), linearDistance);
        ValidateLength(nameof(zeroLength), zeroLength);

        if (!double.IsFinite(angleDegrees) ||
            angleDegrees < 0 ||
            angleDegrees > 180)
        {
            throw new ArgumentOutOfRangeException(
                nameof(angleDegrees));
        }

        PointDistance = pointDistance;
        LinearDistance = linearDistance;
        ZeroLength = zeroLength;
        AngleDegrees = angleDegrees;
    }

    private static void ValidateLength(
        string parameterName,
        double value)
    {
        if (!double.IsFinite(value) || value < 0)
        {
            throw new ArgumentOutOfRangeException(
                parameterName);
        }
    }
}


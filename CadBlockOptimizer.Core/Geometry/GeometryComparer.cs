
namespace CadBlockOptimizer.Core.Geometry;

public static class GeometryComparer
{
    public static bool ArePointsEqual(
        Point3D first,
        Point3D second,
        GeometryTolerance tolerance)
    {
        ArgumentNullException.ThrowIfNull(tolerance);

        return first.DistanceTo(second)
            <= tolerance.PointDistance;
    }

    public static bool AreVectorsEqual(
        Vector3D first,
        Vector3D second,
        GeometryTolerance tolerance)
    {
        ArgumentNullException.ThrowIfNull(tolerance);

        return (first - second).Length
            <= tolerance.LinearDistance;
    }

    public static bool IsZeroLength(
        Vector3D vector,
        GeometryTolerance tolerance)
    {
        ArgumentNullException.ThrowIfNull(tolerance);

        return vector.Length
            <= tolerance.ZeroLength;
    }
}


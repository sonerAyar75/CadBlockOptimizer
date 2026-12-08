
namespace CadBlockOptimizer.Core.Geometry;

public readonly record struct Arc3D(
    Point3D Center,
    double Radius,
    Vector3D Normal,
    double StartAngleRadians,
    double EndAngleRadians)
    : IGeometry3D
{
    public Arc3D Translate(Vector3D offset)
    {
        return new Arc3D(
            Center + offset,
            Radius,
            Normal,
            StartAngleRadians,
            EndAngleRadians);
    }

    IGeometry3D IGeometry3D.Translate(Vector3D offset)
    {
        return Translate(offset);
    }
}



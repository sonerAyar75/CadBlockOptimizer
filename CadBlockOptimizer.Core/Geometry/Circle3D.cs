
namespace CadBlockOptimizer.Core.Geometry;

public readonly record struct Circle3D(
    Point3D Center,
    double Radius,
    Vector3D Normal)
    : IGeometry3D
{
    public Circle3D Translate(Vector3D offset)
    {
        return new Circle3D(
            Center + offset,
            Radius,
            Normal);
    }

    IGeometry3D IGeometry3D.Translate(Vector3D offset)
    {
        return Translate(offset);
    }
}



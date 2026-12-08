
namespace CadBlockOptimizer.Core.Geometry;

public readonly record struct Point3D(
    double X,
    double Y,
    double Z)
{
    public double DistanceTo(Point3D other)
    {
        double dx = X - other.X;
        double dy = Y - other.Y;
        double dz = Z - other.Z;

        return Math.Sqrt(
            dx * dx +
            dy * dy +
            dz * dz);
    }

    public static Vector3D operator -(
        Point3D a,
        Point3D b)
    {
        return new Vector3D(
            a.X - b.X,
            a.Y - b.Y,
            a.Z - b.Z);
    }

    public static Point3D operator +(
        Point3D point,
        Vector3D vector)
    {
        return new Point3D(
            point.X + vector.X,
            point.Y + vector.Y,
            point.Z + vector.Z);
    }

    public static Point3D operator -(
        Point3D point,
        Vector3D vector)
    {
        return new Point3D(
            point.X - vector.X,
            point.Y - vector.Y,
            point.Z - vector.Z);
    }
}


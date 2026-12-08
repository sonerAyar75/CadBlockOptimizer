
namespace CadBlockOptimizer.Core.Geometry;

public readonly record struct Vector3D(
    double X,
    double Y,
    double Z)
{
    public double LengthSquared =>
        X * X + Y * Y + Z * Z;

    public double Length =>
        Math.Sqrt(LengthSquared);

    public static Vector3D operator +(
        Vector3D a,
        Vector3D b)
    {
        return new Vector3D(
            a.X + b.X,
            a.Y + b.Y,
            a.Z + b.Z);
    }

    public static Vector3D operator -(
        Vector3D a,
        Vector3D b)
    {
        return new Vector3D(
            a.X - b.X,
            a.Y - b.Y,
            a.Z - b.Z);
    }

    public static Vector3D operator *(
        Vector3D vector,
        double scalar)
    {
        return new Vector3D(
            vector.X * scalar,
            vector.Y * scalar,
            vector.Z * scalar);
    }
}


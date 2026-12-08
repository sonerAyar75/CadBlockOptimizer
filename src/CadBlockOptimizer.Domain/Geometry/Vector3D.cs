namespace CadBlockOptimizer.Domain.Geometry;

/// <summary>
/// An immutable direction and magnitude in 3D space.
/// </summary>
/// <remarks>
/// Unlike <see cref="Point3D"/>, a vector is not affected by the translation
/// part of a <see cref="Transform3D"/>.
/// </remarks>
/// <param name="X">The X component.</param>
/// <param name="Y">The Y component.</param>
/// <param name="Z">The Z component.</param>
public readonly record struct Vector3D(double X, double Y, double Z)
{
    /// <summary>The zero vector (0, 0, 0).</summary>
    public static Vector3D Zero { get; } = new(0, 0, 0);

    /// <summary>Gets the squared length; cheaper than <see cref="Length"/>.</summary>
    public double LengthSquared => X * X + Y * Y + Z * Z;

    /// <summary>Gets the Euclidean length.</summary>
    public double Length => Math.Sqrt(LengthSquared);

    /// <summary>Adds two vectors component-wise.</summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The sum <c>a + b</c>.</returns>
    public static Vector3D operator +(Vector3D a, Vector3D b) =>
        new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

    /// <summary>Subtracts two vectors component-wise.</summary>
    /// <param name="a">The vector to subtract from.</param>
    /// <param name="b">The vector to subtract.</param>
    /// <returns>The difference <c>a - b</c>.</returns>
    public static Vector3D operator -(Vector3D a, Vector3D b) =>
        new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

    /// <summary>Reverses the direction of a vector.</summary>
    /// <param name="vector">The vector to negate.</param>
    /// <returns>The vector <c>-vector</c>.</returns>
    public static Vector3D operator -(Vector3D vector) =>
        new(-vector.X, -vector.Y, -vector.Z);

    /// <summary>Multiplies a vector by a scalar.</summary>
    /// <param name="vector">The vector to scale.</param>
    /// <param name="scalar">The scale factor.</param>
    /// <returns>The scaled vector.</returns>
    public static Vector3D operator *(Vector3D vector, double scalar) =>
        new(vector.X * scalar, vector.Y * scalar, vector.Z * scalar);

    /// <summary>Computes the dot product.</summary>
    /// <param name="other">The other vector.</param>
    /// <returns>The dot product.</returns>
    public double Dot(Vector3D other) => (X * other.X) + (Y * other.Y) + (Z * other.Z);

    /// <summary>Computes the cross product <c>this × other</c>.</summary>
    /// <param name="other">The other vector.</param>
    /// <returns>The cross product.</returns>
    public Vector3D Cross(Vector3D other) => new(
        (Y * other.Z) - (Z * other.Y),
        (Z * other.X) - (X * other.Z),
        (X * other.Y) - (Y * other.X));
}

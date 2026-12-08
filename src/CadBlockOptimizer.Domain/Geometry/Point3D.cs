namespace CadBlockOptimizer.Domain.Geometry;

/// <summary>
/// An immutable location in 3D space.
/// </summary>
/// <param name="X">The X coordinate.</param>
/// <param name="Y">The Y coordinate.</param>
/// <param name="Z">The Z coordinate.</param>
public readonly record struct Point3D(double X, double Y, double Z)
{
    /// <summary>The origin (0, 0, 0).</summary>
    public static Point3D Origin { get; } = new(0, 0, 0);

    /// <summary>Returns a copy of this point with a different Z coordinate.</summary>
    /// <param name="z">The new Z coordinate.</param>
    /// <returns>The point (X, Y, <paramref name="z"/>).</returns>
    public Point3D WithZ(double z) => new(X, Y, z);

    /// <summary>Gets the Euclidean distance to another point.</summary>
    /// <param name="other">The other point.</param>
    /// <returns>The distance, always zero or positive.</returns>
    public double DistanceTo(Point3D other) => (this - other).Length;

    /// <summary>
    /// Determines whether another point lies within <paramref name="tolerance"/>
    /// of this point.
    /// </summary>
    /// <param name="other">The point to compare with.</param>
    /// <param name="tolerance">The maximum allowed distance; must be zero or positive.</param>
    /// <returns><see langword="true"/> when the points are considered equal.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="tolerance"/> is negative or not finite.
    /// </exception>
    public bool IsEqualTo(Point3D other, double tolerance)
    {
        if (!double.IsFinite(tolerance) || tolerance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tolerance), tolerance, "Tolerance must be a finite, non-negative number.");
        }

        return DistanceTo(other) <= tolerance;
    }

    /// <summary>Gets the vector that leads from <paramref name="b"/> to <paramref name="a"/>.</summary>
    /// <param name="a">The end point.</param>
    /// <param name="b">The start point.</param>
    /// <returns>The vector <c>a - b</c>.</returns>
    public static Vector3D operator -(Point3D a, Point3D b) =>
        new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

    /// <summary>Moves a point by a vector.</summary>
    /// <param name="point">The point to move.</param>
    /// <param name="vector">The displacement.</param>
    /// <returns>The moved point.</returns>
    public static Point3D operator +(Point3D point, Vector3D vector) =>
        new(point.X + vector.X, point.Y + vector.Y, point.Z + vector.Z);

    /// <summary>Moves a point by the opposite of a vector.</summary>
    /// <param name="point">The point to move.</param>
    /// <param name="vector">The displacement to subtract.</param>
    /// <returns>The moved point.</returns>
    public static Point3D operator -(Point3D point, Vector3D vector) =>
        new(point.X - vector.X, point.Y - vector.Y, point.Z - vector.Z);
}

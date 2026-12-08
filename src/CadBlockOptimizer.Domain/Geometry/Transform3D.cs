namespace CadBlockOptimizer.Domain.Geometry;

/// <summary>
/// An immutable affine 3D transformation stored as a 4x4 row-major matrix
/// whose last row is always (0, 0, 0, 1).
/// </summary>
/// <remarks>
/// Points are treated as column vectors, so <c>a * b</c> applies
/// <c>b</c> first and <c>a</c> second. This matches the convention of
/// AutoCAD's <c>Matrix3d</c>, which lets a block reference transform be
/// copied into the domain without reinterpretation.
/// </remarks>
public sealed class Transform3D
{
    private const int Size = 4;

    private readonly double[,] _m;

    private Transform3D(double[,] matrix)
    {
        _m = matrix;
    }

    /// <summary>Gets the transform that leaves every point unchanged.</summary>
    public static Transform3D Identity { get; } = new(new double[,]
    {
        { 1, 0, 0, 0 },
        { 0, 1, 0, 0 },
        { 0, 0, 1, 0 },
        { 0, 0, 0, 1 },
    });

    /// <summary>
    /// Creates a transform from 16 values in row-major order (row 0 first).
    /// </summary>
    /// <param name="values">Exactly 16 finite values; the last row must be 0, 0, 0, 1.</param>
    /// <returns>The new transform.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// The count is not 16, a value is not finite, or the matrix is not affine.
    /// </exception>
    public static Transform3D FromRowMajor(IReadOnlyList<double> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Count != Size * Size)
        {
            throw new ArgumentException("A 4x4 transform needs exactly 16 values.", nameof(values));
        }

        var matrix = new double[Size, Size];

        for (int i = 0; i < values.Count; i++)
        {
            if (!double.IsFinite(values[i]))
            {
                throw new ArgumentException("Transform values must be finite.", nameof(values));
            }

            matrix[i / Size, i % Size] = values[i];
        }

        if (matrix[3, 0] != 0 || matrix[3, 1] != 0 || matrix[3, 2] != 0 || matrix[3, 3] != 1)
        {
            throw new ArgumentException("Only affine transforms (last row 0, 0, 0, 1) are supported.", nameof(values));
        }

        return new Transform3D(matrix);
    }

    /// <summary>Creates a translation.</summary>
    /// <param name="x">Displacement along X.</param>
    /// <param name="y">Displacement along Y.</param>
    /// <param name="z">Displacement along Z.</param>
    /// <returns>The translation transform.</returns>
    public static Transform3D CreateTranslation(double x, double y, double z) => new(new double[,]
    {
        { 1, 0, 0, x },
        { 0, 1, 0, y },
        { 0, 0, 1, z },
        { 0, 0, 0, 1 },
    });

    /// <summary>Creates a translation.</summary>
    /// <param name="offset">The displacement.</param>
    /// <returns>The translation transform.</returns>
    public static Transform3D CreateTranslation(Vector3D offset) =>
        CreateTranslation(offset.X, offset.Y, offset.Z);

    /// <summary>Creates a scale about the origin.</summary>
    /// <param name="x">Scale factor along X.</param>
    /// <param name="y">Scale factor along Y.</param>
    /// <param name="z">Scale factor along Z.</param>
    /// <returns>The scale transform.</returns>
    public static Transform3D CreateScale(double x, double y, double z) => new(new double[,]
    {
        { x, 0, 0, 0 },
        { 0, y, 0, 0 },
        { 0, 0, z, 0 },
        { 0, 0, 0, 1 },
    });

    /// <summary>Creates a counter-clockwise rotation about the X axis.</summary>
    /// <param name="radians">The rotation angle in radians.</param>
    /// <returns>The rotation transform.</returns>
    public static Transform3D CreateRotationX(double radians)
    {
        double c = Math.Cos(radians);
        double s = Math.Sin(radians);

        return new(new double[,]
        {
            { 1, 0, 0, 0 },
            { 0, c, -s, 0 },
            { 0, s, c, 0 },
            { 0, 0, 0, 1 },
        });
    }

    /// <summary>Creates a counter-clockwise rotation about the Y axis.</summary>
    /// <param name="radians">The rotation angle in radians.</param>
    /// <returns>The rotation transform.</returns>
    public static Transform3D CreateRotationY(double radians)
    {
        double c = Math.Cos(radians);
        double s = Math.Sin(radians);

        return new(new double[,]
        {
            { c, 0, s, 0 },
            { 0, 1, 0, 0 },
            { -s, 0, c, 0 },
            { 0, 0, 0, 1 },
        });
    }

    /// <summary>Creates a counter-clockwise rotation about the Z axis.</summary>
    /// <param name="radians">The rotation angle in radians.</param>
    /// <returns>The rotation transform.</returns>
    public static Transform3D CreateRotationZ(double radians)
    {
        double c = Math.Cos(radians);
        double s = Math.Sin(radians);

        return new(new double[,]
        {
            { c, -s, 0, 0 },
            { s, c, 0, 0 },
            { 0, 0, 1, 0 },
            { 0, 0, 0, 1 },
        });
    }

    /// <summary>Applies the full transform (including translation) to a point.</summary>
    /// <param name="point">The point to transform.</param>
    /// <returns>The transformed point.</returns>
    public Point3D TransformPoint(Point3D point) => new(
        _m[0, 0] * point.X + _m[0, 1] * point.Y + _m[0, 2] * point.Z + _m[0, 3],
        _m[1, 0] * point.X + _m[1, 1] * point.Y + _m[1, 2] * point.Z + _m[1, 3],
        _m[2, 0] * point.X + _m[2, 1] * point.Y + _m[2, 2] * point.Z + _m[2, 3]);

    /// <summary>
    /// Applies only the linear part (rotation, scale, mirror) to a vector;
    /// translation is ignored.
    /// </summary>
    /// <param name="vector">The vector to transform.</param>
    /// <returns>The transformed vector.</returns>
    public Vector3D TransformVector(Vector3D vector) => new(
        _m[0, 0] * vector.X + _m[0, 1] * vector.Y + _m[0, 2] * vector.Z,
        _m[1, 0] * vector.X + _m[1, 1] * vector.Y + _m[1, 2] * vector.Z,
        _m[2, 0] * vector.X + _m[2, 1] * vector.Y + _m[2, 2] * vector.Z);

    /// <summary>Composes two transforms: the result applies <paramref name="other"/> first, then this one.</summary>
    /// <param name="other">The transform applied first.</param>
    /// <returns>The composed transform <c>this * other</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
    public Transform3D Multiply(Transform3D other)
    {
        ArgumentNullException.ThrowIfNull(other);

        var result = new double[Size, Size];

        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                for (int k = 0; k < Size; k++)
                {
                    result[row, col] += _m[row, k] * other._m[k, col];
                }
            }
        }

        return new Transform3D(result);
    }

    /// <summary>Attempts to compute the inverse transform.</summary>
    /// <param name="inverse">
    /// When this method returns <see langword="true"/>, the inverse; otherwise <see langword="null"/>.
    /// </param>
    /// <returns><see langword="false"/> when the transform is singular (for example a zero scale).</returns>
    public bool TryInvert([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out Transform3D? inverse)
    {
        double a = _m[0, 0], b = _m[0, 1], c = _m[0, 2];
        double d = _m[1, 0], e = _m[1, 1], f = _m[1, 2];
        double g = _m[2, 0], h = _m[2, 1], i = _m[2, 2];

        double det = a * (e * i - f * h) - b * (d * i - f * g) + c * (d * h - e * g);

        if (!double.IsFinite(det) || det == 0)
        {
            inverse = null;
            return false;
        }

        double invDet = 1.0 / det;
        var r = new double[Size, Size];

        r[0, 0] = (e * i - f * h) * invDet;
        r[0, 1] = (c * h - b * i) * invDet;
        r[0, 2] = (b * f - c * e) * invDet;
        r[1, 0] = (f * g - d * i) * invDet;
        r[1, 1] = (a * i - c * g) * invDet;
        r[1, 2] = (c * d - a * f) * invDet;
        r[2, 0] = (d * h - e * g) * invDet;
        r[2, 1] = (b * g - a * h) * invDet;
        r[2, 2] = (a * e - b * d) * invDet;

        double tx = _m[0, 3], ty = _m[1, 3], tz = _m[2, 3];

        r[0, 3] = -(r[0, 0] * tx + r[0, 1] * ty + r[0, 2] * tz);
        r[1, 3] = -(r[1, 0] * tx + r[1, 1] * ty + r[1, 2] * tz);
        r[2, 3] = -(r[2, 0] * tx + r[2, 1] * ty + r[2, 2] * tz);
        r[3, 3] = 1;

        inverse = new Transform3D(r);
        return true;
    }

    /// <summary>Composes two transforms; see <see cref="Multiply(Transform3D)"/>.</summary>
    /// <param name="a">The transform applied second.</param>
    /// <param name="b">The transform applied first.</param>
    /// <returns>The composed transform.</returns>
    public static Transform3D operator *(Transform3D a, Transform3D b)
    {
        ArgumentNullException.ThrowIfNull(a);
        return a.Multiply(b);
    }
}

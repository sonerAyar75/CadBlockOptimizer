
namespace CadBlockOptimizer.Core.Geometry;

public sealed class Transform3D
{
    private readonly double[,] _m;

    private Transform3D(double[,] matrix)
    {
        _m = (double[,])matrix.Clone();
    }

    public static Transform3D Identity =>
        new(new double[,]
        {
            { 1, 0, 0, 0 },
            { 0, 1, 0, 0 },
            { 0, 0, 1, 0 },
            { 0, 0, 0, 1 }
        });

    /// <summary>
    /// Creates a transform from 16 values in row-major order
    /// (row 0 first). The last row must be 0, 0, 0, 1.
    /// </summary>
    public static Transform3D FromRowMajor(IReadOnlyList<double> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Count != 16)
        {
            throw new ArgumentException(
                "A 4x4 transform needs exactly 16 values.",
                nameof(values));
        }

        var matrix = new double[4, 4];

        for (int i = 0; i < 16; i++)
        {
            if (!double.IsFinite(values[i]))
            {
                throw new ArgumentException(
                    "Transform values must be finite.",
                    nameof(values));
            }

            matrix[i / 4, i % 4] = values[i];
        }

        if (matrix[3, 0] != 0 || matrix[3, 1] != 0 ||
            matrix[3, 2] != 0 || matrix[3, 3] != 1)
        {
            throw new ArgumentException(
                "Only affine transforms (last row 0, 0, 0, 1) are supported.",
                nameof(values));
        }

        return new Transform3D(matrix);
    }

    public static Transform3D CreateTranslation(
        double x, double y, double z)
    {
        return new(new double[,]
        {
            { 1, 0, 0, x },
            { 0, 1, 0, y },
            { 0, 0, 1, z },
            { 0, 0, 0, 1 }
        });
    }

    public static Transform3D CreateScale(
        double x, double y, double z)
    {
        return new(new double[,]
        {
            { x, 0, 0, 0 },
            { 0, y, 0, 0 },
            { 0, 0, z, 0 },
            { 0, 0, 0, 1 }
        });
    }

    public static Transform3D CreateRotationX(double radians)
    {
        double c = Math.Cos(radians);
        double s = Math.Sin(radians);

        return new(new double[,]
        {
            { 1, 0, 0, 0 },
            { 0, c, -s, 0 },
            { 0, s, c, 0 },
            { 0, 0, 0, 1 }
        });
    }

    public static Transform3D CreateRotationY(double radians)
    {
        double c = Math.Cos(radians);
        double s = Math.Sin(radians);

        return new(new double[,]
        {
            { c, 0, s, 0 },
            { 0, 1, 0, 0 },
            { -s, 0, c, 0 },
            { 0, 0, 0, 1 }
        });
    }

    public static Transform3D CreateRotationZ(double radians)
    {
        double c = Math.Cos(radians);
        double s = Math.Sin(radians);

        return new(new double[,]
        {
            { c, -s, 0, 0 },
            { s, c, 0, 0 },
            { 0, 0, 1, 0 },
            { 0, 0, 0, 1 }
        });
    }

    public Point3D TransformPoint(Point3D point)
    {
        double x = _m[0, 0] * point.X
                 + _m[0, 1] * point.Y
                 + _m[0, 2] * point.Z
                 + _m[0, 3];

        double y = _m[1, 0] * point.X
                 + _m[1, 1] * point.Y
                 + _m[1, 2] * point.Z
                 + _m[1, 3];

        double z = _m[2, 0] * point.X
                 + _m[2, 1] * point.Y
                 + _m[2, 2] * point.Z
                 + _m[2, 3];

        return new Point3D(x, y, z);
    }

    public Vector3D TransformVector(Vector3D vector)
    {
        double x = _m[0, 0] * vector.X
                 + _m[0, 1] * vector.Y
                 + _m[0, 2] * vector.Z;

        double y = _m[1, 0] * vector.X
                 + _m[1, 1] * vector.Y
                 + _m[1, 2] * vector.Z;

        double z = _m[2, 0] * vector.X
                 + _m[2, 1] * vector.Y
                 + _m[2, 2] * vector.Z;

        return new Vector3D(x, y, z);
    }

    // A * B: first B, then A.
    public Transform3D Multiply(Transform3D other)
    {
        ArgumentNullException.ThrowIfNull(other);

        var result = new double[4, 4];

        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                for (int k = 0; k < 4; k++)
                {
                    result[row, col] +=
                        _m[row, k] * other._m[k, col];
                }
            }
        }

        return new Transform3D(result);
    }

    public bool TryInvert(out Transform3D inverse)
    {
        double a = _m[0, 0], b = _m[0, 1], c = _m[0, 2];
        double d = _m[1, 0], e = _m[1, 1], f = _m[1, 2];
        double g = _m[2, 0], h = _m[2, 1], i = _m[2, 2];

        double det =
            a * (e * i - f * h) -
            b * (d * i - f * g) +
            c * (d * h - e * g);

        if (!double.IsFinite(det) || det == 0)
        {
            inverse = null!;
            return false;
        }

        double invDet = 1.0 / det;

        var r = new double[4, 4];

        r[0, 0] = (e * i - f * h) * invDet;
        r[0, 1] = (c * h - b * i) * invDet;
        r[0, 2] = (b * f - c * e) * invDet;

        r[1, 0] = (f * g - d * i) * invDet;
        r[1, 1] = (a * i - c * g) * invDet;
        r[1, 2] = (c * d - a * f) * invDet;

        r[2, 0] = (d * h - e * g) * invDet;
        r[2, 1] = (b * g - a * h) * invDet;
        r[2, 2] = (a * e - b * d) * invDet;

        double tx = _m[0, 3];
        double ty = _m[1, 3];
        double tz = _m[2, 3];

        r[0, 3] = -(r[0, 0] * tx + r[0, 1] * ty + r[0, 2] * tz);
        r[1, 3] = -(r[1, 0] * tx + r[1, 1] * ty + r[1, 2] * tz);
        r[2, 3] = -(r[2, 0] * tx + r[2, 1] * ty + r[2, 2] * tz);

        r[3, 3] = 1;

        inverse = new Transform3D(r);
        return true;
    }

    public static Transform3D operator *(
        Transform3D a, Transform3D b)
    {
        return a.Multiply(b);
    }
}


using Autodesk.AutoCAD.Geometry;
using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Conversion;

/// <summary>
/// Converts between AutoCAD geometry types and domain geometry types.
/// </summary>
public static class AcadGeometryConverter
{
    /// <summary>Converts an AutoCAD point to a domain point.</summary>
    /// <param name="point">The AutoCAD point.</param>
    /// <returns>The equivalent domain point.</returns>
    public static Point3D ToDomain(Point3d point) => new(point.X, point.Y, point.Z);

    /// <summary>Converts a domain vector to an AutoCAD vector.</summary>
    /// <param name="vector">The domain vector.</param>
    /// <returns>The equivalent AutoCAD vector.</returns>
    public static Vector3d ToAcad(Vector3D vector) => new(vector.X, vector.Y, vector.Z);

    /// <summary>Converts an AutoCAD matrix to a domain transform.</summary>
    /// <param name="matrix">An affine AutoCAD matrix, such as <c>BlockReference.BlockTransform</c>.</param>
    /// <returns>The equivalent domain transform.</returns>
    public static Transform3D ToDomain(Matrix3d matrix)
    {
        var values = new double[16];

        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                values[(row * 4) + col] = matrix[row, col];
            }
        }

        return Transform3D.FromRowMajor(values);
    }
}

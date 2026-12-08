using Autodesk.AutoCAD.Geometry;
using CoreGeometry = CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Application;

/// <summary>
/// Converts between AutoCAD geometry types and the Core geometry types.
/// </summary>
internal static class AcadGeometryConverter
{
    public static CoreGeometry.Point3D ToCore(Point3d point) =>
        new(point.X, point.Y, point.Z);

    public static Vector3d ToAcad(CoreGeometry.Vector3D vector) =>
        new(vector.X, vector.Y, vector.Z);

    public static CoreGeometry.Transform3D ToCore(Matrix3d matrix)
    {
        var values = new double[16];

        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                values[row * 4 + col] = matrix[row, col];
            }
        }

        return CoreGeometry.Transform3D.FromRowMajor(values);
    }
}

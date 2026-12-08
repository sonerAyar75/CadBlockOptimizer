using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Flattening;

/// <summary>Small helpers shared by the entity flatteners.</summary>
internal static class Elevation
{
    /// <summary>The Z difference below which a point counts as on the target plane.</summary>
    public const double Tolerance = 1e-8;

    /// <summary>Determines whether <paramref name="z"/> equals <paramref name="elevation"/> within <see cref="Tolerance"/>.</summary>
    /// <param name="z">The value to test.</param>
    /// <param name="elevation">The target Z.</param>
    /// <returns><see langword="true"/> when the values match.</returns>
    public static bool IsAt(double z, double elevation) => Math.Abs(z - elevation) <= Tolerance;

    /// <summary>Returns <paramref name="point"/> with its Z replaced by <paramref name="elevation"/>.</summary>
    /// <param name="point">The point.</param>
    /// <param name="elevation">The new Z.</param>
    /// <returns>The projected point.</returns>
    public static Point3d Project(Point3d point, double elevation) => new(point.X, point.Y, elevation);

    /// <summary>
    /// Moves a planar entity along Z so that a point currently at
    /// <paramref name="currentZ"/> ends up at <paramref name="elevation"/>.
    /// </summary>
    /// <param name="entity">The entity, opened for write.</param>
    /// <param name="currentZ">The Z of the entity's plane.</param>
    /// <param name="elevation">The target Z.</param>
    /// <returns><see cref="FlattenOutcome.AlreadyFlat"/> or <see cref="FlattenOutcome.Flattened"/>.</returns>
    public static FlattenOutcome MoveTo(Entity entity, double currentZ, double elevation)
    {
        if (IsAt(currentZ, elevation))
        {
            return FlattenOutcome.AlreadyFlat;
        }

        entity.TransformBy(Matrix3d.Displacement(new Vector3d(0, 0, elevation - currentZ)));
        return FlattenOutcome.Flattened;
    }

    /// <summary>Determines whether a plane normal points along the Z axis (either direction).</summary>
    /// <param name="normal">The normal to test.</param>
    /// <returns><see langword="true"/> for a horizontal plane.</returns>
    public static bool IsHorizontal(Vector3d normal) => normal.IsParallelTo(Vector3d.ZAxis);
}

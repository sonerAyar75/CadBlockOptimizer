using Autodesk.AutoCAD.DatabaseServices;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Flattening;

/// <summary>
/// Fallback for any other entity (text, attribute definitions, hatches,
/// dimensions, points, 2D solids, ...): when its extents have no height, the
/// entity is moved along Z onto the target plane.
/// </summary>
/// <remarks>
/// Entities with a height (tilted or truly 3D objects) and entities without
/// extents are skipped. Register this flattener last.
/// </remarks>
public sealed class ExtentsFlattener : IEntityFlattener
{
    /// <inheritdoc />
    public bool CanFlatten(Entity entity) => entity is not null;

    /// <inheritdoc />
    public FlattenOutcome Flatten(Entity entity, double elevation)
    {
        ArgumentNullException.ThrowIfNull(entity);

        Autodesk.AutoCAD.DatabaseServices.Extents3d extents;

        try
        {
            extents = entity.GeometricExtents;
        }
        catch (Autodesk.AutoCAD.Runtime.Exception)
        {
            // Empty text, rays and construction lines have no extents.
            return FlattenOutcome.Skipped;
        }

        return Elevation.IsAt(extents.MinPoint.Z, extents.MaxPoint.Z)
            ? Elevation.MoveTo(entity, extents.MinPoint.Z, elevation)
            : FlattenOutcome.Skipped;
    }
}

using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Flattening;

/// <summary>
/// Moves a planar curve whose plane is horizontal along Z: arcs and circles
/// (center), ellipses, lightweight and 2D polylines (elevation).
/// </summary>
/// <remarks>
/// A curve on a tilted plane is skipped, because flattening it would change
/// its shape (a tilted circle would become an ellipse).
/// </remarks>
public sealed class PlanarCurveFlattener : IEntityFlattener
{
    /// <inheritdoc />
    public bool CanFlatten(Entity entity) => entity is Curve { IsPlanar: true };

    /// <inheritdoc />
    public FlattenOutcome Flatten(Entity entity, double elevation)
    {
        var curve = (Curve)entity;
        Plane plane;

        try
        {
            plane = curve.GetPlane();
        }
        catch (Autodesk.AutoCAD.Runtime.Exception)
        {
            // Degenerate curves (zero length, all points coincident) have no plane.
            return FlattenOutcome.Skipped;
        }

        return Elevation.IsHorizontal(plane.Normal)
            ? Elevation.MoveTo(curve, curve.StartPoint.Z, elevation)
            : FlattenOutcome.Skipped;
    }
}

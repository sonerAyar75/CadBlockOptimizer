using Autodesk.AutoCAD.DatabaseServices;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Flattening;

/// <summary>Sets the Z of every fit point and control point of a spline.</summary>
/// <remarks>
/// Fit points are flattened first, which keeps the fit data. Control points
/// are flattened afterwards only if some are still off the plane (for example
/// because of 3D end tangents); setting them discards the fit data, as it does
/// when the same edit is made in AutoCAD.
/// </remarks>
public sealed class SplineFlattener : IEntityFlattener
{
    /// <inheritdoc />
    public bool CanFlatten(Entity entity) => entity is Spline;

    /// <inheritdoc />
    public FlattenOutcome Flatten(Entity entity, double elevation)
    {
        var spline = (Spline)entity;
        var outcome = FlattenOutcome.AlreadyFlat;

        if (spline.HasFitData)
        {
            for (int i = 0; i < spline.NumFitPoints; i++)
            {
                var point = spline.GetFitPointAt(i);

                if (!Elevation.IsAt(point.Z, elevation))
                {
                    spline.SetFitPointAt(i, Elevation.Project(point, elevation));
                    outcome = FlattenOutcome.Flattened;
                }
            }
        }

        for (int i = 0; i < spline.NumControlPoints; i++)
        {
            var point = spline.GetControlPointAt(i);

            if (!Elevation.IsAt(point.Z, elevation))
            {
                spline.SetControlPointAt(i, Elevation.Project(point, elevation));
                outcome = FlattenOutcome.Flattened;
            }
        }

        return outcome;
    }
}

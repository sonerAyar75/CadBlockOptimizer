using Autodesk.AutoCAD.DatabaseServices;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Flattening;

/// <summary>Sets the Z of both end points of a line.</summary>
public sealed class LineFlattener : IEntityFlattener
{
    /// <inheritdoc />
    public bool CanFlatten(Entity entity) => entity is Line;

    /// <inheritdoc />
    public FlattenOutcome Flatten(Entity entity, double elevation)
    {
        var line = (Line)entity;

        if (Elevation.IsAt(line.StartPoint.Z, elevation) && Elevation.IsAt(line.EndPoint.Z, elevation))
        {
            return FlattenOutcome.AlreadyFlat;
        }

        line.StartPoint = Elevation.Project(line.StartPoint, elevation);
        line.EndPoint = Elevation.Project(line.EndPoint, elevation);
        return FlattenOutcome.Flattened;
    }
}

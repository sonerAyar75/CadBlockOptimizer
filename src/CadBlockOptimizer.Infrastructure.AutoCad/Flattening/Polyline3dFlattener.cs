using Autodesk.AutoCAD.DatabaseServices;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Flattening;

/// <summary>Sets the Z of every vertex of a 3D polyline.</summary>
public sealed class Polyline3dFlattener : IEntityFlattener
{
    /// <inheritdoc />
    public bool CanFlatten(Entity entity) => entity is Polyline3d;

    /// <inheritdoc />
    public FlattenOutcome Flatten(Entity entity, double elevation)
    {
        var polyline = (Polyline3d)entity;
        var outcome = FlattenOutcome.AlreadyFlat;

        foreach (ObjectId vertexId in polyline)
        {
            // Vertices are separate objects; they open in the caller's transaction.
            var vertex = (PolylineVertex3d)vertexId.GetObject(OpenMode.ForRead);

            if (Elevation.IsAt(vertex.Position.Z, elevation))
            {
                continue;
            }

            vertex.UpgradeOpen();
            vertex.Position = Elevation.Project(vertex.Position, elevation);
            outcome = FlattenOutcome.Flattened;
        }

        return outcome;
    }
}

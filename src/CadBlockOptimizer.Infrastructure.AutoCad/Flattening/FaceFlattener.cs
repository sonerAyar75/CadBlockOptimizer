using Autodesk.AutoCAD.DatabaseServices;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Flattening;

/// <summary>Sets the Z of the four corners of a 3D face.</summary>
public sealed class FaceFlattener : IEntityFlattener
{
    private const short CornerCount = 4;

    /// <inheritdoc />
    public bool CanFlatten(Entity entity) => entity is Face;

    /// <inheritdoc />
    public FlattenOutcome Flatten(Entity entity, double elevation)
    {
        var face = (Face)entity;
        var outcome = FlattenOutcome.AlreadyFlat;

        for (short i = 0; i < CornerCount; i++)
        {
            var corner = face.GetVertexAt(i);

            if (!Elevation.IsAt(corner.Z, elevation))
            {
                face.SetVertexAt(i, Elevation.Project(corner, elevation));
                outcome = FlattenOutcome.Flattened;
            }
        }

        return outcome;
    }
}

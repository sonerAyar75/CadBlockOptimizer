
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Blocks;

public sealed class BlockReference
{
    public string Id { get; }

    public string DefinitionId { get; }

    public Transform3D Transform { get; private set; }

    public BlockReference(
        string id,
        string definitionId,
        Transform3D transform)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException(
                "Block reference ID cannot be empty.",
                nameof(id));

        if (string.IsNullOrWhiteSpace(definitionId))
            throw new ArgumentException(
                "Block reference definition ID cannot be empty.",
                nameof(definitionId));

        ArgumentNullException.ThrowIfNull(transform);

        Id = id;
        DefinitionId = definitionId;
        Transform = transform;
    }

    public void AdjustForBasePointChange(Vector3D basePointDelta)
    {
        Transform *= Transform3D.CreateTranslation(
                                    basePointDelta.X,
                                    basePointDelta.Y,
                                    basePointDelta.Z);
    }

    internal void SetTransform(Transform3D transform)
    {
        ArgumentNullException.ThrowIfNull(transform);

        Transform = transform;
    }
}


using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Blocks;

public sealed class BlockModel
{
    private readonly BlockDefinitionCollection _definitions = new();

    private readonly BlockReferenceCollection _references = new();

    public int DefinitionCount => _definitions.Count;

    public int ReferenceCount => _references.Count;

    public void AddDefinition(BlockDefinition definition)
    {
        _definitions.Add(definition);
    }

    public void AddReference(BlockReference reference)
    {
        ArgumentNullException.ThrowIfNull(reference);

        if (!_definitions.Contains(reference.DefinitionId))
        {
            throw new InvalidOperationException(
                $"Block definition '{reference.DefinitionId}' does not exist.");
        }

        _references.Add(reference);
    }

    public BlockDefinition? FindDefinition(string id)
    {
        return _definitions.FindById(id);
    }

    public BlockReference? FindReference(string id)
    {
        return _references.FindById(id);
    }

    public IReadOnlyList<BlockReference> GetReferences(
        string definitionId)
    {
        if (!_definitions.Contains(definitionId))
        {
            throw new KeyNotFoundException(
                $"Block definition '{definitionId}' does not exist.");
        }

        return _references.GetByDefinitionId(definitionId);
    }

    public void ChangeBlockBasePoint(
        string definitionId,
        Point3D newBasePoint)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(definitionId);

        var definition = _definitions.FindById(definitionId) ?? throw new KeyNotFoundException(
                $"Block definition '{definitionId}' does not exist.");
        Vector3D delta = newBasePoint - definition.BasePoint;

        var references = _references.GetByDefinitionId(definitionId);

        var translation = Transform3D.CreateTranslation(
            delta.X,
            delta.Y,
            delta.Z);

        var updates = references
            .Select(reference => new
            {
                Reference = reference,
                Transform = reference.Transform * translation
            })
            .ToList();

        definition.ChangeBasePoint(newBasePoint);

        foreach (var update in updates)
        {
            update.Reference.SetTransform(update.Transform);
        }
    }
}

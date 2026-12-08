
namespace CadBlockOptimizer.Core.Blocks;

public sealed class BlockReferenceCollection
{
    private readonly Dictionary<string, BlockReference> _references =
        new(StringComparer.Ordinal);

    public int Count => _references.Count;

    public void Add(BlockReference reference)
    {
        ArgumentNullException.ThrowIfNull(reference);

        if (_references.ContainsKey(reference.Id))
        {
            throw new InvalidOperationException(
                $"A block reference with ID '{reference.Id}' already exists.");
        }

        _references.Add(reference.Id, reference);
    }

    public BlockReference? FindById(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        _references.TryGetValue(id, out var reference);

        return reference;
    }

    public IReadOnlyList<BlockReference> GetByDefinitionId(
        string definitionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(definitionId);

        return _references.Values
            .Where(reference =>
                reference.DefinitionId == definitionId)
            .ToList();
    }

    public bool Contains(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        return _references.ContainsKey(id);
    }
}


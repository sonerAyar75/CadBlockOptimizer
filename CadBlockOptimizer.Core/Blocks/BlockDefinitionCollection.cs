
namespace CadBlockOptimizer.Core.Blocks;

public sealed class BlockDefinitionCollection
{
    private readonly Dictionary<string, BlockDefinition> _definitions =
        new(StringComparer.Ordinal);

    public int Count => _definitions.Count;

    public void Add(BlockDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        if (_definitions.ContainsKey(definition.Id))
        {
            throw new InvalidOperationException(
                $"A block definition with ID '{definition.Id}' already exists.");
        }

        _definitions.Add(definition.Id, definition);
    }

    public BlockDefinition? FindById(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        _definitions.TryGetValue(id, out var definition);

        return definition;
    }

    public IReadOnlyList<BlockDefinition> FindByName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return _definitions.Values
            .Where(definition => definition.Name == name)
            .ToList();
    }

    public bool Contains(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        return _definitions.ContainsKey(id);
    }
}


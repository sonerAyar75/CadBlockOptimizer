
using CadBlockOptimizer.Core.Blocks;
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Tests.Blocks;

public class BlockDefinitionCollectionTests
{
    private static BlockDefinition CreateDefinition(
        string id,
        string name)
    {
        return new BlockDefinition(
            id,
            name,
            new Point3D(0, 0, 0));
    }

    [Fact]
    public void Add_WithValidDefinition_IncreasesCount()
    {
        var collection = new BlockDefinitionCollection();

        collection.Add(CreateDefinition("BLOCK-001", "DOOR"));

        Assert.Equal(1, collection.Count);
    }

    [Fact]
    public void Add_WithNullDefinition_ThrowsException()
    {
        var collection = new BlockDefinitionCollection();

        Assert.Throws<ArgumentNullException>(() =>
            collection.Add(null!));
    }

    [Fact]
    public void Add_WithDuplicateId_ThrowsException()
    {
        var collection = new BlockDefinitionCollection();

        collection.Add(CreateDefinition("BLOCK-001", "DOOR"));

        Assert.Throws<InvalidOperationException>(() =>
            collection.Add(CreateDefinition("BLOCK-001", "WINDOW")));
    }

    [Fact]
    public void FindById_WithExistingId_ReturnsDefinition()
    {
        var collection = new BlockDefinitionCollection();

        var definition = CreateDefinition("BLOCK-001", "DOOR");
        collection.Add(definition);

        var result = collection.FindById("BLOCK-001");

        Assert.Same(definition, result);
    }

    [Fact]
    public void FindById_WithUnknownId_ReturnsNull()
    {
        var collection = new BlockDefinitionCollection();

        var result = collection.FindById("UNKNOWN");

        Assert.Null(result);
    }

    [Fact]
    public void FindByName_ReturnsMatchingDefinitions()
    {
        var collection = new BlockDefinitionCollection();

        collection.Add(CreateDefinition("BLOCK-001", "DOOR"));
        collection.Add(CreateDefinition("BLOCK-002", "WINDOW"));
        collection.Add(CreateDefinition("BLOCK-003", "DOOR"));

        var result = collection.FindByName("DOOR");

        Assert.Equal(2, result.Count);
        Assert.All(result, definition =>
            Assert.Equal("DOOR", definition.Name));
    }

    [Fact]
    public void FindByName_WithNoMatches_ReturnsEmptyList()
    {
        var collection = new BlockDefinitionCollection();

        collection.Add(CreateDefinition("BLOCK-001", "DOOR"));

        var result = collection.FindByName("WINDOW");

        Assert.Empty(result);
    }

    [Fact]
    public void Contains_WithExistingId_ReturnsTrue()
    {
        var collection = new BlockDefinitionCollection();

        collection.Add(CreateDefinition("BLOCK-001", "DOOR"));

        Assert.True(collection.Contains("BLOCK-001"));
    }

    [Fact]
    public void Contains_WithUnknownId_ReturnsFalse()
    {
        var collection = new BlockDefinitionCollection();

        Assert.False(collection.Contains("UNKNOWN"));
    }

    [Fact]
    public void FindById_WithEmptyId_ThrowsException()
    {
        var collection = new BlockDefinitionCollection();

        Assert.Throws<ArgumentException>(() =>
            collection.FindById(""));
    }

    [Fact]
    public void FindByName_WithEmptyName_ThrowsException()
    {
        var collection = new BlockDefinitionCollection();

        Assert.Throws<ArgumentException>(() =>
            collection.FindByName(""));
    }
}


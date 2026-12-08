
using CadBlockOptimizer.Core.Blocks;
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Tests.Blocks;

public class BlockReferenceCollectionTests
{
    private static BlockReference CreateReference(
        string id,
        string definitionId)
    {
        return new BlockReference(
            id,
            definitionId,
            Transform3D.Identity);
    }

    [Fact]
    public void Add_WithValidReference_IncreasesCount()
    {
        var collection = new BlockReferenceCollection();

        collection.Add(CreateReference("REF-001", "BLOCK-001"));

        Assert.Equal(1, collection.Count);
    }

    [Fact]
    public void Add_WithNullReference_ThrowsException()
    {
        var collection = new BlockReferenceCollection();

        Assert.Throws<ArgumentNullException>(() =>
            collection.Add(null!));
    }

    [Fact]
    public void Add_WithDuplicateId_ThrowsException()
    {
        var collection = new BlockReferenceCollection();

        collection.Add(CreateReference("REF-001", "BLOCK-001"));

        Assert.Throws<InvalidOperationException>(() =>
            collection.Add(CreateReference("REF-001", "BLOCK-002")));
    }

    [Fact]
    public void FindById_WithExistingId_ReturnsReference()
    {
        var collection = new BlockReferenceCollection();

        var reference = CreateReference("REF-001", "BLOCK-001");
        collection.Add(reference);

        var result = collection.FindById("REF-001");

        Assert.Same(reference, result);
    }

    [Fact]
    public void FindById_WithUnknownId_ReturnsNull()
    {
        var collection = new BlockReferenceCollection();

        var result = collection.FindById("UNKNOWN");

        Assert.Null(result);
    }

    [Fact]
    public void GetByDefinitionId_ReturnsMatchingReferences()
    {
        var collection = new BlockReferenceCollection();

        collection.Add(CreateReference("REF-001", "BLOCK-001"));
        collection.Add(CreateReference("REF-002", "BLOCK-002"));
        collection.Add(CreateReference("REF-003", "BLOCK-001"));

        var result = collection.GetByDefinitionId("BLOCK-001");

        Assert.Equal(2, result.Count);
        Assert.All(result, reference =>
            Assert.Equal("BLOCK-001", reference.DefinitionId));
    }

    [Fact]
    public void GetByDefinitionId_WithNoMatches_ReturnsEmptyList()
    {
        var collection = new BlockReferenceCollection();

        collection.Add(CreateReference("REF-001", "BLOCK-001"));

        var result = collection.GetByDefinitionId("BLOCK-002");

        Assert.Empty(result);
    }

    [Fact]
    public void Contains_WithExistingId_ReturnsTrue()
    {
        var collection = new BlockReferenceCollection();

        collection.Add(CreateReference("REF-001", "BLOCK-001"));

        Assert.True(collection.Contains("REF-001"));
    }

    [Fact]
    public void Contains_WithUnknownId_ReturnsFalse()
    {
        var collection = new BlockReferenceCollection();

        Assert.False(collection.Contains("UNKNOWN"));
    }

    [Fact]
    public void FindById_WithEmptyId_ThrowsException()
    {
        var collection = new BlockReferenceCollection();

        Assert.Throws<ArgumentException>(() =>
            collection.FindById(""));
    }

    [Fact]
    public void GetByDefinitionId_WithEmptyId_ThrowsException()
    {
        var collection = new BlockReferenceCollection();

        Assert.Throws<ArgumentException>(() =>
            collection.GetByDefinitionId(""));
    }
}


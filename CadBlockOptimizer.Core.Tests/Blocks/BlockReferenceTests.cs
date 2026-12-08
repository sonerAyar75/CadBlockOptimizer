
using CadBlockOptimizer.Core.Blocks;
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Tests.Blocks;

public class BlockReferenceTests
{
    [Fact]
    public void Constructor_WithValidValues_CreatesBlockReference()
    {
        var transform = Transform3D.CreateTranslation(
            100, 200, 300);

        var reference = new BlockReference(
            "REF-001",
            "BLOCK-001",
            transform);

        Assert.Equal("REF-001", reference.Id);
        Assert.Equal("BLOCK-001", reference.DefinitionId);
        Assert.Same(transform, reference.Transform);
    }

    [Fact]
    public void Constructor_WithEmptyId_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new BlockReference(
                "",
                "BLOCK-001",
                Transform3D.Identity));
    }

    [Fact]
    public void Constructor_WithEmptyDefinitionId_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new BlockReference(
                "REF-001",
                "",
                Transform3D.Identity));
    }

    [Fact]
    public void Constructor_WithNullTransform_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new BlockReference(
                "REF-001",
                "BLOCK-001",
                null!));
    }

    [Fact]
    public void BlockReference_Properties_RemainUnchanged()
    {
        var transform = Transform3D.CreateTranslation(10, 20, 30);

        var reference = new BlockReference(
            "REF-001",
            "BLOCK-001",
            transform);

        Assert.Equal("REF-001", reference.Id);
        Assert.Equal("BLOCK-001", reference.DefinitionId);
        Assert.Same(transform, reference.Transform);
    }


    [Fact]
    public void AdjustForBasePointChange_UpdatesTransform()
    {
        var originalTransform =
            Transform3D.CreateTranslation(100, 200, 0)
            *
            Transform3D.CreateRotationZ(Math.PI / 4)
            *
            Transform3D.CreateScale(2, 2, 1);

        var reference = new BlockReference(
            "REF-1",
            "DEF-1",
            originalTransform);

        var delta = new Vector3D(10, 20, 0);

        reference.AdjustForBasePointChange(delta);

        var originalLocalPoint = new Point3D(15, 15, 0);
        var updatedLocalPoint = originalLocalPoint - delta;

        var originalWorldPoint =
            originalTransform.TransformPoint(originalLocalPoint);

        var updatedWorldPoint =
            reference.Transform.TransformPoint(updatedLocalPoint);

        Assert.True(
            GeometryComparer.ArePointsEqual(
                originalWorldPoint,
                updatedWorldPoint,
                GeometryTolerance.Default));
    }

}


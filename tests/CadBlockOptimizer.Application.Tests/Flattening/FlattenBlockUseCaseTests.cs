using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Application.Flattening;
using CadBlockOptimizer.Application.Tests.BasePoints;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Blocks.Eligibility;
using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Application.Tests.Flattening;

public class FlattenBlockUseCaseTests
{
    private static readonly Point3D[] Contents =
    [
        new(0, 0, 0), new(10, 0, 3), new(10, 10, -2),
    ];

    private static FlattenBlockUseCase CreateUseCase(FakeDrawing drawing) =>
        new(drawing, drawing, BlockEligibilityPolicy.CreateForFlattening(), drawing);

    [Fact]
    public void Execute_FlattensOntoBasePointPlaneInsideOneUndoGroup()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo block = drawing.AddDefinition("A1", "PART", new Point3D(1, 2, 0), BlockTraits.None, Contents);
        CadObjectId picked = drawing.AddReference("B1", block, new Point3D(50, 50, 0), Transform3D.Identity);

        FlattenBlockResult result = CreateUseCase(drawing).Execute(new FlattenBlockRequest(picked));

        Assert.True(result.IsSucceeded);
        Assert.Equal(new FlattenResult(2, 1, 0), result.Flattening);
        Assert.Equal(["undo-begin", "flatten:0", "undo-end"], drawing.Log);
        Assert.All(drawing.ContentsOf(block), p => Assert.Equal(0, p.Z));
        Assert.Equal(new Point3D(50, 50, 0), drawing.PositionOf(picked));
    }

    [Fact]
    public void Execute_AllowsDynamicBlockWithBasePointParameter()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo block = drawing.AddDefinition("A1", "PART", Point3D.Origin, BlockTraits.Dynamic | BlockTraits.HasBasePointParameter, Contents);
        CadObjectId picked = drawing.AddReference("B1", block, Point3D.Origin, Transform3D.Identity);

        Assert.True(CreateUseCase(drawing).Execute(new FlattenBlockRequest(picked)).IsSucceeded);
    }

    [Fact]
    public void Execute_WithIneligibleBlock_IsRejectedWithoutChanges()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo block = drawing.AddDefinition("A1", "XREF", Point3D.Origin, BlockTraits.ExternalReference, Contents);
        CadObjectId picked = drawing.AddReference("B1", block, Point3D.Origin, Transform3D.Identity);

        FlattenBlockResult result = CreateUseCase(drawing).Execute(new FlattenBlockRequest(picked));

        Assert.False(result.IsSucceeded);
        Assert.Equal(IneligibilityReason.ExternalReference, result.IneligibilityReason);
        Assert.Empty(drawing.Log);
    }

    [Fact]
    public void Execute_WithNullRequest_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => CreateUseCase(new FakeDrawing()).Execute(null!));
    }
}

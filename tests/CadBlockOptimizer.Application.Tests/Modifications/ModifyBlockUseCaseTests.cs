using CadBlockOptimizer.Application.BasePoints;
using CadBlockOptimizer.Application.Flattening;
using CadBlockOptimizer.Application.Modifications;
using CadBlockOptimizer.Application.Tests.BasePoints;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Blocks.Eligibility;
using CadBlockOptimizer.Domain.Geometry;
using CadBlockOptimizer.Domain.Styling;

namespace CadBlockOptimizer.Application.Tests.Modifications;

public class ModifyBlockUseCaseTests
{
    private static readonly Point3D[] Contents = [new(0, 0, 0), new(10, 0, 2), new(10, 10, 0)];

    private static readonly ObjectStyle ByBlockStyle = new()
    {
        Color = EntityColor.ByBlock,
        Layer = "0",
        Linetype = ObjectStyle.LinetypeByBlock,
    };

    private static ModifyBlockUseCase CreateUseCase(FakeDrawing drawing) => new(
        drawing,
        new ChangeBasePointUseCase(drawing, drawing, [drawing], drawing, BlockEligibilityPolicy.CreateForBasePointChange(), drawing),
        new FlattenBlockUseCase(drawing, drawing, BlockEligibilityPolicy.CreateForFlattening(), drawing),
        drawing,
        drawing,
        BlockEligibilityPolicy.CreateForFlattening(),
        drawing);

    [Fact]
    public void Execute_AppliesEveryChangeInOneUndoGroup()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo block = drawing.AddDefinition("A1", "PART", Point3D.Origin, BlockTraits.None, Contents);
        CadObjectId first = drawing.AddReference("B1", block, new Point3D(50, 50, 0), Transform3D.Identity);
        CadObjectId second = drawing.AddReference("B2", block, new Point3D(90, 0, 0), Transform3D.Identity);

        ModifyBlockResult result = CreateUseCase(drawing).Execute(new ModifyBlockRequest(first)
        {
            NewBasePoint = new Point3D(55, 55, 7),
            ZeroBasePointZ = true,
            FlattenContents = true,
            ContentStyle = ByBlockStyle,
            ReferenceLayer = " DOORS ",
        });

        Assert.Equal(["undo-begin", "shift", "move", "flatten:0", "style", "refstyle:DOORS:2", "undo-end"], drawing.Log);
        Assert.Equal(ChangeBasePointStatus.Succeeded, result.BasePoint?.Status);
        Assert.Null(result.Flattening);
        Assert.Equal(3, result.StyledObjectCount);
        Assert.Equal("DOORS", result.ReferenceLayer);
        Assert.Equal(2, result.MovedReferenceCount);
        Assert.Equal(ByBlockStyle, drawing.Styles[block.Id]);
        Assert.Equal(new ObjectStyle { Layer = "DOORS" }, drawing.ReferenceStyles[second]);
    }

    [Fact]
    public void Execute_ReferenceLayer_MovesOnlyTopLevelReferences()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo block = drawing.AddDefinition("A1", "PART", Point3D.Origin, BlockTraits.None, Contents);
        CadObjectId picked = drawing.AddReference("B1", block, Point3D.Origin, Transform3D.Identity);
        CadObjectId nested = drawing.AddReference("N1", block, Point3D.Origin, Transform3D.Identity, isNested: true);

        ModifyBlockResult result = CreateUseCase(drawing).Execute(new ModifyBlockRequest(picked) { ReferenceLayer = "DOORS" });

        Assert.Equal(["undo-begin", "refstyle:DOORS:1", "undo-end"], drawing.Log);
        Assert.Equal(1, result.MovedReferenceCount);
        Assert.Null(result.NormalizedNestedCount);
        Assert.True(drawing.ReferenceStyles.ContainsKey(picked));
        Assert.False(drawing.ReferenceStyles.ContainsKey(nested));
    }

    [Fact]
    public void Execute_NormalizeNestedReferences_AppliesStandardToNestedOnly()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo block = drawing.AddDefinition("A1", "PART", Point3D.Origin, BlockTraits.None, Contents);
        CadObjectId picked = drawing.AddReference("B1", block, Point3D.Origin, Transform3D.Identity);
        CadObjectId nested = drawing.AddReference("N1", block, Point3D.Origin, Transform3D.Identity, isNested: true);

        ModifyBlockResult result = CreateUseCase(drawing).Execute(new ModifyBlockRequest(picked) { NormalizeNestedReferences = true });

        Assert.Equal(["undo-begin", "refstyle:0:1", "undo-end"], drawing.Log);
        Assert.Equal(1, result.NormalizedNestedCount);
        Assert.Equal(ObjectStyle.NestedReferenceStandard, drawing.ReferenceStyles[nested]);
        Assert.False(drawing.ReferenceStyles.ContainsKey(picked));
    }

    [Fact]
    public void Execute_WithoutBasePoint_FlattensStandAlone()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo block = drawing.AddDefinition("A1", "PART", Point3D.Origin, BlockTraits.None, Contents);
        CadObjectId picked = drawing.AddReference("B1", block, Point3D.Origin, Transform3D.Identity);

        ModifyBlockResult result = CreateUseCase(drawing).Execute(new ModifyBlockRequest(picked) { FlattenContents = true });

        Assert.Equal(["undo-begin", "flatten:0", "undo-end"], drawing.Log);
        Assert.Null(result.BasePoint);
        Assert.True(result.Flattening?.IsSucceeded);
        Assert.Null(result.StyledObjectCount);
        Assert.Null(result.ReferenceLayer);
    }

    [Fact]
    public void Execute_WithRejectedBasePoint_StillAppliesOtherChanges()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo block = drawing.AddDefinition(
            "A1", "PART", Point3D.Origin, BlockTraits.Dynamic | BlockTraits.HasBasePointParameter, Contents);
        CadObjectId picked = drawing.AddReference("B1", block, Point3D.Origin, Transform3D.Identity);

        ModifyBlockResult result = CreateUseCase(drawing).Execute(new ModifyBlockRequest(picked)
        {
            NewBasePoint = new Point3D(5, 5, 0),
            ContentStyle = ByBlockStyle,
        });

        Assert.Equal(ChangeBasePointStatus.Rejected, result.BasePoint?.Status);
        Assert.Equal(IneligibilityReason.BasePointParameter, result.BasePoint?.IneligibilityReason);
        Assert.Equal(["undo-begin", "style", "undo-end"], drawing.Log);
    }

    [Fact]
    public void Execute_WithIneligibleBlock_ChangesNothing()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo block = drawing.AddDefinition("A1", "XREF", Point3D.Origin, BlockTraits.ExternalReference, Contents);
        CadObjectId picked = drawing.AddReference("B1", block, Point3D.Origin, Transform3D.Identity);

        ModifyBlockResult result = CreateUseCase(drawing).Execute(new ModifyBlockRequest(picked) { ContentStyle = ByBlockStyle });

        Assert.Equal(IneligibilityReason.ExternalReference, result.IneligibilityReason);
        Assert.Empty(drawing.Log);
    }

    [Fact]
    public void Describe_ReportsWhatTheUserInterfaceNeeds()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo block = drawing.AddDefinition(
            "A1", "VALVE", Point3D.Origin, BlockTraits.Dynamic | BlockTraits.HasBasePointParameter, Contents);
        CadObjectId picked = drawing.AddReference("B1", block, Point3D.Origin, Transform3D.Identity);
        drawing.AddReference("B2", block, new Point3D(5, 0, 0), Transform3D.Identity);
        drawing.AddReference("N1", block, Point3D.Origin, Transform3D.Identity, isNested: true);

        BlockSummary summary = CreateUseCase(drawing).Describe(picked);

        Assert.Equal(new BlockSummary("VALVE", IsDynamic: true, ReferenceCount: 2, NestedReferenceCount: 1, IneligibilityReason: null, CanChangeBasePoint: false), summary);
    }

    [Fact]
    public void Request_HasChanges_IgnoresEmptyValues()
    {
        var id = new CadObjectId("B1");

        Assert.False(new ModifyBlockRequest(id) { ContentStyle = new ObjectStyle(), ReferenceLayer = "  " }.HasChanges);
        Assert.True(new ModifyBlockRequest(id) { ContentStyle = new ObjectStyle { Linetype = "DASHED" } }.HasChanges);
    }

    [Fact]
    public void Execute_WithNullRequest_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => CreateUseCase(new FakeDrawing()).Execute(null!));
    }
}

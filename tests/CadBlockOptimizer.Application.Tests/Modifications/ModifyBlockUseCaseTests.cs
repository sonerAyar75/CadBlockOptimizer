using CadBlockOptimizer.Application.BasePoints;
using CadBlockOptimizer.Application.Flattening;
using CadBlockOptimizer.Application.Modifications;
using CadBlockOptimizer.Application.Tests.BasePoints;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Blocks.Eligibility;
using CadBlockOptimizer.Domain.Geometry;
using CadBlockOptimizer.Domain.Scaling;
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
        drawing,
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

        Assert.Equal("VALVE", summary.Name);
        Assert.True(summary.IsDynamic);
        Assert.Equal(2, summary.ReferenceCount);
        Assert.Equal(1, summary.NestedReferenceCount);
        Assert.Null(summary.IneligibilityReason);
        Assert.False(summary.CanChangeBasePoint);
        Assert.Equal(new BlockDefinitionSettings(DrawingUnit.Unitless, BlockScaling.Any, Explodable: true), summary.Settings);
        Assert.Equal(DrawingUnit.Millimeters, summary.DrawingUnits);
        Assert.Equal(ReferenceScaleState.Unscaled, summary.ReferenceScale.State);
        Assert.False(summary.CanNormalizeReferenceScale);
    }

    [Fact]
    public void Execute_NormalizeReferenceScale_KeepsTheDrawingAndResetsEveryScale()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo block = drawing.AddDefinition("A1", "PART", new Point3D(1, 2, 0), BlockTraits.None, Contents);
        Transform3D scaled = Transform3D.CreateRotationZ(0.5) * Transform3D.CreateScale(1000, 1000, 1000);
        CadObjectId picked = drawing.AddReference("B1", block, new Point3D(50, 50, 0), scaled);
        CadObjectId nested = drawing.AddReference("N1", block, new Point3D(-5, 0, 0), Transform3D.CreateScale(1000, 1000, 1000), isNested: true);
        List<Point3D> before = drawing.WorldPoints();

        ModifyBlockResult result = CreateUseCase(drawing).Execute(new ModifyBlockRequest(picked) { NormalizeReferenceScale = true });

        Assert.Equal(["undo-begin", "rescale:1000", "undo-end"], drawing.Log);
        Assert.Equal(2, result.RescaledReferenceCount);
        Assert.Equal(1000, result.ReferenceScale?.Factor);
        AssertSamePoints(before, drawing.WorldPoints());
        Assert.Equal(
            ReferenceScaleState.Unscaled,
            ReferenceScale.Analyze([drawing.GetReference(picked).Transform, drawing.GetReference(nested).Transform]).State);
    }

    [Fact]
    public void Execute_NormalizeReferenceScale_WithMixedScales_ReportsAndChangesNothing()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo block = drawing.AddDefinition("A1", "PART", Point3D.Origin, BlockTraits.None, Contents);
        CadObjectId picked = drawing.AddReference("B1", block, Point3D.Origin, Transform3D.CreateScale(2, 2, 2));
        drawing.AddReference("B2", block, Point3D.Origin, Transform3D.CreateScale(3, 3, 3));

        ModifyBlockResult result = CreateUseCase(drawing).Execute(new ModifyBlockRequest(picked) { NormalizeReferenceScale = true });

        Assert.Equal(["undo-begin", "undo-end"], drawing.Log);
        Assert.Equal(ReferenceScaleState.Mixed, result.ReferenceScale?.State);
        Assert.Equal(0, result.RescaledReferenceCount);
    }

    [Fact]
    public void Execute_NormalizeReferenceScale_IgnoresDynamicBlocks()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo block = drawing.AddDefinition("A1", "VALVE", Point3D.Origin, BlockTraits.Dynamic, Contents);
        CadObjectId picked = drawing.AddReference("B1", block, Point3D.Origin, Transform3D.CreateScale(2, 2, 2));

        ModifyBlockResult result = CreateUseCase(drawing).Execute(new ModifyBlockRequest(picked) { NormalizeReferenceScale = true });

        Assert.Equal(["undo-begin", "undo-end"], drawing.Log);
        Assert.Null(result.ReferenceScale);
        Assert.False(CreateUseCase(drawing).Describe(picked).CanNormalizeReferenceScale);
    }

    [Fact]
    public void Execute_DefinitionSettings_AreWrittenOnlyWhenTheyChange()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo block = drawing.AddDefinition("A1", "PART", Point3D.Origin, BlockTraits.None, Contents);
        CadObjectId picked = drawing.AddReference("B1", block, Point3D.Origin, Transform3D.Identity);
        var millimeters = new BlockDefinitionSettings(DrawingUnit.Millimeters, BlockScaling.Uniform, Explodable: false);
        ModifyBlockUseCase useCase = CreateUseCase(drawing);

        ModifyBlockResult first = useCase.Execute(new ModifyBlockRequest(picked) { DefinitionSettings = millimeters });
        ModifyBlockResult second = useCase.Execute(new ModifyBlockRequest(picked) { DefinitionSettings = millimeters });

        Assert.Equal(["undo-begin", "settings:Millimeters", "undo-end", "undo-begin", "undo-end"], drawing.Log);
        Assert.Equal(millimeters, first.DefinitionSettings);
        Assert.Null(second.DefinitionSettings);
        Assert.Equal(millimeters, drawing.Settings[block.Id]);
    }

    [Fact]
    public void Execute_RemovesOverlapsAfterStylingSoPropertiesMatch()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo block = drawing.AddDefinition("A1", "PART", Point3D.Origin, BlockTraits.None, Contents);
        CadObjectId picked = drawing.AddReference("B1", block, Point3D.Origin, Transform3D.Identity);

        ModifyBlockResult result = CreateUseCase(drawing).Execute(new ModifyBlockRequest(picked)
        {
            ContentStyle = ByBlockStyle,
            OverlapTolerance = 0.001,
        });

        Assert.Equal(["undo-begin", "style", "overlaps:0.001", "undo-end"], drawing.Log);
        Assert.Equal(3, result.Overlaps?.Total);
    }

    [Fact]
    public void Execute_RemoveOverlaps_IgnoresDynamicBlocks()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo block = drawing.AddDefinition("A1", "VALVE", Point3D.Origin, BlockTraits.Dynamic, Contents);
        CadObjectId picked = drawing.AddReference("B1", block, Point3D.Origin, Transform3D.Identity);
        ModifyBlockUseCase useCase = CreateUseCase(drawing);

        ModifyBlockResult result = useCase.Execute(new ModifyBlockRequest(picked) { OverlapTolerance = 0.001 });

        Assert.Equal(["undo-begin", "undo-end"], drawing.Log);
        Assert.Null(result.Overlaps);
        Assert.False(useCase.Describe(picked).CanRemoveOverlaps);
    }

    [Fact]
    public void Request_HasChanges_IgnoresEmptyValues()
    {
        var id = new CadObjectId("B1");

        Assert.False(new ModifyBlockRequest(id) { ContentStyle = new ObjectStyle(), ReferenceLayer = "  " }.HasChanges);
        Assert.True(new ModifyBlockRequest(id) { ContentStyle = new ObjectStyle { Linetype = "DASHED" } }.HasChanges);
        Assert.True(new ModifyBlockRequest(id) { NormalizeReferenceScale = true }.HasChanges);
        Assert.True(new ModifyBlockRequest(id) { DefinitionSettings = new BlockDefinitionSettings(DrawingUnit.Meters, BlockScaling.Any, true) }.HasChanges);
    }

    [Fact]
    public void Execute_WithNullRequest_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => CreateUseCase(new FakeDrawing()).Execute(null!));
    }

    private static void AssertSamePoints(List<Point3D> expected, List<Point3D> actual)
    {
        Assert.Equal(expected.Count, actual.Count);

        for (int i = 0; i < expected.Count; i++)
        {
            Assert.True((expected[i] - actual[i]).Length < 1e-6, $"Point {i}: expected {expected[i]}, got {actual[i]}.");
        }
    }
}

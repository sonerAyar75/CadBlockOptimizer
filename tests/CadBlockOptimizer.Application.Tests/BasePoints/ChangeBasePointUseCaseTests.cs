using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Application.BasePoints;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Blocks.Eligibility;
using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Application.Tests.BasePoints;

public class ChangeBasePointUseCaseTests
{
    private const double Tolerance = 1e-9;

    private static readonly Point3D[] DoorOutline =
    [
        new(0, 0, 0), new(900, 0, 0), new(900, 2100, 0), new(0, 2100, 0), new(450, 1050, 50),
    ];

    private static ChangeBasePointUseCase CreateUseCase(FakeDrawing drawing) =>
        new(drawing, drawing, [drawing], drawing, BlockEligibilityPolicy.CreateForBasePointChange(), drawing);

    [Theory]
    [InlineData(BlockTraits.None)]
    [InlineData(BlockTraits.Dynamic)]
    public void Execute_KeepsEveryReferenceVisuallyInPlace(BlockTraits traits)
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo door = drawing.AddDefinition("A1", "DOOR", Point3D.Origin, traits, DoorOutline);
        CadObjectId picked = drawing.AddReference("B1", door, new Point3D(100, 200, 0), Transform3D.CreateRotationZ(Math.PI / 6) * Transform3D.CreateScale(2, 2, 2));
        drawing.AddReference("B2", door, new Point3D(-500, 40, 10), Transform3D.CreateScale(-1, 1, 1));
        drawing.AddReference("B3", door, new Point3D(0, 0, 0), Transform3D.CreateRotationX(0.4));
        List<Point3D> before = drawing.WorldPoints();

        Point3D pickedWorldPoint = drawing.GetReference(picked).Transform.TransformPoint(new Point3D(900, 2100, 0));

        ChangeBasePointResult result = CreateUseCase(drawing).Execute(new ChangeBasePointRequest(picked, pickedWorldPoint));

        Assert.Equal(ChangeBasePointStatus.Succeeded, result.Status);
        Assert.Equal(3, result.UpdatedReferenceCount);
        Assert.All(before.Zip(drawing.WorldPoints()), pair => Assert.True(pair.First.IsEqualTo(pair.Second, Tolerance)));
        Assert.True(drawing.PositionOf(picked).IsEqualTo(pickedWorldPoint, Tolerance));
    }

    [Fact]
    public void Execute_ShiftsBeforeMovingInsideOneUndoGroup()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo door = drawing.AddDefinition("A1", "DOOR", Point3D.Origin, BlockTraits.None, DoorOutline);
        CadObjectId picked = drawing.AddReference("B1", door, Point3D.Origin, Transform3D.Identity);

        CreateUseCase(drawing).Execute(new ChangeBasePointRequest(picked, new Point3D(5, 5, 0)));

        Assert.Equal(["undo-begin", "shift", "move", "undo-end"], drawing.Log);
    }

    [Fact]
    public void Execute_WithCurrentBasePoint_ChangesNothing()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo door = drawing.AddDefinition("A1", "DOOR", new Point3D(10, 10, 0), BlockTraits.None, DoorOutline);
        CadObjectId picked = drawing.AddReference("B1", door, new Point3D(300, 300, 0), Transform3D.CreateRotationZ(1));

        ChangeBasePointResult result = CreateUseCase(drawing).Execute(new ChangeBasePointRequest(picked, new Point3D(300, 300, 0)));

        Assert.Equal(ChangeBasePointStatus.NoChange, result.Status);
        Assert.Empty(drawing.Log);
    }

    [Fact]
    public void Execute_WithIneligibleBlock_IsRejectedWithoutChanges()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo door = drawing.AddDefinition("A1", "DOOR", Point3D.Origin, BlockTraits.Dynamic | BlockTraits.HasBasePointParameter, DoorOutline);
        CadObjectId picked = drawing.AddReference("B1", door, Point3D.Origin, Transform3D.Identity);

        ChangeBasePointResult result = CreateUseCase(drawing).Execute(new ChangeBasePointRequest(picked, new Point3D(5, 5, 0)));

        Assert.Equal(ChangeBasePointStatus.Rejected, result.Status);
        Assert.Equal(ChangeBasePointRejection.NotEligible, result.Rejection);
        Assert.Equal(IneligibilityReason.BasePointParameter, result.IneligibilityReason);
        Assert.Empty(drawing.Log);
    }

    [Fact]
    public void Execute_WithZeroScaleReference_IsRejected()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo door = drawing.AddDefinition("A1", "DOOR", Point3D.Origin, BlockTraits.None, DoorOutline);
        CadObjectId picked = drawing.AddReference("B1", door, Point3D.Origin, Transform3D.CreateScale(1, 0, 1));

        ChangeBasePointResult result = CreateUseCase(drawing).Execute(new ChangeBasePointRequest(picked, new Point3D(5, 5, 0)));

        Assert.Equal(ChangeBasePointRejection.DegenerateReference, result.Rejection);
        Assert.Empty(drawing.Log);
    }

    [Fact]
    public void Execute_WithoutMatchingShifter_IsRejected()
    {
        var drawing = new FakeDrawing { ShifterAcceptsDynamic = false };
        BlockDefinitionInfo door = drawing.AddDefinition("A1", "DOOR", Point3D.Origin, BlockTraits.Dynamic, DoorOutline);
        CadObjectId picked = drawing.AddReference("B1", door, Point3D.Origin, Transform3D.Identity);

        ChangeBasePointResult result = CreateUseCase(drawing).Execute(new ChangeBasePointRequest(picked, new Point3D(5, 5, 0)));

        Assert.Equal(ChangeBasePointRejection.UnsupportedBlockKind, result.Rejection);
        Assert.Empty(drawing.Log);
    }

    [Fact]
    public void Execute_WithFlatten_IgnoresPickedZAndFlattensAfterMoving()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo door = drawing.AddDefinition("A1", "DOOR", new Point3D(0, 0, 5), BlockTraits.None, DoorOutline);
        CadObjectId picked = drawing.AddReference("B1", door, new Point3D(100, 100, 5), Transform3D.Identity);

        ChangeBasePointResult result = CreateUseCase(drawing).Execute(
            new ChangeBasePointRequest(picked, new Point3D(200, 300, 999), FlattenContents: true));

        Assert.Equal(ChangeBasePointStatus.Succeeded, result.Status);
        Assert.Equal(["undo-begin", "shift", "move", "flatten:5", "undo-end"], drawing.Log);
        Assert.True(drawing.PositionOf(picked).IsEqualTo(new Point3D(200, 300, 5), Tolerance));
        Assert.All(drawing.ContentsOf(door), p => Assert.Equal(5, p.Z));
        Assert.Equal(new FlattenResult(5, 0, 0), result.Flattening);
    }

    [Fact]
    public void Execute_WithFlattenAtCurrentBasePoint_OnlyFlattens()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo door = drawing.AddDefinition("A1", "DOOR", Point3D.Origin, BlockTraits.None, DoorOutline);
        CadObjectId picked = drawing.AddReference("B1", door, new Point3D(100, 100, 0), Transform3D.Identity);

        ChangeBasePointResult result = CreateUseCase(drawing).Execute(
            new ChangeBasePointRequest(picked, new Point3D(100, 100, 40), FlattenContents: true));

        Assert.Equal(ChangeBasePointStatus.Succeeded, result.Status);
        Assert.Equal(0, result.UpdatedReferenceCount);
        Assert.Equal(["undo-begin", "flatten:0", "undo-end"], drawing.Log);
        Assert.Equal(new FlattenResult(1, 4, 0), result.Flattening);
    }

    [Fact]
    public void Execute_WithoutFlatten_DoesNotFlatten()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo door = drawing.AddDefinition("A1", "DOOR", Point3D.Origin, BlockTraits.None, DoorOutline);
        CadObjectId picked = drawing.AddReference("B1", door, Point3D.Origin, Transform3D.Identity);

        ChangeBasePointResult result = CreateUseCase(drawing).Execute(new ChangeBasePointRequest(picked, new Point3D(5, 5, 0)));

        Assert.Null(result.Flattening);
        Assert.DoesNotContain(drawing.Log, entry => entry.StartsWith("flatten", StringComparison.Ordinal));
    }

    [Fact]
    public void Execute_WithZeroBasePointZ_PlacesBasePointOnBlockXyPlane()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo door = drawing.AddDefinition("A1", "DOOR", Point3D.Origin, BlockTraits.None, DoorOutline);
        CadObjectId picked = drawing.AddReference("B1", door, new Point3D(100, 100, 0), Transform3D.Identity);
        List<Point3D> before = drawing.WorldPoints();

        ChangeBasePointResult result = CreateUseCase(drawing).Execute(
            new ChangeBasePointRequest(picked, new Point3D(150, 160, 50), ZeroBasePointZ: true));

        Assert.Equal(ChangeBasePointStatus.Succeeded, result.Status);
        Assert.True(drawing.PositionOf(picked).IsEqualTo(new Point3D(150, 160, 0), Tolerance));
        Assert.All(before.Zip(drawing.WorldPoints()), pair => Assert.True(pair.First.IsEqualTo(pair.Second, Tolerance)));
    }

    [Fact]
    public void Execute_WithZeroBasePointZAndFlatten_FlattensOntoZeroPlane()
    {
        var drawing = new FakeDrawing();
        BlockDefinitionInfo door = drawing.AddDefinition("A1", "DOOR", new Point3D(0, 0, 5), BlockTraits.None, DoorOutline);
        CadObjectId picked = drawing.AddReference("B1", door, new Point3D(0, 0, 5), Transform3D.Identity);

        CreateUseCase(drawing).Execute(
            new ChangeBasePointRequest(picked, new Point3D(10, 10, 99), FlattenContents: true, ZeroBasePointZ: true));

        // The new base point (block Z = 0) is mapped to the definition origin (Z = 5),
        // so the contents end up flat on the base point plane.
        Assert.True(drawing.PositionOf(picked).IsEqualTo(new Point3D(10, 10, 0), Tolerance));
        Assert.All(drawing.ContentsOf(door), p => Assert.Equal(5, p.Z));
    }

    [Fact]
    public void Execute_WithNullRequest_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => CreateUseCase(new FakeDrawing()).Execute(null!));
    }
}

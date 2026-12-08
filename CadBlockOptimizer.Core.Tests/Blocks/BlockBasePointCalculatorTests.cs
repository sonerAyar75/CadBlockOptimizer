
using CadBlockOptimizer.Core.Blocks;
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Tests.Blocks;

public class BlockBasePointCalculatorTests
{
    [Fact]
    public void IdentityTransform_Should_Return_BasePointDelta()
    {
        var oldPoint = new Point3D(0, 0, 0);
        var newPoint = new Point3D(100, 50, 0);

        var result = BlockBasePointCalculator.CalculatePositionOffset(
            oldPoint,
            newPoint,
            Transform3D.Identity);

        Assert.Equal(new Vector3D(100, 50, 0), result);
    }

    [Fact]
    public void Rotation_Should_Rotate_PositionOffset()
    {
        var oldPoint = new Point3D(0, 0, 0);
        var newPoint = new Point3D(10, 0, 0);

        var transform =
            Transform3D.CreateRotationZ(Math.PI / 2);

        var result = BlockBasePointCalculator.CalculatePositionOffset(
            oldPoint,
            newPoint,
            transform);

        Assert.Equal(0, result.X, 10);
        Assert.Equal(10, result.Y, 10);
        Assert.Equal(0, result.Z, 10);
    }

    [Fact]
    public void Scale_Should_Change_PositionOffset()
    {
        var oldPoint = new Point3D(0, 0, 0);
        var newPoint = new Point3D(10, 5, 2);

        var transform =
            Transform3D.CreateScale(2, 3, 4);

        var result = BlockBasePointCalculator.CalculatePositionOffset(
            oldPoint,
            newPoint,
            transform);

        Assert.Equal(new Vector3D(20, 15, 8), result);
    }

    [Fact]
    public void Translation_Should_Not_Affect_PositionOffset()
    {
        var oldPoint = new Point3D(0, 0, 0);
        var newPoint = new Point3D(10, 20, 30);

        var transform =
            Transform3D.CreateTranslation(500, 600, 700);

        var result = BlockBasePointCalculator.CalculatePositionOffset(
            oldPoint,
            newPoint,
            transform);

        Assert.Equal(new Vector3D(10, 20, 30), result);
    }

    [Fact]
    public void CombinedTransform_Should_Calculate_CorrectOffset()
    {
        var oldPoint = new Point3D(0, 0, 0);
        var newPoint = new Point3D(10, 0, 0);

        var transform =
            Transform3D.CreateRotationZ(Math.PI / 2) *
            Transform3D.CreateScale(2, 2, 2);

        var result = BlockBasePointCalculator.CalculatePositionOffset(
            oldPoint,
            newPoint,
            transform);

        Assert.Equal(0, result.X, 10);
        Assert.Equal(20, result.Y, 10);
        Assert.Equal(0, result.Z, 10);
    }

    [Fact]
    public void CalculateDefinitionShift_MovesNewBasePointOntoBasePoint()
    {
        var basePoint = new Point3D(0, 0, 0);
        var newBasePoint = new Point3D(12, -4, 3);

        var shift = BlockBasePointCalculator.CalculateDefinitionShift(
            basePoint,
            newBasePoint);

        Assert.Equal(basePoint, newBasePoint + shift);
    }

    [Fact]
    public void ShiftAndOffset_TogetherPreserveWorldPosition()
    {
        var basePoint = new Point3D(5, 5, 0);
        var newBasePoint = new Point3D(20, 30, 0);
        var localPoint = new Point3D(7, -3, 2);

        // Insert-style transform: world = P + L * (local - basePoint)
        var position = new Point3D(100, 200, 0);
        var linear =
            Transform3D.CreateRotationZ(0.7) *
            Transform3D.CreateScale(2, -1, 3);

        Transform3D BuildTransform(Point3D insertion) =>
            Transform3D.CreateTranslation(insertion.X, insertion.Y, insertion.Z)
            * linear
            * Transform3D.CreateTranslation(-basePoint.X, -basePoint.Y, -basePoint.Z);

        var before = BuildTransform(position);

        var shift = BlockBasePointCalculator.CalculateDefinitionShift(
            basePoint, newBasePoint);

        var newPosition = position +
            BlockBasePointCalculator.CalculatePositionOffset(
                basePoint, newBasePoint, before);

        var after = BuildTransform(newPosition);

        Assert.True(
            GeometryComparer.ArePointsEqual(
                before.TransformPoint(localPoint),
                after.TransformPoint(localPoint + shift),
                GeometryTolerance.Default));

        Assert.True(
            GeometryComparer.ArePointsEqual(
                before.TransformPoint(newBasePoint),
                newPosition,
                GeometryTolerance.Default));
    }

    [Fact]
    public void NullTransform_Should_ThrowException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            BlockBasePointCalculator.CalculatePositionOffset(
                new Point3D(0, 0, 0),
                new Point3D(10, 10, 0),
                null!));
    }


    [Fact]
    public void CalculatePositionOffset_PreservesWorldPositionAfterBasePointChange()
    {
        // Arrange
        var oldBasePoint = new Point3D(10, 10, 0);
        var newBasePoint = new Point3D(20, 30, 0);

        var delta = newBasePoint - oldBasePoint;

        var referenceTransform =
            Transform3D.CreateTranslation(100, 200, 0)
            *
            Transform3D.CreateRotationZ(
                Math.PI / 4)
            *
            Transform3D.CreateScale(2, 2, 1);

        var originalLocalPoint = new Point3D(15, 15, 0);

        // Act
        var offset =
            BlockBasePointCalculator.CalculatePositionOffset(
                oldBasePoint,
                newBasePoint,
                referenceTransform);

        var updatedLocalPoint =
            originalLocalPoint - delta;

        var updatedTransform =
            referenceTransform *
            Transform3D.CreateTranslation(
                delta.X,
                delta.Y,
                delta.Z);

        // Assert
        var originalWorldPoint =
            referenceTransform.TransformPoint(originalLocalPoint);

        var updatedWorldPoint =
            updatedTransform.TransformPoint(updatedLocalPoint);

        var expectedOffset =
            referenceTransform.TransformVector(delta);

        Assert.Equal(expectedOffset, offset);

        Assert.True(
            GeometryComparer.ArePointsEqual(
                originalWorldPoint,
                updatedWorldPoint,
                GeometryTolerance.Default));
    }

}


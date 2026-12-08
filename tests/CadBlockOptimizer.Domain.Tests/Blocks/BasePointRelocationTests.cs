using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Domain.Tests.Blocks;

public class BasePointRelocationTests
{
    private const double Tolerance = 1e-9;

    /// <summary>Builds an insert-style transform: world = position + linear * (local - basePoint).</summary>
    private static Transform3D InsertTransform(Point3D position, Transform3D linear, Point3D basePoint) =>
        Transform3D.CreateTranslation(position - Point3D.Origin)
        * linear
        * Transform3D.CreateTranslation(Point3D.Origin - basePoint);

    public static TheoryData<Transform3D> LinearParts => new()
    {
        Transform3D.Identity,
        Transform3D.CreateRotationZ(Math.PI / 6),
        Transform3D.CreateRotationZ(0.7) * Transform3D.CreateScale(2, 2, 2),
        Transform3D.CreateScale(-1, 1, 1),
        Transform3D.CreateRotationX(0.3) * Transform3D.CreateRotationY(-1.1) * Transform3D.CreateScale(1.5, 0.5, 3),
    };

    [Fact]
    public void DefinitionShift_MovesNewBasePointOntoCurrentBasePoint()
    {
        var relocation = new BasePointRelocation(new Point3D(5, 5, 0), new Point3D(20, 30, 4));

        Assert.Equal(relocation.CurrentBasePoint, relocation.NewBasePoint + relocation.DefinitionShift);
    }

    [Theory]
    [MemberData(nameof(LinearParts))]
    public void ShiftAndOffset_KeepEveryPointAtItsWorldPosition(Transform3D linear)
    {
        var basePoint = new Point3D(5, -2, 1);
        var position = new Point3D(100, 200, 0);
        var relocation = new BasePointRelocation(basePoint, new Point3D(20, 30, 4));

        Transform3D before = InsertTransform(position, linear, basePoint);
        Transform3D after = InsertTransform(position + relocation.GetInsertionOffset(before), linear, basePoint);

        foreach (var local in new[] { new Point3D(0, 0, 0), new Point3D(7, -3, 2), new Point3D(-40, 12, 9) })
        {
            Point3D expected = before.TransformPoint(local);
            Point3D actual = after.TransformPoint(local + relocation.DefinitionShift);

            Assert.True(expected.IsEqualTo(actual, Tolerance), $"{expected} != {actual}");
        }
    }

    [Theory]
    [MemberData(nameof(LinearParts))]
    public void NewInsertionPoint_IsWherePickedPointWasDisplayed(Transform3D linear)
    {
        var basePoint = new Point3D(5, -2, 1);
        var position = new Point3D(100, 200, 0);
        var relocation = new BasePointRelocation(basePoint, new Point3D(20, 30, 4));

        Transform3D before = InsertTransform(position, linear, basePoint);
        Point3D newPosition = position + relocation.GetInsertionOffset(before);

        Assert.True(before.TransformPoint(relocation.NewBasePoint).IsEqualTo(newPosition, Tolerance));
    }

    [Fact]
    public void InsertionOffset_IgnoresTranslationOfTransform()
    {
        var relocation = new BasePointRelocation(Point3D.Origin, new Point3D(10, 20, 30));

        Vector3D offset = relocation.GetInsertionOffset(Transform3D.CreateTranslation(500, 600, 700));

        Assert.Equal(new Vector3D(10, 20, 30), offset);
    }

    [Fact]
    public void InsertionOffset_WithNullTransform_Throws()
    {
        var relocation = new BasePointRelocation(Point3D.Origin, new Point3D(1, 1, 1));

        Assert.Throws<ArgumentNullException>(() => relocation.GetInsertionOffset(null!));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1e-10, true)]
    [InlineData(1e-6, false)]
    public void IsNoOp_ComparesWithinTolerance(double distance, bool expected)
    {
        var relocation = new BasePointRelocation(new Point3D(1, 1, 1), new Point3D(1 + distance, 1, 1));

        Assert.Equal(expected, relocation.IsNoOp(Tolerance));
    }
}

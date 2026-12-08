using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Domain.Tests.Geometry;

public class Transform3DTests
{
    [Fact]
    public void Identity_Should_Preserve_Point()
    {
        var point = new Point3D(10, 20, 30);

        var result = Transform3D.Identity.TransformPoint(point);

        Assert.Equal(point, result);
    }

    [Fact]
    public void FromRowMajor_Should_Read_Rows_In_Order()
    {
        var transform = Transform3D.FromRowMajor(
        [
            0, -1, 0, 10,
            1,  0, 0, 20,
            0,  0, 1, 30,
            0,  0, 0, 1
        ]);

        var result = transform.TransformPoint(new Point3D(1, 0, 0));

        Assert.Equal(new Point3D(10, 21, 30), result);
    }

    [Fact]
    public void FromRowMajor_Should_Reject_Wrong_Length()
    {
        Assert.Throws<ArgumentException>(() =>
            Transform3D.FromRowMajor(new double[15]));
    }

    [Fact]
    public void FromRowMajor_Should_Reject_Projective_Matrix()
    {
        Assert.Throws<ArgumentException>(() =>
            Transform3D.FromRowMajor(new double[16]));
    }

    [Fact]
    public void Translation_Should_Move_Point()
    {
        var transform =
            Transform3D.CreateTranslation(10, 20, 30);

        var result = transform.TransformPoint(
            new Point3D(1, 2, 3));

        Assert.Equal(new Point3D(11, 22, 33), result);
    }

    [Fact]
    public void Translation_Should_Not_Move_Vector()
    {
        var transform =
            Transform3D.CreateTranslation(10, 20, 30);

        var result = transform.TransformVector(
            new Vector3D(1, 2, 3));

        Assert.Equal(new Vector3D(1, 2, 3), result);
    }

    [Fact]
    public void Scale_Should_Change_Point()
    {
        var transform =
            Transform3D.CreateScale(2, 3, 4);

        var result = transform.TransformPoint(
            new Point3D(1, 2, 3));

        Assert.Equal(new Point3D(2, 6, 12), result);
    }

    [Fact]
    public void RotationZ_Should_Rotate_Point_90_Degrees()
    {
        var transform =
            Transform3D.CreateRotationZ(Math.PI / 2);

        var result = transform.TransformPoint(
            new Point3D(1, 0, 0));

        Assert.Equal(0, result.X, 10);
        Assert.Equal(1, result.Y, 10);
        Assert.Equal(0, result.Z, 10);
    }

    [Fact]
    public void RotationX_Should_Rotate_Point_90_Degrees()
    {
        var transform =
            Transform3D.CreateRotationX(Math.PI / 2);

        var result = transform.TransformPoint(
            new Point3D(0, 1, 0));

        Assert.Equal(0, result.X, 10);
        Assert.Equal(0, result.Y, 10);
        Assert.Equal(1, result.Z, 10);
    }

    [Fact]
    public void RotationY_Should_Rotate_Point_90_Degrees()
    {
        var transform =
            Transform3D.CreateRotationY(Math.PI / 2);

        var result = transform.TransformPoint(
            new Point3D(1, 0, 0));

        Assert.Equal(0, result.X, 10);
        Assert.Equal(0, result.Y, 10);
        Assert.Equal(-1, result.Z, 10);
    }

    [Fact]
    public void Multiply_Should_Apply_Right_Transform_First()
    {
        var translation =
            Transform3D.CreateTranslation(10, 0, 0);

        var rotation =
            Transform3D.CreateRotationZ(Math.PI / 2);

        var transform = translation * rotation;

        var result = transform.TransformPoint(
            new Point3D(1, 0, 0));

        Assert.Equal(10, result.X, 10);
        Assert.Equal(1, result.Y, 10);
        Assert.Equal(0, result.Z, 10);
    }

    [Fact]
    public void TryInvert_Should_Return_Valid_Inverse()
    {
        var transform =
            Transform3D.CreateTranslation(10, 20, 30) *
            Transform3D.CreateRotationZ(Math.PI / 4) *
            Transform3D.CreateScale(2, 3, 4);

        Assert.True(transform.TryInvert(out var inverse));

        var original = new Point3D(5, 6, 7);

        var transformed = transform.TransformPoint(original);
        var restored = inverse.TransformPoint(transformed);

        Assert.Equal(original.X, restored.X, 10);
        Assert.Equal(original.Y, restored.Y, 10);
        Assert.Equal(original.Z, restored.Z, 10);
    }

    [Fact]
    public void TryInvert_Should_Fail_For_Zero_Scale()
    {
        var transform =
            Transform3D.CreateScale(1, 0, 1);

        Assert.False(transform.TryInvert(out _));
    }
}


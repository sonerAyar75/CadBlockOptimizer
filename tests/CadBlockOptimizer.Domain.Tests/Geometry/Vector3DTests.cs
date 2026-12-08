using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Domain.Tests.Geometry;

public class Vector3DTests
{
    [Fact]
    public void Length_Should_Return_Correct_Value()
    {
        var vector = new Vector3D(3, 4, 0);

        var result = vector.Length;

        Assert.Equal(5d, result, 10);
    }

    [Fact]
    public void LengthSquared_Should_Return_Correct_Value()
    {
        var vector = new Vector3D(3, 4, 12);

        var result = vector.LengthSquared;

        Assert.Equal(169d, result);
    }

    [Fact]
    public void Multiply_Should_Scale_Vector()
    {
        var vector = new Vector3D(2, 3, 4);

        var result = vector * 2;

        Assert.Equal(new Vector3D(4, 6, 8), result);
    }
}


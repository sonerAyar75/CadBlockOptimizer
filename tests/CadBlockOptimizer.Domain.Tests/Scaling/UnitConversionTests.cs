using CadBlockOptimizer.Domain.Scaling;

namespace CadBlockOptimizer.Domain.Tests.Scaling;

public class UnitConversionTests
{
    [Theory]
    [InlineData(DrawingUnit.Meters, DrawingUnit.Millimeters, 1000)]
    [InlineData(DrawingUnit.Millimeters, DrawingUnit.Meters, 0.001)]
    [InlineData(DrawingUnit.Inches, DrawingUnit.Millimeters, 25.4)]
    [InlineData(DrawingUnit.Feet, DrawingUnit.Inches, 12)]
    [InlineData(DrawingUnit.Centimeters, DrawingUnit.Centimeters, 1)]
    public void GetInsertionFactor_ConvertsBetweenUnits(DrawingUnit from, DrawingUnit to, double expected)
    {
        Assert.Equal(expected, UnitConversion.GetInsertionFactor(from, to), 9);
    }

    [Theory]
    [InlineData(DrawingUnit.Unitless, DrawingUnit.Millimeters)]
    [InlineData(DrawingUnit.Meters, DrawingUnit.Unitless)]
    public void GetInsertionFactor_WithUnitless_IsOne(DrawingUnit from, DrawingUnit to)
    {
        Assert.Equal(1, UnitConversion.GetInsertionFactor(from, to));
    }

    [Fact]
    public void EveryUnitExceptUnitless_HasALength()
    {
        foreach (DrawingUnit unit in Enum.GetValues<DrawingUnit>().Where(u => u != DrawingUnit.Unitless))
        {
            Assert.True(UnitConversion.TryGetMeters(unit, out double meters) && meters > 0, unit.ToString());
        }
    }
}

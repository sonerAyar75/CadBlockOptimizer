using CadBlockOptimizer.Domain.Styling;

namespace CadBlockOptimizer.Domain.Tests.Styling;

public class EntityLineweightTests
{
    [Theory]
    [InlineData((short)-1, "ByLayer")]
    [InlineData((short)-2, "ByBlock")]
    [InlineData((short)-3, "Default")]
    [InlineData((short)0, "0.00 mm")]
    [InlineData((short)25, "0.25 mm")]
    [InlineData((short)211, "2.11 mm")]
    public void FromValue_RoundTripsAndFormats(short value, string expected)
    {
        EntityLineweight lineweight = EntityLineweight.FromValue(value);

        Assert.Equal(value, lineweight.Value);
        Assert.Equal(expected, lineweight.ToString());
    }

    [Theory]
    [InlineData((short)-4)]
    [InlineData((short)24)]
    [InlineData((short)212)]
    public void FromValue_RejectsNonStandardValues(short value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => EntityLineweight.FromValue(value));
    }

    [Fact]
    public void NestedReferenceStandard_IsLayerZeroAndByBlock()
    {
        ObjectStyle standard = ObjectStyle.NestedReferenceStandard;

        Assert.Equal(ObjectStyle.LayerZero, standard.Layer);
        Assert.Equal(EntityColor.ByBlock, standard.Color);
        Assert.Equal(ObjectStyle.LinetypeByBlock, standard.Linetype);
        Assert.Equal(EntityLineweight.ByBlock, standard.Lineweight);
    }
}

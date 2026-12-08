using CadBlockOptimizer.Domain.Styling;

namespace CadBlockOptimizer.Domain.Tests.Styling;

public class EntityColorTests
{
    [Theory]
    [InlineData((short)0)]
    [InlineData((short)256)]
    public void FromIndex_RejectsValuesOutsideAci(short index)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => EntityColor.FromIndex(index));
    }

    [Fact]
    public void Colors_AreValueObjects()
    {
        Assert.Equal(EntityColor.FromIndex(3), EntityColor.FromIndex(3));
        Assert.Equal(EntityColor.FromRgb(10, 20, 30), EntityColor.FromRgb(10, 20, 30));
        Assert.NotEqual(EntityColor.ByLayer, EntityColor.ByBlock);
    }

    [Fact]
    public void ToString_MatchesAutoCadNotation()
    {
        Assert.Equal("ByLayer", EntityColor.ByLayer.ToString());
        Assert.Equal("ByBlock", EntityColor.ByBlock.ToString());
        Assert.Equal("1", EntityColor.FromIndex(1).ToString());
        Assert.Equal("255,128,0", EntityColor.FromRgb(255, 128, 0).ToString());
    }

    [Fact]
    public void ContentStyle_IsEmpty_WhenNoPropertyIsSet()
    {
        Assert.True(new ObjectStyle { Layer = " " }.IsEmpty);
        Assert.False(new ObjectStyle { Color = EntityColor.ByBlock }.IsEmpty);
    }
}

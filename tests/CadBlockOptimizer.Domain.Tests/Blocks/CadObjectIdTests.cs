using CadBlockOptimizer.Domain.Blocks;

namespace CadBlockOptimizer.Domain.Tests.Blocks;

public class CadObjectIdTests
{
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_RejectsEmptyValues(string value)
    {
        Assert.Throws<ArgumentException>(() => new CadObjectId(value));
    }

    [Fact]
    public void Ids_WithSameValue_AreEqual()
    {
        Assert.Equal(new CadObjectId("2A"), new CadObjectId("2A"));
        Assert.Equal("2A", new CadObjectId("2A").ToString());
    }
}

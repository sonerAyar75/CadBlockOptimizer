using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Blocks.Eligibility;
using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Domain.Tests.Blocks;

public class BlockEligibilityPolicyTests
{
    private static BlockDefinitionInfo Definition(BlockTraits traits) =>
        new(new CadObjectId("1F"), "DOOR", Point3D.Origin, traits);

    [Theory]
    [InlineData(BlockTraits.None)]
    [InlineData(BlockTraits.Dynamic)]
    public void Default_AcceptsStaticAndDynamicBlocks(BlockTraits traits)
    {
        Assert.Null(BlockEligibilityPolicy.CreateForBasePointChange().Evaluate(Definition(traits)));
    }

    [Theory]
    [InlineData(BlockTraits.Layout, IneligibilityReason.Layout)]
    [InlineData(BlockTraits.ExternalReference, IneligibilityReason.ExternalReference)]
    [InlineData(BlockTraits.Anonymous, IneligibilityReason.Anonymous)]
    [InlineData(BlockTraits.Dynamic | BlockTraits.HasBasePointParameter, IneligibilityReason.BasePointParameter)]
    public void Default_RejectsUnsupportedBlocks(BlockTraits traits, IneligibilityReason expected)
    {
        Assert.Equal(expected, BlockEligibilityPolicy.CreateForBasePointChange().Evaluate(Definition(traits)));
    }

    [Fact]
    public void Evaluate_ReportsFirstFailingRule()
    {
        var traits = BlockTraits.ExternalReference | BlockTraits.Anonymous;

        Assert.Equal(IneligibilityReason.ExternalReference, BlockEligibilityPolicy.CreateForBasePointChange().Evaluate(Definition(traits)));
    }

    [Fact]
    public void Flattening_AcceptsDynamicBlockWithBasePointParameter()
    {
        Assert.Null(BlockEligibilityPolicy.CreateForFlattening().Evaluate(Definition(BlockTraits.Dynamic | BlockTraits.HasBasePointParameter)));
    }

    [Theory]
    [InlineData(BlockTraits.Layout, IneligibilityReason.Layout)]
    [InlineData(BlockTraits.ExternalReference, IneligibilityReason.ExternalReference)]
    [InlineData(BlockTraits.Anonymous, IneligibilityReason.Anonymous)]
    public void Flattening_RejectsUnsupportedBlocks(BlockTraits traits, IneligibilityReason expected)
    {
        Assert.Equal(expected, BlockEligibilityPolicy.CreateForFlattening().Evaluate(Definition(traits)));
    }

    [Fact]
    public void CustomRules_AreHonoured()
    {
        var policy = new BlockEligibilityPolicy([new TraitEligibilityRule(BlockTraits.Dynamic, IneligibilityReason.Anonymous)]);

        Assert.Equal(IneligibilityReason.Anonymous, policy.Evaluate(Definition(BlockTraits.Dynamic)));
        Assert.Null(policy.Evaluate(Definition(BlockTraits.Layout)));
    }
}

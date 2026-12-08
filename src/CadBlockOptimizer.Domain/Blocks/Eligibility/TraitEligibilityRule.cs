namespace CadBlockOptimizer.Domain.Blocks.Eligibility;

/// <summary>
/// Rejects definitions that carry a given <see cref="BlockTraits"/> flag.
/// </summary>
public sealed class TraitEligibilityRule : IBlockEligibilityRule
{
    private readonly BlockTraits _forbiddenTrait;
    private readonly IneligibilityReason _reason;

    /// <summary>Initializes a new rule.</summary>
    /// <param name="forbiddenTrait">The trait that makes a definition ineligible.</param>
    /// <param name="reason">The reason reported when the trait is present.</param>
    public TraitEligibilityRule(BlockTraits forbiddenTrait, IneligibilityReason reason)
    {
        _forbiddenTrait = forbiddenTrait;
        _reason = reason;
    }

    /// <inheritdoc />
    public IneligibilityReason? Check(BlockDefinitionInfo definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        return definition.Traits.HasFlag(_forbiddenTrait) ? _reason : null;
    }
}

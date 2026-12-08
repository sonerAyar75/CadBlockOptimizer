namespace CadBlockOptimizer.Domain.Blocks.Eligibility;

/// <summary>
/// One condition a block definition must meet before its base point may change.
/// </summary>
/// <remarks>
/// New restrictions are added by implementing this interface and registering
/// the rule with <see cref="BlockEligibilityPolicy"/>; existing rules stay untouched.
/// </remarks>
public interface IBlockEligibilityRule
{
    /// <summary>Checks a definition against this rule.</summary>
    /// <param name="definition">The definition to check.</param>
    /// <returns>The reason it fails this rule, or <see langword="null"/> when it passes.</returns>
    IneligibilityReason? Check(BlockDefinitionInfo definition);
}

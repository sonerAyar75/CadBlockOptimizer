namespace CadBlockOptimizer.Domain.Blocks.Eligibility;

/// <summary>
/// Decides whether a block definition's base point may be changed, by running
/// a set of <see cref="IBlockEligibilityRule"/> instances in order.
/// </summary>
public sealed class BlockEligibilityPolicy
{
    private readonly IReadOnlyList<IBlockEligibilityRule> _rules;

    /// <summary>Initializes a policy from explicit rules.</summary>
    /// <param name="rules">The rules, checked in order; the first failure wins.</param>
    /// <exception cref="ArgumentNullException"><paramref name="rules"/> is <see langword="null"/>.</exception>
    public BlockEligibilityPolicy(IEnumerable<IBlockEligibilityRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        _rules = rules.ToList();
    }

    /// <summary>
    /// Creates the policy for changing a base point: layouts, xrefs, anonymous
    /// blocks and dynamic blocks with a Base Point parameter are rejected.
    /// </summary>
    /// <returns>The base point policy.</returns>
    public static BlockEligibilityPolicy CreateForBasePointChange() => new(
    [
        .. CommonRules(),
        new TraitEligibilityRule(BlockTraits.HasBasePointParameter, IneligibilityReason.BasePointParameter),
    ]);

    /// <summary>
    /// Creates the policy for flattening block contents: layouts, xrefs and
    /// anonymous blocks are rejected. A Base Point parameter does not matter here.
    /// </summary>
    /// <returns>The flattening policy.</returns>
    public static BlockEligibilityPolicy CreateForFlattening() => new(CommonRules());

    private static IBlockEligibilityRule[] CommonRules() =>
    [
        new TraitEligibilityRule(BlockTraits.Layout, IneligibilityReason.Layout),
        new TraitEligibilityRule(BlockTraits.ExternalReference, IneligibilityReason.ExternalReference),
        new TraitEligibilityRule(BlockTraits.Anonymous, IneligibilityReason.Anonymous),
    ];

    /// <summary>Evaluates all rules against a definition.</summary>
    /// <param name="definition">The definition to evaluate.</param>
    /// <returns>The first failing rule's reason, or <see langword="null"/> when the definition is eligible.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="definition"/> is <see langword="null"/>.</exception>
    public IneligibilityReason? Evaluate(BlockDefinitionInfo definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        foreach (var rule in _rules)
        {
            if (rule.Check(definition) is { } reason)
            {
                return reason;
            }
        }

        return null;
    }
}

using CadBlockOptimizer.Domain.Blocks.Eligibility;

namespace CadBlockOptimizer.Application.Modifications;

/// <summary>
/// What a user interface needs to know about a block before offering changes.
/// </summary>
/// <param name="Name">The block name.</param>
/// <param name="IsDynamic">Whether the block is a dynamic block.</param>
/// <param name="ReferenceCount">How many references lie in model space and layouts.</param>
/// <param name="NestedReferenceCount">How many references lie inside other blocks.</param>
/// <param name="IneligibilityReason">Why the block cannot be modified at all, or <see langword="null"/>.</param>
/// <param name="CanChangeBasePoint">Whether the base point can be changed (the block has no Base Point parameter).</param>
public sealed record BlockSummary(
    string Name,
    bool IsDynamic,
    int ReferenceCount,
    int NestedReferenceCount,
    IneligibilityReason? IneligibilityReason,
    bool CanChangeBasePoint);

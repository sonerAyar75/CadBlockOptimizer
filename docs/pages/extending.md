# Extending the plug-in {#extending}

[TOC]

The extension points follow the open/closed principle: add a class and
register it in `CompositionRoot`; existing classes stay unchanged.

## Support a new kind of block

Implement CadBlockOptimizer.Application.Abstractions.IBlockContentShifter in `Infrastructure.AutoCad`:

```cs
public sealed class MyBlockContentShifter : IBlockContentShifter
{
    public bool CanShift(BlockDefinitionInfo definition) => /* which blocks */;

    public void Shift(BlockDefinitionInfo definition, Vector3D offset)
    {
        // Move everything in the definition by offset, or throw BlockEditException.
    }
}
```

Register it in `CompositionRoot.CreateChangeBasePoint`. Shifters are tried in
order and the first whose `CanShift` returns `true` is used, so put more
specific shifters first.

If the new kind needs to be recognised, add a flag to
CadBlockOptimizer.Domain.Blocks.BlockTraits and set it in `AcadBlockRepository.GetTraits`.

## Flatten a new entity type

Implement CadBlockOptimizer.Infrastructure.AutoCad.Flattening.IEntityFlattener:

```cs
public sealed class MyEntityFlattener : IEntityFlattener
{
    public bool CanFlatten(Entity entity) => entity is MyEntity;

    public FlattenOutcome Flatten(Entity entity, double elevation)
    {
        // Set the Z values of the entity (already opened for write) to elevation,
        // or return FlattenOutcome.Skipped if that would change its shape.
    }
}
```

Register it in `CompositionRoot.CreateFlattener`, before
CadBlockOptimizer.Infrastructure.AutoCad.Flattening.ExtentsFlattener, which
is the catch-all and must stay last.

## Add a restriction

Implement CadBlockOptimizer.Domain.Blocks.Eligibility.IBlockEligibilityRule (or reuse
CadBlockOptimizer.Domain.Blocks.Eligibility.TraitEligibilityRule for a trait-based rule), add a value to
CadBlockOptimizer.Domain.Blocks.Eligibility.IneligibilityReason, describe it in `ResultMessages`, and pass the
rule to CadBlockOptimizer.Domain.Blocks.Eligibility.BlockEligibilityPolicy.

## Add a command

1. Put the logic in a new use case in `Application`, depending only on ports.
2. Add any missing port interfaces to `Application/Abstractions` and their
   AutoCAD adapters to `Infrastructure.AutoCad`.
3. Add a factory method to `CompositionRoot`.
4. Add a command class in `Plugin.AutoCad/Commands` that only collects input,
   calls the use case, and prints the result.

## Conventions

- Production code must carry XML documentation; a missing comment fails the build.
- Warnings are errors, with the `latest-recommended` .NET analyzers enabled.
- User-facing text belongs to the Plugin layer only.
- Code comments and documentation are written in English.

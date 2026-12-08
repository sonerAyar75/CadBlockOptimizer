# Architecture {#architecture}

[TOC]

The solution follows a layered (clean / hexagonal) architecture. Dependencies
point inwards only: the business rules know nothing about AutoCAD, and AutoCAD
code is confined to the two outer projects.

\dot
digraph layers {
  rankdir=TB;
  node [shape=box, style="rounded,filled", fontname="Helvetica", fontsize=11];
  plugin  [label="Plugin.AutoCad\ncommands, composition root, messages", fillcolor="#fde2e2"];
  infra   [label="Infrastructure.AutoCad\nrepository, content shifters, undo, filer", fillcolor="#fdf0d5"];
  app     [label="Application\nChangeBasePointUseCase + ports", fillcolor="#e2f0fd"];
  domain  [label="Domain\nPoint3D, Transform3D, BasePointRelocation, eligibility rules", fillcolor="#e2fde8"];
  acad    [label="AutoCAD .NET API", shape=component, fillcolor="#eeeeee"];
  plugin -> infra; plugin -> app;
  infra -> app; infra -> acad; plugin -> acad;
  app -> domain;
}
\enddot

## Projects

| Project | Target | Responsibility | May reference |
|---|---|---|---|
| `CadBlockOptimizer.Domain` | net8.0 | Geometry primitives, the base point arithmetic (CadBlockOptimizer.Domain.Blocks.BasePointRelocation) and the rules deciding which blocks can be processed. | nothing |
| `CadBlockOptimizer.Application` | net8.0 | Use cases (CadBlockOptimizer.Application.BasePoints.ChangeBasePointUseCase, CadBlockOptimizer.Application.Flattening.FlattenBlockUseCase, CadBlockOptimizer.Application.Modifications.ModifyBlockUseCase) and the *ports* they need, as interfaces. | Domain |
| `CadBlockOptimizer.Infrastructure.AutoCad` | net8.0-windows | AutoCAD implementations of the ports (*adapters*). | Application, AutoCAD |
| `CadBlockOptimizer.Plugin.AutoCad` | net8.0-windows | The assembly loaded with `NETLOAD`: command classes, the WPF Optimize Block dialog (view model + window), result messages and the composition root. | all of the above |

Domain and Application are plain .NET libraries, so all business logic is
unit tested without AutoCAD.

## Ports and adapters

| Port (Application) | Adapter (Infrastructure.AutoCad) | Purpose |
|---|---|---|
| CadBlockOptimizer.Application.Abstractions.IBlockReader | CadBlockOptimizer.Infrastructure.AutoCad.Blocks.AcadBlockRepository | Reads definitions and references as domain snapshots. |
| CadBlockOptimizer.Application.Abstractions.IReferenceMover | CadBlockOptimizer.Infrastructure.AutoCad.Blocks.AcadBlockRepository | Moves insertion points. |
| CadBlockOptimizer.Application.Abstractions.IBlockContentShifter | CadBlockOptimizer.Infrastructure.AutoCad.Blocks.StaticBlockContentShifter, CadBlockOptimizer.Infrastructure.AutoCad.Blocks.DynamicBlockContentShifter | Translates everything inside a definition. |
| CadBlockOptimizer.Application.Abstractions.IBlockContentFlattener | CadBlockOptimizer.Infrastructure.AutoCad.Flattening.AcadBlockContentFlattener (with one CadBlockOptimizer.Infrastructure.AutoCad.Flattening.IEntityFlattener per entity type) | Moves the contents onto one horizontal plane. |
| CadBlockOptimizer.Application.Abstractions.IBlockContentStyler | CadBlockOptimizer.Infrastructure.AutoCad.Styling.AcadBlockContentStyler | Sets color, layer and linetype of the contents. |
| CadBlockOptimizer.Application.Abstractions.IReferenceStyler | CadBlockOptimizer.Infrastructure.AutoCad.Styling.AcadReferenceStyler | Sets layer, color, linetype and lineweight of block references. |
| CadBlockOptimizer.Application.Abstractions.IBlockScaleNormalizer | CadBlockOptimizer.Infrastructure.AutoCad.Blocks.AcadBlockScaleNormalizer | Moves a common reference scale into the block definition. |
| CadBlockOptimizer.Application.Abstractions.IBlockSettingsStore | CadBlockOptimizer.Infrastructure.AutoCad.Blocks.AcadBlockSettingsStore | Reads and writes block units, uniform scaling and the explodable flag. |
| CadBlockOptimizer.Application.Abstractions.IBlockOverlapCleaner | CadBlockOptimizer.Infrastructure.AutoCad.Overlaps.AcadBlockOverlapCleaner | Deletes duplicate objects and combines overlapping collinear lines. |
| CadBlockOptimizer.Application.Abstractions.IUndoGrouping | CadBlockOptimizer.Infrastructure.AutoCad.Editing.AcadUndoGrouping | One undo step for the whole change; nested groups join the outer one. |

## Flow of `CBO_BASEPOINT`

\msc
  hscale="1.8";
  Command, UseCase, Reader, Shifter, Mover;
  Command => UseCase [label="Execute(reference, point)"];
  UseCase => Reader [label="GetReference / GetDefinition"];
  UseCase box UseCase [label="check eligibility"];
  UseCase box UseCase [label="picked point to block coords"];
  UseCase => Reader [label="GetReferences (all inserts)"];
  UseCase box UseCase [label="compute offsets"];
  UseCase => Shifter [label="Shift(definition, B - N)"];
  UseCase => Mover [label="MoveInsertionPoints(offsets)"];
  UseCase >> Command [label="ChangeBasePointResult"];
\endmsc

The offsets are computed **before** anything changes, because they depend on
the references' current transforms.

## SOLID in practice

- **Single responsibility.** Prompts live in the command, wording in
  `ResultMessages`, arithmetic in `BasePointRelocation`, orchestration in the
  use case, and AutoCAD access in one adapter per concern.
- **Open/closed.** A new block kind is a new `IBlockContentShifter`; a new
  entity type for flattening is a new `IEntityFlattener`; a new
  restriction is a new `IBlockEligibilityRule`. Neither requires editing
  existing classes, only registering them in the composition root.
- **Liskov substitution.** Every shifter honours the same contract: move
  *everything* in the definition by the offset, or throw `BlockEditException`.
- **Interface segregation.** Reading (`IBlockReader`) and writing
  (`IReferenceMover`) are separate ports, and undo is its own port.
- **Dependency inversion.** The use case depends on interfaces declared in the
  Application layer; the concrete AutoCAD classes are chosen only in
  `CompositionRoot`.

## Results instead of text

The use case returns codes (`ChangeBasePointStatus`,
`ChangeBasePointRejection`, `IneligibilityReason`), never sentences. The
Plugin layer turns them into messages, so wording and localization stay out
of the business logic.

using Autodesk.AutoCAD.ApplicationServices;
using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Application.BasePoints;
using CadBlockOptimizer.Application.Flattening;
using CadBlockOptimizer.Application.Modifications;
using CadBlockOptimizer.Domain.Blocks.Eligibility;
using CadBlockOptimizer.Infrastructure.AutoCad.Blocks;
using CadBlockOptimizer.Infrastructure.AutoCad.Editing;
using CadBlockOptimizer.Infrastructure.AutoCad.Flattening;
using CadBlockOptimizer.Infrastructure.AutoCad.Overlaps;
using CadBlockOptimizer.Infrastructure.AutoCad.Styling;

namespace CadBlockOptimizer.Plugin.AutoCad;

/// <summary>
/// The only place where concrete AutoCAD adapters are wired to the use cases.
/// </summary>
/// <remarks>
/// Commands ask this class for ready-made use cases, so they never depend on
/// adapter constructors. Supporting a new block kind means registering one
/// more <see cref="IBlockContentShifter"/> here; supporting a new entity type
/// for flattening means registering one more <see cref="IEntityFlattener"/>.
/// </remarks>
internal static class CompositionRoot
{
    /// <summary>Creates the base point use case for a document.</summary>
    /// <param name="document">The active document.</param>
    /// <returns>A use case bound to the document's database and command line.</returns>
    public static ChangeBasePointUseCase CreateChangeBasePoint(Document document) =>
        new Wiring(document).ChangeBasePoint();

    /// <summary>Creates the flatten use case for a document.</summary>
    /// <param name="document">The active document.</param>
    /// <returns>A use case bound to the document's database and command line.</returns>
    public static FlattenBlockUseCase CreateFlattenBlock(Document document) =>
        new Wiring(document).FlattenBlock();

    /// <summary>Creates the combined modification use case for a document.</summary>
    /// <param name="document">The active document.</param>
    /// <returns>A use case bound to the document's database and command line.</returns>
    public static ModifyBlockUseCase CreateModifyBlock(Document document)
    {
        var wiring = new Wiring(document);

        return new ModifyBlockUseCase(
            wiring.Repository,
            wiring.ChangeBasePoint(),
            wiring.FlattenBlock(),
            new AcadBlockContentStyler(document.Database),
            new AcadReferenceStyler(document.Database),
            new AcadBlockScaleNormalizer(document.Database),
            new AcadBlockSettingsStore(document.Database),
            new AcadBlockOverlapCleaner(document.Database),
            BlockEligibilityPolicy.CreateForFlattening(),
            wiring.Undo);
    }

    /// <summary>
    /// Adapters for one document. Use cases built from the same instance share
    /// one undo grouping, so nested use cases produce a single undo step.
    /// </summary>
    private sealed class Wiring
    {
        private readonly Document _document;
        private readonly AcadCommandRunner _commands;

        public Wiring(Document document)
        {
            _document = document;
            _commands = new AcadCommandRunner(document);
            Repository = new AcadBlockRepository(document.Database);
            Undo = new AcadUndoGrouping(_commands);
        }

        public AcadBlockRepository Repository { get; }

        public AcadUndoGrouping Undo { get; }

        public ChangeBasePointUseCase ChangeBasePoint()
        {
            IBlockContentShifter[] shifters =
            [
                new StaticBlockContentShifter(_document.Database),
                new DynamicBlockContentShifter(_document.Database, _commands),
            ];

            return new ChangeBasePointUseCase(
                Repository,
                Repository,
                shifters,
                Flattener(),
                BlockEligibilityPolicy.CreateForBasePointChange(),
                Undo);
        }

        public FlattenBlockUseCase FlattenBlock() => new(
            Repository,
            Flattener(),
            BlockEligibilityPolicy.CreateForFlattening(),
            Undo);

        private AcadBlockContentFlattener Flattener() => new(
            _document.Database,
            [
                // Specific entity types first; ExtentsFlattener is the catch-all.
                new LineFlattener(),
                new Polyline3dFlattener(),
                new SplineFlattener(),
                new FaceFlattener(),
                new BlockReferenceFlattener(),
                new PlanarCurveFlattener(),
                new ExtentsFlattener(),
            ]);
    }
}

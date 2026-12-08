using Autodesk.AutoCAD.ApplicationServices;
using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Application.BasePoints;
using CadBlockOptimizer.Application.Flattening;
using CadBlockOptimizer.Domain.Blocks.Eligibility;
using CadBlockOptimizer.Infrastructure.AutoCad.Blocks;
using CadBlockOptimizer.Infrastructure.AutoCad.Editing;
using CadBlockOptimizer.Infrastructure.AutoCad.Flattening;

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
    public static ChangeBasePointUseCase CreateChangeBasePoint(Document document)
    {
        var commands = new AcadCommandRunner(document);
        var repository = new AcadBlockRepository(document.Database);

        IBlockContentShifter[] shifters =
        [
            new StaticBlockContentShifter(document.Database),
            new DynamicBlockContentShifter(document.Database, commands),
        ];

        return new ChangeBasePointUseCase(
            repository,
            repository,
            shifters,
            CreateFlattener(document),
            BlockEligibilityPolicy.CreateForBasePointChange(),
            new AcadUndoGrouping(commands));
    }

    /// <summary>Creates the flatten use case for a document.</summary>
    /// <param name="document">The active document.</param>
    /// <returns>A use case bound to the document's database and command line.</returns>
    public static FlattenBlockUseCase CreateFlattenBlock(Document document) => new(
        new AcadBlockRepository(document.Database),
        CreateFlattener(document),
        BlockEligibilityPolicy.CreateForFlattening(),
        new AcadUndoGrouping(new AcadCommandRunner(document)));

    private static AcadBlockContentFlattener CreateFlattener(Document document) => new(
        document.Database,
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

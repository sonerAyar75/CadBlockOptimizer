using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Application.Modifications;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Geometry;
using CadBlockOptimizer.Infrastructure.AutoCad.Conversion;
using CadBlockOptimizer.Infrastructure.AutoCad.Styling;
using CadBlockOptimizer.Plugin.AutoCad.Presentation;
using AcadApplication = Autodesk.AutoCAD.ApplicationServices.Application;

[assembly: CommandClass(typeof(CadBlockOptimizer.Plugin.AutoCad.Commands.OptimizeBlockCommand))]

namespace CadBlockOptimizer.Plugin.AutoCad.Commands;

/// <summary>
/// The <c>CBO_OPTIMIZE</c> command: opens the Optimize Block dialog for a
/// selected block and applies the chosen changes in one undo step.
/// </summary>
/// <remarks>
/// Flow: select a block reference, choose options in the dialog, specify the
/// new base point if requested, then <see cref="ModifyBlockUseCase"/> applies
/// everything. The dialog choices are remembered for the session.
/// </remarks>
public sealed class OptimizeBlockCommand
{
    /// <summary>The command name typed at the AutoCAD command line.</summary>
    public const string CommandName = "CBO_OPTIMIZE";

    private static OptimizeBlockSettings s_settings = new();

    /// <summary>Runs the command.</summary>
    [CommandMethod(CommandName, CommandFlags.Modal)]
    public static void Execute()
    {
        var document = AcadApplication.DocumentManager.MdiActiveDocument;

        if (document is null)
        {
            return;
        }

        Editor editor = document.Editor;

        if (!BlockPrompts.TryGetReference(editor, out ObjectId referenceId))
        {
            return;
        }

        try
        {
            ModifyBlockUseCase useCase = CompositionRoot.CreateModifyBlock(document);
            CadObjectId domainId = AcadObjectIdMapper.ToDomain(referenceId);
            BlockSummary summary = useCase.Describe(domainId);

            if (summary.IneligibilityReason is not null)
            {
                editor.WriteMessage($"\n{ResultMessages.Describe(summary)}");
                return;
            }

            var catalog = new AcadSymbolCatalog(document.Database);
            var viewModel = new OptimizeBlockViewModel(
                summary,
                catalog.GetLayerNames(),
                catalog.GetLinetypeNames(),
                s_settings,
                catalog.GetLayerOf(referenceId));

            var window = new OptimizeBlockWindow(viewModel, AcadSymbolCatalog.IsValidSymbolName);

            if (AcadApplication.ShowModalWindow(window) != true)
            {
                return;
            }

            s_settings = viewModel.ToSettings(s_settings);
            Point3D? newBasePoint = null;

            if (viewModel.ChangeBasePoint)
            {
                var pick = BlockPrompts.GetBasePoint(editor, referenceId, "\nSpecify new base point: ");

                if (pick.Status != PromptStatus.OK)
                {
                    return;
                }

                newBasePoint = AcadGeometryConverter.ToDomain(pick.Point);
            }

            ModifyBlockResult result = useCase.Execute(viewModel.ToRequest(domainId, newBasePoint));

            editor.Regen();

            foreach (string line in ResultMessages.Describe(result))
            {
                editor.WriteMessage($"\n{line}");
            }
        }
        catch (BlockEditException exception)
        {
            editor.WriteMessage($"\n{ResultMessages.Failure(exception)}");
        }
    }
}

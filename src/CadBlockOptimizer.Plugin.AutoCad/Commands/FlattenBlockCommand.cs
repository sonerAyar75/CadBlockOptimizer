using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Application.Flattening;
using CadBlockOptimizer.Infrastructure.AutoCad.Conversion;
using CadBlockOptimizer.Plugin.AutoCad.Presentation;
using AcadApplication = Autodesk.AutoCAD.ApplicationServices.Core.Application;

[assembly: CommandClass(typeof(CadBlockOptimizer.Plugin.AutoCad.Commands.FlattenBlockCommand))]

namespace CadBlockOptimizer.Plugin.AutoCad.Commands;

/// <summary>
/// The <c>CBO_FLATTEN</c> command: flattens the contents of a block onto the
/// plane of its base point, without moving the base point.
/// </summary>
/// <remarks>
/// This class only handles user interaction; the work is done by
/// <see cref="FlattenBlockUseCase"/>.
/// </remarks>
public sealed class FlattenBlockCommand
{
    /// <summary>The command name typed at the AutoCAD command line.</summary>
    public const string CommandName = "CBO_FLATTEN";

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
            FlattenBlockResult result = CompositionRoot.CreateFlattenBlock(document)
                .Execute(new FlattenBlockRequest(AcadObjectIdMapper.ToDomain(referenceId)));

            editor.Regen();
            editor.WriteMessage($"\n{ResultMessages.Describe(result)}");
        }
        catch (BlockEditException exception)
        {
            editor.WriteMessage($"\n{ResultMessages.Failure(exception)}");
        }
    }
}

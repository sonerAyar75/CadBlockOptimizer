using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Application.BasePoints;
using CadBlockOptimizer.Infrastructure.AutoCad.Conversion;
using CadBlockOptimizer.Plugin.AutoCad.Presentation;
using AcadApplication = Autodesk.AutoCAD.ApplicationServices.Core.Application;

[assembly: CommandClass(typeof(CadBlockOptimizer.Plugin.AutoCad.Commands.ChangeBasePointCommand))]

namespace CadBlockOptimizer.Plugin.AutoCad.Commands;

/// <summary>
/// The <c>CBO_BASEPOINT</c> command: moves a block's base point to a picked
/// point while every reference of the block stays where it is.
/// </summary>
/// <remarks>
/// This class only handles user interaction; the work is done by
/// <see cref="ChangeBasePointUseCase"/>. The point prompt offers a
/// <c>Flatten</c> option that toggles flattening of the block contents.
/// </remarks>
public sealed class ChangeBasePointCommand
{
    /// <summary>The command name typed at the AutoCAD command line.</summary>
    public const string CommandName = "CBO_BASEPOINT";

    private const string FlattenKeyword = "Flatten";

    // The Flatten option is remembered for the rest of the AutoCAD session.
    private static bool s_flattenContents;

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

        if (!TryPickReference(editor, out ObjectId referenceId) ||
            !TryPickNewBasePoint(editor, document.Database, referenceId, out Point3d newBasePoint))
        {
            return;
        }

        try
        {
            var request = new ChangeBasePointRequest(
                AcadObjectIdMapper.ToDomain(referenceId),
                AcadGeometryConverter.ToDomain(newBasePoint),
                s_flattenContents);

            ChangeBasePointResult result = CompositionRoot.CreateChangeBasePoint(document).Execute(request);

            editor.Regen();
            editor.WriteMessage($"\n{ResultMessages.Describe(result)}");
        }
        catch (BlockEditException exception)
        {
            editor.WriteMessage($"\nBase point change failed: {exception.Message} Use UNDO if the drawing was partly changed.");
        }
    }

    private static bool TryPickReference(Editor editor, out ObjectId referenceId)
    {
        var options = new PromptEntityOptions("\nSelect a block reference: ");
        options.SetRejectMessage("\nOnly block references can be selected.");
        options.AddAllowedClass(typeof(BlockReference), exactMatch: false);

        PromptEntityResult result = editor.GetEntity(options);
        referenceId = result.ObjectId;
        return result.Status == PromptStatus.OK;
    }

    /// <summary>
    /// Asks for the new base point and returns it in WCS (prompts work in the current UCS).
    /// </summary>
    private static bool TryPickNewBasePoint(Editor editor, Database database, ObjectId referenceId, out Point3d newBasePoint)
    {
        Matrix3d ucsToWcs = editor.CurrentUserCoordinateSystem;
        Point3d insertionPoint;

        using (Transaction transaction = database.TransactionManager.StartTransaction())
        {
            insertionPoint = ((BlockReference)transaction.GetObject(referenceId, OpenMode.ForRead)).Position;
            transaction.Commit();
        }

        while (true)
        {
            var options = new PromptPointOptions($"\nPick the new base point (flatten contents: {(s_flattenContents ? "On" : "Off")})")
            {
                UseBasePoint = true,
                BasePoint = insertionPoint.TransformBy(ucsToWcs.Inverse()),
                AppendKeywordsToMessage = true,
            };
            options.Keywords.Add(FlattenKeyword);

            PromptPointResult result = editor.GetPoint(options);

            if (result.Status == PromptStatus.Keyword)
            {
                s_flattenContents = !s_flattenContents;
                continue;
            }

            newBasePoint = result.Value.TransformBy(ucsToWcs);
            return result.Status == PromptStatus.OK;
        }
    }
}

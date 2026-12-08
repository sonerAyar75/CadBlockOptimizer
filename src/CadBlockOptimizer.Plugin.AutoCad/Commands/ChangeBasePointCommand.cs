using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Application.BasePoints;
using CadBlockOptimizer.Infrastructure.AutoCad.Conversion;
using CadBlockOptimizer.Plugin.AutoCad.Presentation;
using AcadApplication = Autodesk.AutoCAD.ApplicationServices.Core.Application;

[assembly: CommandClass(typeof(CadBlockOptimizer.Plugin.AutoCad.Commands.ChangeBasePointCommand))]

namespace CadBlockOptimizer.Plugin.AutoCad.Commands;

/// <summary>
/// The <c>CBO_BASEPOINT</c> command: moves a block's base point to a specified
/// point while every reference of the block stays where it is.
/// </summary>
/// <remarks>
/// This class only handles user interaction; the work is done by
/// <see cref="ChangeBasePointUseCase"/>. The point prompt offers two options:
/// <c>Flatten</c> toggles flattening of the block contents and <c>Zero</c>
/// toggles overriding the base point Z to 0. Both are remembered for the session.
/// </remarks>
public sealed class ChangeBasePointCommand
{
    /// <summary>The command name typed at the AutoCAD command line.</summary>
    public const string CommandName = "CBO_BASEPOINT";

    private const string FlattenKeyword = "Flatten";
    private const string ZeroKeyword = "Zero";

    private static bool s_flattenContents;
    private static bool s_zeroBasePointZ = true;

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

        BasePointPick pick;

        while (true)
        {
            editor.WriteMessage(
                $"\nCurrent settings: Flatten = {OnOff(s_flattenContents)}, Override base point Z to 0 = {OnOff(s_zeroBasePointZ)}");

            pick = BlockPrompts.GetBasePoint(editor, referenceId, "\nSpecify new base point or", FlattenKeyword, ZeroKeyword);

            if (pick.Status != PromptStatus.Keyword)
            {
                break;
            }

            if (pick.Keyword == FlattenKeyword)
            {
                s_flattenContents = !s_flattenContents;
            }
            else if (pick.Keyword == ZeroKeyword)
            {
                s_zeroBasePointZ = !s_zeroBasePointZ;
            }
        }

        if (pick.Status != PromptStatus.OK)
        {
            return;
        }

        try
        {
            var request = new ChangeBasePointRequest(
                AcadObjectIdMapper.ToDomain(referenceId),
                AcadGeometryConverter.ToDomain(pick.Point),
                s_flattenContents,
                s_zeroBasePointZ);

            ChangeBasePointResult result = CompositionRoot.CreateChangeBasePoint(document).Execute(request);

            editor.Regen();
            editor.WriteMessage($"\n{ResultMessages.Describe(result)}");
        }
        catch (BlockEditException exception)
        {
            editor.WriteMessage($"\n{ResultMessages.Failure(exception)}");
        }
    }

    private static string OnOff(bool value) => value ? "On" : "Off";
}

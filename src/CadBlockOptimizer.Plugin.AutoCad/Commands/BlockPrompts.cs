using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;

namespace CadBlockOptimizer.Plugin.AutoCad.Commands;

/// <summary>Command line prompts shared by the commands.</summary>
internal static class BlockPrompts
{
    /// <summary>Asks the user to select a block reference.</summary>
    /// <param name="editor">The editor of the active document.</param>
    /// <param name="referenceId">The selected reference.</param>
    /// <returns><see langword="true"/> when a reference was selected.</returns>
    public static bool TryGetReference(Editor editor, out ObjectId referenceId)
    {
        var options = new PromptEntityOptions("\nSelect block reference: ");
        options.SetRejectMessage("\nThe object must be a block reference.");
        options.AddAllowedClass(typeof(BlockReference), exactMatch: false);

        PromptEntityResult result = editor.GetEntity(options);
        referenceId = result.ObjectId;
        return result.Status == PromptStatus.OK;
    }

    /// <summary>
    /// Asks for a point with a rubber band from the reference's insertion point.
    /// Prompts work in the current UCS; the returned point is in WCS.
    /// </summary>
    /// <param name="editor">The editor of the active document.</param>
    /// <param name="referenceId">The selected reference.</param>
    /// <param name="message">The prompt, without keywords.</param>
    /// <param name="keywords">Optional keywords appended to the prompt.</param>
    /// <returns>The prompt result; for <see cref="PromptStatus.OK"/> its value is converted to WCS.</returns>
    public static BasePointPick GetBasePoint(
        Editor editor,
        ObjectId referenceId,
        string message,
        params string[] keywords)
    {
        Matrix3d ucsToWcs = editor.CurrentUserCoordinateSystem;
        Point3d insertionPoint;

        using (Transaction transaction = referenceId.Database.TransactionManager.StartTransaction())
        {
            insertionPoint = ((BlockReference)transaction.GetObject(referenceId, OpenMode.ForRead)).Position;
            transaction.Commit();
        }

        var options = new PromptPointOptions(message)
        {
            UseBasePoint = true,
            BasePoint = insertionPoint.TransformBy(ucsToWcs.Inverse()),
            AppendKeywordsToMessage = keywords.Length > 0,
        };

        foreach (string keyword in keywords)
        {
            options.Keywords.Add(keyword);
        }

        PromptPointResult result = editor.GetPoint(options);

        return new BasePointPick(
            result.Status,
            result.Value.TransformBy(ucsToWcs),
            result.Status == PromptStatus.Keyword ? result.StringResult : null);
    }
}

/// <summary>The answer to the base point prompt.</summary>
/// <param name="Status">How the prompt ended.</param>
/// <param name="Point">The specified point in WCS, valid for <see cref="PromptStatus.OK"/>.</param>
/// <param name="Keyword">The chosen keyword, for <see cref="PromptStatus.Keyword"/>.</param>
internal readonly record struct BasePointPick(PromptStatus Status, Point3d Point, string? Keyword);

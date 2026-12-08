using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using AcadApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

[assembly: CommandClass(typeof(CadBlockOptimizer.Application.Commands))]

namespace CadBlockOptimizer.Application;

public sealed class Commands
{
    /// <summary>
    /// Pick a block reference, then a new insertion point. The block
    /// definition's base point is moved there; all references of that
    /// block keep their position in the drawing.
    /// </summary>
    [CommandMethod("CBO_BASEPOINT", CommandFlags.Modal)]
    public void ChangeBlockBasePoint()
    {
        var document = AcadApp.DocumentManager.MdiActiveDocument;
        if (document is null)
            return;

        var editor = document.Editor;

        var entityOptions = new PromptEntityOptions(
            "\nBlok referansı seçin: ");
        entityOptions.SetRejectMessage("\nYalnızca blok referansı seçilebilir.");
        entityOptions.AddAllowedClass(typeof(BlockReference), exactMatch: false);

        var entityResult = editor.GetEntity(entityOptions);
        if (entityResult.Status != PromptStatus.OK)
            return;

        using var transaction =
            document.Database.TransactionManager.StartTransaction();

        var reference = (BlockReference)transaction.GetObject(
            entityResult.ObjectId, OpenMode.ForRead);

        var definition = (BlockTableRecord)transaction.GetObject(
            reference.BlockTableRecord, OpenMode.ForRead);

        string? unsupported =
            BlockBasePointService.GetUnsupportedReason(definition);

        if (unsupported is not null)
        {
            editor.WriteMessage($"\n{definition.Name}: {unsupported}");
            return;
        }

        Matrix3d ucsToWcs = editor.CurrentUserCoordinateSystem;

        var pointOptions = new PromptPointOptions(
            $"\n'{definition.Name}' için yeni insert noktası: ")
        {
            UseBasePoint = true,
            BasePoint = reference.Position.TransformBy(ucsToWcs.Inverse()),
        };

        var pointResult = editor.GetPoint(pointOptions);
        if (pointResult.Status != PromptStatus.OK)
            return;

        Point3d newBaseWorld = pointResult.Value.TransformBy(ucsToWcs);

        Matrix3d blockTransform = reference.BlockTransform;
        if (Math.Abs(blockTransform.GetDeterminant()) < 1e-12)
        {
            editor.WriteMessage(
                "\nSeçilen referansın ölçeği sıfır; nokta hesaplanamıyor.");
            return;
        }

        Point3d newBaseLocal = newBaseWorld.TransformBy(blockTransform.Inverse());

        if (newBaseLocal.IsEqualTo(definition.Origin))
        {
            editor.WriteMessage("\nSeçilen nokta zaten insert noktası.");
            return;
        }

        definition.UpgradeOpen();

        var result = BlockBasePointService.ChangeBasePoint(
            transaction,
            definition,
            newBaseLocal);

        transaction.Commit();

        editor.Regen();
        editor.WriteMessage(
            $"\n'{definition.Name}': {result.EntityCount} nesne kaydırıldı, " +
            $"{result.ReferenceCount} referans güncellendi.");
    }
}

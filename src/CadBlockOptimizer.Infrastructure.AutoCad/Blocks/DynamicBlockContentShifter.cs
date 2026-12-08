using System.Globalization;
using Autodesk.AutoCAD.DatabaseServices;
using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Geometry;
using CadBlockOptimizer.Infrastructure.AutoCad.Conversion;
using CadBlockOptimizer.Infrastructure.AutoCad.Editing;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Blocks;

/// <summary>
/// Shifts the contents of a dynamic block through AutoCAD's Block Editor.
/// </summary>
/// <remarks>
/// <para>
/// A dynamic block stores its parameters, grips and actions in an evaluation
/// graph that the .NET API does not expose. Moving only the geometry would
/// leave those elements behind, so later grip edits (stretch, flip, ...)
/// would act from the wrong place. The Block Editor treats them as ordinary
/// selectable objects, so <c>MOVE ALL</c> there moves everything together.
/// Saving the block regenerates its anonymous representations.
/// </para>
/// <para>
/// Sequence: <c>-BEDIT</c>, show objects hidden by visibility states,
/// <c>UCS World</c>, <c>MOVE ALL</c> by the offset, <c>BSAVE</c>,
/// <c>BCLOSE</c>. Layers used by the block are unlocked and thawed meanwhile.
/// </para>
/// </remarks>
public sealed class DynamicBlockContentShifter : IBlockContentShifter
{
    private readonly Database _database;
    private readonly AcadCommandRunner _commands;

    /// <summary>Initializes the shifter.</summary>
    /// <param name="database">The drawing database.</param>
    /// <param name="commands">Runs the Block Editor commands.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public DynamicBlockContentShifter(Database database, AcadCommandRunner commands)
    {
        ArgumentNullException.ThrowIfNull(database);
        ArgumentNullException.ThrowIfNull(commands);

        _database = database;
        _commands = commands;
    }

    /// <inheritdoc />
    public bool CanShift(BlockDefinitionInfo definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return definition.IsDynamic;
    }

    /// <inheritdoc />
    public void Shift(BlockDefinitionInfo definition, Vector3D offset)
    {
        ArgumentNullException.ThrowIfNull(definition);
        EnsureBlockEditorAvailable();

        ObjectId definitionId = AcadObjectIdMapper.ToAcad(_database, definition.Id);

        using (LayerAccessScope.Open(_database, definitionId))
        {
            _commands.Run("_.-BEDIT", definition.Name);

            try
            {
                MoveEverything(offset);
                _commands.Run("_.BSAVE");
            }
            finally
            {
                _commands.Run("_.BCLOSE");
            }
        }
    }

    private void MoveEverything(Vector3D offset)
    {
        object visibilityMode = AcadCommandRunner.GetVariable("BVMODE");

        try
        {
            // 1 = show objects hidden by the current visibility state, so ALL selects them too.
            AcadCommandRunner.SetVariable("BVMODE", (short)1);
            _commands.Run("_.UCS", "_World");

            // Base point = the offset itself, then Enter: AutoCAD uses it as a displacement.
            // "_non" stops running object snaps from altering the typed coordinates.
            _commands.Run("_.MOVE", "_ALL", string.Empty, "_non", FormatDisplacement(offset), string.Empty);
        }
        finally
        {
            AcadCommandRunner.SetVariable("BVMODE", visibilityMode);
        }
    }

    private static void EnsureBlockEditorAvailable()
    {
        if (Convert.ToInt32(AcadCommandRunner.GetVariable("BLOCKEDITOR"), CultureInfo.InvariantCulture) != 0)
        {
            throw new BlockEditException("Close the Block Editor before changing a dynamic block's base point.");
        }

        if (Convert.ToInt32(AcadCommandRunner.GetVariable("BLOCKEDITLOCK"), CultureInfo.InvariantCulture) != 0)
        {
            throw new BlockEditException("Block editing is locked (BLOCKEDITLOCK = 1).");
        }
    }

    private static string FormatDisplacement(Vector3D offset) =>
        string.Create(CultureInfo.InvariantCulture, $"{offset.X:R},{offset.Y:R},{offset.Z:R}");
}

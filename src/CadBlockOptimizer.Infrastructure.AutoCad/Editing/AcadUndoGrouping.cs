using CadBlockOptimizer.Application.Abstractions;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Editing;

/// <summary>
/// Wraps changes in <c>UNDO Begin</c> / <c>UNDO End</c> so a single UNDO
/// reverts the whole base point change, including the Block Editor steps
/// used for dynamic blocks.
/// </summary>
public sealed class AcadUndoGrouping : IUndoGrouping
{
    private readonly AcadCommandRunner _commands;

    /// <summary>Initializes the grouping.</summary>
    /// <param name="commands">Runs the UNDO command.</param>
    /// <exception cref="ArgumentNullException"><paramref name="commands"/> is <see langword="null"/>.</exception>
    public AcadUndoGrouping(AcadCommandRunner commands)
    {
        ArgumentNullException.ThrowIfNull(commands);
        _commands = commands;
    }

    /// <inheritdoc />
    public IDisposable Begin()
    {
        _commands.Run("_.UNDO", "_Begin");
        return new Group(_commands);
    }

    private sealed class Group(AcadCommandRunner commands) : IDisposable
    {
        private bool _ended;

        public void Dispose()
        {
            if (_ended)
            {
                return;
            }

            _ended = true;
            commands.Run("_.UNDO", "_End");
        }
    }
}

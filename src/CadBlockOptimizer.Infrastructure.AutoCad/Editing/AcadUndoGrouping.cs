using CadBlockOptimizer.Application.Abstractions;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Editing;

/// <summary>
/// Wraps changes in <c>UNDO Begin</c> / <c>UNDO End</c> so a single UNDO
/// reverts the whole operation, including the Block Editor steps used for
/// dynamic blocks.
/// </summary>
/// <remarks>
/// Nested <see cref="Begin"/> calls on the same instance only count depth;
/// the UNDO commands run for the outermost group. Share one instance between
/// use cases that call each other.
/// </remarks>
public sealed class AcadUndoGrouping : IUndoGrouping
{
    private readonly AcadCommandRunner _commands;
    private int _depth;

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
        if (_depth++ == 0)
        {
            _commands.Run("_.UNDO", "_Begin");
        }

        return new Group(this);
    }

    private void End()
    {
        if (--_depth == 0)
        {
            _commands.Run("_.UNDO", "_End");
        }
    }

    private sealed class Group(AcadUndoGrouping owner) : IDisposable
    {
        private bool _ended;

        public void Dispose()
        {
            if (_ended)
            {
                return;
            }

            _ended = true;
            owner.End();
        }
    }
}

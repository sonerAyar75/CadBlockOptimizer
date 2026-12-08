using Autodesk.AutoCAD.ApplicationServices;
using CadBlockOptimizer.Application.Abstractions;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Editing;

/// <summary>
/// Runs AutoCAD commands synchronously from inside a command.
/// </summary>
/// <remarks>
/// Uses <c>Editor.Command</c>, so it must be called from a modal command
/// (not from the application context or a modeless dialog).
/// </remarks>
public sealed class AcadCommandRunner
{
    private readonly Document _document;

    /// <summary>Initializes a runner for a document.</summary>
    /// <param name="document">The document whose command line is used.</param>
    /// <exception cref="ArgumentNullException"><paramref name="document"/> is <see langword="null"/>.</exception>
    public AcadCommandRunner(Document document)
    {
        ArgumentNullException.ThrowIfNull(document);
        _document = document;
    }

    /// <summary>Runs a command with all of its inputs.</summary>
    /// <param name="inputs">
    /// The command name followed by its answers; use <c>""</c> for Enter.
    /// Prefix command names with <c>_.</c> so they are language-independent
    /// and cannot be redefined.
    /// </param>
    /// <exception cref="BlockEditException">The command failed or was cancelled.</exception>
    public void Run(params object[] inputs)
    {
        try
        {
            _document.Editor.Command(inputs);
        }
        catch (Exception exception) when (exception is not BlockEditException)
        {
            throw new BlockEditException($"Command '{inputs.FirstOrDefault()}' failed: {exception.Message}", exception);
        }
    }

    /// <summary>Reads a system variable.</summary>
    /// <param name="name">The system variable name.</param>
    /// <returns>Its current value.</returns>
    public static object GetVariable(string name) =>
        Autodesk.AutoCAD.ApplicationServices.Core.Application.GetSystemVariable(name);

    /// <summary>Sets a system variable.</summary>
    /// <param name="name">The system variable name.</param>
    /// <param name="value">The new value.</param>
    public static void SetVariable(string name, object value) =>
        Autodesk.AutoCAD.ApplicationServices.Core.Application.SetSystemVariable(name, value);
}

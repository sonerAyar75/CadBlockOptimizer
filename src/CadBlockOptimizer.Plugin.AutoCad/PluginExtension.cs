using Autodesk.AutoCAD.Runtime;
using CadBlockOptimizer.Plugin.AutoCad.Commands;
using AcadApplication = Autodesk.AutoCAD.ApplicationServices.Core.Application;

[assembly: ExtensionApplication(typeof(CadBlockOptimizer.Plugin.AutoCad.PluginExtension))]

namespace CadBlockOptimizer.Plugin.AutoCad;

/// <summary>
/// AutoCAD entry point, called once when the assembly is loaded with NETLOAD.
/// </summary>
public sealed class PluginExtension : IExtensionApplication
{
    /// <summary>Announces the available commands on the command line.</summary>
    public void Initialize()
    {
        AcadApplication.DocumentManager.MdiActiveDocument?.Editor.WriteMessage(
            $"\nCadBlockOptimizer loaded. Commands: {OptimizeBlockCommand.CommandName}, {ChangeBasePointCommand.CommandName}, {FlattenBlockCommand.CommandName}");
    }

    /// <summary>Called when AutoCAD shuts down; nothing to release.</summary>
    public void Terminate()
    {
    }
}

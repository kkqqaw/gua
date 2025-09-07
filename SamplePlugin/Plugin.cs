using Dalamud.Game.Command;
using Dalamud.IoC;
using Dalamud.Plugin;
using System.IO;
using Dalamud.Configuration;
using Dalamud.Game;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin.Services;
using SamplePlugin.Windows;

namespace SamplePlugin;

public sealed class Plugin : IDalamudPlugin
{
    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ITextureProvider TextureProvider { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IClientState ClientState { get; private set; } = null!;
    [PluginService] internal static IDataManager DataManager { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;
    
    internal static SigScanner SigScanner { get; private set; } = new();
    

    public readonly WindowSystem WindowSystem = new("SamplePlugin");
    private MainWindow MainWindow { get; init; }

    public Plugin()
    {
        
        var goatImagePath = Path.Combine(PluginInterface.AssemblyLocation.Directory?.FullName!, "goat.png");
        
        MainWindow = new MainWindow(this, goatImagePath);
        
        WindowSystem.AddWindow(MainWindow);
        

        PluginInterface.UiBuilder.Draw += DrawUI;
        
        
        PluginInterface.UiBuilder.OpenMainUi += ToggleMainUI;
        
    }

    public void Dispose()
    {
        WindowSystem.RemoveAllWindows();
        MainWindow.Dispose();
        
    }
    

    private void DrawUI() => WindowSystem.Draw();
    
    public void ToggleMainUI() => MainWindow.Toggle();
}

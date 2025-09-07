using System;
using System.Numerics;
using System.Runtime.InteropServices;
using Dalamud.Game;
using Dalamud.Interface.Windowing;
using FFXIVClientStructs.FFXIV.Client.System.Framework;
using ImGuiNET;

namespace SamplePlugin.Windows;

public class MainWindow : Window, IDisposable
{
    private string GoatImagePath;
    private Plugin Plugin;
    byte[] data = new byte[]
    {
        0x26, 0x03, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0x20, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0xE5, 0x01, 0x1B, 0x00, 0x00, 0x00, 0x00, 0x00
    };
    byte[] data2 = new byte[]
    {
        0x26, 0x03, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0x20, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0xE6, 0x03, 0x1B, 0x00, 0x00, 0x00, 0x00, 0x00
    };
    private delegate long MyCallbackDelegate(long a1, long a2, int a3, int a4, byte a5);
    
    private static MyCallbackDelegate? callback;
    private static nint baseAddr;
    private static nint frameworkPtr;
    private static string sig="E8 ?? ?? ?? ?? 4C 8B 44 24 ?? 49 8B 48";
    public unsafe void SendPacket(byte[] packet)
    {
        if (baseAddr == 0)
        {
            baseAddr = Plugin.SigScanner.ScanText(sig);
        }

        if (frameworkPtr == 0)
        {
            frameworkPtr = (nint)Framework.Instance();
        }

        callback ??= Marshal.GetDelegateForFunctionPointer<MyCallbackDelegate>(baseAddr);


        if (!Framework.Instance()->IsNetworkModuleInitialized)
        {
            return;
        }

        var networkModule = frameworkPtr + 0x1678;
        var unmanagedPointer = Marshal.AllocHGlobal(packet.Length);
        Marshal.Copy(packet, 0, unmanagedPointer, packet.Length);
        callback(Marshal.ReadIntPtr(Marshal.ReadIntPtr(Marshal.ReadIntPtr(networkModule) + 0x8) + 0xA70),
                 unmanagedPointer, 0, 0, 0);

        Marshal.FreeHGlobal(unmanagedPointer);
    }

    public MainWindow(Plugin plugin, string goatImagePath)
        : base("My Amazing Window##With a hidden ID", ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse)
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(375, 330),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };

        GoatImagePath = goatImagePath;
        Plugin = plugin;
    }

    public void Dispose() { }

    public override void Draw()
    {
        if (ImGui.Button("5.0"))
        {
            var objectId = Plugin.ClientState.LocalPlayer.GameObjectId;
            var bytes = BitConverter.GetBytes(objectId);
            Array.Copy(bytes, 0, data, 32, bytes.Length);

            SendPacket(data);
        }
        
        
        if (ImGui.Button("6.0"))
        {
            var objectId = Plugin.ClientState.LocalPlayer.GameObjectId;
            var bytes = BitConverter.GetBytes(objectId);
            Array.Copy(bytes, 0, data2, 32, bytes.Length);
            SendPacket(data2);
        }
    }
}

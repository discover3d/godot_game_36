using System;
using Godot;
using MuAaaa.Core.EventKit;
using MuAaaa.Core.RxKit;
using MuAaaa.Core.SingletonKit;
using MuaCore.addons.AnimaLog;

[Tool]
public partial class AnimaLog : EditorPlugin
{
    private Control _outputWindowInstance;

    public override void _EnterTree()
    {
        GD.PrintRich("[color=yellow][b]Load Addon -> AnimaLog ![/b][/color]");
        HookDock();
    }

    private void HookDock()
    {
        PackedScene outputWindowScene =
            GD.Load("res://addons/AnimaLog/OutputWindow.tscn") as PackedScene;
        _outputWindowInstance = outputWindowScene.Instantiate() as Control;

        AddControlToBottomPanel(_outputWindowInstance, "Console");
        // AddControlToDock(DockSlot.RightUr, _outputWindowInstance);
        // _outputWindowInstance.Name = "Console";
        AddAutoloadSingleton("LogSharedBuffer", "res://addons/AnimaLog/LogSharedBuffer.cs");
    }

    private void UnHookDock()
    {
        RemoveControlFromBottomPanel(_outputWindowInstance);
        _outputWindowInstance.QueueFree();
        // RemoveControlFromDocks(_outputWindowInstance);
        // _outputWindowInstance.QueueFree();
        RemoveAutoloadSingleton("LogSharedBuffer");
    }

    public override void _Ready()
    {
        GD.PrintRich("[color=green][b]AnimaLog Ready[/b][/color]");
    }

    public override void _ExitTree()
    {
        GD.PrintRich("[color=red][b]Unload Addon -> AnimaLog ![/b][/color]");
        UnHookDock();
    }
}

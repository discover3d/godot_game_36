using System;
using Godot;
using MuAaaa.Core.EventKit;
using MuAaaa.Core.RxKit;

namespace MuaCore.scripts.Example;

public partial class EventExample : Node
{
    private IDisposable ad;

    private IDisposable ac;

    private IDisposable ab;

    public override void _Ready()
    {
        ac = Events.OnGameTest.Subscribe(
            (_) =>
            {
                GD.Print("OnGameTest 1");
            }
        );

        ad = Events.OnGameTest.Subscribe(
            (_) =>
            {
                GD.Print("OnGameTest 2");
            }
        );

        Events.OnTest.Subscribe(val =>
        {
            GD.Print($"{val.Name} / {val.Age}");
        });

        Events.OnTest.Trigger(new MYMY() { Name = "MUA", Age = 1 });

        ab = Events.stringEvent.Subscribe(
            "hello",
            (_) =>
            {
                GD.Print("hello");
            }
        );

        Events.stringEvent.Trigger("hello");
    }

    public override void _ExitTree()
    {
        ad.Dispose();
        ac.Dispose();
        ab.Dispose();
    }
}

public static class Events
{
    public static readonly StringEvent stringEvent = new();

    public static readonly SimpleEvent OnGameTest = new();

    public static readonly SimpleEvent<MYMY> OnTest = new();
}

public struct MYMY
{
    public string Name;
    public int Age;
}

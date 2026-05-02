using Godot;
using MuAaaa.Core.ActionKit;
using MuAaaa.Core.StateMachineKit;

namespace MuaCore.scripts.Example;

public partial class StateMachineExample1 : Node
{
    public enum States
    {
        A,
        B,
    }

    public StateMachine<States> sm = new();

    public override void _Ready()
    {
        sm.OnStateChanged(
            (prev, now) =>
            {
                GD.Print($"{prev} => {now}");
            }
        );
        sm.State(States.A)
            .OnCondition(() =>
            {
                return sm.CurrentStateId == States.B;
            })
            .OnEnter(() =>
            {
                GD.Print("ENTER A");
            })
            .OnProcess(() =>
            {
                GD.Print("PROCESS A");
            })
            .OnPhysicsProcess(() =>
            {
                GD.Print("PHYSICS PROCESS A");
            })
            .OnExit(() =>
            {
                GD.Print("EXIT A");
            });
        sm.State(States.B)
            .OnCondition(() =>
            {
                return sm.CurrentStateId == States.A;
            });

        sm.StartState(States.A);

        this.AppendAction(
            this.Delay(
                2f,
                this.Callback(() =>
                {
                    sm.SwitchState(States.B);
                })
            )
        );
    }

    public override void _Process(double delta)
    {
        sm._Process(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        sm._PhysicsProcess(delta);
    }

    public override void _ExitTree()
    {
        sm.Clear();
    }
}

using Godot;
using MuAaaa.Core.StateMachineKit;

namespace MuaCore.scripts.Example;

public partial class StateMachineExample2 : Node
{
    public enum States2
    {
        A,
        B,
        C,
    }

    public StateMachine<States2> machine = new();

    public class StateA : AbstractState<States2, StateMachineExample2>
    {
        public StateA(StateMachine<States2> machine, StateMachineExample2 target)
            : base(machine, target) { }

        protected override bool OnCondition()
        {
            return machine.CurrentStateId == States2.B;
        }
    }

    public class StateB : AbstractState<States2, StateMachineExample2>
    {
        public StateB(StateMachine<States2> machine, StateMachineExample2 target)
            : base(machine, target) { }

        protected override bool OnCondition()
        {
            return machine.CurrentStateId == States2.A;
        }
    }

    public override void _Process(double delta)
    {
        machine._Process(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        machine._PhysicsProcess(delta);
    }

    public override void _Ready()
    {
        machine.AddState(States2.A, new StateA(machine, this));
        machine.AddState(States2.B, new StateB(machine, this));

        // * 支持和链式模式混用
        machine
            .State(States2.C)
            .OnEnter(() =>
            {
                GD.Print("C Enter");
            });

        machine.StartState(States2.A);
    }

    public override void _ExitTree()
    {
        machine.Clear();
    }
}

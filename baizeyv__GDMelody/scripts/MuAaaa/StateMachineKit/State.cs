using System;

namespace MuAaaa.Core.StateMachineKit;

public interface IState
{
    bool Condition();
    void Enter();
    void Process();
    void PhysicsProcess();
    void Exit();
}

public class SimpleState : IState
{
    private Func<bool> _onCondition;
    private Action _onEnter;
    private Action _onProcess;
    private Action _onPhysicsProcess;
    private Action _onDraw;
    private Action _onExit;

    public SimpleState OnCondition(Func<bool> condition)
    {
        _onCondition = condition;
        return this;
    }

    public SimpleState OnEnter(Action onEnter)
    {
        _onEnter = onEnter;
        return this;
    }

    public SimpleState OnProcess(Action onProcess)
    {
        _onProcess = onProcess;
        return this;
    }

    public SimpleState OnPhysicsProcess(Action onPhysicsProcess)
    {
        _onPhysicsProcess = onPhysicsProcess;
        return this;
    }

    public SimpleState OnExit(Action onExit)
    {
        _onExit = onExit;
        return this;
    }

    public bool Condition()
    {
        var result = _onCondition?.Invoke();
        return result == null || result.Value;
    }

    public void Enter()
    {
        _onEnter?.Invoke();
    }

    public void Process()
    {
        _onProcess?.Invoke();
    }

    public void PhysicsProcess()
    {
        _onPhysicsProcess?.Invoke();
    }

    public void Exit()
    {
        _onExit?.Invoke();
    }
}

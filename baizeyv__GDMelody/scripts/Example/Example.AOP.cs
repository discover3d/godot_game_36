using Godot;
using MuaCore.scripts.AOPKit;

namespace MuaCore.scripts.Example;

public partial class AOPExample : Node
{
    public override void _Ready()
    {
        Proxy
            .Instance.SetTarget(this)
            .SetMethod("TestFOOBAR")
            .SetArguments(new object[] { "HELLO" })
            .SetInvocationHandler(LogInvocationHandler.Instance)
            .Invoke();
    }
}

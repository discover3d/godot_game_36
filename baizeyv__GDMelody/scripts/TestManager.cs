using Godot;
using MuAaaa.Core.SingletonKit;
using MuaCore.scripts.LogKit;

namespace MuaCore.scripts;

[NodePath("[TestManager]")]
public partial class TestManager : NodeSingleton<TestManager>
{
    [Export]
    public int testValue = 5;

    private TestManager() { }

    public void Run()
    {
        // Log.Info().Msg("TestManager RUN!!!").Do();
        testValue = 7;
    }
}

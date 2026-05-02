using Godot;
using MuAaaa.Core.ResKit;
using MuaCore.scripts;

namespace MuAaaa.Core.SingletonKit;

public sealed partial class SingletonManager
{
    public void SubscribeAll()
    {
        Register<ResourceManager>();
        Register<TestManager>();
        Register<MyManager>();
        // HACK:
    }
}

using Godot;
using MuAaaa.Core.ResKit;
using MuaCore.scripts.LogKit;

namespace MuaCore.scripts.Example;

public partial class ExampleLoadAsync : Node
{
    [Export]
    public Sprite2D sprite;

    ResLoader _resLoader;

    public override void _Ready()
    {
        _resLoader = ResLoader.Create();
        _resLoader.EnqueueLoad(
            "res://testpic.png",
            (succeed, res) =>
            {
                if (succeed)
                {
                    // Log.Debug().Msg($"Loaded res://testpic.png").Do();
                    sprite.Texture = res.Asset as Texture2D;
                }
            }
        );
        _resLoader.LoadAsync(() =>
        {
            // Log.Warn().Msg($"FINISH ALL LOAD").Do();
            _resLoader.AddNodeForQueueFreeWhenFree(sprite);
            _resLoader.Free();
        });
    }

    public override void _ExitTree()
    {
        _resLoader.Free();
    }
}

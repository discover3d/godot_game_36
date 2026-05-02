using Godot;
using MuAaaa.Core.ResKit;

namespace MuaCore.scripts.Example;

public partial class LoadSyncExample : Node
{
    [Export]
    public Sprite2D sprite;

    ResLoader _resLoader;

    public override void _Ready()
    {
        _resLoader = ResLoader.Create();
        var t = _resLoader.LoadSync<Texture2D>("res://testpic.png");
        sprite.Texture = t;
    }

    public override void _ExitTree()
    {
        _resLoader.Free();
    }
}

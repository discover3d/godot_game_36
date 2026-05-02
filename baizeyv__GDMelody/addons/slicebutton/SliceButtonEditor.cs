#if TOOLS
using Godot;

namespace MuaCore.addons.slicebutton;

[Tool]
public partial class SliceButtonEditor : EditorPlugin
{
    public override void _EnterTree()
    {
        var script = GD.Load<Script>("res://scripts/MuAaaa/GenericBase/SliceButton.cs");
        // var icon = GD.Load<Texture2D>("res://icon.svg");
        var icon = EditorInterface
            .Singleton.GetBaseControl()
            .GetThemeIcon("TextureButton", "EditorIcons");
        AddCustomType("SliceButton", "TextureButton", script, icon);
    }

    public override void _ExitTree()
    {
        RemoveCustomType("SliceButton");
    }
}
#endif

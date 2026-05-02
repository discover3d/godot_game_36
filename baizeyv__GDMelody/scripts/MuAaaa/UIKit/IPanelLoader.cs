using System;
using Godot;

namespace Anima.UIKit;

public interface IPanelLoader
{
    PackedScene LoadSync(PanelSearchKeys key);

    void LoadAsync(PanelSearchKeys key, Action<PackedScene> onLoad);

    void Unload();
}

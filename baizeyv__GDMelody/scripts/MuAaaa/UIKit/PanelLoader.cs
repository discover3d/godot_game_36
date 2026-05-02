using System;
using Godot;
using MuAaaa.Core;
using MuAaaa.Core.ResKit;

namespace Anima.UIKit;

public class PanelLoader : IPanelLoader, IPoolable
{
    /// <summary>
    /// * 资源加载器
    /// </summary>
    private ResLoader _resLoader;

    /// <summary>
    /// * 当前预制体
    /// </summary>
    private PackedScene _prefab;

    public PanelLoader()
    {
        _resLoader = ResLoader.Create();
    }

    public PackedScene LoadSync(PanelSearchKeys key)
    {
        _prefab = _resLoader.LoadSync<PackedScene>(key.TscnName);
        return _prefab;
    }

    public void LoadAsync(PanelSearchKeys key, Action<PackedScene> onLoad)
    {
        _resLoader.EnqueueLoad(
            key.TscnName,
            (success, res) =>
            {
                if (!success)
                    return;
                _prefab = res.Asset as PackedScene;
                onLoad?.Invoke(_prefab);
            }
        );
    }

    public void Unload()
    {
        _prefab = null;
        _resLoader.Free();
        _resLoader = null;
    }

    public void Reset()
    {
        _resLoader?.Free();
        _resLoader = null;
        _prefab = null;
    }
}

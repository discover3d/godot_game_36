using System;
using MuAaaa.Core;
using MuAaaa.Core.PoolKit;

namespace Anima.UIKit;

public class PanelSearchKeys : IPoolable
{
    /// <summary>
    /// * 界面类型
    /// </summary>
    public Type PanelType;

    /// <summary>
    /// * 对象名称 (包含路径 for example: res://prefabs/aaa.tscn)
    /// </summary>
    public string TscnName;

    /// <summary>
    /// * 层级
    /// </summary>
    public UILayer Layer = UILayer.Generic;

    /// <summary>
    /// * 界面数据
    /// </summary>
    public IPanelData PanelData;

    /// <summary>
    /// * 界面
    /// </summary>
    public IPanel Panel;

    /// <summary>
    /// * 打开类型
    /// </summary>
    public OpenType OpenType = OpenType.Single;

    public static PanelSearchKeys Create()
    {
        return SafeObjectPool<PanelSearchKeys>.Instance.Obtain();
    }

    public void Free()
    {
        SafeObjectPool<PanelSearchKeys>.Instance.Free(this);
    }

    public void Reset()
    {
        PanelType = null;
        TscnName = null;
        PanelData = null;
        Panel = null;
        Layer = UILayer.Generic;
        OpenType = OpenType.Single;
    }

    public override string ToString()
    {
        return $"PanelSearchKeys PanelType: {PanelType}, PanelData: {PanelData}, Panel: {Panel}, OpenType: {OpenType}, TscnName: {TscnName}, Layer: {Layer}";
    }
}

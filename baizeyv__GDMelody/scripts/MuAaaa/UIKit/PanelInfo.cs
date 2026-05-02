using System;
using MuAaaa.Core;
using MuAaaa.Core.PoolKit;

namespace Anima.UIKit;

public class PanelInfo : IPoolable
{
    public IPanelData PanelData;

    public UILayer Layer = UILayer.Generic;

    public string TscnName;

    public Type PanelType;

    public static PanelInfo Create(
        string TscnName,
        UILayer layer,
        IPanelData panelData,
        Type panelType
    )
    {
        var info = SafeObjectPool<PanelInfo>.Instance.Obtain();

        info.PanelData = panelData;
        info.TscnName = TscnName;
        info.Layer = layer;
        info.PanelType = panelType;
        return info;
    }

    public void Free()
    {
        SafeObjectPool<PanelInfo>.Instance.Free(this);
    }

    public void Reset()
    {
        PanelData = null;
        TscnName = null;
        PanelType = null;
        Layer = UILayer.Generic;
    }
}

namespace Anima.UIKit;

public interface IPanelData { }

public class PanelData : IPanelData { }

public abstract class UIPanel : IPanel
{
    public IPanelLoader Loader { get; set; }
    public PanelInfo Info { get; set; }

    public PanelStatus Status { get; set; }

    public void Init(IPanelData data = null) { }

    public void Setup(IPanelData data = null) { }

    public void Show() { }

    public void Hide() { }

    public void Open() { }

    public void Close() { }

    public void Back() { }
}

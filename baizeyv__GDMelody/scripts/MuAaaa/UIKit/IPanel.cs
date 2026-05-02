namespace Anima.UIKit;

public interface IPanel
{
    /// <summary>
    /// * 界面加载器
    /// </summary>
    public IPanelLoader Loader { get; set; }

    public PanelInfo Info { get; set; }

    /// <summary>
    /// * 界面状态
    /// </summary>
    public PanelStatus Status { get; set; }

    /// <summary>
    /// * 第一次初始化时执行
    /// </summary>
    /// <param name="data"></param>
    void Init(IPanelData data = null);

    void Setup(IPanelData data = null);

    #region 展示与隐藏
    /// <summary>
    /// * 主动显示窗口
    /// </summary>
    void Show();

    /// <summary>
    /// * 主动隐藏窗口
    /// </summary>
    void Hide();
    #endregion

    #region 打开与关闭
    /// <summary>
    /// * 主动打开窗口
    /// </summary>
    void Open();

    /// <summary>
    /// * 主动关闭窗口
    /// </summary>
    void Close();
    #endregion

    /// <summary>
    /// * 返回按键
    /// </summary>
    void Back();
}

public enum PanelStatus
{
    /// <summary>
    /// * 待机态
    /// </summary>
    Idle,

    /// <summary>
    /// * 入场动画状态
    /// </summary>
    InAnimation,

    /// <summary>
    /// * 正在展示
    /// </summary>
    Shown,

    /// <summary>
    /// * 退场动画状态
    /// </summary>
    OutAnimation,

    /// <summary>
    /// * 已关闭
    /// </summary>
    Closed,

    /// <summary>
    /// * 已隐藏
    /// </summary>
    Hidden,
}

namespace MuaCore.Core;

/// <summary>
/// * 数据查询接口
/// </summary>
/// <typeparam name="T"></typeparam>
public interface IQuery<T>
    : MuA.IGameModule,
        MuA.ICanGetModel,
        MuA.ICanGetSystem,
        MuA.ICanGetUtility,
        ICanDoQuery,
        MuA.ISetGame
{
    T DoQuery();
}

/// <summary>
/// * 可以做查询
/// </summary>
public interface ICanDoQuery : MuA.IGameModule { }

public abstract class AbstractQuery<T> : IQuery<T>
{
    private MuA.IMainGame _game;

    public T DoQuery() => OnQuery();

    protected abstract T OnQuery();

    public MuA.IMainGame GetMainGame() => _game;

    public void SetGame(MuA.IMainGame game)
    {
        _game = game;
    }
}

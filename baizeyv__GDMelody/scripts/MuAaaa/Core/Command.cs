namespace MuaCore.Core;

/// <summary>
/// * 数据的增删改
/// </summary>
public interface ICommand
    : MuA.IGameModule,
        MuA.ISetGame,
        MuA.ICanGetModel,
        MuA.ICanGetSystem,
        MuA.ICanGetUtility,
        MuA.ICanDoEvent,
        ICanDoQuery,
        ICanDoCommand
{
    void DoCommand();
}

public interface ICommand<T>
    : MuA.IGameModule,
        MuA.ISetGame,
        MuA.ICanGetModel,
        MuA.ICanGetSystem,
        MuA.ICanGetUtility,
        MuA.ICanDoEvent,
        ICanDoQuery,
        ICanDoCommand
{
    T DoCommand();
}

public interface ICanDoCommand : MuA.IGameModule { }

public abstract class AbstractCommand : ICommand
{
    private MuA.IMainGame _game;

    public MuA.IMainGame GetMainGame() => _game;

    public void SetGame(MuA.IMainGame game)
    {
        _game = game;
    }

    public void DoCommand() => OnCommand();

    protected abstract void OnCommand();
}

public abstract class AbstractCommand<T> : ICommand<T>
{
    private MuA.IMainGame _game;

    public T DoCommand() => OnCommand();

    public MuA.IMainGame GetMainGame() => _game;

    public void SetGame(MuA.IMainGame game)
    {
        _game = game;
    }

    protected abstract T OnCommand();
}

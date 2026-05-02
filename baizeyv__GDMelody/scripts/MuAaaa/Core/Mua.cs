namespace MuaCore.Core;

public class MuA
{
    public interface IMainGame
    {
        public T GetSystem<T>()
            where T : class, ISystem;

        public T GetModel<T>()
            where T : class, IModel;

        public T GetUtility<T>()
            where T : class, IUtility;

        /// <summary>
        /// * 订阅系统
        /// </summary>
        /// <param name="system"></param>
        /// <typeparam name="T"></typeparam>
        public void SubscribeSystem<T>(T system)
            where T : ISystem;

        /// <summary>
        /// * 订阅数据
        /// </summary>
        /// <param name="model"></param>
        /// <typeparam name="T"></typeparam>
        public void SubscribeModel<T>(T model)
            where T : IModel;

        /// <summary>
        /// * 订阅工具
        /// </summary>
        /// <param name="utility"></param>
        /// <typeparam name="T"></typeparam>
        public void SubscribeUtility<T>(T utility)
            where T : IUtility;

        /// <summary>
        /// * 发出增删改命令
        /// </summary>
        /// <param name="command"></param>
        /// <typeparam name="T"></typeparam>
        public void CallCommand<T>(T command)
            where T : ICommand;

        public void CallCommand<T>(ICommand<T> command);

        public void CallQuery<T>(IQuery<T> query);

        public void CallEvent<T>()
            where T : new();

        public void CallEvent<T>(T evt);
    }

    public interface ISetGame
    {
        void SetGame(IMainGame game);
    }

    public interface IGameModule
    {
        IMainGame GetMainGame();
    }

    public interface IViewModel { }

    public interface ISystem
        : IGameModule,
            ICanSetup,
            ICanGetModel,
            ICanGetSystem,
            ICanGetUtility,
            ICanDoEvent { }

    /// <summary>
    /// * 可以获取系统
    /// </summary>
    public interface ICanGetSystem : IGameModule { }

    public interface IModel : IGameModule { }

    public interface ICanGetModel : IGameModule { }

    public interface IUtility { }

    public interface ICanGetUtility : IGameModule { }

    public interface ICanDoEvent : IGameModule { }

    public interface ICanSubscribeEvent : IGameModule { }

    public interface ICanSetup
    {
        bool Setuped { get; set; }

        void Setup();

        void UnSetup();
    }
}

public static class MuAExtensions
{
    public static T GetSystem<T>(this MuA.ICanGetSystem self)
        where T : class, MuA.ISystem
    {
        return self.GetMainGame().GetSystem<T>();
    }

    public static T GetModel<T>(this MuA.ICanGetModel self)
        where T : class, MuA.IModel
    {
        return self.GetMainGame().GetModel<T>();
    }

    public static T GetUtility<T>(this MuA.ICanGetUtility self)
        where T : class, MuA.IUtility
    {
        return self.GetMainGame().GetUtility<T>();
    }
}

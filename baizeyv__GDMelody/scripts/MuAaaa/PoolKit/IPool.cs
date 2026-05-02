namespace MuAaaa.Core.PoolKit;

public interface IPool<T>
{
    T Obtain();

    void Free(T obj);
}

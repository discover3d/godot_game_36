using System;
using Godot;
using MuAaaa.Core.SingletonKit;

namespace MuAaaa.Core.PoolKit;

public class SafeObjectPool<T> : Pool<T>, ISingleton, IDisposable
    where T : IPoolable, new()
{
    public static SafeObjectPool<T> Instance => SingletonProperty<SafeObjectPool<T>>.Instance;

    protected SafeObjectPool()
    {
        SetObjectFactory(new DefaultObjectFactory<T>());
    }

    public void OnSingletonInitialize() { }

    protected override void CustomFree(T obj) { }

    public void Dispose()
    {
        SingletonProperty<SafeObjectPool<T>>.Dispose();
    }
}

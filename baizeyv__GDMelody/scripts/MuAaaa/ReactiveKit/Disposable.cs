using System;

namespace MuAaaa.Core.RxKit
{
    public class Disposable
    {
        public static readonly IDisposable Empty = new EmptyDisposable();
    }

    internal sealed class EmptyDisposable : IDisposable
    {
        public void Dispose() { }
    }
}

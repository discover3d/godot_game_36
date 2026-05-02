using System;
using System.Threading.Tasks;

namespace MuAaaa.Core.ResKit;

public interface IAsyncTask
{
    public Task DoLoadAsync(Action callback);
}

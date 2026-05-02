using System.Text.RegularExpressions;
using MuAaaa.Core.SingletonKit;
using MuaCore.scripts.LogKit;

namespace MuaCore.scripts;

[NodePath("MYMANAGER")]
public partial class MyManager : NodeSingleton<MyManager>
{
    private MyManager() { }

    public void Test() { }

    public override void _Ready()
    {
        var a = 1283;
        Log.Debug().Var("a value", a).Sep().Msg("hello").Tag("MYMANAGER").Do();
        Log.Warn().Msg("test content hello world").Cr().Msg("????").Do();
        Log.Error().Msg("test content hello world").Cr().Msg("????").Do();
        Log.Info().Msg("test content hello world").Cr().Msg("????").Do();
        Log.Debug().Msg("GOGOGO").Do();
        Log.Debug().Msg("GOGOGO").Do();
        for (var i = 0; i < 10; i++)
        {
            Log.Error().Var("i value", i).Do();
        }
        // this.AppendAction(
        //     this.Delay(
        //         3f,
        //         this.Callback(() =>
        //         {
        //             Log.Debug().Msg("GOGOGO Test Delay").Do();
        //         })
        //     )
        // );
    }

    public override void _Process(double delta) { }
}

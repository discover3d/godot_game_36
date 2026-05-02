using Godot;
using MuAaaa.Core.ActionKit;

namespace MuaCore.scripts.Example;

public partial class ActionExample : Node2D
{
    [Export]
    public Curve cv;

    public override void _Ready()
    {
        this.AppendAction(this.MoveBy(200, 200, 2).SetReverse<MoveByAction>());
        this.AppendAction(
            this.Parallel(
                this.Alpha(0, 2f)
                    .SetInterpolation<AlphaAction>(cv)
                    .SetReverse<AlphaAction>()
                    .SetSelf(),
                this.Delay(
                    2f,
                    this.Callback(() =>
                    {
                        GD.Print("CCC");
                    })
                )
            )
        );
        // this.AddAction(this.Alpha(0, 2f));
        this.AppendAction(
            this.Callback(() =>
            {
                GD.Print("Callback");
            })
        );
        this.AppendAction(
            this.Delay(
                2f,
                this.Callback(() =>
                {
                    GD.Print("Callback2s");
                })
            )
        );
        this.AppendAction(
            this.DelayFrame(
                100,
                this.Callback(() =>
                {
                    GD.Print("Callback100F");
                })
            )
        );
        this.AppendAction(
            this.Repeat(
                5,
                this.Callback(() =>
                {
                    GD.Print("Callback555");
                })
            )
        );
        this.AppendAction(
            this.Sequence(
                this.Delay(
                    3,
                    this.Callback(() =>
                    {
                        GD.Print("Callback--------3");
                    })
                ),
                this.Delay(
                    2,
                    this.Callback(() =>
                    {
                        GD.Print("Callback--------2");
                    })
                )
            )
        );
        this.AppendAction(this.Delay(5f, this.RemoveNode()));
        this.AppendAction(
            this.Float(100, 500, 2)
                .OnProgress(val =>
                {
                    GD.Print(val);
                })
                .OnCompleted(val =>
                {
                    GD.Print(val + " END");
                })
        );
    }
}

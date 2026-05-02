using System;
using Godot;
using MuAaaa.Core.ActionKit;
using MuAaaa.Core.RxKit;

namespace MuAaaa.Core
{
    public partial class SliceButton : TextureButton
    {
        [Export]
        public NinePatchRect NinePatchRect;

        [Export]
        public Color NormalColor = new Color(1, 1, 1, 1);

        [Export]
        public Color HoverColor = new Color(0.961f, 0.961f, 0.961f, 1);

        [Export]
        public Color FocusColor = new Color(0.961f, 0.961f, 0.961f, 1);

        [Export]
        public Color PressColor = new Color(0.784f, 0.784f, 0.784f, 1);

        [Export]
        public Color DisabledColor = new Color(0.784f, 0.784f, 0.784f, 0.5f);

        [Export]
        public float FadeDuration = 0.1f;

        /// <summary>
        /// * 可反应颜色变量
        /// </summary>
        private ReactiveVariable<Color> _colorVariable;

        private bool _focusFlag;

        private bool _hoverFlag;

        private bool _pressFlag;

        public override void _Ready()
        {
            NinePatchRect.SetSelfColor(NormalColor);
            _colorVariable = new ReactiveVariable<Color>(NormalColor, CustomEqualityComparer.Color);
            _colorVariable.Subscribe(clr =>
            {
                NinePatchRect.AppendAction(NinePatchRect.Color(clr, FadeDuration).SetSelf());
            });
            ChangeColor(Disabled);
        }

        private void ChangeColor(bool newDisabled)
        {
            if (newDisabled)
            {
                _colorVariable.Value = DisabledColor;
                return;
            }

            if (_pressFlag)
            {
                // * 按下的情况下
                _colorVariable.Value = PressColor;
            }
            else
            {
                // * 没有按下的情况下
                if (_focusFlag)
                {
                    // * 焦点聚焦时
                    _colorVariable.Value = FocusColor;
                }
                else
                {
                    // * 没有聚焦时
                    if (_hoverFlag)
                    {
                        _colorVariable.Value = HoverColor;
                    }
                    else
                    {
                        _colorVariable.Value = NormalColor;
                    }
                }
            }
        }

        public override bool _Set(StringName property, Variant value)
        {
            var val = base._Set(property, value);
            if (property == "disabled")
            {
                if (Disabled != (bool)value)
                {
                    ChangeColor((bool)value);
                }
            }

            return val;
        }

        public void OnMouseEnter()
        {
            _hoverFlag = true;
            ChangeColor(Disabled);
        }

        public void OnMouseExit()
        {
            _hoverFlag = false;
            ChangeColor(Disabled);
        }

        public void OnButtonDown()
        {
            _pressFlag = true;
            ChangeColor(Disabled);
        }

        public void OnButtonUp()
        {
            _pressFlag = false;
            ChangeColor(Disabled);
        }

        public void OnFocusEntered()
        {
            _focusFlag = true;
            ChangeColor(Disabled);
        }

        public void OnFocusExited()
        {
            _focusFlag = false;
            ChangeColor(Disabled);
        }

        public void OnPress()
        {
            // TODO:
            GD.Print("PRESS");
        }
    }
}

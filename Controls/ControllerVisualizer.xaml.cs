using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using GamePadControllerPro.Models;
using GamePadControllerPro.Services;

namespace GamePadControllerPro.Controls
{
    public partial class ControllerVisualizer : UserControl
    {
        private ControllerType _currentType = ControllerType.XboxSeriesX;

        public ControllerVisualizer()
        {
            InitializeComponent();
            
            // Subscribe to gamepad updates
            GamepadService.Instance.StateUpdated += OnGamepadStateUpdated;
        }

        private void ControllerSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ControllerSelector.SelectedItem is ComboBoxItem item && item.Tag is string tag)
            {
                if (Enum.TryParse<ControllerType>(tag, out var type))
                {
                    _currentType = type;
                    UpdateControllerVisual(type);
                    ControllerDetectionService.Instance.SetControllerType(type);
                }
            }
        }

        private void UpdateControllerVisual(ControllerType type)
        {
            // Hide all canvases
            XboxSeriesCanvas.Visibility = Visibility.Collapsed;
            PS5Canvas.Visibility = Visibility.Collapsed;

            // Show appropriate controller
            switch (type)
            {
                case ControllerType.Xbox360:
                case ControllerType.XboxOne:
                case ControllerType.XboxSeriesX:
                case ControllerType.XboxElite:
                case ControllerType.XboxElite2:
                case ControllerType.GenericXInput:
                    XboxSeriesCanvas.Visibility = Visibility.Visible;
                    UpdateXboxControllerInfo(type);
                    break;

                case ControllerType.PS3_DualShock3:
                case ControllerType.PS4_DualShock4:
                case ControllerType.PS5_DualSense:
                case ControllerType.PS5_DualSenseEdge:
                    PS5Canvas.Visibility = Visibility.Visible;
                    // TODO: Implémenter les visuels PlayStation
                    break;
            }
        }

        private void UpdateXboxControllerInfo(ControllerType type)
        {
            var info = type switch
            {
                ControllerType.Xbox360 => ("Xbox 360 Controller", "Microsoft"),
                ControllerType.XboxOne => ("Xbox One Controller", "Microsoft"),
                ControllerType.XboxSeriesX => ("Xbox Series X|S Controller", "Microsoft"),
                ControllerType.XboxElite => ("Xbox Elite Controller", "Microsoft"),
                ControllerType.XboxElite2 => ("Xbox Elite Series 2", "Microsoft"),
                _ => ("Xbox Controller", "Microsoft")
            };

            ControllerName.Text = info.Item1;
            ControllerManufacturer.Text = info.Item2;
        }

        private void OnGamepadStateUpdated(object? sender, GamepadState state)
        {
            Dispatcher.Invoke(() =>
            {
                if (!state.IsConnected) { return; }

                // Update sticks position
                UpdateStickPosition(LeftStickTransform, state.LeftStick, 25);
                UpdateStickPosition(RightStickTransform, state.RightStick, 25);

                // Update buttons (index based)
                // A=0, B=1, X=2, Y=3, LB=4, RB=5, Back=6, Start=7
                UpdateButton(BtnA_Xbox, BtnA_Glow, state.Buttons.Length > 0 && state.Buttons[0]);
                UpdateButton(BtnB_Xbox, BtnB_Glow, state.Buttons.Length > 1 && state.Buttons[1]);
                UpdateButton(BtnX_Xbox, BtnX_Glow, state.Buttons.Length > 2 && state.Buttons[2]);
                UpdateButton(BtnY_Xbox, BtnY_Glow, state.Buttons.Length > 3 && state.Buttons[3]);

                UpdateButton(LB_Xbox, LB_Glow, state.Buttons.Length > 4 && state.Buttons[4]);
                UpdateButton(RB_Xbox, RB_Glow, state.Buttons.Length > 5 && state.Buttons[5]);

                UpdateButton(BtnBack_Xbox, BtnBack_Glow, state.Buttons.Length > 6 && state.Buttons[6]);
                UpdateButton(BtnStart_Xbox, BtnStart_Glow, state.Buttons.Length > 7 && state.Buttons[7]);

                // Update triggers
                LT_Xbox.Value = state.LeftTrigger * 100;
                RT_Xbox.Value = state.RightTrigger * 100;

                // Update D-Pad (index 8-11)
                DPadUp.Opacity = (state.Buttons.Length > 8 && state.Buttons[8]) ? 1.0 : 0.2;
                DPadDown.Opacity = (state.Buttons.Length > 9 && state.Buttons[9]) ? 1.0 : 0.2;
                DPadLeft.Opacity = (state.Buttons.Length > 10 && state.Buttons[10]) ? 1.0 : 0.2;
                DPadRight.Opacity = (state.Buttons.Length > 11 && state.Buttons[11]) ? 1.0 : 0.2;
                
                // Update PADDLE BUTTONS (P1/P2/P3/P4 - index 12-13 ou détection click sticks)
                // Note: Les paddles arrière peuvent être mappés sur LeftThumb/RightThumb (index 12-13)
                if (BtnP1 != null && BtnP1_Glow != null)
                {
                    UpdateButton(BtnP1, BtnP1_Glow, state.Buttons.Length > 12 && state.Buttons[12]);
                }
                if (BtnP2 != null && BtnP2_Glow != null)
                {
                    UpdateButton(BtnP2, BtnP2_Glow, state.Buttons.Length > 13 && state.Buttons[13]);
                }
                // P3/P4 peuvent être configurables ou non détectés par XInput standard
                if (BtnP3 != null && BtnP3_Glow != null)
                {
                    UpdateButton(BtnP3, BtnP3_Glow, false); // TODO: mapper si possible
                }
                if (BtnP4 != null && BtnP4_Glow != null)
                {
                    UpdateButton(BtnP4, BtnP4_Glow, false); // TODO: mapper si possible
                }
            });
        }

        private void UpdateStickPosition(TranslateTransform transform, JoystickState stick, double maxOffset)
        {
            transform.X = stick.X * maxOffset;
            transform.Y = -stick.Y * maxOffset; // Y inversé pour WPF
            
            // Sync grip texture if exists
            if (transform == LeftStickTransform && LeftStickGripTransform != null)
            {
                LeftStickGripTransform.X = transform.X;
                LeftStickGripTransform.Y = transform.Y;
            }
            else if (transform == RightStickTransform && RightStickGripTransform != null)
            {
                RightStickGripTransform.X = transform.X;
                RightStickGripTransform.Y = transform.Y;
            }
        }

        private void UpdateButton(UIElement element, DropShadowEffect glow, bool isPressed)
        {
            if (element is Border border)
            {
                border.Opacity = isPressed ? 1.0 : 0.6;
                glow.Opacity = isPressed ? 1.0 : 0;
            }
            else if (element is Ellipse ellipse)
            {
                ellipse.Opacity = isPressed ? 1.0 : 0.6;
                glow.Opacity = isPressed ? 1.0 : 0;
            }
        }
    }
}

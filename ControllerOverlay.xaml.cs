using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using GamePadControllerPro.Services;

namespace GamePadControllerPro
{
    public partial class ControllerOverlay : Window
    {
        private readonly DispatcherTimer _updateTimer;

        public ControllerOverlay()
        {
            InitializeComponent();

            // Draggable window
            this.MouseLeftButtonDown += (s, e) => this.DragMove();

            // Update timer 60 FPS
            _updateTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(16)
            };
            _updateTimer.Tick += UpdateTimer_Tick;
            _updateTimer.Start();
        }

        private void UpdateTimer_Tick(object? sender, EventArgs e)
        {
            var state = GamepadService.Instance.GetCurrentState();

            if (!state.IsConnected) return;

            // LEFT STICK - Position sur Canvas 140x140 (centre 70, rayon max 55)
            double leftX = 70 + (state.LeftStick.X * 55) - 15; // -15 pour centrer l'ellipse 30px
            double leftY = 70 - (state.LeftStick.Y * 55) - 15; // Inverser Y pour écran
            Canvas.SetLeft(OverlayLeftStick, leftX);
            Canvas.SetTop(OverlayLeftStick, leftY);
            
            // Centrer le point grip
            Canvas.SetLeft(OverlayLeftStickCenter, leftX + 9);
            Canvas.SetTop(OverlayLeftStickCenter, leftY + 9);
            
            // PRÉCISION CHIRURGICALE - 4 décimales
            OverlayLeftStickText.Text = $"X: {state.LeftStick.X:F4} | Y: {state.LeftStick.Y:F4}";
            OverlayLeftStickRaw.Text = $"Raw: {state.LeftStick.RawX:F4}, {state.LeftStick.RawY:F4}";
            OverlayLeftStickMag.Text = $"Mag: {state.LeftStick.Magnitude:F4} | Angle: {state.LeftStick.Angle:F1}°";

            // RIGHT STICK - Position sur Canvas 140x140 (centre 70, rayon max 55)
            double rightX = 70 + (state.RightStick.X * 55) - 15;
            double rightY = 70 - (state.RightStick.Y * 55) - 15;
            Canvas.SetLeft(OverlayRightStick, rightX);
            Canvas.SetTop(OverlayRightStick, rightY);
            
            // Centrer le point grip
            Canvas.SetLeft(OverlayRightStickCenter, rightX + 9);
            Canvas.SetTop(OverlayRightStickCenter, rightY + 9);
            
            // PRÉCISION CHIRURGICALE - 4 décimales
            OverlayRightStickText.Text = $"X: {state.RightStick.X:F4} | Y: {state.RightStick.Y:F4}";
            OverlayRightStickRaw.Text = $"Raw: {state.RightStick.RawX:F4}, {state.RightStick.RawY:F4}";
            OverlayRightStickMag.Text = $"Mag: {state.RightStick.Magnitude:F4} | Angle: {state.RightStick.Angle:F1}°";

            // TRIGGERS - Barres de progression
            OverlayLT.Value = state.LeftTrigger * 100;
            OverlayRT.Value = state.RightTrigger * 100;

            // BUTTONS (avec glow effect quand pressé)
            UpdateButton(OverlayA, state.Buttons.Length > 0 && state.Buttons[0]);
            UpdateButton(OverlayB, state.Buttons.Length > 1 && state.Buttons[1]);
            UpdateButton(OverlayX, state.Buttons.Length > 2 && state.Buttons[2]);
            UpdateButton(OverlayY, state.Buttons.Length > 3 && state.Buttons[3]);
            UpdateButton(OverlayLB, state.Buttons.Length > 4 && state.Buttons[4]);
            UpdateButton(OverlayRB, state.Buttons.Length > 5 && state.Buttons[5]);
        }

        private void UpdateButton(System.Windows.Shapes.Ellipse button, bool isPressed)
        {
            button.Opacity = isPressed ? 1.0 : 0.3;
            
            if (isPressed && button.Effect == null)
            {
                button.Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = ((SolidColorBrush)button.Fill).Color,
                    BlurRadius = 15,
                    ShadowDepth = 0,
                    Opacity = 1.0
                };
            }
            else if (!isPressed && button.Effect != null)
            {
                button.Effect = null;
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            _updateTimer.Stop();
            base.OnClosed(e);
        }
    }
}

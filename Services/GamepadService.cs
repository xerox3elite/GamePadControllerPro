using System;
using System.Timers;
using SharpDX.XInput;
using GamePadControllerPro.Models;
using GamePadControllerPro.Core;

namespace GamePadControllerPro.Services
{
    public class GamepadService : IDisposable
    {
        private static readonly Lazy<GamepadService> _instance = new(() => new GamepadService());
        public static GamepadService Instance => _instance.Value;

        private Controller? _controller;
        private readonly Timer _pollTimer;
        private bool _isEnabled = true;
        private GamepadState _currentState = new();

        public event EventHandler<GamepadState>? StateUpdated;

        private GamepadService()
        {
            var pollingRate = AppConfiguration.Instance.GetInt("Gamepad.PollingRateHz", 60);
            var intervalMs = 1000.0 / pollingRate;
            
            _pollTimer = new Timer(intervalMs);
            _pollTimer.Elapsed += PollGamepad;
            _pollTimer.Start();

            Logger.Instance.Info($"Gamepad service initialized with {pollingRate}Hz polling rate");
            DetectController();
        }

        private void DetectController()
        {
            var maxControllers = AppConfiguration.Instance.GetInt("Gamepad.MaxControllers", 4);
            
            // Try to find any connected Xbox controller
            for (int i = 0; i < maxControllers; i++)
            {
                var controller = new Controller((UserIndex)i);
                if (controller.IsConnected)
                {
                    _controller = controller;
                    _currentState.IsConnected = true;
                    Logger.Instance.Info($"Xbox controller detected at index {i}");
                    break;
                }
            }
            
            if (_controller == null)
            {
                Logger.Instance.Debug("No Xbox controller detected");
            }
        }

        private void PollGamepad(object? sender, ElapsedEventArgs e)
        {
            if (_controller == null || !_controller.IsConnected)
            {
                if (_currentState.IsConnected)
                {
                    _currentState.IsConnected = false;
                    StateUpdated?.Invoke(this, _currentState);
                }
                DetectController();
                return;
            }

            try
            {
                var state = _controller.GetState();
                var gamepad = state.Gamepad;
                var settings = SettingsManager.Instance.CurrentSettings;

                // Process left stick
                _currentState.LeftStick = ProcessJoystick(
                    gamepad.LeftThumbX,
                    gamepad.LeftThumbY,
                    settings.LeftJoystick
                );

                // Process right stick
                _currentState.RightStick = ProcessJoystick(
                    gamepad.RightThumbX,
                    gamepad.RightThumbY,
                    settings.RightJoystick
                );

                // Process triggers
                _currentState.LeftTrigger = gamepad.LeftTrigger / 255f;
                _currentState.RightTrigger = gamepad.RightTrigger / 255f;

                // Process buttons
                _currentState.Buttons[0] = (gamepad.Buttons & GamepadButtonFlags.A) != 0;
                _currentState.Buttons[1] = (gamepad.Buttons & GamepadButtonFlags.B) != 0;
                _currentState.Buttons[2] = (gamepad.Buttons & GamepadButtonFlags.X) != 0;
                _currentState.Buttons[3] = (gamepad.Buttons & GamepadButtonFlags.Y) != 0;
                _currentState.Buttons[4] = (gamepad.Buttons & GamepadButtonFlags.LeftShoulder) != 0;
                _currentState.Buttons[5] = (gamepad.Buttons & GamepadButtonFlags.RightShoulder) != 0;
                _currentState.Buttons[6] = (gamepad.Buttons & GamepadButtonFlags.Back) != 0;
                _currentState.Buttons[7] = (gamepad.Buttons & GamepadButtonFlags.Start) != 0;
                _currentState.Buttons[8] = (gamepad.Buttons & GamepadButtonFlags.LeftThumb) != 0;
                _currentState.Buttons[9] = (gamepad.Buttons & GamepadButtonFlags.RightThumb) != 0;
                _currentState.Buttons[10] = (gamepad.Buttons & GamepadButtonFlags.DPadUp) != 0;
                _currentState.Buttons[11] = (gamepad.Buttons & GamepadButtonFlags.DPadDown) != 0;
                _currentState.Buttons[12] = (gamepad.Buttons & GamepadButtonFlags.DPadLeft) != 0;
                _currentState.Buttons[13] = (gamepad.Buttons & GamepadButtonFlags.DPadRight) != 0;

                _currentState.IsConnected = true;
                StateUpdated?.Invoke(this, _currentState);
            }
            catch
            {
                _currentState.IsConnected = false;
            }
        }

        private JoystickState ProcessJoystick(short rawX, short rawY, JoystickSettings settings)
        {
            // Normalize to -1.0 to 1.0
            float x = rawX / 32768f;
            float y = rawY / 32768f;

            var state = new JoystickState
            {
                RawX = x,
                RawY = y
            };

            // Apply calibration offset
            x -= settings.CalibrationOffsetX;
            y -= settings.CalibrationOffsetY;

            // Calculate magnitude
            float magnitude = (float)Math.Sqrt(x * x + y * y);
            state.Magnitude = magnitude;
            state.Angle = (float)(Math.Atan2(y, x) * 180.0 / Math.PI);

            // Apply deadzone
            if (magnitude < settings.DeadZone)
            {
                x = 0;
                y = 0;
                magnitude = 0;
            }
            else
            {
                // Normalize after deadzone
                float normalizedMag = (magnitude - settings.DeadZone) / (1.0f - settings.DeadZone);
                
                // Apply response curve
                normalizedMag = (float)Math.Pow(normalizedMag, settings.ResponseCurve);
                
                // Apply anti-deadzone if enabled
                if (settings.EnableAntiDeadzone && normalizedMag > 0)
                {
                    normalizedMag = settings.AntiDeadzone + normalizedMag * (1.0f - settings.AntiDeadzone);
                }
                
                // Apply sensitivity
                normalizedMag *= settings.Sensitivity;
                
                // Apply saturation
                normalizedMag = Math.Min(normalizedMag, settings.Saturation);
                
                // Reconstruct x, y
                float angle = (float)Math.Atan2(y, x);
                x = normalizedMag * (float)Math.Cos(angle);
                y = normalizedMag * (float)Math.Sin(angle);
            }

            // Apply axis inversion
            if (settings.InvertX) x = -x;
            if (settings.InvertY) y = -y;

            // Clamp to -1.0 to 1.0
            state.X = Math.Clamp(x, -1.0f, 1.0f);
            state.Y = Math.Clamp(y, -1.0f, 1.0f);

            return state;
        }

        public void SetEnabled(bool enabled)
        {
            _isEnabled = enabled;
            
            // If disabled, send zero state to "block" the controller
            if (!enabled && _controller != null && _controller.IsConnected)
            {
                try
                {
                    // Set vibration to zero (side effect of disabling)
                    _controller.SetVibration(new Vibration { LeftMotorSpeed = 0, RightMotorSpeed = 0 });
                }
                catch { }
            }
        }

        public bool IsEnabled => _isEnabled;

        public GamepadState GetCurrentState() => _currentState;

        public void Dispose()
        {
            _pollTimer?.Stop();
            _pollTimer?.Dispose();
        }
    }
}

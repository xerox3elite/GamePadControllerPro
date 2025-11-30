namespace GamePadControllerPro.Models
{
    public enum AppTheme
    {
        CyberpunkBlue,
        NeonPurple,
        MatrixGreen,
        DarkRed
    }

    public class AppSettings
    {
        public AppTheme Theme { get; set; } = AppTheme.CyberpunkBlue;
        public bool StartWithWindows { get; set; } = false;
        public bool GamepadEnabled { get; set; } = true;
        public JoystickSettings LeftJoystick { get; set; } = new();
        public JoystickSettings RightJoystick { get; set; } = new();
    }

    public class JoystickSettings
    {
        // Deadzone settings
        public float DeadZone { get; set; } = 0.15f; // 15% default
        
        // Sensitivity
        public float Sensitivity { get; set; } = 1.0f;
        
        // Response curve (linear = 1.0, exponential > 1.0)
        public float ResponseCurve { get; set; } = 1.0f;
        
        // Saturation (max value)
        public float Saturation { get; set; } = 1.0f;
        
        // Axis inversion
        public bool InvertX { get; set; } = false;
        public bool InvertY { get; set; } = false;
        
        // Calibration offset (to fix the "zero point" drift)
        public float CalibrationOffsetX { get; set; } = 0f;
        public float CalibrationOffsetY { get; set; } = 0f;
        
        // Advanced
        public bool EnableAntiDeadzone { get; set; } = false;
        public float AntiDeadzone { get; set; } = 0.0f;
    }

    public struct JoystickState
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float RawX { get; set; }
        public float RawY { get; set; }
        public float Magnitude { get; set; }
        public float Angle { get; set; }
    }

    public class GamepadState
    {
        public bool IsConnected { get; set; }
        public string DeviceName { get; set; } = "Xbox Controller";
        public JoystickState LeftStick { get; set; }
        public JoystickState RightStick { get; set; }
        public float LeftTrigger { get; set; }
        public float RightTrigger { get; set; }
        public bool[] Buttons { get; set; } = new bool[14];
    }
}

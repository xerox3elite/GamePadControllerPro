namespace GamePadControllerPro.Models
{
    /// <summary>
    /// Types de manettes supportées avec détection automatique
    /// </summary>
    public enum ControllerType
    {
        Unknown,
        
        // PlayStation
        PS3_DualShock3,
        PS4_DualShock4,
        PS5_DualSense,
        PS5_DualSenseEdge,
        
        // Xbox
        Xbox360,
        XboxOne,
        XboxSeriesX,
        XboxElite,
        XboxElite2,
        XboxAdaptive,
        
        // Generic
        GenericXInput
    }

    public class ControllerInfo
    {
        public ControllerType Type { get; set; } = ControllerType.Unknown;
        public string DisplayName { get; set; } = "Unknown Controller";
        public string Manufacturer { get; set; } = "Unknown";
        public bool HasTouchpad { get; set; } = false;
        public bool HasGyro { get; set; } = false;
        public bool HasPaddles { get; set; } = false;
        public int ButtonCount { get; set; } = 14;
    }
}

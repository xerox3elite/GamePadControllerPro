# Changelog

All notable changes to GamePad Controller Pro will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2025-11-12

### Added - Initial Release ✨

#### Core Features
- Toggle ON/OFF switch for gamepad control
- Real-time joystick visualization (left and right sticks)
- Automatic Xbox controller detection
- 4 modern themes (Cyberpunk Blue, Neon Purple, Matrix Green, Dark Red)

#### Calibration System
- Automatic drift calibration for left joystick
- 1-second sample collection (60 samples at 60Hz)
- Intelligent deadzone suggestion based on variance
- Offset calculation for X and Y axes

#### Advanced Settings
- Dead Zone adjustment (0-50%)
- Sensitivity control (0.1x-2.0x)
- Response Curve modification (0.5-2.5, linear to exponential)
- Saturation limiting (10-100%)
- Independent X/Y axis inversion

#### System Features
- Automatic settings persistence to `%APPDATA%`
- Optional Windows startup integration
- Theme selection with instant switching

#### Architecture
- Clean folder structure (src, config, docs, build, logs, temp, assets)
- Zero hardcoded values - all in `config/appsettings.json`
- Professional logging system with auto-rotation
- AppConfiguration service for centralized config
- Logger service with levels (Trace→Critical)

#### Documentation
- Complete user guides in `docs/user-guide/`
- Technical documentation in `docs/technical/`
- Quick start guide
- UI guide with visual references
- Architecture documentation

#### Build System
- PowerShell build script with checks
- Batch file launcher for easy building
- Automatic dependency restoration
- Clean temp files before build

### Technical Details

#### Dependencies
- .NET 8.0 (Windows)
- SharpDX 4.2.0
- SharpDX.XInput 4.2.0
- Newtonsoft.Json 13.0.3

#### Performance
- 60Hz polling rate (configurable)
- <1% CPU usage
- ~50MB RAM
- <5ms latency

#### Configuration
All values configurable in `config/appsettings.json`:
- Application settings (name, version, default theme)
- Paths (user data, logs, temp, backups)
- Gamepad parameters (polling rate, defaults)
- Calibration settings (samples, multipliers, limits)
- UI configuration (sizes, animation duration, effects)
- Logging configuration (level, rotation, retention)
- Performance settings

---

## [Unreleased]

### Planned Features
- Right joystick configuration
- Per-game profiles
- Global hotkeys
- System tray integration
- In-game overlay
- PS4/PS5 controller support

### Possible Improvements
- Hardware-level input blocking (driver-based)
- Statistics tracking
- Cloud profile sync
- Auto-updater
- MSI installer

---

## Version History

- **1.0.0** (2025-11-12) - Initial release with core features

---

[1.0.0]: https://github.com/xerox/gamepad-controller-pro/releases/tag/v1.0.0

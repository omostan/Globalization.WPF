# Changelog

All notable changes to the Globalization.WPF project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.0.0] - 2026-03-06

### Added
- Initial release of Globalization.WPF application
- Dynamic language switching functionality using MEF (Managed Extensibility Framework)
- Support for English (en-US) language resources
- Support for French (fr-FR) language resources
- MVVM architecture implementation with ViewModelBase
- MainWindow with employee form fields:
  - Employee Name
  - Address
  - Country
  - State
  - City
  - Phone Number
  - Designation
- Language selector ComboBox with dropdown functionality
- Singleton BaseModel pattern for MEF catalog management
- ImportModule for discovering and loading resource dictionaries
- MEF-based resource dictionary discovery from application directory
- Thread culture synchronization with selected language
- Automatic UI update on language change without application restart
- Separate Globalization.WPF.Resources library project
- Dynamic resource binding for all localizable strings
- Culture-aware resource dictionary loading

### Technical Details
- Built on .NET 10.0 (Windows)
- Uses WPF with SDK-style project format
- Implements System.ComponentModel.Composition (MEF) version 10.0.3
- Follows MVVM design pattern
- Supports extensibility through MEF exports

### Project Structure
- Globalization.WPF: Main WPF application project
- Globalization.WPF.Resources: Language resource dictionary library

### Known Issues
- None at this time

---

## Template for Future Entries

### [Version] - YYYY-MM-DD

#### Added
- New features that have been added

#### Changed
- Changes to existing functionality

#### Deprecated
- Features that will be removed in upcoming releases

#### Removed
- Features that have been removed

#### Fixed
- Bug fixes

#### Security
- Security vulnerability fixes

---

[Unreleased]: https://github.com/YOUR_USERNAME/Globalization/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/YOUR_USERNAME/Globalization/releases/tag/v1.0.0

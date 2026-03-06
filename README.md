# Globalization.WPF

A WPF desktop application demonstrating dynamic language switching and localization using MEF (Managed Extensibility Framework) and Resource Dictionaries.

## Overview

This project showcases how to implement a robust globalization/localization system in a WPF application using .NET 10. The solution demonstrates runtime language switching without requiring application restart, making it ideal for multi-language desktop applications.

## Features

- **Dynamic Language Switching**: Switch between languages at runtime using a dropdown selector
- **MEF-based Architecture**: Uses Managed Extensibility Framework for extensible resource loading
- **MVVM Pattern**: Implements Model-View-ViewModel pattern for clean separation of concerns
- **Multiple Language Support**: Currently supports:
  - English (en-US)
  - French (fr-FR)
- **Extensible Design**: Easy to add new languages without modifying core application code

## Project Structure

The solution consists of two projects:

### Globalization.WPF
The main WPF application that provides the user interface and application logic.

**Key Components:**
- `MainWindow.xaml`: Main application window with language selector and employee form
- `MainWindowViewModel.cs`: ViewModel managing language selection and available languages
- `BaseModel.cs`: Singleton managing the MEF import catalog
- `ImportModule.cs`: MEF composition class for discovering resource dictionaries
- `Languages.cs`: Model representing language information (Code and Name)

### Globalization.WPF.Resources
A separate library containing language-specific resource dictionaries that are dynamically loaded via MEF.

**Key Components:**
- `EnglishLanguage.xaml`: English language resource dictionary
- `FrenchLanguage.xaml`: French language resource dictionary

## Architecture

### MEF Integration
The application uses the Managed Extensibility Framework (MEF) to discover and load language resource dictionaries at runtime:

1. At startup, the application scans the base directory for MEF-exported resource dictionaries
2. Each resource dictionary is decorated with metadata indicating its culture code
3. When a language is selected, the appropriate dictionary is merged into the application resources
4. All UI elements using `DynamicResource` bindings automatically update to reflect the new language

### Resource Keys
The application uses the following resource keys for localization:
- `KeySelectLanguage`: Language selector label
- `KeyEmployeeName`: Employee name field label
- `KeyAddress`: Address field label
- `KeyCountry`: Country field label
- `KeyState`: State field label
- `KeyCity`: City field label
- `KeyPhone`: Phone number field label
- `KeyDesignation`: Designation field label

## Technical Requirements

- **.NET 10.0** (Windows)
- **WPF Framework**
- **System.ComponentModel.Composition** (MEF) - Version 10.0.3

## Getting Started

See [QUICK_START.md](QUICK_START.md) for detailed instructions on building and running the application.

## Adding New Languages

To add support for a new language:

1. Create a new `ResourceDictionary` XAML file in the `Globalization.WPF.Resources` project
2. Add the `ExportMetadata` attribute with the culture code
3. Define all required string resources with the appropriate translations
4. Add the language to the `LanguageList` in `MainWindowViewModel.cs`
5. Build the solution - MEF will automatically discover the new resource dictionary

Example:
```xaml
<ResourceDictionary
    x:Class="Globalization.WPF.Resources.SpanishLanguage"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:s="clr-namespace:System;assembly=mscorlib">
    
    <s:String x:Key="KeySelectLanguage">Seleccionar Idioma:</s:String>
    <!-- Add other resources -->
</ResourceDictionary>
```

## Design Patterns

- **MVVM (Model-View-ViewModel)**: Separates UI from business logic
- **Singleton Pattern**: `BaseModel` ensures single instance of import catalog
- **MEF Composition**: Provides extensibility without tight coupling
- **Dynamic Resource Binding**: Enables runtime UI updates without code changes

## Author

**Stanley Omoregie**  
Omotech Digital Solutions  
Copyright © 2026

## License

Copyright © 2026 Omotech Digital Solutions. All rights reserved.

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## Version History

See [CHANGELOG.md](CHANGELOG.md) for detailed version history.

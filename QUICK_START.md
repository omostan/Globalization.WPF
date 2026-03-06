# Quick Start Guide

Get up and running with Globalization.WPF in minutes!

## Prerequisites

Before you begin, ensure you have the following installed:

- **.NET 10 SDK** or later ([Download here](https://dotnet.microsoft.com/download))
- **Visual Studio 2025** or later (with .NET desktop development workload)
  - OR **Visual Studio Code** with C# Dev Kit extension
- **Windows OS** (Required for WPF applications)

## Installation

### Option 1: Clone the Repository

```powershell
git clone https://github.com/YOUR_USERNAME/Globalization.git
cd Globalization
```

### Option 2: Download ZIP

1. Download the repository as a ZIP file
2. Extract to your desired location
3. Navigate to the extracted directory

## Building the Project

### Using Visual Studio

1. Open `Globalization.sln` in Visual Studio
2. Right-click the solution in Solution Explorer
3. Select **"Restore NuGet Packages"** (if not done automatically)
4. Press **F6** or select **Build → Build Solution**
5. Wait for the build to complete successfully

### Using Command Line

```powershell
# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Or build in Release mode
dotnet build -c Release
```

## Running the Application

### Using Visual Studio

1. Set `Globalization.WPF` as the startup project (if not already set)
2. Press **F5** to run with debugging
   - OR **Ctrl+F5** to run without debugging
3. The application window will appear

### Using Command Line

```powershell
# Run the application
dotnet run --project Globalization.WPF/Globalization.WPF.csproj
```

## Using the Application

1. **Launch the Application**: The main window displays an employee information form
2. **Select a Language**: Click the dropdown at the top labeled "Select Language:"
3. **Choose Your Language**:
   - **English**: Displays all labels in English
   - **French**: Displays all labels in French (français)
4. **Notice the Changes**: All form field labels update instantly without restarting

### Supported Languages

| Language | Culture Code | Display Name |
|----------|--------------|--------------|
| English  | en-US        | English      |
| French   | fr-FR        | French       |

## Project Structure Overview

```
Globalization/
├── Globalization.WPF/                    # Main WPF Application
│   ├── Model/                            # Data models
│   │   └── Languages.cs
│   ├── ViewModel/                        # View models (MVVM)
│   │   ├── BaseModel.cs                  # MEF catalog singleton
│   │   ├── ImportModule.cs               # MEF import definitions
│   │   ├── MainWindowViewModel.cs        # Main window logic
│   │   └── ViewModelBase.cs              # Base VM with INotifyPropertyChanged
│   ├── App.xaml/App.xaml.cs             # Application entry point
│   ├── MainWindow.xaml/MainWindow.xaml.cs # Main window UI
│   └── Globalization.WPF.csproj
│
├── Globalization.WPF.Resources/          # Resource Library
│   ├── EnglishLanguage.xaml/.cs          # English resources
│   ├── FrenchLanguage.xaml/.cs           # French resources
│   └── Globalization.WPF.Resources.csproj
│
├── README.md                             # Project documentation
├── CHANGELOG.md                          # Version history
└── QUICK_START.md                        # This file
```

## Troubleshooting

### Build Errors

**Problem**: NuGet package restore fails

**Solution**: 
```powershell
dotnet nuget locals all --clear
dotnet restore --force
```

**Problem**: "Cannot find MEF exports"

**Solution**: 
- Ensure the `Globalization.WPF.Resources.dll` is in the same directory as the main executable
- Check that the Resources project builds successfully
- Verify the project reference in `Globalization.WPF.csproj`

### Runtime Errors

**Problem**: Language doesn't change when selected

**Solution**: 
- Verify that resource dictionaries use `DynamicResource` (not `StaticResource`)
- Check that the culture code in `Languages.cs` matches the metadata in resource dictionaries
- Ensure MEF successfully discovered the resource dictionaries (check debug output)

**Problem**: Application crashes on startup

**Solution**: 
- Check that the default culture "en-US" resource dictionary exists
- Verify all required NuGet packages are restored
- Review the Output window for exception details

## Next Steps

- **Add a New Language**: See the "Adding New Languages" section in [README.md](README.md)
- **Customize the Form**: Modify `MainWindow.xaml` to add/remove fields
- **Extend Functionality**: Add more features using the MVVM pattern
- **Deploy the Application**: Use ClickOnce or create an installer

## Additional Resources

- [WPF Documentation](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/)
- [MEF Documentation](https://docs.microsoft.com/en-us/dotnet/framework/mef/)
- [Globalization in .NET](https://docs.microsoft.com/en-us/dotnet/core/extensions/globalization)
- [MVVM Pattern](https://docs.microsoft.com/en-us/dotnet/architecture/maui/mvvm)

## Support

For issues, questions, or contributions, please contact:
- **Author**: Stanley Omoregie
- **Organization**: Omotech Digital Solutions
- **Email**: [Add your email here]
- **GitHub Issues**: [Repository Issues Page]

---

**Happy Coding!** 🚀

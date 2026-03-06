# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [WPF_Globalization.Resources\WPF_Globalization.Resources.csproj](#wpf_globalizationresourceswpf_globalizationresourcescsproj)
  - [WPF_Globalization\WPF_Globalization.csproj](#wpf_globalizationwpf_globalizationcsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 2 | All require upgrade |
| Total NuGet Packages | 0 | All compatible |
| Total Code Files | 13 |  |
| Total Code Files with Incidents | 14 |  |
| Total Lines of Code | 439 |  |
| Total Number of Issues | 107 |  |
| Estimated LOC to modify | 103+ | at least 23.5% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :--- |
| [WPF_Globalization.Resources\WPF_Globalization.Resources.csproj](#wpf_globalizationresourceswpf_globalizationresourcescsproj) | net48 | 🟢 Low | 0 | 26 | 26+ | ClassicWpf, Sdk Style = False |
| [WPF_Globalization\WPF_Globalization.csproj](#wpf_globalizationwpf_globalizationcsproj) | net48 | 🟡 Medium | 0 | 77 | 77+ | ClassicWpf, Sdk Style = False |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 0 | 0.0% |
| ⚠️ Incompatible | 0 | 0.0% |
| 🔄 Upgrade Recommended | 0 | 0.0% |
| ***Total NuGet Packages*** | ***0*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 74 | High - Require code changes |
| 🟡 Source Incompatible | 20 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 9 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 300 |  |
| ***Total APIs Analyzed*** | ***403*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| WPF (Windows Presentation Foundation) | 16 | 15.5% | WPF APIs for building Windows desktop applications with XAML-based UI that are available in .NET on Windows. WPF provides rich desktop UI capabilities with data binding and styling. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>. |
| Legacy Configuration System | 4 | 3.9% | Legacy XML-based configuration system (app.config/web.config) that has been replaced by a more flexible configuration model in .NET Core. The old system was rigid and XML-based. Migrate to Microsoft.Extensions.Configuration with JSON/environment variables; use System.Configuration.ConfigurationManager NuGet package as interim bridge if needed. |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Windows.Application | 12 | 11.7% | Binary Incompatible |
| T:System.Windows.ResourceDictionary | 9 | 8.7% | Binary Incompatible |
| T:System.Uri | 5 | 4.9% | Behavioral Change |
| M:System.Uri.#ctor(System.String,System.UriKind) | 4 | 3.9% | Behavioral Change |
| P:System.Windows.Application.Current | 4 | 3.9% | Binary Incompatible |
| M:System.Windows.ResourceDictionary.#ctor | 4 | 3.9% | Binary Incompatible |
| P:System.Windows.Application.Resources | 3 | 2.9% | Binary Incompatible |
| P:System.Windows.ResourceDictionary.MergedDictionaries | 3 | 2.9% | Binary Incompatible |
| T:System.Windows.Markup.XmlLanguage | 3 | 2.9% | Binary Incompatible |
| T:System.Windows.Window | 3 | 2.9% | Binary Incompatible |
| T:System.Windows.Controls.ComboBox | 3 | 2.9% | Binary Incompatible |
| M:System.Windows.Application.LoadComponent(System.Object,System.Uri) | 3 | 2.9% | Binary Incompatible |
| T:System.Windows.Markup.IComponentConnector | 3 | 2.9% | Binary Incompatible |
| M:System.Configuration.ApplicationSettingsBase.#ctor | 2 | 1.9% | Source Incompatible |
| T:System.Configuration.ApplicationSettingsBase | 2 | 1.9% | Source Incompatible |
| T:System.Windows.MessageBox | 2 | 1.9% | Binary Incompatible |
| T:System.Windows.MessageBoxResult | 2 | 1.9% | Binary Incompatible |
| M:System.Windows.MessageBox.Show(System.String) | 2 | 1.9% | Binary Incompatible |
| P:System.Windows.Application.MainWindow | 2 | 1.9% | Binary Incompatible |
| P:System.Windows.FrameworkElement.DataContext | 2 | 1.9% | Binary Incompatible |
| M:System.Windows.Window.#ctor | 2 | 1.9% | Binary Incompatible |
| T:System.Windows.Controls.SelectionChangedEventHandler | 2 | 1.9% | Binary Incompatible |
| M:System.ComponentModel.Composition.ExportAttribute.#ctor(System.Type) | 2 | 1.9% | Source Incompatible |
| T:System.ComponentModel.Composition.ExportAttribute | 2 | 1.9% | Source Incompatible |
| M:System.ComponentModel.Composition.ExportMetadataAttribute.#ctor(System.String,System.Object) | 2 | 1.9% | Source Incompatible |
| T:System.ComponentModel.Composition.ExportMetadataAttribute | 2 | 1.9% | Source Incompatible |
| M:System.Windows.Markup.InternalTypeHelper.#ctor | 1 | 1.0% | Binary Incompatible |
| T:System.Windows.Markup.InternalTypeHelper | 1 | 1.0% | Binary Incompatible |
| M:System.ComponentModel.Composition.ImportManyAttribute.#ctor(System.Type) | 1 | 1.0% | Source Incompatible |
| T:System.ComponentModel.Composition.ImportManyAttribute | 1 | 1.0% | Source Incompatible |
| T:System.ComponentModel.Composition.AttributedModelServices | 1 | 1.0% | Source Incompatible |
| M:System.ComponentModel.Composition.AttributedModelServices.ComposeParts(System.ComponentModel.Composition.Hosting.CompositionContainer,System.Object[]) | 1 | 1.0% | Source Incompatible |
| T:System.ComponentModel.Composition.Hosting.CompositionContainer | 1 | 1.0% | Source Incompatible |
| M:System.ComponentModel.Composition.Hosting.CompositionContainer.#ctor(System.ComponentModel.Composition.Primitives.ComposablePartCatalog,System.ComponentModel.Composition.Hosting.ExportProvider[]) | 1 | 1.0% | Source Incompatible |
| T:System.ComponentModel.Composition.Hosting.DirectoryCatalog | 1 | 1.0% | Source Incompatible |
| M:System.ComponentModel.Composition.Hosting.DirectoryCatalog.#ctor(System.String) | 1 | 1.0% | Source Incompatible |
| T:System.Windows.StartupEventArgs | 1 | 1.0% | Binary Incompatible |
| M:System.Windows.Application.Run | 1 | 1.0% | Binary Incompatible |
| P:System.Windows.Application.StartupUri | 1 | 1.0% | Binary Incompatible |
| M:System.Windows.Application.#ctor | 1 | 1.0% | Binary Incompatible |
| T:System.Windows.Controls.SelectionChangedEventArgs | 1 | 1.0% | Binary Incompatible |
| M:System.Windows.Markup.XmlLanguage.GetLanguage(System.String) | 1 | 1.0% | Binary Incompatible |
| P:System.Windows.FrameworkElement.Language | 1 | 1.0% | Binary Incompatible |
| E:System.Windows.Controls.Primitives.Selector.SelectionChanged | 1 | 1.0% | Binary Incompatible |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>⚙️&nbsp;WPF_Globalization.csproj</b><br/><small>net48</small>"]
    P2["<b>⚙️&nbsp;WPF_Globalization.Resources.csproj</b><br/><small>net48</small>"]
    P1 --> P2
    click P1 "#wpf_globalizationwpf_globalizationcsproj"
    click P2 "#wpf_globalizationresourceswpf_globalizationresourcescsproj"

```

## Project Details

<a id="wpf_globalizationresourceswpf_globalizationresourcescsproj"></a>
### WPF_Globalization.Resources\WPF_Globalization.Resources.csproj

#### Project Info

- **Current Target Framework:** net48
- **Proposed Target Framework:** net10.0-windows
- **SDK-style**: False
- **Project Kind:** ClassicWpf
- **Dependencies**: 0
- **Dependants**: 1
- **Number of Files**: 4
- **Number of Files with Incidents**: 6
- **Lines of Code**: 111
- **Estimated LOC to modify**: 26+ (at least 23.4% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P1["<b>⚙️&nbsp;WPF_Globalization.csproj</b><br/><small>net48</small>"]
        click P1 "#wpf_globalizationwpf_globalizationcsproj"
    end
    subgraph current["WPF_Globalization.Resources.csproj"]
        MAIN["<b>⚙️&nbsp;WPF_Globalization.Resources.csproj</b><br/><small>net48</small>"]
        click MAIN "#wpf_globalizationresourceswpf_globalizationresourcescsproj"
    end
    P1 --> MAIN

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 12 | High - Require code changes |
| 🟡 Source Incompatible | 10 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 4 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 36 |  |
| ***Total APIs Analyzed*** | ***62*** |  |

#### Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Legacy Configuration System | 2 | 7.7% | Legacy XML-based configuration system (app.config/web.config) that has been replaced by a more flexible configuration model in .NET Core. The old system was rigid and XML-based. Migrate to Microsoft.Extensions.Configuration with JSON/environment variables; use System.Configuration.ConfigurationManager NuGet package as interim bridge if needed. |
| WPF (Windows Presentation Foundation) | 2 | 7.7% | WPF APIs for building Windows desktop applications with XAML-based UI that are available in .NET on Windows. WPF provides rich desktop UI capabilities with data binding and styling. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>. |

<a id="wpf_globalizationwpf_globalizationcsproj"></a>
### WPF_Globalization\WPF_Globalization.csproj

#### Project Info

- **Current Target Framework:** net48
- **Proposed Target Framework:** net10.0-windows
- **SDK-style**: False
- **Project Kind:** ClassicWpf
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 9
- **Number of Files with Incidents**: 8
- **Lines of Code**: 328
- **Estimated LOC to modify**: 77+ (at least 23.5% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["WPF_Globalization.csproj"]
        MAIN["<b>⚙️&nbsp;WPF_Globalization.csproj</b><br/><small>net48</small>"]
        click MAIN "#wpf_globalizationwpf_globalizationcsproj"
    end
    subgraph downstream["Dependencies (1"]
        P2["<b>⚙️&nbsp;WPF_Globalization.Resources.csproj</b><br/><small>net48</small>"]
        click P2 "#wpf_globalizationresourceswpf_globalizationresourcescsproj"
    end
    MAIN --> P2

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 62 | High - Require code changes |
| 🟡 Source Incompatible | 10 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 5 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 264 |  |
| ***Total APIs Analyzed*** | ***341*** |  |

#### Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Legacy Configuration System | 2 | 2.6% | Legacy XML-based configuration system (app.config/web.config) that has been replaced by a more flexible configuration model in .NET Core. The old system was rigid and XML-based. Migrate to Microsoft.Extensions.Configuration with JSON/environment variables; use System.Configuration.ConfigurationManager NuGet package as interim bridge if needed. |
| WPF (Windows Presentation Foundation) | 14 | 18.2% | WPF APIs for building Windows desktop applications with XAML-based UI that are available in .NET on Windows. WPF provides rich desktop UI capabilities with data binding and styling. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>. |


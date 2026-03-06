# Contributing to Globalization.WPF

Thank you for your interest in contributing to this project! This document provides guidelines and instructions for contributing.

## Code of Conduct

- Be respectful and inclusive
- Welcome newcomers and encourage diverse perspectives
- Focus on constructive feedback
- Keep discussions relevant to the project

## How to Contribute

### Reporting Bugs

If you find a bug, please create an issue with:
- Clear, descriptive title
- Steps to reproduce the issue
- Expected behavior vs actual behavior
- Screenshots (if applicable)
- Your environment details (.NET version, OS, Visual Studio version)

### Suggesting Enhancements

Enhancement suggestions are welcome! Please include:
- Clear description of the feature
- Use cases and benefits
- Potential implementation approach (optional)

### Adding New Languages

1. Fork the repository
2. Create a new branch: `git checkout -b feature/add-spanish-language`
3. Add your language resource dictionary in `Globalization.WPF.Resources`
4. Update `MainWindowViewModel.cs` to include the new language
5. Test the changes thoroughly
6. Submit a pull request

### Code Contributions

1. **Fork** the repository
2. **Create a feature branch** from `main`:
   ```bash
   git checkout -b feature/your-feature-name
   ```
3. **Make your changes** following the coding standards below
4. **Test your changes** thoroughly
5. **Commit** with clear, descriptive messages:
   ```bash
   git commit -m "Add feature: description of what you added"
   ```
6. **Push** to your fork:
   ```bash
   git push origin feature/your-feature-name
   ```
7. **Create a Pull Request** with a clear description

## Coding Standards

### General Guidelines

- Follow the existing code style and conventions
- Use meaningful variable and method names
- Keep methods focused and concise
- Write self-documenting code

### C# Conventions

- Use PascalCase for class names, method names, and properties
- Use camelCase for private fields with underscore prefix (`_fieldName`)
- Use meaningful names that describe intent
- Follow the existing copyright header format in all new files

### XAML Conventions

- Use proper indentation (4 spaces)
- Group related properties together
- Use descriptive names for x:Key values
- Follow the existing resource dictionary structure

### Comments

- Add XML documentation comments for public members
- Use inline comments only when the code's intent isn't clear
- Match the existing copyright header format

## Pull Request Process

1. Ensure your code builds without errors or warnings
2. Test all functionality affected by your changes
3. Update documentation if you've changed functionality
4. Add an entry to CHANGELOG.md under "Unreleased"
5. Ensure your PR description clearly describes the changes and their purpose
6. Link any related issues in your PR description

## Testing

Before submitting a PR:
- Build the solution in both Debug and Release configurations
- Run the application and test all affected features
- Test language switching for all supported languages
- Verify that no existing functionality is broken

## Questions?

Feel free to open an issue with the "question" label if you need clarification on anything.

---

Thank you for contributing to Globalization.WPF!

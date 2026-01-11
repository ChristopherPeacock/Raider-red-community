# Contributing to RaiderRed Community Edition

Thank you for your interest in contributing to RaiderRed! We welcome contributions from the community and are grateful for your support.

## Code of Conduct

This project adheres to a code of conduct that all contributors are expected to follow. Please be respectful and professional in all interactions.

## How to Contribute

### Reporting Bugs

Before creating bug reports, please check existing issues to avoid duplicates. When creating a bug report, include:

- **Clear title and description**
- **Steps to reproduce** the issue
- **Expected behavior** vs actual behavior
- **.NET version** and operating system
- **Relevant logs or error messages**

### Suggesting Enhancements

Enhancement suggestions are tracked as GitHub issues. When creating an enhancement suggestion:

- **Use a clear and descriptive title**
- **Provide detailed description** of the proposed functionality
- **Explain why this enhancement would be useful**
- **List similar features** in other tools (if applicable)

### Pull Requests

1. **Fork the repository** and create your branch from `main`
2. **Follow the coding standards** outlined below
3. **Add tests** for new functionality
4. **Update documentation** as needed
5. **Ensure all tests pass** before submitting
6. **Write clear commit messages**

## Development Setup

### Prerequisites

- .NET 9 SDK or later
- Git
- Your preferred IDE (Visual Studio, VS Code, Rider)

### Getting Started

```bash
# Clone your fork
git clone https://github.com/yourusername/raiderred-ce.git
cd raiderred-ce

# Create a feature branch
git checkout -b feature/your-feature-name

# Build the project
cd src
dotnet build

# Run tests
dotnet test
```

## Coding Standards

### C# Style Guide

- Follow [Microsoft's C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- Use **meaningful variable and method names**
- Add **XML documentation comments** for public APIs
- Keep methods **focused and concise**
- Use **async/await** for I/O operations

### Code Organization

```csharp
// Example of well-structured code
namespace RaiderRed.Recon
{
    /// <summary>
    /// Performs subdomain enumeration for a given target domain.
    /// </summary>
    public class SubdomainEnumerator
    {
        private readonly IDnsClient _dnsClient;
        
        /// <summary>
        /// Initializes a new instance of the SubdomainEnumerator class.
        /// </summary>
        /// <param name="dnsClient">DNS client for performing lookups</param>
        public SubdomainEnumerator(IDnsClient dnsClient)
        {
            _dnsClient = dnsClient ?? throw new ArgumentNullException(nameof(dnsClient));
        }
        
        /// <summary>
        /// Enumerates subdomains for the specified target.
        /// </summary>
        /// <param name="target">The target domain to enumerate</param>
        /// <returns>List of discovered subdomains</returns>
        public async Task<List<string>> EnumerateAsync(string target)
        {
            // Implementation
        }
    }
}
```

### Testing

- Write **unit tests** for new functionality
- Aim for **high code coverage** (target: >80%)
- Use **descriptive test names** that explain what's being tested
- Follow **Arrange-Act-Assert** pattern

```csharp
[Fact]
public async Task EnumerateAsync_ValidDomain_ReturnsSubdomains()
{
    // Arrange
    var mockDnsClient = new Mock<IDnsClient>();
    var enumerator = new SubdomainEnumerator(mockDnsClient.Object);
    
    // Act
    var result = await enumerator.EnumerateAsync("example.com");
    
    // Assert
    Assert.NotEmpty(result);
}
```

### Commit Messages

Follow the [Conventional Commits](https://www.conventionalcommits.org/) specification:

```
feat: add port scanning capability
fix: resolve subdomain enumeration timeout
docs: update installation instructions
test: add tests for technology detection
refactor: simplify DNS resolution logic
```

## Project Structure

Understanding the codebase organization:

```
src/
├── ApiClients/         # External API integrations
├── Commands/           # Command pattern for operations
├── External/           # External reconnaissance logic
│   └── Recon/         # Recon modules (subdomains, tech discovery)
├── Internal/           # Internal scanning (future)
├── Models/             # Data models and DTOs
├── services/           # Service layer and interfaces
├── Settings/           # Configuration management
├── Tests/              # Unit tests
├── Tools/              # Utility tools
├── UI/                 # Spectre.Console UI components
└── Utilities/          # Helper utilities
```

## Adding New Features

### Example: Adding a New Recon Module

1. **Create the module** in `src/External/Recon/`
2. **Define the interface** in `src/services/`
3. **Implement the service** logic
4. **Add unit tests** in `src/Tests/`
5. **Update the menu** in `src/services/MenuService.cs`
6. **Document the feature** in README.md

## Documentation

- Update **README.md** for user-facing changes
- Add **code comments** for complex logic
- Update **architecture docs** for structural changes
- Include **usage examples** where appropriate

## Testing Your Changes

Before submitting a pull request:

```bash
# Build the project
dotnet build

# Run all tests
dotnet test

# Test manually
dotnet run

# Check for warnings
dotnet build --warnaserror
```

## Licensing

By contributing to RaiderRed Community Edition, you agree that your contributions will be licensed under the Apache License 2.0.

When adding new files, include the license header:

```csharp
// Copyright 2026 RaiderRed Contributors
// Licensed under the Apache License, Version 2.0

namespace RaiderRed
{
    // Your code here
}
```

## Questions?

- Open a [GitHub Discussion](https://github.com/yourusername/raiderred-ce/discussions)
- Check existing [Issues](https://github.com/yourusername/raiderred-ce/issues)
- Review the [README](README.md) and documentation

## Recognition

Contributors will be recognized in:

- **CONTRIBUTORS.md** file
- **Release notes** for significant contributions
- Project README (for major features)

Thank you for making RaiderRed better! 🎯

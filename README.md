# RaiderRed Community Edition

[![License](https://img.shields.io/badge/License-Apache%202.0-blue.svg)](https://opensource.org/licenses/Apache-2.0)
[![.NET Version](https://img.shields.io/badge/.NET-9.0-purple.svg)](https://dotnet.microsoft.com/download)

**RaiderRed Community Edition** is an open-source reconnaissance automation tool designed for penetration testers and security professionals. It provides comprehensive subdomain enumeration, passive technology discovery, and external attack surface mapping capabilities.

## 🎯 Overview

RaiderRed CE is the free, open-source core of the RaiderRed reconnaissance platform. Built with .NET 9 and powered by Spectre.Console, it offers a powerful CLI-based workflow for security assessments.

### Key Features

- **🌐 Subdomain Discovery** - DNS enumeration and subdomain brute-forcing
- **🔍 Passive Technology Detection** - Identify web technologies, frameworks, and services
- **📊 External Attack Surface Mapping** - Comprehensive reconnaissance of target infrastructure
- **💾 SQLite Backend** - Lightweight, portable data storage
- **🎨 Modern CLI Interface** - Beautiful terminal UI powered by Spectre.Console
- **📜 Scan History** - Track and review previous reconnaissance operations

## 🚀 Quick Start

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Windows, Linux, or macOS

### Installation

```bash
# Clone the repository
git clone https://github.com/yourusername/raiderred-ce.git
cd raiderred-ce

# Build the project
cd src
dotnet build

# Run RaiderRed
dotnet run
```

### Usage

Launch RaiderRed and select from the interactive menu:

```
🎯 Select an operation:
  📜 History
  🌐 External Scan
  🔍 Internal Scan
  🔧 Settings
  ❌ Exit
```

#### External Scan Example

1. Select "🌐 External Scan"
2. Enter target domain (e.g., `example.com`)
3. RaiderRed will:
   - Enumerate subdomains
   - Perform passive technology discovery
   - Save results to SQLite database

## 📖 Documentation

- **Architecture**: Understanding the codebase structure
- **API Integration**: Working with external reconnaissance APIs
- **Contributing**: Guidelines for contributors

## 🏗️ Architecture

```
raiderred-ce/
├── src/
│   ├── Program.cs              # Main entry point
│   ├── ApiClients/             # External API integrations
│   ├── Commands/               # Command pattern implementations
│   ├── External/               # External scan logic
│   │   └── Recon/             # Reconnaissance modules
│   ├── Internal/               # Internal scan capabilities (future)
│   ├── Models/                 # Data models
│   ├── services/               # Service layer
│   ├── Settings/               # Configuration management
│   ├── Tests/                  # Unit tests
│   ├── Tools/                  # Utility tools
│   ├── UI/                     # Spectre.Console UI components
│   └── Utilities/              # Helper utilities
├── LICENSE                     # Apache 2.0 License
└── README.md                   # This file
```

## 🔧 Development

### Building from Source

```bash
cd src
dotnet restore
dotnet build --configuration Release
```

### Running Tests

```bash
dotnet test
```

### Creating a Release Build

```bash
dotnet publish -c Release -r win-x64 --self-contained
```

Platform targets: `win-x64`, `linux-x64`, `osx-x64`

## 🤝 Contributing

We welcome contributions! Please see [CONTRIBUTING.md](CONTRIBUTING.md) for guidelines.

### Ways to Contribute

- 🐛 Report bugs and issues
- 💡 Suggest new features
- 🔧 Submit pull requests
- 📚 Improve documentation
- 🧪 Add test coverage

## 📋 Roadmap

- [ ] Port scanning integration
- [ ] Enhanced vulnerability detection
- [ ] Screenshot capture
- [ ] Report generation (JSON/HTML/PDF)
- [ ] Multi-threaded scanning
- [ ] Active reconnaissance modules
- [ ] Integration with popular recon APIs

## 🆚 Community vs Enterprise

| Feature | Community Edition | Enterprise Edition |
|---------|------------------|-------------------|
| Subdomain Enumeration | ✅ | ✅ |
| Technology Discovery | ✅ | ✅ |
| SQLite Backend | ✅ | ❌ |
| CLI Interface | ✅ | ✅ |
| Multi-user Support | ❌ | ✅ |
| ASP.NET Core API | ❌ | ✅ |
| Blazor Web UI | ❌ | ✅ |
| Team Collaboration | ❌ | ✅ |
| Central Database | ❌ | ✅ |
| SSO/SAML | ❌ | ✅ |

Enterprise Edition information: [Contact for details]

## 📄 License

RaiderRed Community Edition is licensed under the **Apache License 2.0**. See [LICENSE](LICENSE) for details.

## ⚠️ Legal Disclaimer

RaiderRed is intended for **authorized security testing only**. Users are responsible for complying with all applicable laws and regulations. Unauthorized reconnaissance or attacks against systems you do not own or have explicit permission to test is illegal.

## 🙏 Acknowledgments

- [Spectre.Console](https://spectreconsole.net/) - Beautiful console applications
- [DnsClient.NET](https://dnsclient.michaco.net/) - DNS resolution library
- The open-source security community

## 📞 Support & Community

- **Issues**: [GitHub Issues](https://github.com/yourusername/raiderred-ce/issues)
- **Discussions**: [GitHub Discussions](https://github.com/yourusername/raiderred-ce/discussions)
- **Twitter**: [@RaiderRedSec](https://twitter.com/raiderredsec) (example)

---

**Built with ❤️ by the security community**

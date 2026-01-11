# Quick Start: Initialize RaiderRed CE as Git Repository

## Step 1: Initialize Local Git Repository

```powershell
# Navigate to the raiderred-ce directory
cd "c:\Users\ChrisPeacock\source\repos\DevZone\14_Secuirty\RaiderRed\raiderred-ce"

# Initialize git repository
git init

# Stage all files
git add .

# Create initial commit
git commit -m "Initial commit: RaiderRed Community Edition v1.0.0

- Core reconnaissance engine with subdomain enumeration
- Passive technology discovery
- SQLite backend for scan storage
- Interactive CLI powered by Spectre.Console
- Cross-platform support (Windows, Linux, macOS)
- Apache 2.0 licensed open source project

Features:
- DNS-based subdomain discovery
- External attack surface mapping
- Scan history tracking
- Modern terminal UI
- Comprehensive unit tests"
```

## Step 2: Create GitHub Repository (Option A - Using GitHub CLI)

```powershell
# Install GitHub CLI if not already installed
# winget install --id GitHub.cli

# Login to GitHub
gh auth login

# Create public repository and push
gh repo create raiderred-ce --public --source=. --remote=origin --push

# Set main as default branch
git branch -M main
git push -u origin main
```

## Step 2: Create GitHub Repository (Option B - Manual)

1. **Go to GitHub**: <https://github.com/new>
2. **Repository name**: `raiderred-ce`
3. **Description**: `Open source reconnaissance automation tool for penetration testers`
4. **Visibility**: Public (recommended for open source)
5. **Do NOT check**: Initialize with README, .gitignore, or license (we already have these)
6. **Click**: Create repository

Then run:

```powershell
# Add remote origin (replace YOUR_USERNAME)
git remote add origin https://github.com/YOUR_USERNAME/raiderred-ce.git

# Set main as default branch
git branch -M main

# Push to GitHub
git push -u origin main
```

## Step 3: Configure Repository on GitHub

### Repository Settings

1. **About section** (top right):
   - Description: `Open source reconnaissance automation tool for penetration testers`
   - Website: (add your website if you have one)
   - Topics: `security`, `pentesting`, `reconnaissance`, `subdomain-enumeration`, `osint`, `csharp`, `dotnet`, `security-tools`, `infosec`

2. **Enable Features**:
   - ✅ Issues
   - ✅ Discussions
   - ✅ Preserve this repository (GitHub Archive Program)

3. **Branch Protection** (Settings → Branches):
   - Add rule for `main` branch:
     - ✅ Require pull request reviews
     - ✅ Require status checks to pass

### Add Repository Badges

Edit [README.md](README.md) to replace placeholder with actual repository URL:

```markdown
[![License](https://img.shields.io/badge/License-Apache%202.0-blue.svg)](https://opensource.org/licenses/Apache-2.0)
[![.NET Version](https://img.shields.io/badge/.NET-9.0-purple.svg)](https://dotnet.microsoft.com/download)
[![GitHub stars](https://img.shields.io/github/stars/YOUR_USERNAME/raiderred-ce?style=social)](https://github.com/YOUR_USERNAME/raiderred-ce)
[![GitHub forks](https://img.shields.io/github/forks/YOUR_USERNAME/raiderred-ce?style=social)](https://github.com/YOUR_USERNAME/raiderred-ce)
```

## Step 4: Create First Release

### Build Release Binaries

```powershell
# Navigate to src directory
cd src

# Build for Windows
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o ..\releases\v1.0.0\win-x64

# Build for Linux
dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=true -o ..\releases\v1.0.0\linux-x64

# Build for macOS Intel
dotnet publish -c Release -r osx-x64 --self-contained -p:PublishSingleFile=true -o ..\releases\v1.0.0\osx-x64

# Build for macOS Apple Silicon
dotnet publish -c Release -r osx-arm64 --self-contained -p:PublishSingleFile=true -o ..\releases\v1.0.0\osx-arm64

# Go back to root
cd ..
```

### Create Release Archives

```powershell
# Create releases directory
New-Item -ItemType Directory -Force -Path releases\v1.0.0

# Windows
Compress-Archive -Path releases\v1.0.0\win-x64\* -DestinationPath releases\raiderred-ce-v1.0.0-win-x64.zip

# Linux
tar -czf releases/raiderred-ce-v1.0.0-linux-x64.tar.gz -C releases/v1.0.0/linux-x64 .

# macOS Intel
tar -czf releases/raiderred-ce-v1.0.0-osx-x64.tar.gz -C releases/v1.0.0/osx-x64 .

# macOS ARM
tar -czf releases/raiderred-ce-v1.0.0-osx-arm64.tar.gz -C releases/v1.0.0/osx-arm64 .
```

### Create GitHub Release

1. Go to: `https://github.com/YOUR_USERNAME/raiderred-ce/releases/new`
2. **Tag**: `v1.0.0`
3. **Release title**: `RaiderRed CE v1.0.0 - Initial Release`
4. **Description**:

```markdown
## 🎉 Initial Release

This is the first public release of RaiderRed Community Edition - an open source reconnaissance automation tool for penetration testers.

### ✨ Features

- 🌐 **Subdomain Enumeration** - DNS-based subdomain discovery
- 🔍 **Technology Detection** - Passive technology fingerprinting
- 📊 **Attack Surface Mapping** - Comprehensive external reconnaissance
- 💾 **SQLite Storage** - Local database for scan results
- 🎨 **Modern CLI** - Beautiful terminal interface with Spectre.Console
- 📜 **Scan History** - Track and review previous operations

### 📦 Downloads

Choose the appropriate binary for your platform:

- **Windows**: `raiderred-ce-v1.0.0-win-x64.zip`
- **Linux**: `raiderred-ce-v1.0.0-linux-x64.tar.gz`
- **macOS (Intel)**: `raiderred-ce-v1.0.0-osx-x64.tar.gz`
- **macOS (ARM64)**: `raiderred-ce-v1.0.0-osx-arm64.tar.gz`

### 🚀 Quick Start

Extract and run:

**Windows**:
```cmd
RaiderRed.Engine.exe
```

**Linux/macOS**:

```bash
chmod +x RaiderRed.Engine
./RaiderRed.Engine
```

### 📖 Documentation

See [README.md](https://github.com/YOUR_USERNAME/raiderred-ce/blob/main/README.md) for full documentation.

### ⚠️ Legal Notice

Use only on systems you own or have explicit permission to test.

### 📄 License

Apache 2.0 - See [LICENSE](https://github.com/YOUR_USERNAME/raiderred-ce/blob/main/LICENSE)

```

5. Upload the 4 release archives
6. **Publish release**

## Step 5: Update Documentation Links

Replace `YOUR_USERNAME` and `yourusername` in these files:

- [README.md](README.md) - Multiple occurrences
- [CONTRIBUTING.md](CONTRIBUTING.md) - Repository URLs
- [SECURITY.md](SECURITY.md) - Security contact email

```powershell
# Quick find and replace (PowerShell)
$files = @("README.md", "CONTRIBUTING.md", "SECURITY.md")
foreach ($file in $files) {
    (Get-Content $file) -replace 'yourusername', 'YOUR_ACTUAL_USERNAME' | Set-Content $file
}

# Commit the changes
git add .
git commit -m "docs: update repository URLs with actual username"
git push
```

## Step 6: Announce the Release

### Share on

- 🐦 Twitter/X with hashtags: #infosec #pentesting #opensource #bugbounty
- 💬 Reddit: r/netsec, r/AskNetsec, r/websecurity
- 🗨️ Discord: Infosec servers
- 📝 Blog post about the release
- 💼 LinkedIn

### Example Announcement

```
🎉 Launching RaiderRed Community Edition - Open Source Recon Tool

I'm excited to release RaiderRed CE, a free reconnaissance automation tool for penetration testers!

✨ Features:
🌐 Subdomain enumeration
🔍 Technology detection
📊 Attack surface mapping
💾 SQLite backend
🎨 Modern CLI

📦 Apache 2.0 licensed
🔗 GitHub: github.com/YOUR_USERNAME/raiderred-ce

Built with .NET 9 + Spectre.Console

#infosec #pentesting #opensource #bugbounty #appsec
```

## ✅ Post-Launch Checklist

- [ ] Repository created on GitHub
- [ ] All files pushed successfully
- [ ] Repository settings configured
- [ ] Topics/tags added
- [ ] Issues enabled
- [ ] Discussions enabled
- [ ] First release published (v1.0.0)
- [ ] Release binaries uploaded
- [ ] Documentation URLs updated
- [ ] README badges working
- [ ] Social media announcement
- [ ] Monitor for first issues/PRs

## 🔄 Regular Maintenance

### Weekly

- Respond to issues and PRs
- Monitor discussions

### Monthly

- Review and merge contributions
- Update dependencies
- Patch releases if needed

### Quarterly

- Feature releases
- Security audits
- Documentation updates

---

**You're ready to go!** 🚀

Start with: `git init` in the raiderred-ce directory!

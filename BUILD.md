# RaiderRed Community Edition - Build & Packaging Guide

## Building RaiderRed

### Development Build

```bash
cd src
dotnet build
```

### Release Build

```bash
cd src
dotnet build --configuration Release
```

### Self-Contained Executable

Create a standalone executable that doesn't require .NET runtime installed:

**Windows (x64)**

```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

**Linux (x64)**

```bash
dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=true
```

**macOS (x64)**

```bash
dotnet publish -c Release -r osx-x64 --self-contained -p:PublishSingleFile=true
```

**macOS (ARM64 - Apple Silicon)**

```bash
dotnet publish -c Release -r osx-arm64 --self-contained -p:PublishSingleFile=true
```

### Framework-Dependent Build

Smaller executable size but requires .NET 9 runtime:

```bash
dotnet publish -c Release -r win-x64 --no-self-contained -p:PublishSingleFile=true
```

## Output Locations

Published binaries will be located at:

```
src/bin/Release/net9.0/{runtime-identifier}/publish/
```

Examples:

- Windows: `src/bin/Release/net9.0/win-x64/publish/RaiderRed.Engine.exe`
- Linux: `src/bin/Release/net9.0/linux-x64/publish/RaiderRed.Engine`
- macOS: `src/bin/Release/net9.0/osx-x64/publish/RaiderRed.Engine`

## Distribution Packages

### Creating a Release Archive

**Windows (PowerShell)**

```powershell
cd src
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
cd bin\Release\net9.0\win-x64\publish
Compress-Archive -Path * -DestinationPath raiderred-ce-v1.0.0-win-x64.zip
```

**Linux/macOS**

```bash
cd src
dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=true
cd bin/Release/net9.0/linux-x64/publish
tar -czf raiderred-ce-v1.0.0-linux-x64.tar.gz *
```

## Running Tests

```bash
cd src
dotnet test
```

With coverage:

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

## Optimizations

### Trimming (Reduce Size)

```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:PublishTrimmed=true
```

⚠️ **Warning**: Test thoroughly as trimming can break reflection-based features.

### Ready to Run (Faster Startup)

```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:PublishReadyToRun=true
```

## Version Management

Update version in [RaiderRed.Engine.csproj](src/RaiderRed.Engine.csproj):

```xml
<PropertyGroup>
  <Version>1.0.0</Version>
  <AssemblyVersion>1.0.0.0</AssemblyVersion>
  <FileVersion>1.0.0.0</FileVersion>
</PropertyGroup>
```

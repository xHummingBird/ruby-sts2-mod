# Ruby – Slay the Spire 2 Mod

Character mod for Slay the Spire 2, built with C# (net9.0), Godot 4.5.1 (MegaDot mono) and BaseLib.

## Setup

### 1. Install prerequisites

- .NET 9 SDK
- MegaDot / Godot **4.5.1 mono** (a newer Godot version produces a `.pck` the game won't load)
- Slay the Spire 2 installed through Steam, with BaseLib installed in the game's `mods/` folder

### 2. Create your local build config

`Directory.Build.props` holds machine-specific paths and is git-ignored, so it is not part of the repository. After cloning (or pulling on a new machine), create it in the repository root:

```xml
<Project>
    <PropertyGroup>
        <!-- MegaDot / Godot 4.5.1 mono executable used for export-pack when publishing.
             A newer Godot version produces a .pck the game won't load. -->
        <GodotPath>/path/to/MegaDot_v4.5.1-stable_mono_linux.x86_64</GodotPath>

        <!-- Set this if the game is not found automatically. -->
        <Sts2Path>/path/to/Slay the Spire 2</Sts2Path>
        <!-- Use the data folder that matches your game build (linuxbsd or windows). -->
        <Sts2DataDir>$(Sts2Path)/data_sts2_linuxbsd_x86_64</Sts2DataDir>
    </PropertyGroup>
</Project>
```

- `Sts2Path` is optional if the game is found automatically (see `Sts2PathDiscovery.props`).
- Use `data_sts2_windows_x86_64` instead if the game is the Windows build.

### 3. Build and publish

```bash
dotnet restore
dotnet build                          # compiles and copies Ruby.dll + Ruby.json to <Sts2Path>/mods/Ruby/
dotnet publish -c ExportRelease       # also exports Ruby.pck with GodotPath
```

Close the game before publishing. If it's running, the DLL copy to the mods folder fails with "Access denied".

## Default values

### `Directory.Build.props`

| Property | Default | Notes |
|---|---|---|
| `GodotPath` | `/home/adsfgh01/megadot/MegaDot_v4.5.1-stable_mono_linux.x86_64` | Must be a Godot 4.5.1 mono executable. Change to your own path. |
| `Sts2Path` | `/mnt/g/SteamLibrary/steamapps/common/Slay the Spire 2` | Overrides auto-detection. Remove or change for your machine. |
| `Sts2DataDir` | `$(Sts2Path)/data_sts2_windows_x86_64` | Windows data folder, since this file's `Sts2Path` points at a Windows install. |

### `Sts2PathDiscovery.props`

Only sets a value when it is not already set, so `Directory.Build.props` and command-line overrides take precedence.

| Property | Windows | Linux | macOS |
|---|---|---|---|
| `SteamLibraryPath` | Steam registry path + `\steamapps` (falls back to `C:/Program Files (x86)/Steam/steamapps`) | `$(HOME)/.local/share/Steam/steamapps` | `$(HOME)/Library/Application Support/Steam/steamapps` |
| `Sts2Path` | Registry uninstall entry (`Steam App 2868840`), then `SteamLibraryPath/common/Slay the Spire 2` | `SteamLibraryPath/common/Slay the Spire 2` | `SteamLibraryPath/common/Slay the Spire 2` |
| `Sts2DataDir` | `Sts2Path/data_sts2_windows_x86_64` | `Sts2Path/data_sts2_linuxbsd_x86_64` | `Sts2Path/SlayTheSpire2.app/Contents/Resources/data_sts2_macos_x86_64` |
| `ModsPath` | `Sts2Path/mods/` | `Sts2Path/mods/` | `Sts2Path/SlayTheSpire2.app/Contents/MacOS/mods/` |

Override any of these on the command line, for example:

```bash
dotnet build -p:Sts2Path="/path/to/Slay the Spire 2"
```

## Project layout

- `RubyCode/` – C# source (compiled)
- `Ruby/` – Godot resources: images, sounds, localization (not compiled)
- `Ruby.json` – mod manifest (depends on `BaseLib`)

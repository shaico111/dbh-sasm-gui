# DbhSasmGui

Windows desktop **launcher and companion** for the existing **Session Auto Save Manager** (Detroit: Become Human). This app does **not** replace autosave, restore, or monitoring logic; it configures and starts the legacy tool and helps you browse save folders.

## Requirements

- Windows 10 or later
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (to build)
- Your copy of **SessionAutoSaveManager.exe** or **SessionAutoSaveManager.py** (from the original 7z distribution)
- Python 3.6+ on PATH (only if you launch the `.py` script instead of the EXE)

## Build

```powershell
dotnet build DbhSasmGui.sln -c Release
```

Publish a self-contained executable (optional):

```powershell
dotnet publish src\DbhSasmGui\DbhSasmGui.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

Output is under `src\DbhSasmGui\bin\Release\net8.0-windows\` (or the publish folder).

## Usage

1. Run **DbhSasmGui**.
2. On the **Launch** tab, set the path to the legacy **EXE** or enable **Python script** mode and point to **SessionAutoSaveManager.py**.
3. Optionally set **DetroitBecomeHuman.exe** and choose whether to pass **-e** (see in-app note about Steam).
4. Adjust **session name**, **frequency**, and **max saves** (0 = unlimited, matching the original readme).
5. Click **Launch Session Auto Save Manager**. When checkpoints exist, use the **legacy console window** for restore/continue (option `0`, etc.).

The **Saves on disk** tab lists `%USERPROFILE%\Saved Games\Quantic Dream\autosaves` sessions and checkpoint folders, opens them in File Explorer, and supports renaming checkpoints or duplicating a session folder (same ideas as the original readme).

## Settings

Profiles and options are stored under:

`%AppData%\DbhSasmGui\settings.json`

## Legacy tool reference

A vendor copy of the original script and readme lives under [SessionAutoSaveManager-10-1-02-1643180394](SessionAutoSaveManager-10-1-02-1643180394/). The GUI does not bundle **SessionAutoSaveManager.exe**; obtain it from the original release archive if you use the EXE.

## Disclaimer

Detroit: Become Human and Session Auto Save Manager are not affiliated with this repository. This wrapper is an independent convenience layer.

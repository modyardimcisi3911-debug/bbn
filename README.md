# Free Money Player

A small, open-source Windows music player. Pick a local MP3 from the drop-down, press the Star of David to play it, and use the volume, pause, stop, and rewind controls below.

## Features

- Small Windows desktop window
- MP3 picker populated from the `Audio` folder
- Star-shaped Play button
- Pause, Stop, 10-second Rewind, and volume controls
- Optional single-file Windows installer that installs to Program Files and adds a desktop shortcut

## Build from source

Requirements: Windows and the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

1. Put MP3 files you are permitted to use in the `Audio` folder.
2. Run:

```powershell
dotnet run --project .\HavaNagilaPlayer\HavaNagilaPlayer.csproj
```

The player detects every `.mp3` in `Audio` when it starts.

## Creating the installer

After adding audio you are licensed to distribute, run:

```powershell
dotnet publish .\HavaNagilaPlayer\HavaNagilaPlayer.csproj --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeAllContentForSelfExtract=true --output .\HavaNagilaPlayer\publish-single
dotnet publish .\FreeMoneyPlayerSetup\FreeMoneyPlayerSetup.csproj --configuration Release --output .\Installer
```

Your single-file installer will be `Installer\FreeMoneyPlayerSetup.exe`.

## Music and artwork

This repository contains no MP3 files. Add only music you created yourself, have licensed, or that is in the public domain. You may use your own application or shortcut icon when publishing a modified version.

## Security

The player has no networking, telemetry, advertisements, or account system. The installer only writes the player to Program Files, creates a desktop shortcut, and starts the player after installation.

## License

Source code is available under the [MIT License](LICENSE).

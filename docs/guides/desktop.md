# Publish for Windows and Linux

Your friend downloads a zip, opens your game and plays. They have nothing to install, neither .NET nor Khaos, and they do not need the Internet after that.

![One, publish, one command makes a folder. Two, zip, everything in one file. Three, play, they choose Extract All and open Pond](../images/guides/desktop.svg)

The samples use a game with the name `Pond`. Replace it with yours. [Publish your game](publishing.md) shows how to give it a name and an icon first.

## For Windows

```bash
dotnet publish Pond.Desktop -c Release -r win-x64
```

The command prints the folder where your game is. It holds more than `Pond.exe`.

```text
publish/
├─ Pond.exe              what the player opens
├─ assets/               your images and your levels
├─ appsettings.json      your settings
├─ licenses/             the licenses of what Khaos uses
└─ many .dll files       your code, .NET and Khaos
```

Put **everything** in a zip, since `Pond.exe` needs the files around it. Select them all, and make a zip with a right click. In PowerShell, this line does it.

```powershell
Compress-Archive Pond.Desktop/bin/Release/net11.0/win-x64/publish/* Pond-windows.zip -Force
```

Send `Pond-windows.zip`, and ask your friend to right-click it and choose **Extract All** before they play. Inside the zip, the game does not start.

You can leave out the `.pdb` files. They only help to find errors. To have fewer files, [put the game in one](#put-it-in-one-file).

The window with the logs, which opens beside your game while you work, does not open for your players.

### "Windows protected your PC"

Your friend may see this message the first time. Windows does not know your game yet, and says it for every program that few people have
downloaded. They click on **More info**, then on **Run anyway**. Warn them, or they will think that something is wrong.
[Microsoft explains](https://learn.microsoft.com/windows/apps/package-and-deploy/smartscreen-reputation) how a program becomes known.

## For Linux

```bash
dotnet publish Pond.Desktop -c Release -r linux-x64
```

It is the same folder, with `Pond` in place of `Pond.exe`. You can make it from Windows too.

When the zip comes from Windows, Linux does not know that `Pond` is a program, and answers *Permission denied*. The player fixes it once.

```bash
chmod +x Pond
./Pond
```

Write these two lines on the page of your game. When you make the zip on Linux, nobody needs them.

Your game runs on Ubuntu 24.04, Debian 13, Fedora 41, Arch Linux and everything newer. On an older system, send the link of [the browser version](browser.md).

## Put it on itch.io

[itch.io](https://itch.io) is free, and gives your game a page where people download it.

1. Create a project, and choose **Downloadable** as its kind.
2. Upload `Pond-windows.zip`, and say that it is for Windows.
3. Upload the zip for Linux, and say that it is for Linux.
4. Save the page as a **draft**, download your own game from it, and play.
5. When all is well, make it public and send the link.

Is [your browser version](browser.md#put-it-on-itchio) already there? Add the two zips to the same page, and keep its kind. People then play at once, or download
the game.

## From your editor

The commands above do all of it. If you would rather click, your editor makes the same folder.

### Visual Studio

1. In **Solution Explorer**, right-click `Pond.Desktop` and choose **Publish**.
2. Choose **Folder**, then **Next**, and keep the folder that it proposes. Choose **Finish**.
3. Choose **Show all settings**, and check these three.

   | Setting | Choose |
   | :--- | :--- |
   | **Configuration** | Release |
   | **Deployment mode** | Self-contained, so that players have nothing to install |
   | **Target runtime** | `win-x64` for Windows, or `linux-x64` for Linux |

   ![The window Profile settings, with Release, Self-contained and win-x64](../images/guides/vs-publish.webp)

4. Choose **Save**, then **Publish**.

Your game is in `Pond.Desktop/bin/Release/net11.0/win-x64/publish/`, as with the command.

The error `NETSDK1102` means that **Deployment mode** is not on **Self-contained**.

Visual Studio remembers these choices, so the next time is one click.

### Rider

Add a configuration of the type **Publish to folder**, and make the same three choices. The
[docs of Rider](https://www.jetbrains.com/help/rider/Run_Debug_Configuration_Publish_to_Folder.html) show each field.

### Visual Studio Code

Open the terminal inside the editor, with **Terminal**, then **New Terminal**, and use the commands.

## Advanced

You can make a whole game without this part. Come back when you need it.

### Put it in one file

The folder for Windows or Linux holds about seventy files, and a player can wonder which one to open. There are two ways to have fewer of them.

| | What the player sees | The zip |
| :--- | :--- | :--- |
| As it is | `Pond.exe` among many files | 15 MB |
| One file | `Pond.exe`, `appsettings.json`, `assets` and `licenses` | 11 MB |
| [A native program](#make-it-one-native-program) | The same, with four `.dll` files | 6 MB |

For one file, add these two lines to `Pond.Desktop.csproj`, below `PublishTrimmed`.

```xml
<PublishSingleFile>true</PublishSingleFile>
<IncludeNativeLibrariesForSelfExtract>true</IncludeNativeLibrariesForSelfExtract>
```

The commands do not change. Your images stay in `assets`, beside the program, so still send the whole folder. The first time that it starts, the game
[writes a few files](https://learn.microsoft.com/dotnet/core/deploying/single-file/overview) in a folder of the player.

### Make it one native program

.NET can also turn your whole game into a native program. It starts faster, and makes the smallest zip. Replace these two lines of
`Pond.Desktop.csproj`, and do not add those of the single file.

```xml
<SelfContained>true</SelfContained>
<PublishTrimmed>true</PublishTrimmed>
```

Write this one in their place.

```xml
<PublishAot>true</PublishAot>
```

The command is the same. It needs the [C++ tools](https://learn.microsoft.com/dotnet/core/deploying/native-aot/) of your system, and makes a program only
for the system where you are, so the Linux version is made on Linux. There, it asks for a system at least as new as yours.

`dotnet new khaos --aot` does it from the start.

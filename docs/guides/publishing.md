# Publish your game

Your game runs on your computer. On this page, you turn it into something that other people can play, with one command for each place. They have
nothing to install, neither .NET nor Khaos.

| Where | What you get | The size of the game that the template creates |
| :--- | :--- | :--- |
| [In the browser](#in-the-browser) | A zip for a website | 4 MB |
| [On Windows](#on-windows) | A folder to put in a zip | 15 MB |
| [On Linux](#on-linux) | A folder to put in a zip | 14 MB |

Not sure? Start with the browser. Your friends click on a link and play, on Windows, on Linux, on a Mac or on a phone.

This page uses commands. You can also do it [from your editor](#from-your-editor).

The samples use a game with the name `Pond`. Replace it with yours.

## In the browser

```bash
dotnet publish Pond.Web -c Release
```

Your game is `Pond.zip`, in `Pond.Web/bin/Release/net11.0/publish/`. It is a small website, with a page that waits for the player.

![A dark page with the name of the game, Pond, and a Play button](../images/guides/publish-page.webp)

To put it on [itch.io](https://itch.io), which is free, follow these steps.

1. Create a project, and choose **HTML** as its kind.
2. Upload `Pond.zip`, and check **This file will be played in the browser**.
3. Give the size of your game, such as 1280 by 720.
4. Save it as a **draft**, open its page and play.
5. When all is well, make it public and send the link.

[Your game on a web page](browser.md) shows how to change this page, and how to put the game in your own website.

> [!NOTE]
> A double click on `index.html`, on your computer, does not start the game. A browser refuses to load a game from a folder, so try it on a draft
> page, or with `dotnet run --project Pond.Web`.

## On Windows

```bash
dotnet publish Pond.Desktop -c Release -r win-x64
```

The command prints the folder where your game is. Put **everything** in it in a zip, since `Pond.exe` needs the files around it.

```text
publish/
├─ Pond.exe              what the player opens
├─ assets/               your images and your levels
├─ appsettings.json      your settings
├─ licenses/             the licenses of what Khaos uses
└─ many .dll files       your code, .NET and Khaos
```

You can leave out the `.pdb` files. They only help to find errors. To have fewer files, [put the game in one](#put-it-in-one-file).

The window with the logs, which opens beside your game while you work, does not open for your players.

### "Windows protected your PC"

Your friend may see this message the first time. Windows does not know your game yet, and says it for every program that few people have
downloaded. They click on **More info**, then on **Run anyway**. Warn them, or they will think that something is wrong.
[Microsoft explains](https://learn.microsoft.com/windows/apps/package-and-deploy/smartscreen-reputation) how a program becomes known.

The browser has no such message.

## On Linux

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

Your game runs on Ubuntu 24.04, Debian 13, Fedora 41, Arch Linux and everything newer. On an older system, send the link of the browser version.

## From your editor

The commands above do all of it. If you would rather click, your editor makes the same folder for Windows and Linux.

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

> [!IMPORTANT]
> For the browser, use the command. Visual Studio says that `Pond.Web` is published, and makes no file. Choose **View**, then **Terminal**, and write
> `dotnet publish Pond.Web -c Release`.

### Rider

Add a configuration of the type **Publish to folder**, and make the same three choices. The
[docs of Rider](https://www.jetbrains.com/help/rider/Run_Debug_Configuration_Publish_to_Folder.html) show each field.

### Visual Studio Code

Open the terminal inside the editor, with **Terminal**, then **New Terminal**, and use the commands.

## Give it a name and an icon

The name that players see is in `Directory.Build.props`, with the version and your own name.

```xml
<Product>Duck Pond</Product>
<Version>1.2.0</Version>
<Company>Your name or studio</Company>
```

It is the title of the window and of the page, and Windows shows all three in the details of the file.

The files still have the name of your project. To change it, and to add an icon on Windows, open `Pond.Desktop.csproj`.

```xml
<KhaosGameName>DuckPond</KhaosGameName>
<ApplicationIcon>icon.ico</ApplicationIcon>
```

You now publish `DuckPond.exe`, with `icon.ico` from the same folder. Many paint programs save an `.ico`, which holds the same picture in several
sizes. `KhaosGameName` also works in `Pond.Web.csproj`, for the name of the zip.

## Before you send it

- **Play the published game**, from the first screen to the last one. It is not built like the one of your editor.
- **Read the warnings** that the command printed. Those that start with `IL` point to code that can break in the published game.
- **Unzip it somewhere else** and start it there, as your friend will do.
- **Ask one person to try it** while you watch, and say nothing. You will learn a lot.

## Thank the others

Your game stands on the work of other people. Their licenses are in the `licenses` folder, which Khaos puts in your game for you. Leave it in the
zip.

One of them asks for a line in your credits, or on the page of your game.

```text
This game is based in part on the work of the FreeType Team (www.freetype.org).
```

Add the names of those who made the images that you found. You can name Khaos too, and it makes us happy, but nothing asks for it.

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

### Write code for one place

```csharp
if (OperatingSystem.IsBrowser())
    ShowTouchButtons();
else if (OperatingSystem.IsWindows())
    AskForFullscreen();
```

There is `IsLinux` too. When something does not exist everywhere, such as a file on the disk of the player, this is where you choose.

### Send a new version with one command

[butler](https://itch.io/docs/butler/) is the tool of itch.io. It uploads only what has changed, and gives Linux players a program that starts
without `chmod`.

```bash
butler push Pond.Web/bin/Release/net11.0/publish/wwwroot your-name/pond:html
```

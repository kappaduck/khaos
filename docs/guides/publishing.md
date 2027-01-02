# Publish your game

Your game runs on your computer. Now you want other people to play it. There are two ways to send it, and they have nothing to install, neither .NET nor Khaos.

![Two ways to send your game. For the browser, they click on a link and play. For Windows and Linux, they download a zip and open the game](../images/guides/publish.svg)

| You want them to | Go to | Size of a new game |
| :--- | :--- | :--- |
| Click on a link and play | [Publish for the browser](browser.md) | 4 MB |
| Download the game | [Publish for Windows and Linux](desktop.md) | 15 MB |

Not sure? Start with the browser. Your friends play at once, on Windows, on Linux, on a Mac or on a phone. The code is the same, so you can do both, and put
them on one page.

What follows is for both of them. The samples use a game with the name `Pond`. Replace it with yours.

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
without `chmod`. Give it the folder that you have just published, and where it goes.

```bash
butler push Pond.Web/bin/Release/net11.0/publish/wwwroot your-name/pond:html
butler push Pond.Desktop/bin/Release/net11.0/win-x64/publish your-name/pond:windows
butler push Pond.Desktop/bin/Release/net11.0/linux-x64/publish your-name/pond:linux
```

What comes after `:` is a [channel](https://itch.io/docs/butler/pushing.html#channel-names). With `windows` or `linux` in its name, itch.io knows who can play
it.

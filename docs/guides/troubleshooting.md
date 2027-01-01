# When something goes wrong

It happens to everybody, and nearly always for a small reason. Find what you see on this page. Each answer starts with what to do.

## Look for the line that says KHAOS

When your game does not build, C# often speaks first, and it does not help much. Khaos reads your code too. Its line says what to do.

```text
error CS1061: 'AssetLibrary' does not contain a definition for 'Duck' and no accessible extension method...
error KHAOS402: no file gives 'Assets.Duck'; add it in 'assets', or put [PlaceholderImage] on 'Assets' until it is drawn
```

Each number has [its page](../rules/readme.md), with the mistake and the code that fixes it. Read the warnings too. They do not stop the game, but they
often say why it does nothing.

## The game does not start

### "Couldn't find a project to run"

The terminal is in the wrong folder, or you did not say which project to run. Go in the folder of your game, and name the project.

```bash
dotnet run --project Pond.Desktop
```

### "The process cannot access the file"

Your game is still open, so .NET cannot replace it. The numbers are `MSB3021` and `MSB3027`. Close the game and try again. If you do not see its window,
press <kbd>Ctrl</kbd>+<kbd>C</kbd> in the terminal that started it.

### "Value cannot be null"

Your game draws something that does not exist yet.

```text
System.ArgumentNullException: Value cannot be null. (Parameter 'drawable')
```

Somewhere, a field such as `_kosmos` never got its value. Give it one in `Initialize`. The first line below the message that names one of your files says
where the game was when it stopped.

### "The file was not found"

Look at the name, letter by letter. On Windows, `Kosmos.png` and `kosmos.png` are the same file. On Linux and on the web, they are two. Write `Assets.Kosmos`
rather than a path, and [the name is always right](assets.md#each-file-has-a-name).

### "The settings could not be read"

A comma is missing in `appsettings.json`. Go to the line of the number that the message gives, and look at its end.

### The tools for the browser are missing

The numbers are `KHAOS003` and `NETSDK1147`. They come back sometimes after an update of .NET.

```bash
dotnet workload install wasm-tools
```

## Something is not on the screen

Kosmos is there, and you do not see it. There are four usual reasons.

![Four ponds. Kosmos is half out of the picture, then behind a green wall, then as small as a crumb, then nearly invisible](../images/guides/lost.webp)

1. **Outside.** The place is not the one that you think. (0, 0) is the corner [at the top left](drawing.md), and y goes down.
2. **Behind.** What you draw last covers the rest. Draw the background first.
3. **Too small.** Look at `Scale`, or at the size of the image.
4. **Invisible.** Look at the opacity of its color.

To know which one it is, draw a red circle at the same place, at the end of `Draw`.

```csharp
canvas.Draw(new Circle(_kosmos.Position, 60f), Color.Red, 4f);
```

You see the circle and not Kosmos? It is behind, too small or invisible. You do not see the circle? It is outside.

### Nothing moves at all

One of your methods has the right name, but Khaos never calls it. `override` is missing, or what is between its parentheses is different. Khaos warns you
with [KHAOS103](../rules/khaos103.md).

```csharp
protected override void Update(GameTime time)
```

### A magenta and black checker

It takes the place of [an image that is not drawn yet](assets.md#use-an-image-before-it-is-drawn). Put the real one in `assets`.

### The image is blurry

It is small and drawn large. [Keep its pixels sharp](sprites.md#keep-the-pixels-sharp).

### Black bands around the game

The window does not have the same shape as your game. [Choose what goes there](scaling.md#when-the-shape-is-different).

## It moves, but not well

| What you see | What to do |
| :--- | :--- |
| It is faster on another computer | Move in `FixedUpdate`, and [multiply by `time.Delta`](game-loop.md#move-at-the-same-speed-everywhere) |
| It goes forward in small jumps | [Draw it between two steps](game-loop.md#make-it-smooth) |
| The whole game sticks | [Find what is slow](smooth.md) |
| It jumps far away when you come back to the game | Multiply by `time.Delta`, and never read the clock of the computer |

## In the browser

### It stays on the loading screen

You opened `index.html` with a double click. A browser refuses to load a game from a folder. Run it with .NET.

```bash
dotnet run --project Pond.Web
```

Otherwise, press <kbd>F12</kbd> and open **Console**. The reason is there, in red.

### The keyboard does nothing

Click on the game. A browser gives the keyboard to the part of the page that you clicked last.

### It shows the old version

The browser kept it. Press <kbd>Ctrl</kbd>+<kbd>Shift</kbd>+<kbd>R</kbd> to load everything again.

### "Address already in use"

Another of your games still runs, maybe in another terminal. Stop it with <kbd>Ctrl</kbd>+<kbd>C</kbd>. To run two at once, change the number in
`applicationUrl`, in `Pond.Web/Properties/launchSettings.json`.

## On the computer of a friend

### Nothing happens after a double click

They opened the game inside the zip. Windows then takes `Pond.exe` alone, without the files that it needs. Ask them to right-click the zip and choose
**Extract All**, then to open the game in the new folder.

If it still does not start, [ask for its logs](logs.md#when-a-friend-says-that-it-does-not-work). They say why.

### The computer refuses the game

- **"Windows protected your PC"** is normal for a new game. [They can go on](publishing.md#windows-protected-your-pc).
- **"Permission denied"**, on Linux, asks for [one command](publishing.md#on-linux).
- **"GLIBC not found"**, on Linux, means that the system is too old. Send them the version for the browser.

## Still stuck

[Open an issue on GitHub](https://github.com/kappaduck/khaos/issues). No question is too small, and if you wondered, somebody else did too. Say these
things, and the answer comes faster.

- What you wanted, and what you got.
- The whole message, copied as text.
- The first line that Khaos writes when your game starts. It has the version, the system and the graphics.
- The smallest code that still does it. Remove what has nothing to do with the problem. Half of the time, you find the reason on the way.

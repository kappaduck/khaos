# Your game on a web page

In the browser, your game lives in a page, and this page is yours. On this one, you give it the colors of your game, you see it on a phone, and
you put it in your own website.

![A page in the colors of a game. Fireworks and Kosmos are behind the title, with a yellow button that says Start the show](../images/guides/browser-mine.webp)

Everything is in the folder `Pond.Web/wwwroot`. Run this line, open the address that it prints, and refresh the page after each change.

```bash
dotnet run --project Pond.Web
```

## The screens of the page

The page shows one screen at a time around your game.

![Four screens. A name with a bar, a Play button, Thanks for playing with a button, and a worried Kosmos above an error](../images/guides/browser-screens.webp)

| Screen | When the player sees it |
| :--- | :--- |
| `loading` | The game downloads, and the bar grows |
| `ready` | The game waits for a click on **Play** |
| `ended` | Your game called `Exit` |
| `failed` | Something went wrong, with the details that you need to fix it |

Keep the **Play** button. A browser gives the keyboard to a game only after a click.

## Change the colors

Open `css/app.css`. Each color has a name, and you write only those that you change.

```css
:root {
  --khaos-background: #191970;
  --khaos-accent: #ffd700;       /* the buttons */
  --khaos-on-accent: #191970;    /* the text of the buttons */
}
```

To put a picture of your game behind **Play**, save it as `css/cover.webp` and add these lines.

```css
[data-khaos="ready"],
[data-khaos="ended"] {
  background: url("cover.webp") center / cover;
}
```

It is ordinary [CSS](https://developer.mozilla.org/en-US/docs/Web/CSS), so you can change anything else in the same file.

> [!TIP]
> Give the same background to the bars around your game, with [`letterboxColor`](scaling.md#when-the-shape-is-different) in `appsettings.json`. The page and the game
> then look like one thing.

## Change the words

Open `index.html`. Each screen is there, with what it says, and you can write what you want in it.

```html
<div data-khaos="ready">
  <h1 data-khaos="title"></h1>
  <p>Click in the sky to light it up.</p>
  <button type="button" data-khaos="play">Start the show</button>
</div>
```

Khaos finds each part by its `data-khaos`, so keep this word when you move things around. The title is empty because Khaos writes
[the name of your game](publishing.md#give-it-a-name-and-an-icon) in it. If you write something there, yours stays.

The `loading` screen is empty too, and Khaos adds the name and the bar. Put something inside, and it takes their place.
`--khaos-progress` goes from 0 to 1 while the game downloads.

```html
<div data-khaos="loading" role="progressbar" aria-label="Loading">
  <p>Filling the pond...</p>
  <div style="width: calc(var(--khaos-progress, 0) * 300px); height: 20px; background: gold"></div>
</div>
```

If you break something, delete `index.html`. Khaos then uses its own.

## On a phone

![The same game on a phone. Held upright, it is a band in the middle of the screen, and on its side it fills almost all of it](../images/guides/browser-phone.webp)

The page already fits. What matters is how people play.

- **A finger is a left click.** A game that only needs the mouse works as it is.
- **There is no keyboard**, no right button and no wheel. Draw buttons for what the player needs, and
  [touch them](touching.md#touch-with-the-mouse) with `Contains`.
- **A finger hides what is under it**, and is much larger than a mouse. Make the buttons large, near the bottom corners.
- **Your game is wide, and a phone is tall.** Ask the player to turn it, or make a tall game, such as `Game2D(720, 1280)`.

Try it on a real phone, with a draft page on [itch.io](publishing.md#in-the-browser).

## In your own website

[Publish the game](publishing.md#in-the-browser), unzip it in a folder of your website, such as `pond`, and show it in any page with an `<iframe>`.

```html
<iframe src="/pond/" title="Duck Pond" width="854" height="480" allow="fullscreen; gamepad; autoplay"></iframe>
```

![A simple website with a title and two lines of text. The game waits below, in a frame, with its Play button](../images/guides/browser-site.webp)

The game fits the frame, whatever its size. It takes the keyboard only after a click, so your visitors can still scroll and type in the rest of your
page.

## What is different in a browser

Your code is the same, with a few things to know.

| In a browser | What to do |
| :--- | :--- |
| The player has to download the game before the first picture | Keep your images small, and remove [the files that nothing uses](assets.md#files-that-nothing-uses) |
| Everything runs on one thread, even what you put in a `Task` | Cut a long work into pieces, or the picture freezes |
| The game stops when the player opens another tab, and goes on when they come back | Nothing. Khaos does it |
| The logs are in the tools of the browser | Press <kbd>F12</kbd>, and open **Console** |
| A game can read another website only when that one [allows it](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CORS) | Try your online scores in the browser early |

You do not have to remember what a browser cannot do. When you call something that does not work there, such as `Thread.Start`, your editor warns you with
[CA1416](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/quality-rules/ca1416).

> [!WARNING]
> Never put a password or a secret key in a browser game. The player downloads all of it, and .NET code
> [cannot be protected](https://learn.microsoft.com/aspnet/core/blazor/security/webassembly/) from someone who wants to read it.

## Advanced

You can make a whole game without this part. Come back when you need it.

### Keep the best score

A browser has a small place where a website keeps texts, and .NET can call it. Write this class in your game.

```csharp
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;

[SupportedOSPlatform("browser")]
internal static partial class BrowserStorage
{
    public static string Read(string name)
    {
        try
        {
            return GetItem(name) ?? "";
        }
        catch (JSException)
        {
            return "";
        }
    }

    public static void Write(string name, string value)
    {
        try
        {
            SetItem(name, value);
        }
        catch (JSException)
        {
            // This website does not keep anything
        }
    }

    [JSImport("globalThis.localStorage.getItem")]
    private static partial string? GetItem(string name);

    [JSImport("globalThis.localStorage.setItem")]
    private static partial void SetItem(string name, string value);
}
```

In `Pond.csproj`, add what the calls need.

```xml
<PropertyGroup>
  <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
</PropertyGroup>
```

Ask where the game runs before you use it, since it exists only in a browser.

```csharp
if (OperatingSystem.IsBrowser())
    _ = int.TryParse(BrowserStorage.Read("best-score"), out _best);
```

```csharp
if (OperatingSystem.IsBrowser())
    BrowserStorage.Write("best-score", $"{_best}");
```

The player can erase it at any time. Some websites also block it, and the two `catch` keep your game alive there, without a best score. The docs of .NET say
[what else you can call](https://learn.microsoft.com/aspnet/core/client-side/dotnet-interop/).

When your game also runs on a computer, [give each place its own best score](startup.md#keep-the-best-score-everywhere), without an `if`.

### Start the game when you want

The game starts to download as soon as the page opens. To wait for a button of your own, add `data-autostart="false"`, and call `Khaos.start`.

```html
<button id="start">Start</button>

<script type="module" src="_khaos/khaos.js" data-autostart="false"></script>
<script type="module">
  document.querySelector("#start").addEventListener("click", () => Khaos.start({ clickToPlay: false }));
</script>
```

The player has already clicked, so `clickToPlay: false` skips the **Play** screen.

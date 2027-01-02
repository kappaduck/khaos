# Publish for the browser

Your friends click on a link and play, with nothing to install. Here is how to put your game online, what they see, and how it plays on a phone.

![A page in the colors of a game. Fireworks and Kosmos are behind the title, with a yellow button that says Start the show](../images/guides/browser-mine.webp)

The samples use a game with the name `Pond`. Replace it with yours. [Publish your game](publishing.md) shows how to give it a name first.

## Make the zip

```bash
dotnet publish Pond.Web -c Release
```

Your game is `Pond.zip`, in `Pond.Web/bin/Release/net11.0/publish/`. It is a small website, with a page that waits for the player.

> [!NOTE]
> A double click on `index.html`, on your computer, does not start the game. A browser refuses to load a game from a folder, so try it on a draft
> page, or with `dotnet run --project Pond.Web`.

Use the command, even if you work in Visual Studio. Its **Publish** button says that `Pond.Web` is published, and makes no file. Choose **View**, then
**Terminal**, to write the command there.

## Put it on itch.io

[itch.io](https://itch.io) is free, and gives your game a page where people play it.

1. Create a project, and choose **HTML** as its kind.
2. Upload `Pond.zip`, and check **This file will be played in the browser**.
3. Give the size of your game, such as 1280 by 720.
4. Save it as a **draft**, open its page and play.
5. When all is well, make it public and send the link.

Your [version for Windows and Linux](desktop.md) can go on the same page, for those who would rather download it.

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

The page is yours. [Make the page yours](page-style.md) changes its colors and its words, and [The page around your game](web-page.md) makes it talk with your game.

## On a phone

![The same game on a phone. Held upright, it is a band in the middle of the screen, and on its side it fills almost all of it](../images/guides/browser-phone.webp)

The page already fits. What matters is how people play.

- **A finger is a left click.** A game that only needs the mouse works as it is.
- **There is no keyboard**, no right button and no wheel. Draw buttons for what the player needs, and
  [touch them](touching.md#touch-with-the-mouse) with `Contains`.
- **A finger hides what is under it**, and is much larger than a mouse. Make the buttons large, near the bottom corners.
- **Your game is wide, and a phone is tall.** Ask the player to turn it, or make a tall game, such as `Game2D(720, 1280)`.

Try it on a real phone, with a draft page on [itch.io](#put-it-on-itchio).

## In your own website

[Make the zip](#make-the-zip), open it in a folder of your website, such as `pond`, and show it in any page with an `<iframe>`.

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

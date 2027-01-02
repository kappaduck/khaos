# Your game on a web page

In the browser, your game lives in a page, with nothing to install for the player. Here is what they see, how it plays on a phone, and how to put it in your own
website.

![A page in the colors of a game. Fireworks and Kosmos are behind the title, with a yellow button that says Start the show](../images/guides/browser-mine.webp)

Run it on your computer with this line, and open the address that it prints.

```bash
dotnet run --project Pond.Web
```

[Publish your game](publishing.md#in-the-browser) shows how to put it online.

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

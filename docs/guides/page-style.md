# Make the page yours

In the browser, a page opens before your game, with its name and a **Play** button. Give it the colors of your game, a picture, and your own words. It takes
two files and a few lines.

![Two pages side by side. The first one is dark green, with the name Pond and a Play button. The second one has a lighthouse at night behind the name, a line that says Bring the boat home, and a yellow button that says Set sail](../images/guides/page-style.webp)

Run this line, and open the address that it prints. Refresh the page after each change.

```bash
dotnet run --project Pond.Web
```

## The two files

They are in `Pond.Web/wwwroot`.

```text
Pond.Web/
└─ wwwroot/
   ├─ index.html      the words
   └─ css/
      └─ app.css      the colors
```

If you have never written a page, the [first steps of MDN](https://developer.mozilla.org/en-US/docs/Learn_web_development/Getting_started/Your_first_website)
explain HTML and CSS in an afternoon. You do not need them for what follows.

## Change the colors

Open `css/app.css`. Each color has a name, and you write only those that you change.

```css
:root {
  --khaos-background: #191970;
  --khaos-accent: #ffd700;       /* the buttons */
  --khaos-on-accent: #191970;    /* the text of the buttons */
}
```

There are three more, `--khaos-text`, `--khaos-error` and `--khaos-font`.

> [!TIP]
> Give the same background to the bars around your game, with [`letterboxColor`](scaling.md#when-the-shape-is-different) in `appsettings.json`. The page and the
> game then look like one thing.

## Put a picture behind Play

Take a picture of your game, save it as `css/cover.webp`, and add these lines to `app.css`.

```css
[data-khaos="ready"],
[data-khaos="ended"] {
  background: url("cover.webp") center / cover;
}
```

It is there before the game, with **Play**, and after it, with **Play again**. A `.png` or a `.jpg` works too, with its name in `url`.

## Change the words

Open `index.html`. Each screen is there, with what it says. This is the one with **Play**, with a new line and another button.

```html
<div data-khaos="ready">
  <h1 data-khaos="title"></h1>
  <p>Bring the boat home.</p>
  <button type="button" data-khaos="play">Set sail</button>
</div>
```

It is the best place to say how to play. Write what you want between the tags, and keep each `data-khaos`, since Khaos finds the parts of the page with it.

The title is empty because Khaos writes [the name of your game](publishing.md#give-it-a-name-and-an-icon) in it. If you write something there, yours stays.

Lower in the file, `ended` is the screen that says "Thanks for playing!", and `failed` is the one that says what went wrong.

> [!NOTE]
> If you break something, delete `index.html`. Khaos then shows its own page, without your words and without `app.css`.

## Go further

[The page around your game](web-page.md) shows how to draw your own loading screen, put a button or a score beside the game, and make the page and the game talk
to each other.

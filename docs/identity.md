# The identity of Khaos

What Khaos is, who it is for, and how it speaks. Read it before you write a page.

## What it is

> Khaos is a .NET game engine. Write your whole game in C#, and play it on Windows, on Linux and in the browser.

Its motto is **Make chaos. Khaos keeps the order.** The chaos is your game, with its explosions and its thousand enemies. The
order is what Khaos does under it, so the game stays smooth and a mistake shows before the game runs.

Someone picks Khaos for these reasons. The readmes and the home page say them in this order.

- **Your code is the project.** There is no editor to learn. Open your usual one and write C#.
- **One game, every platform.** The same code runs on Windows, on Linux and in the browser.
- **It stays smooth.** What Khaos does in each frame allocates nothing, so .NET has nothing to clean up in the middle of a jump.
- **Mistakes show while you type.** Khaos reads your code in the editor, and explains what is wrong.
- **No pointers.** Khaos is built on SDL, and a game never has to know.

## Who it is for

Anyone who wants to make a game. Think of these people when you write.

- A 14-year-old who makes a first game, and wants to show it to friends tonight.
- Someone who makes games as a hobby, in the evening.
- Someone in a game jam, with 48 hours and no time to search.
- Someone who comes from Unity, Godot, MonoGame or raylib, and looks for what they know.
- A developer who knows .NET, or another language, and has never made a game.

They do not know the same things, so a page never assumes. When it needs a word such as *frame* or *delta time*, it explains
it or links to the page that does.

## How it speaks

**The test of every sentence.** Someone reads it once and understands it. If they have to stop and wonder, write it again.

### It starts with what you get

> **No.** In this page you create a game, run it on your computer and in your browser, change it, and make the file you would
> upload to a game jam or a website.
>
> **Yes.** By the end of this page, you have a pond full of ducks that you made yourself, running on your computer and in your
> browser. You need no experience with games.

### It uses plain words

Short sentences, one idea in each. Many readers have English as a second language, and so do we. A comment on a class or a
method takes one or two sentences. A guide takes the room it needs.

> **No.** The simulation is decoupled from the presentation through a fixed timestep.
>
> **Yes.** Your game moves 60 times per second on every computer. A faster screen makes it smoother, never faster.

### It shows, then explains

The code or the picture comes first, and the reason after. A sample is something a reader can picture, such as a lantern, a
pond or a paddle. It is never `Foo`.

### It gives the number

> **No.** Khaos is blazing fast.
>
> **Yes.** Drawing a thousand sprites allocates nothing.

Write a number only when a test or a benchmark gives it.

### It is kind with mistakes

It says what happened, why, and what to do. It never jokes about an error, and never blames the reader.

> **No.** Invalid parameter.
>
> **Yes.** `PinballGame` asks for the window in its constructor, but `Game2D` already gives it. Use `Window` from `Initialize`.

### It is a little playful

A duck in a sample, a wink in a title. One is enough on a page, and the reader who skips it misses nothing.

## The small rules

- Say "you" and "your game".
- Write the words out, "do not" rather than "don't".
- No emoji.
- No "simply", "easy", "just", "powerful", "seamless", "blazing" or "magic". What is easy for us may not be for the reader.
- Khaos is an engine, not a framework.
- No "plain C#". It makes the language sound dull. Say "in C#".
- No colon in a sentence, unless it opens a list or a code block.
- Do not name SDL in a guide, since nobody needs it to make a game. The readmes name it once, for the developers who look for it.
- Link to the [C# docs](https://learn.microsoft.com/dotnet/csharp/) when a sample uses something a beginner may not know.

## Kosmos

Kosmos is the duck, and the logo. Its name is the Greek word for *order*, the opposite of chaos. It is also a rubber duck, the
one programmers explain their bugs to.

Kosmos welcomes you, then helps when something goes wrong. It appears nowhere else, so seeing it always means something.

| Kosmos | Where |
| :--- | :--- |
| Happy, the logo itself | The game that `dotnet new khaos` creates, where it bounces around its pond |
| Happy, on the water | The place of a game that is not on the site yet, `play/coming-soon.html` |
| Worried, `kosmos-worried.svg` | The page a browser shows when the game stops on an error, and the one the site shows for an address that does not exist |

Kosmos never speaks. It is a picture beside the text, and the text explains.

A guide warns its reader with an alert (`> [!NOTE]`), never with Kosmos.

| Alert | For |
| :--- | :--- |
| `NOTE` | Something good to know |
| `TIP` | A faster or easier way |
| `IMPORTANT` | Something to do, or the rest does not work |
| `WARNING` | Something that can cause a problem |
| `CAUTION` | Something the reader could lose |

## The colors

| Color | From | For |
| :--- | :--- | :--- |
| Teal, `#2CC1AF` on dark and `#137266` on light | The body and the wing of Kosmos | The order. What you can click |
| Red, `#E8314F` | Its beak | The chaos. Rare, for one thing on a page |
| Ink, `#0B2321` | Its eye | The dark of the logo |

Everything else is a neutral gray, white or almost black. The teal is an accent, not a background. When everything is teal,
nothing stands out.

Text keeps a contrast of at least 4.5 to 1 with what is behind it ([WCAG](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html)).

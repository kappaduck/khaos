# The docs

This folder is the website, [khaos.kappaduck.com](https://khaos.kappaduck.com). This page is for whoever writes it, and is
not on the site.

## What goes where

A page has one reader and answers one question. A fact is written once, and the other pages link to it.

| Page | Its reader | Their question |
| :--- | :--- | :--- |
| The home page, `index.md` | Someone who discovers Khaos | Is it for me? |
| The guides, `guides/` | Someone who makes a game | How do I do this? |
| The examples, `examples/` | Someone who wants code to copy | What does it look like? |
| The demos, `demo/` | A player, then someone curious | What can I make? |
| The API, in the `///` comments of `src/` | Someone who types code | What does this do? |
| The rules, `rules/` | Someone with an error | What happened, and how do I fix it? |
| The performance, `performance/` | Someone who compares | How fast is it? |
| The roadmap, `guides/roadmap.md` | Someone who waits for a feature | When does it come? |
| About, `guides/about.md` | Someone curious | Who makes it, and can I sell my game? |

Some pages are outside the site.

| Page | Its reader | Their question |
| :--- | :--- | :--- |
| `readme.md`, at the root | A visitor of GitHub | What is it, and where do I start? |
| `assets/nuget/readme.md` | Someone on NuGet | The same, shorter |
| `native/packages/readme.md` | Someone who sees `KappaDuck.Khaos.Native` on NuGet | Do I need it, and what can it open? |
| The readme of the template | Someone who has just created a game | How do I run it and share it? |
| `changelog.md` | Someone who updates Khaos | What changed for my game? |
| `contributing.md`, and the readme of each folder | Someone who works on Khaos | How do I work here? |
| `docs/design/` | Someone who works on Khaos | What did we decide, and why? |

- Only the roadmap speaks of what comes next. Every other page says what exists.
- The `///` comments and the readmes of NuGet and the template ship inside the packages. A mistake there stays until the
  next version, so read them again before a release.

The API comes from the `///` comments. Three files complete it.

- `api/index.md` is its home page. A new topic gets its line there.
- `namespaces.md` has the words at the top of each namespace, with the guides that go with it.
- `api-filter.yml` leaves out the members that every type of .NET has, such as `Equals`.

[The identity of Khaos](identity.md) says how a page speaks, with examples. Read it before you write one.

## See the site

```bash
dotnet build src/Khaos/Khaos.csproj -c Release
dotnet tool restore
dotnet docfx docs/docfx.json --serve
```

Open `http://localhost:8080`. Kosmos waits in place of each game there, since only the real site publishes them.
That page is `play/coming-soon.html`.

A guide is a Markdown file in `guides/`, with a line in `guides/toc.yml`. The look of the site is in
`templates/kappaduck/public/main.css`. The page for an address that does not exist is `404.md`.

## Add an example

An example is one C# file that shows one thing. Someone pastes it in the `Game.cs` of a new game, and it runs.

```text
docs/examples/<topic>/<name>/
├─ <name>.cs      the whole program
├─ readme.md      its page
└─ assets/        only when it needs some
```

`input/keyboard` is the model.

- **The class is `public sealed class Game`**, between `// <game>` and `// </game>`. The page shows what is between them, without the lines that
  start the game.
- **The only image is `kosmos.png`**, the one that a new game has. An example that needs another one says to save it.
- **A second tag**, such as `// <swim>`, goes around the few lines that matter. Keep them under 30.

Each page has the same parts, in this order.

1. What one sees, and what to press, in two sentences.
2. A note when it needs a keyboard, a mouse or a gamepad, so nobody on a phone thinks that it is broken.
3. The game.
4. **The lines to remember**, with two or three points.
5. **Try this**, three small changes.
6. **The whole game**, then one link to the guide.

```bash
dotnet docs/examples/<topic>/<name>/<name>.cs                       # on your computer
dotnet run --project docs/examples/Web -p:Example=<topic>/<name>    # in your browser
```

Add its page to `examples/toc.yml`. The page shows the `.cs` file itself, so the two never differ.

An example with sound or input uses `play/?click` as the address of its frame. It then waits for a click, which the browser
wants before it plays a sound or reads the keyboard.

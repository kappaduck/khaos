# The page around your game

In the browser, your game lives in a web page, and the two can talk to each other. On this one, a button of the page makes Kosmos jump, and the game tells the
page how many times.

![A click on a button under the game makes Kosmos jump, and the text beside the button counts the jumps](../images/guides/web-page.webp)

To change only the colors and the words, [Make the page yours](page-style.md) is enough. To put the page inside your website, see
[Your game on a web page](browser.md#in-your-own-website).

## What is in the folder

Your page is in `Pond.Web/wwwroot`, with `index.html` for what it contains and `css/app.css` for how it looks.

Khaos adds two files when your game builds, `_khaos/khaos.js` and `_khaos/khaos.css`. The first one starts the game, and the second one draws the screens. They
are not in your folder, and you never change them.

Run this line, and open the address that it prints. Refresh the page after each change.

```bash
dotnet run --project Pond.Web
```

## What happens when the page opens

The page is always in one *state*, and each state shows one screen.

![The page goes from loading to ready, then to playing after a click. From there, it goes to ended or to failed](../images/guides/web-states.svg)

| State | What happens | What the player sees |
| :--- | :--- | :--- |
| `loading` | The browser downloads your game | Its name, and a bar that grows |
| `ready` | Everything is there, and the game waits for a click | The **Play** button |
| `playing` | The game runs | The game alone |
| `ended` | The game called `Exit` | Thanks for playing |
| `failed` | An error stopped it, at any moment | What went wrong |

Why wait for a click? A browser gives the keyboard to a game only after one.

## The parts of the page

Khaos finds each part of `index.html` by its `data-khaos`. Move them, style them, put them in other tags, and keep this word.

| `data-khaos` | What it is | Without it |
| :--- | :--- | :--- |
| `game` | What holds the game and its screens | Khaos takes what is around the `<canvas>` |
| `loading`, `ready`, `ended`, `failed` | The screen of each state | This state shows nothing |
| `title` | [The name of your game](publishing.md#give-it-a-name-and-an-icon). If you write something there, yours stays | No name |
| `play` | Starts the game | A click anywhere starts it |
| `play-again` | Opens the page again | |
| `error`, `error-details` | Where Khaos writes what went wrong | The error is only in the console |
| `fullscreen` | Goes to fullscreen and back | No button |

### Your own loading screen

The `loading` screen is empty, and Khaos adds the name and the bar. Put something inside, and it takes their place. `--khaos-progress` goes from 0 to 1 while
the game downloads.

```html
<div data-khaos="loading" role="progressbar" aria-label="Loading">
  <p>Filling the pond...</p>
  <div style="width: calc(var(--khaos-progress, 0) * 300px); height: 20px; background: gold"></div>
</div>
```

## Put something beside the game

The game takes the whole page. To leave some room, give it a size in `app.css`. This one keeps the shape of the game, and never gets wider than the page.

```css
body {
  background: #0b2321;
  color: #e6f4f1;
  font-family: system-ui, sans-serif;
}

[data-khaos="game"] {
  width: min(100%, 960px);
  height: auto;
  margin: 0 auto;
  aspect-ratio: 16 / 9;
}
```

Then write in `index.html`, after the `</main>` of the game.

```html
<footer>
  <button type="button" id="jump" disabled>Jump!</button>
  <p>Kosmos has jumped <strong id="jumps">0</strong> times</p>
</footer>
```

Khaos writes the state of the page in `data-khaos-state`, so your CSS can follow it. Here, the text under the game is pale until the player starts.

```css
footer {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 24px;
  opacity: 0.4;
}

body:has([data-khaos-state="playing"]) footer {
  opacity: 1;
}

footer button {
  min-height: 44px;
  padding: 0 24px;
  border: 0;
  border-radius: 8px;
  background: var(--khaos-accent);
  color: var(--khaos-on-accent);
  font: 600 1rem system-ui, sans-serif;
}
```

The button does nothing yet. For this, the page needs a script.

## Write a script in TypeScript

A page runs JavaScript. [TypeScript](https://www.typescriptlang.org/docs/handbook/typescript-from-scratch.html) is JavaScript with types, so your editor
completes the names, and a typo stops the build, as in C#. You only need a NuGet package. There is no Node.js and no npm to install.

Set it up once, in three steps.

**1. Add the compiler.** Its version goes in `Directory.Packages.props`, beside the one of Khaos.

```xml
<PackageVersion Include="Microsoft.TypeScript.MSBuild" Version="7.0.1" />
```

Then use it in `Pond.Web.csproj`. The `Target` copies the types of Khaos near your script, so your editor knows them.

```xml
<Project Sdk="Microsoft.NET.Sdk.WebAssembly">
  <ItemGroup>
    <ProjectReference Include="../Pond/Pond.csproj" />
    <PackageReference Include="Microsoft.TypeScript.MSBuild" PrivateAssets="all" />
  </ItemGroup>

  <Target Name="CopyKhaosTypes" BeforeTargets="RunTscCompile">
    <Copy SourceFiles="$(KhaosWasmWebDir)_khaos/khaos.d.ts" DestinationFolder="types/_khaos" SkipUnchangedFiles="true" />
  </Target>
</Project>
```

**2. Say where the scripts are.** Create `tsconfig.json` in `Pond.Web`. It turns each file of `scripts` into a JavaScript file in `wwwroot`.

```json
{
  "compilerOptions": {
    "target": "es2023",
    "module": "esnext",
    "moduleResolution": "bundler",
    "strict": true,
    "skipLibCheck": true,
    "rootDirs": [ "scripts", "types" ],
    "rootDir": "scripts",
    "outDir": "wwwroot"
  },
  "include": [ "scripts" ]
}
```

**3. Load the script.** In the `<head>` of `index.html`, add the second line under the first one. It says `page.js`, since a browser reads what the build
made.

```html
<script type="module" src="_khaos/khaos.js"></script>
<script type="module" src="page.js"></script>
```

> [!NOTE]
> You prefer JavaScript? Skip the first two steps, and write `page.js` in `wwwroot` yourself. Everything below works the same, without the types.

## Let them talk

The game is in C# and the page is in TypeScript. .NET makes them call each other, with two words.

| Word | Who calls | For |
| :--- | :--- | :--- |
| `[JSImport]` | The game calls the page | Show the score, save something |
| `[JSExport]` | The page calls the game | A button, a choice in a list |

Put both in one class, `Pond/WebPage.cs`. It has no body to write for `ShowJumps`, since its code is in the page.

```csharp
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;

[SupportedOSPlatform("browser")]
internal static partial class WebPage
{
    [JSImport("globalThis.pond.showJumps")]
    internal static partial void ShowJumps(int jumps);

    [JSExport]
    internal static void Jump() => EventQueue.TryPush(new JumpAsked());
}
```

These calls need one more line in `Pond.csproj`.

```xml
<PropertyGroup>
  <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
</PropertyGroup>
```

### The page calls the game

`Jump` does not touch Kosmos. It sends [an event of your own](events.md#send-your-own-event), and the game receives it like a key.

```csharp
public readonly record struct JumpAsked;

[CustomEvents(typeof(JumpAsked))]
public readonly partial struct PondEvents;
```

```csharp
protected override void OnEvent(Event e)
{
    if (e is CustomEvent { PondEvents: JumpAsked } or KeyPressed { Code: Scancode.Space })
        Jump();
}
```

### The game calls the page

When Kosmos jumps, the game says so. It has no page on a computer, so ask where it runs first.

```csharp
_jumps++;

if (OperatingSystem.IsBrowser())
    WebPage.ShowJumps(_jumps);
```

### The other side

Here is `Pond.Web/scripts/page.ts`, the whole of it.

```ts
import { start } from './_khaos/khaos.js';

const jumps = document.querySelector<HTMLElement>('#jumps')!;
const button = document.querySelector<HTMLButtonElement>('#jump')!;

// The game calls this one
Object.assign(globalThis, {
  pond: {
    showJumps(count: number): void {
      jumps.textContent = `${count}`;
    }
  }
});

// The page calls the game
const runtime = await start();
const game = await runtime.getAssemblyExports('Pond.dll');

button.disabled = false;
button.addEventListener('click', () => {
  game.Pond.WebPage.Jump();
  document.querySelector<HTMLElement>('#canvas')?.focus();
});
```

| The line | What it does |
| :--- | :--- |
| `globalThis.pond.showJumps` | The same name as in `[JSImport]`. Write it before `start`, so it is there when the game looks for it |
| `await start()` | Waits until the player has started the game. Khaos starts it only once, even when you ask again |
| `getAssemblyExports` | Gives what has `[JSExport]` in your game |
| `game.Pond.WebPage.Jump()` | The namespace, the class, then the method |
| `focus()` | Gives the keyboard back to the game. Otherwise, <kbd>Space</kbd> presses the button again |

The docs of .NET say [what can go from one side to the other](https://learn.microsoft.com/aspnet/core/client-side/dotnet-interop/), such as numbers, texts and
dates.

<details>
<summary>The whole <code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(960, 540)
{
    private float _height;
    private int _jumps;
    private Sprite _kosmos;
    private float _speed;

    protected override void Initialize()
    {
        Background = Color.SteelBlue;
        _kosmos = new Sprite(Assets.Load(Assets.Kosmos)) { Origin = new Point(48f, 96f) };
    }

    protected override void OnEvent(Event e)
    {
        if (e is CustomEvent { PondEvents: JumpAsked } or KeyPressed { Code: Scancode.Space })
            Jump();
    }

    protected override void FixedUpdate(GameTime time)
    {
        _speed -= 1500f * time.Delta;
        _height = MathF.Max(0f, _height + (_speed * time.Delta));
        _kosmos.Position = new Point(480f, 420f - _height);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        canvas.Fill(new Rect(0f, 410f, 960f, 130f), Color.DarkSlateBlue);
        canvas.Draw(_kosmos);
    }

    private void Jump()
    {
        if (_height > 0f)
            return;

        _speed = 700f;
        _jumps++;

        if (OperatingSystem.IsBrowser())
            WebPage.ShowJumps(_jumps);
    }
}
```

</details>

## Keep something in the browser

A browser has a small place where a website keeps texts, its *local storage*. Your game can call it, without any script of yours. Write this class in your game.

```csharp
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;

[SupportedOSPlatform("browser")]
internal static partial class LocalStorage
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

It needs the same `AllowUnsafeBlocks` as above.

Ask where the game runs before you use it, since it exists only in a browser.

```csharp
if (OperatingSystem.IsBrowser())
    _ = int.TryParse(LocalStorage.Read("high-score"), out _highScore);
```

```csharp
if (OperatingSystem.IsBrowser())
    LocalStorage.Write("high-score", $"{_highScore}");
```

The player can erase it at any time. Some websites also block it, and the two `catch` keep your game alive there, without a high score. The docs of .NET say
[what else you can call](https://learn.microsoft.com/aspnet/core/client-side/dotnet-interop/).

When your game also runs on a computer, [give each place its own way to keep the high score](startup.md#keep-the-high-score-everywhere), without an `if`.

## Advanced

You can make a whole game without this part. Come back when you need it.

### Start the game when you want

The game starts to download as soon as the page opens. On a page with many games, wait for a click of the player. Add `data-autostart="false"` to the script of
Khaos, and call `start` yourself.

```html
<script type="module" src="_khaos/khaos.js" data-autostart="false"></script>
```

```ts
import { start } from './_khaos/khaos.js';

document.querySelector('#open')!.addEventListener('click', () => start({ clickToPlay: false }));
```

| Option | What it does | When you say nothing |
| :--- | :--- | :--- |
| `clickToPlay` | Shows the **Play** screen. The player has just clicked, so skip it here | `true` |
| `canvas` | Where to draw, such as `'#game'` | `#canvas` |
| `args` | What you would write [after the name of the game](settings.md#try-a-value-once), such as `['--pond:ducks', '150']` | Nothing |

When the game cannot start, the page shows why, and `start` fails with the same error.

### Tell the website around it

[In your own website](browser.md#in-your-own-website), the game is in an `<iframe>`, which is a page inside a page. They do not see each other, and they send
messages. In the page of the game, this is one more line in `showJumps`.

```ts
window.parent.postMessage({ jumps: count }, 'https://example.com');
```

The address is the one of your website, so no other site can read it. There, listen to the game.

```html
<iframe id="pond" src="/pond/" title="Duck Pond" width="854" height="480"></iframe>

<script>
  const pond = document.querySelector('#pond');

  window.addEventListener('message', event => {
    if (event.source === pond.contentWindow)
      console.log(`${event.data.jumps} jumps`);
  });
</script>
```

Any page can send a message to yours, so [check where each one comes from](https://developer.mozilla.org/en-US/docs/Web/API/Window/postMessage#security_concerns).
And a player can always cheat with a score that comes from a browser.

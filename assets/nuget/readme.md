# Khaos

**Make chaos. Khaos keeps the order.**

Khaos is a .NET game engine. Write your whole game in C#, and play it on Windows, on Linux and in the browser.

[Play a game made with Khaos](https://khaos.kappaduck.com/demo/Brickfall/readme.html)

## Start a game

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0).

```bash
dotnet new install KappaDuck.Khaos.Templates
dotnet new khaos -o Pond
dotnet run --project Pond/Pond.Desktop
```

A window opens, with a duck in its pond. Click to add more.

## Usage

Open `Pond.slnx` in your editor, and replace everything in `Game.cs` with this. Kosmos, the duck, follows your mouse, and each
click grows a lily pad.

```csharp
// Pond/Game.cs
namespace Pond;

public sealed class Game() : Game2D(1280, 720)
{
    private readonly List<Circle> _lilies = [];
    private Texture _kosmos;

    protected override void Initialize()
    {
        Background = Color.MidnightBlue;
        _kosmos = Assets.Load(Assets.Kosmos);
    }

    protected override void FixedUpdate(GameTime time)
    {
        if (Mouse.WasPressed(MouseButton.Left, out Point click))
            _lilies.Add(new Circle(click, 40f));
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        foreach (Circle lily in _lilies)
            canvas.Fill(lily, Color.SeaGreen);

        canvas.Draw(_kosmos, Mouse.Position);
    }
}
```

[Your first game](https://khaos.kappaduck.com/guides/getting-started.html) goes on from here, up to a game that you can share.

## Good to know

- The template adds `KappaDuck.Khaos` to your game. It is the only package a game needs.
- Khaos is young. It has no sound and no text yet, and names can change until 1.0. The
  [roadmap](https://khaos.kappaduck.com/guides/roadmap.html) says what comes next.

## Learn more

- [Guides](https://khaos.kappaduck.com/guides/introduction.html), from your first game to one you publish
- [Examples](https://khaos.kappaduck.com/examples/readme.html), to play and to copy
- [Changelog](https://github.com/kappaduck/khaos/blob/main/changelog.md), what changed in each version
- [Source code](https://github.com/kappaduck/khaos), under the MIT license

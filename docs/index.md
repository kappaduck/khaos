---
_layout: landing
title: Khaos
_appTitleOnly: true
_disableContribution: true
---

<div class="khaos-hero">
  <div class="khaos-chaos" aria-hidden="true"><i></i><i></i><i></i><i></i><i></i></div>
  <div class="khaos-hero-text">
    <h1>Make chaos. Khaos keeps the order.</h1>
    <p>Khaos is a .NET game engine. Write your whole game in C#, and play it on Windows, on Linux and in the browser.</p>
    <div class="khaos-actions">
      <a class="quack-btn quack-btn-primary quack-btn-lg" href="guides/getting-started.md">Make your first game</a>
      <a class="quack-btn quack-btn-secondary quack-btn-lg" href="examples/readme.md">See the examples</a>
    </div>
  </div>
  <figure>
    <img src="../assets/github/brickfall.webp" alt="A ball breaks a wall of colored bricks, and the pieces fly" width="800" height="450">
    <figcaption>Brickfall, made with Khaos. <a href="../demo/Brickfall/readme.md">Play it in your browser</a></figcaption>
  </figure>
</div>

<div class="khaos-sample">
<div>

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

</div>
<div>

<h2>This is a whole game</h2>

Kosmos, the duck, follows your mouse, and each click grows a lily pad.

![Kosmos swims between five lily pads, on a dark blue pond](images/home/pond.png)

[Install Khaos](guides/installation.md), create a game, and paste this in its `Game.cs`.

```bash
dotnet new khaos -o Pond
```

</div>
</div>

<h2>Why Khaos</h2>

<dl class="khaos-why">
  <div><dt>Your code is the project</dt><dd>There is no editor to learn. Open your usual one and write C#.</dd></div>
  <div><dt>One game, every platform</dt><dd>The same code runs on Windows, on Linux and in the browser.</dd></div>
  <div><dt>It stays smooth</dt><dd>What Khaos does in each frame allocates nothing, so .NET has nothing to clean up in the middle of a jump.</dd></div>
  <div><dt>Mistakes show while you type</dt><dd>Khaos reads your code in the editor, and explains what is wrong.</dd></div>
  <div><dt>No pointers</dt><dd>Khaos is built on SDL, and a game never has to know.</dd></div>
</dl>

<h2>Where to go</h2>

<div class="khaos-cards">
  <a href="guides/introduction.md"><strong>Guides</strong><span>From your first game to one you publish</span></a>
  <a href="examples/readme.md"><strong>Examples</strong><span>One small program for each thing, to play and to copy</span></a>
  <a href="demo/index.md"><strong>Demos</strong><span>Whole games, with their code</span></a>
  <a href="api/index.md"><strong>API</strong><span>Every class and method</span></a>
  <a href="rules/readme.md"><strong>Errors</strong><span>A message in your build, and how to fix it</span></a>
  <a href="performance/index.md"><strong>Performance</strong><span>How fast Khaos is, measured at each version</span></a>
</div>

Khaos is young. It has no sound and no text yet, and names can change until 1.0. The [roadmap](guides/roadmap.md) says what comes
next, and [About Khaos](guides/about.md) who makes it, and why a duck.

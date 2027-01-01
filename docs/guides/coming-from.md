# Coming from another engine

Most of what you know still works here. This page puts the words of your engine next to those of Khaos.

Go to [Unity](#from-unity), [Godot](#from-godot), [MonoGame](#from-monogame), [raylib](#from-raylib) or
[.NET without an engine](#from-net-without-an-engine).

## What is different for everyone

```csharp
public sealed class Lantern() : Game2D(1280, 720)
{
    private Point _place = new(640f, 360f);

    protected override void Initialize() => Background = Color.MidnightBlue;

    protected override void FixedUpdate(GameTime time)
    {
        if (Keyboard.IsDown(Scancode.Left))
            _place += new Vector2(-300f, 0f) * time.Delta;

        if (Keyboard.IsDown(Scancode.Right))
            _place += new Vector2(300f, 0f) * time.Delta;
    }

    protected override void Draw(Canvas canvas, Frame frame)
        => canvas.Fill(new Circle(_place, 50f), Color.Gold);
}
```

This is a whole game, where you move a lantern with the arrows. It shows the five things to know.

- **Your game is code.** There is no editor, no scene file and nothing to attach. A player, an enemy or a lantern is a class or a
  value that you keep in your game.
- **You draw every frame.** Nothing stays on the screen by itself. To hide something, stop drawing it.
- **The top left corner is (0, 0), and Y goes down.** Positions are in units. This game is 1280 units wide in every window, since
  Khaos scales the picture.
- **A position changes as a whole.** `_place.X += 5f` does not build. Add a `Vector2` instead, as in `_place += new Vector2(5f, 0f)`.
- **Khaos runs the loop.** You write what happens in `FixedUpdate` and `Draw`, and Khaos calls them.

Khaos is also young. It has no sound, no text and no scenes yet, and the [roadmap](roadmap.md) says when they come.

## From Unity

| In Unity | In Khaos |
| :--- | :--- |
| `MonoBehaviour` | A class of your own. Only your game derives from something, `Game2D` |
| `Start` | `Initialize` |
| `Update` and `Time.deltaTime` | `Update` and `time.Delta` |
| `FixedUpdate` | `FixedUpdate` |
| `Sprite Renderer` and `Transform` | `Sprite`, which has the image, the position, the rotation and the scale |
| `Instantiate` and `Destroy` | `new`, and a list that you add to and remove from |
| A prefab | A class |
| The order of the layers | The order in which you draw |
| The actions of the Input System | `Actions`, which you declare [in code](../examples/input/actions/readme.md) |
| `Input.GetKeyDown` | `Keyboard.WasPressed` |
| `Camera` | `Camera2D` |
| The `Assets` folder | The `assets` folder, and `Assets.Load` |

- **Y is upside down.** In Unity, adding to Y goes up. Here, it goes down, so a jump takes away from Y.
- **The game code goes in `FixedUpdate`**, including the keys that were just pressed. None is missed and none counts twice.
- **It runs 60 times per second.** Unity runs [50 by default](https://docs.unity.com/en-us/engine/6000.6/manual/physics-section/physics-overview/physics-optimization/cpu/frequency).

## From Godot

| In Godot | In Khaos |
| :--- | :--- |
| A node with a script | A class of your own |
| `_ready` | `Initialize` |
| `_process` | `Update` |
| `_physics_process` | `FixedUpdate` |
| `_input` | `OnEvent` |
| `_draw` | `Draw` |
| `Sprite2D` | `Sprite` |
| `Camera2D` | `Camera2D` |
| `add_child` and `queue_free` | A list that you add to and remove from |
| `z_index` | The order in which you draw |
| The input map | `Actions`, which you declare [in code](../examples/input/actions/readme.md) |
| `Input.is_action_just_pressed` | `Actions.Jump.WasPressed` |
| `load("res://duck.png")` | `Assets.Load(Assets.Duck)` |

- **`Draw` runs every frame.** Godot [keeps what `_draw` made](https://docs.godotengine.org/en/stable/tutorials/2d/custom_drawing_in_2d.html)
  until you call `queue_redraw`. Khaos starts from an empty picture each time.
- **Your C# runs in the browser.** In Godot 4, a project in C#
  [cannot be exported to the web](https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_web.html) for now.
- **If you write GDScript**, the ideas are the same and the words change. The
  [tour of C#](https://learn.microsoft.com/dotnet/csharp/tour-of-csharp/overview) is a good start.

## From MonoGame

You will feel at home, since a game is a class with the same methods.

| In MonoGame | In Khaos |
| :--- | :--- |
| `Game` | `Game2D` |
| `Initialize` and `LoadContent` | `Initialize` |
| `Update` | `FixedUpdate` |
| `Draw` with `SpriteBatch` | `Draw` with `canvas.Draw`. There is no `Begin` and no `End` |
| `GraphicsDevice.Clear` | `Background` |
| `Texture2D` | `Texture` |
| `Content.Load<Texture2D>("duck")` | `Assets.Load(Assets.Duck)` |
| `Keyboard.GetState()` | `Keyboard.IsDown` |
| The state of the previous frame, to see a key that was just pressed | `Keyboard.WasPressed` |
| A matrix in `SpriteBatch.Begin` | `canvas.Push(camera)` |

- **There is no content to build.** Put a PNG in `assets/`, and load it.
- **`Update` exists too, for what only changes the look.** A new MonoGame project
  [calls its own 60 times per second](https://docs.monogame.net/articles/getting_to_know/whatis/game_loop/index.html), so what you put
  there goes in `FixedUpdate`.
- **Large windows are taken care of.** You do not need a render target to keep the size of your game.

## From raylib

| In raylib | In Khaos |
| :--- | :--- |
| `InitWindow` | `Game2D(1280, 720)` |
| `while (!WindowShouldClose())` | Nothing. Khaos runs the loop |
| What you write before the loop | `Initialize` |
| What you write between the start of the loop and `BeginDrawing` | `FixedUpdate` |
| What you write between `BeginDrawing` and `EndDrawing` | `Draw` |
| `ClearBackground` | `Background` |
| `DrawCircleV` | `canvas.Fill(new Circle(place, 50f), Color.Gold)` |
| `LoadTexture` and `DrawTexture` | `Assets.Load` and `canvas.Draw` |
| `IsKeyDown` and `IsKeyPressed` | `Keyboard.IsDown` and `Keyboard.WasPressed` |
| `GetFrameTime` | `time.Delta` |
| `BeginMode2D` | `canvas.Push(camera)` |
| `UnloadTexture` and `CloseWindow` | Nothing. Khaos does it at the end |

- **The browser needs no other loop.** With raylib, a web game
  [moves its loop into a function](https://github.com/raysan5/raylib/wiki/Working-for-Web-(HTML5)). Here, the same code runs everywhere.
- **Your variables go in the class**, as fields, rather than in `main`.

## From .NET, without an engine

You know the language and the tools, and the game is the new part. `Program.cs` will look familiar.

```csharp
KhaosApplicationBuilder builder = KhaosApplication.CreateBuilder(args);

builder.Services.AddSingleton<HighScores>();

return builder.Build<Game>()
              .Run();
```

Your game then asks for what it needs in its constructor, as in any .NET application.

```csharp
public sealed class Game(HighScores scores, ILogger<Game> logger)
    : Game2D(1280, 720)
```

| In an application | In Khaos |
| :--- | :--- |
| A request, or an event of the interface | A frame. Your code runs 60 times per second, even when nobody touches anything |
| `appsettings.json` and environments | The same |
| Dependency injection | The same |
| `ILogger` | The same. In the browser, the logs are in its console |
| NuGet packages | The same. For the browser version, the package must run in WebAssembly |

- **Each step is short.** At 60 frames per second, a frame has about 16 milliseconds for everything. Load your files in `Initialize`,
  not in the middle of the game.
- **Never wait for a task with `.Result` or `.Wait()`.** The browser runs your game on one thread, and it cannot wait there.
- **Create fewer objects in `FixedUpdate` and `Draw`.** What you create there, .NET has to clean up later, and it can show as a
  small pause. Keep a list and use it again.

## Where to go next

- [Your first game](getting-started.md) makes a small game, from the first command to your browser.
- The [examples](../examples/readme.md) show one thing at a time, with code to copy.
- The [API reference](../api/index.md) has every class and method.

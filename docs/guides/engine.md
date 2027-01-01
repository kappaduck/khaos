# Talk to the system

You can ship many games and never open this page. Khaos already chooses well for each computer. It is for the day when one computer does not do what you
want, and nothing else in these guides helps.

Under Khaos, a library named [SDL](https://www.libsdl.org) opens the window, hears the gamepads and draws. You never call it. But it has a few hundred
small switches, and this page shows how to reach them.

## Turn a switch

Write its name and its value under `engine:native`, in `appsettings.json`.

```json
{
  "engine": {
    "native": {
      "SDL_VIDEO_ALLOW_SCREENSAVER": "1"
    }
  }
}
```

The screen can now go to sleep while your game runs, which is normally impossible. It is right for a game that one leaves open all day, such as an aquarium.

In the code, it is in each `Program.cs`. The file still wins over it.

```csharp
builder.ConfigureEngine(engine => engine.Native["SDL_VIDEO_ALLOW_SCREENSAVER"] = "1");
```

To try one without changing anything, write it after the command.

```bash
dotnet run --project Pond.Desktop -- --engine:native:SDL_VIDEO_ALLOW_SCREENSAVER 1
```

## Some that help a game

| Name | With `1` |
| :--- | :--- |
| `SDL_VIDEO_ALLOW_SCREENSAVER` | The screen can go to sleep during the game |
| `SDL_JOYSTICK_ALLOW_BACKGROUND_EVENTS` | The gamepads still play when another window is in front |
| `SDL_MOUSE_FOCUS_CLICKTHROUGH` | The click that brings the window to the front counts in the game too |

They are all at `0` when you say nothing. SDL has [the whole list](https://wiki.libsdl.org/SDL3/CategoryHints). The name to write is the one between quotes
on each page, which starts with `SDL_`, and not the one that starts with `SDL_HINT_`.

> [!WARNING]
> A typo in a name does nothing, and nobody tells you. Khaos only checks that it starts with `SDL_`.

## Those that belong to Khaos

A few switches already have a setting with a clearer name. Khaos stops the game and sends you there.

```text
The native setting SDL_RENDER_DRIVER comes from the setting graphics:renderDriver. Use graphics:renderDriver instead
```

| In place of | Use |
| :--- | :--- |
| `SDL_RENDER_DRIVER` | [`graphics:renderDriver`](settings.md#when-the-graphics-card-does-not-help) |
| `SDL_MAIN_CALLBACK_RATE` | [`graphics:maxFrameRate`](game-loop.md#30-60-or-144-pictures-per-second) |
| `SDL_VIDEO_DRIVER` | `engine:videoDriver`, just below |

## Choose what opens the window

`engine:videoDriver` is `auto`, and there are two reasons to change it.

### A player on Linux has a strange window

Linux has two ways to open a window, Wayland and X11. When one of them gives trouble, such as a window that stays empty or that your game
[cannot move](window.md#choose-the-screen), ask the player to try the other.

```bash
./Pond --engine:videoDriver x11
```

### A computer without a screen

The one that [builds your game](https://docs.github.com/actions) for you, on GitHub, has no screen, so no window can open. With `offscreen`, the game runs
and shows nothing.

```bash
dotnet run --project Pond.Desktop -- --engine:videoDriver offscreen
```

If an image is missing or a setting is wrong, it stops with an error there, before a player sees it. Close the game yourself after a few seconds, with
[`Exit`](game-loop.md#close-the-game), or it runs forever.

## Hear what it says

SDL speaks in the logs, and Khaos keeps only its warnings. To hear all of it, change the level of `KappaDuck.Khaos.Native`.

```bash
dotnet run --project Pond.Desktop -- --logging:logLevel:KappaDuck.Khaos.Native Debug
```

It says which graphics it tried, and why it did not take them. Copy these lines in [your question](troubleshooting.md#still-stuck), they often have the
answer.

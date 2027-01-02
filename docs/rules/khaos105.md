# KHAOS105: The game never starts

**Warning**, when `Program.cs` builds your game and does not run it.

The program ends at once, with no window and no error.

## Fix it

Add `.Run()` at the end, and `return` at the start. Put the cursor on the line, press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor does it for you.

```csharp
return KhaosApplication.CreateBuilder(args).Build<PondGame>().Run();
```

## What you see

```csharp
KhaosApplication.CreateBuilder(args).Build<PondGame>();
```

```text
warning KHAOS105: 'Build' only prepares the game, and nothing runs it; add '.Run()'
```

## Why

`Build` prepares your game. `Run` opens the window and plays it until the end, then gives a number that says whether all went well. `return` passes it on
to your computer.

[What starts your game](../guides/startup.md) goes through the whole file.

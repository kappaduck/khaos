# KHAOS105: an application is built and never run

| Item     | Value          |
| :------- | :------------- |
| Category | Hosting        |
| Severity | Warning        |
| Where    | Your game code |

## Cause

`Build` is called, and nothing keeps or runs the application that it gives.

## Why

`Build` prepares your game. `Run` opens the window and plays it until it ends. Without `Run`, the program ends at once, with no window and no
error.

## Reported

```csharp
KhaosApplication.CreateBuilder(args).Build<PondGame>();
//                                   ~~~~~~~~~~~~~~~ KHAOS105: 'Build' only prepares the game, and nothing runs it; add '.Run()'
```

## Fix

Run it, and return what it gives, the exit code of your program. A quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) does it for
you:

```csharp
return KhaosApplication.CreateBuilder(args).Build<PondGame>().Run();
```

## Suppressing

There is no reason to. When a test only builds the game, keep the application in a variable.

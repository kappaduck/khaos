# KHAOS001: No browser version for this .NET

**Error**, when you build for the browser.

Your game asks for a version of .NET that your Khaos does not know yet. It usually happens when a new .NET is out, and your Khaos is older than it.

## Fix it

Update Khaos, in `Directory.Packages.props`. [NuGet](https://www.nuget.org/packages/KappaDuck.Khaos) has the number of the last one.

```xml
<KhaosVersion>0.1.0</KhaosVersion>
```

If the last one does not know this .NET either, go back to the one before, in `Directory.Build.props`.

```xml
<TargetFramework>net11.0</TargetFramework>
```

## What you see

```text
error KHAOS001: This version of Khaos has no browser version for net12.0. Update Khaos, or target an older .NET.
```

## Why

Under Khaos, a library named SDL opens the window and draws. In the browser, it becomes a single file with .NET and your game. They must be prepared with the same tools, so Khaos brings one SDL for each version of .NET, and
cannot have one for a .NET that came after it.

On Windows and Linux, SDL is a file of its own, and any version of .NET can use it. Your game may build there, and not for the browser.

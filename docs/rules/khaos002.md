# KHAOS002: The browser tools and Khaos do not match

**Error**, when you build for the browser.

The tools on your computer and your Khaos come from two different releases. It usually happens after an update of only one of them.

## Fix it

Update the tools first. It is the most common reason.

```bash
dotnet workload update
```

If the message is still there, update Khaos too, in `Directory.Packages.props`. [NuGet](https://www.nuget.org/packages/KappaDuck.Khaos) has the number of the
last one.

```xml
<KhaosVersion>0.1.0</KhaosVersion>
```

## What you see

```text
error KHAOS002: The browser tools of this computer and Khaos come from two different releases (Emscripten 6.0.3 and 6.0.1). Run 'dotnet workload update', or update Khaos.
```

Emscripten is the tool that prepares a game for the browser. Here, your computer has 6.0.3, and Khaos used 6.0.1.

## Why

Under Khaos, a library named SDL opens the window and draws. In the browser, it becomes a single file with .NET and your game. All of it must be prepared with the same Emscripten. Otherwise, the build stops much later,
with a long message that says nothing about the reason. So Khaos looks first.

## Try anyway

When only the last number differs, it may work. Add this to `Pond.Web.csproj`.

```xml
<PropertyGroup>
  <KhaosSkipEmscriptenCheck>true</KhaosSkipEmscriptenCheck>
</PropertyGroup>
```

If the build fails, or if the game does something strange in the browser, remove it and update.

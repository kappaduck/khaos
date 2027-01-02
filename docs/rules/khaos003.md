# KHAOS003: The browser tools are not installed

**Error**, when you build for the browser.

.NET needs the `wasm-tools` to make a game for the browser, and they are not on your computer. It also happens after an update of .NET, since a new one comes
without them.

## Fix it

```bash
dotnet workload install wasm-tools
```

On Linux, add `sudo` in front of it when .NET is in a folder of the system, such as `/usr`. Then build again.

If the message is still there, look for `WasmNativeWorkload` in your project. When it is `false`, remove that line.

## What you see

```text
error KHAOS003: The browser tools for net11.0 are not installed. Run 'dotnet workload install wasm-tools', then build again.
```

Sometimes .NET speaks before Khaos, with `NETSDK1147`. The fix is the same.

## Why

In the browser, .NET, your game and the libraries under Khaos become a single file, and only these tools can make it. Without them, .NET would still build a page.
It would load, then stop as soon as the game starts. So Khaos stops the build, with the command to run.

To make a game for Windows and Linux only, you do not need them.

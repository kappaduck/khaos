# Install

You install these once. After that, one command creates a game.

You need a computer with Windows 11 or Linux, in 64 bits.

## 1. An editor for C#

If you already have one that you like, keep it. Otherwise, take one of these. They are all free to make a game at home.

| Editor | Runs on | Good to know |
| :--- | :--- | :--- |
| [Visual Studio](https://visualstudio.microsoft.com/) | Windows | The Community edition is free. Take version 18.12 or newer, with the **.NET desktop development** workload |
| [Rider](https://www.jetbrains.com/rider/) | Windows, Linux | Free when you do not earn money with your game |
| [Visual Studio Code](https://code.visualstudio.com/) | Windows, Linux | Add the [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) extension |

## 2. The .NET 11 SDK

.NET is what runs C#, and its SDK is what turns your code into a game. Download the
[.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) and install it.

Then open a terminal, the window where you type commands. On Windows, search for **Terminal** in the Start menu. Write this line
and press <kbd>Enter</kbd>.

```bash
dotnet --version
```

A number that starts with `11` means that you are ready.

## 3. The Khaos template

```bash
dotnet new install KappaDuck.Khaos.Templates
```

A template is a model for new projects. This one makes a game that already runs, so you never start from an empty page. You use it from the
terminal, or from the **Create a new project** window of Visual Studio.

## 4. The tools for the browser

```bash
dotnet workload install wasm-tools
```

.NET needs them to build the browser version of your game. You can skip this step for now, and come back to it when you want to
play in your browser.

> [!NOTE]
> On Linux, add `sudo` in front of this command when .NET is in a folder of the system, such as `/usr`.

That is everything. Go and make [your first game](getting-started.md).

## When something does not work

**The terminal does not find `dotnet`.** Close it and open a new one. A terminal only sees what was installed before it opened.

**`No templates or subcommands found matching: 'khaos'`.** The template is not installed. Do step 3 again, and look for an error
in what it prints.

**An error starts with `KHAOS`.** It has [a page](../rules/readme.md) that says what happened and how to fix it.

**Something else.** [When something goes wrong](troubleshooting.md) has the answer to the most common problems.

## Keep them up to date

Run the same command as in step 3 to get the newest template. Your next game uses it, and the games you already have do not
change. [What is in the project](project-structure.md#update-khaos) says how to update them.

When you update the .NET SDK, update the tools for the browser too.

```bash
dotnet workload update
```

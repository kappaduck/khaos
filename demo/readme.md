# Demo

Whole games made with Khaos, to show what it can do. Each one has its own genre and shows features that no other demo
shows. They have the shape that `dotnet new khaos` creates.

```text
demo/<Name>/
├─ <Name>/            the game: code, configuration, assets/
├─ <Name>.Desktop/    the desktop app: Program.cs and a reference to the game
└─ <Name>.Web/        the browser app: the same, on Microsoft.NET.Sdk.WebAssembly
```

| Demo                             | Shows                                                                                      |
| :------------------------------- | :----------------------------------------------------------------------------------------- |
| [Brickfall](Brickfall/readme.md) | Shapes, input actions, the clock that freezes and slows down, a camera that shakes, rumble |

To run a demo on the desktop, then in the browser:

```bash
dotnet run --project demo/<Name>/<Name>.Desktop
dotnet run --project demo/<Name>/<Name>.Web
```

They have their own solution, `demo/demo.slnx`, with the engine beside them. Open it to work on a demo, or build them all:

```bash
dotnet build demo/demo.slnx
```

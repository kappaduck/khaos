# Demos

Whole games made with Khaos, where an example shows one feature. Their page on the site is `docs/demo/index.md`, and the
readme of each demo is its own page there.

```text
demo/<Name>/
├─ <Name>/            the game: code, configuration, assets/
├─ <Name>.Desktop/    the desktop app: Program.cs and a reference to the game
├─ <Name>.Web/        the browser app: the same, on Microsoft.NET.Sdk.WebAssembly
└─ readme.md          the game on its page, how to play, what to look at in the code
```

They have the shape that `dotnet new khaos` creates, and build against `src/` directly.

```bash
dotnet run --project demo/<Name>/<Name>.Desktop
dotnet run --project demo/<Name>/<Name>.Web
```

`demo/demo.slnx` is the solution of the demos, with the engine beside them. `khaos.slnx` does not hold them, so building
the engine never builds them. After a change to the public API, build them yourself. A pull request does it too.

```bash
dotnet build demo/demo.slnx
```

## Adding a demo

A demo joins the others when it has a genre and features that none of them shows. Otherwise, improve one that exists.

1. Create it under `demo/<Name>/`, in the shape above, and add its projects to `demo/demo.slnx`.
2. Write its `readme.md`, with the iframe on `/demo/<Name>/play/`. A player reads it first, so the game and how to play it come
   before the code. Then say what makes this game feel good, how it is cut, and three things to change. `Brickfall` is the model.
3. Use the whole address of a page or a file, since GitHub shows this readme too.
4. Add it to `docs/demo/index.md`, with a clip, and to `docs/demo/toc.yml`.

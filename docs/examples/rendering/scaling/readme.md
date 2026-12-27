# Scaling

A harbor drawn for 320 × 180, shown in a window three times larger. Resize the window or go fullscreen, and the
picture keeps its proportions.

<iframe src="/examples/rendering/scaling/play/" title="Scaling, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

What to look at: the size in the constructor, `Game2D(320, 180)`, is the size of the game, and every number in
`Draw` is counted in it. The moon is at (262, 38) at any size of the window, and the gold outline is `Bounds`, the
rectangle of the whole game. The first lines only choose how large the window opens, 960 × 540, and let the player
resize it.

On your computer, drag the window to a shape that is not 16:9: black bars fill what the game does not cover, and
the gold outline shows where the game ends. Then try the other ways to fit the game:

```bash
dotnet docs/examples/rendering/scaling/scaling.cs --graphics:scaling integerScale
dotnet docs/examples/rendering/scaling/scaling.cs --graphics:scaling overscan
dotnet docs/examples/rendering/scaling/scaling.cs --graphics:scaling stretch
```

See [Scaling to any window](../../../guides/scaling.md) for what each one does.

[!code-csharp[](scaling.cs)]

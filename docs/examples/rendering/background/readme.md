# The background

The smallest Khaos program: a window with a circle, on a background whose color changes a little every frame.

<iframe src="/examples/rendering/background/play/" title="The background, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

What to look at: the whole game is one class. Every frame, Khaos calls `Update` with the time since the start, which
sets `Background` to a color between teal and crimson. Khaos fills the game with it, then calls `Draw`, which puts a
circle on top. There is no loop to write: see [How a game runs](../../../guides/game-loop.md). The `#:property Product` line
names the game, and Khaos shows that name in the title bar since the game gives no title of its own.

[!code-csharp[](background.cs)]

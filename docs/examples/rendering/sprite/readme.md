# A sprite

An image loaded from the game's assets, drawn in the middle of the screen, rocking from side to side and changing
color.

<iframe src="/examples/rendering/sprite/play/" title="A sprite, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

What to look at: the image is loaded once, in `Initialize`, with `Assets.Load` and the same path on every
platform. `PixelArt` keeps its pixels sharp once it is drawn larger. The `Sprite` keeps it with a position, an origin
in its middle so it turns around its center, and a scale of three. Every frame, `Update` only changes the rotation and
the color, and `Draw` draws the sprite in one line.
Khaos releases the image when the game exits. See [Images and sprites](../../../guides/sprites.md).

[!code-csharp[](sprite.cs)]

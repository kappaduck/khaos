# Show an image

On this page, Kosmos swims across the pond. You load an image, move it, flip it and animate it.

![Kosmos the duck swims to the right, then turns around](../images/guides/swim.webp)

## Put an image in your game

Save this picture in the `assets` folder of your game, under the name `kosmos-swim.png`. It is shown larger here.

<p><img src="../images/guides/kosmos-swim.png" alt="Four small pictures of Kosmos, side by side" width="256" height="64" style="image-rendering: pixelated; margin-left: 0"></p>

Build your game once, and the image has a name in your code, `Assets.KosmosSwim`. [Your files](assets.md) says more about these
names.

Load it in `Initialize`, and draw it.

```csharp
public sealed class Game() : Game2D(960, 540)
{
    private Texture _image;

    protected override void Initialize() => _image = Assets.Load(Assets.KosmosSwim);

    protected override void Draw(Canvas canvas, Frame frame)
        => canvas.Draw(_image, new Point(100f, 100f));
}
```

What you load is a `Texture`, an image that is ready to be drawn. One pixel of the image takes one unit of your game, and the point is
where its top left corner goes.

Load each image once, in `Initialize`. When two enemies load the same one, they share it. You never have to free it, since Khaos does
it when the game closes.

## Keep it as a sprite

A player has a place, turns and changes size. For this, make a `Sprite` from the image, and keep it in a field instead of the image.

```csharp
private Sprite _kosmos;
```

```csharp
// In Initialize
Texture sheet = Assets.Load(Assets.KosmosSwim);

_kosmos = new Sprite(sheet, Bounds.Center)
{
    Origin = new Point(32f, 8f),
    Scale = new Vector2(8f, 8f)
};
```

It has the `Position`, the `Rotation`, the `Scale` and the `Origin` of [every shape](drawing.md#keep-a-shape-and-make-it-move), and three
properties of its own.

| Property | What it is | When you say nothing |
| :--- | :--- | :--- |
| `Texture` | The image | The one you gave |
| `Region` | The part of the image to show | The whole image |
| `Color` | The color to tint it with | White, which changes nothing |

> [!TIP]
> Put the `Origin` in the middle of the image. The sprite then turns around its middle, and its `Position` is where its middle is.

## Keep the pixels sharp

The picture is tiny, 16 pixels high, and you draw it 8 times larger. Khaos blends the pixels when it makes an image larger, which is
right for a photo and blurry for pixel art. Say that this one is pixel art.

```csharp
// In Initialize, after the load
sheet.PixelArt = true;
```

When all of your images are pixel art, say it once in `appsettings.json`.

```json
{
  "graphics": {
    "pixelArt": true
  }
}
```

## Animate it

The image holds four pictures, side by side, and each one is 16 by 16. This is a *sprite sheet*. Show one picture at a time with
`Region`, and change it 6 times per second.

```csharp
protected override void Update(GameTime time)
{
    int picture = (int)(time.Total * 6.0) % 4;
    _kosmos.Region = new RectI(picture * 16, 0, 16, 16);
}
```

`picture` goes 0, 1, 2, 3, then 0 again. The region starts at 0, 16, 32 or 48 in the image, and is always 16 wide and 16 high. These
numbers are pixels of the image, not units of the game.

The sprite now has the size of one picture, and its middle has moved. Change its `Origin` to `new Point(8f, 8f)`.

## Turn around

Kosmos looks to the right. To look to the left, flip the image with a negative scale.

```csharp
if (Keyboard.IsDown(Scancode.Left))
{
    _kosmos.Position += new Vector2(-300f, 0f) * time.Delta;
    _kosmos.Scale = new Vector2(-8f, 8f);
}
```

The `Origin` is in the middle, so the duck turns around in place.

## Change its color

`Color` tints the image, and a color that you can see through makes a ghost.

```csharp
_kosmos.Color = Color.White.WithOpacity(0.5f);   // a ghost
_kosmos.Color = Color.Yellow;                    // a green duck
_kosmos.Color = Color.White;                     // back to normal
```

A tint is like colored glass in front of the image. White becomes the color of the glass, and the other colors get darker. Kosmos is teal,
so a red tint makes it almost black. Draw an image in white when you want to give it any color.

## The whole game

<details>
<summary>The whole <code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(960, 540)
{
    private Sprite _kosmos;

    protected override void Initialize()
    {
        Background = Color.SteelBlue;

        Texture sheet = Assets.Load(Assets.KosmosSwim);
        sheet.PixelArt = true;

        _kosmos = new Sprite(sheet, Bounds.Center, new RectI(0, 0, 16, 16))
        {
            Origin = new Point(8f, 8f),
            Scale = new Vector2(8f, 8f)
        };
    }

    protected override void FixedUpdate(GameTime time)
    {
        if (Keyboard.IsDown(Scancode.Left))
        {
            _kosmos.Position += new Vector2(-300f, 0f) * time.Delta;
            _kosmos.Scale = new Vector2(-8f, 8f);
        }

        if (Keyboard.IsDown(Scancode.Right))
        {
            _kosmos.Position += new Vector2(300f, 0f) * time.Delta;
            _kosmos.Scale = new Vector2(8f, 8f);
        }
    }

    protected override void Update(GameTime time)
    {
        int picture = (int)(time.Total * 6.0) % 4;
        _kosmos.Region = new RectI(picture * 16, 0, 16, 16);
    }

    protected override void Draw(Canvas canvas, Frame frame) => canvas.Draw(_kosmos);
}
```

</details>

## Draw without a sprite

For a background or an icon that does not move, `canvas.Draw` is enough.

| You write | It draws |
| :--- | :--- |
| `canvas.Draw(image)` | The image in the top left corner |
| `canvas.Draw(image, place)` | The image at a place |
| `canvas.Draw(image, rectangle)` | The image, stretched to fill a rectangle |
| `canvas.Draw(image, region, rectangle)` | A part of the image, stretched to fill a rectangle |

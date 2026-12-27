// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="The background"

return KhaosApplication.CreateBuilder(args)
                       .Build<Sunset>()
                       .Run();

internal sealed class Sunset() : Game2D(960, 540)
{
    protected override void OnEvent(in Event e)
    {
        if (e is KeyPressed { Code: Scancode.Escape })
            Exit();
    }

    protected override void Update(in GameTime time)
    {
        float amount = (float)(0.5 + (0.5 * Math.Sin(time.Total * Math.PI)));
        Background = Color.Lerp(Color.Teal, Color.Crimson, amount);
    }

    protected override void Draw(Canvas canvas, in Frame frame) => canvas.Fill(new Circle(Bounds.Center, 60f), Color.White);
}

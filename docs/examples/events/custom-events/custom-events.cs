// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Custom events"

return KhaosApplication.CreateBuilder(args)
                       .Build<Levels>()
                       .Run();

internal readonly record struct LoadingFinished(int Levels);

internal readonly record struct LevelFinished(int Level);

[CustomEvents(typeof(LoadingFinished), typeof(LevelFinished))]
internal readonly partial struct GameEvents;

internal sealed class Levels() : Game2D(960, 540)
{
    private static readonly Color[] _levels = [Color.Teal, Color.Gold, Color.Crimson];

    private int _level;
    private int _levelCount;

    protected override void Initialize() => _ = Task.Run(LoadLevelsAsync);

    protected override void OnEvent(in Event e)
    {
        switch (e)
        {
            case CustomEvent { GameEvents: LoadingFinished loaded }:
                _levelCount = loaded.Levels;
                break;

            case CustomEvent { GameEvents: LevelFinished finished }:
                _level = (finished.Level + 1) % _levelCount;
                break;

            case KeyPressed { Code: Scancode.Space } when _levelCount > 0:
                _ = EventQueue.TryPush(new LevelFinished(_level));
                break;

            case KeyPressed { Code: Scancode.Escape }:
                Exit();
                break;
        }
    }

    protected override void Update(in GameTime time)
    {
        float amount = (float)(0.5 + (0.5 * Math.Sin(time.Total * Math.PI * 2)));
        Background = _levelCount == 0 ? Color.Lerp(Color.DimGray, Color.Silver, amount) : _levels[_level];
    }

    protected override void Draw(Canvas canvas, in Frame frame)
    {
        for (int i = 0; i < _levelCount; i++)
            canvas.Fill(new Circle(new Point(420f + (60f * i), 270f), i == _level ? 20f : 10f), Color.White);
    }

    private static async Task LoadLevelsAsync()
    {
        await Task.Delay(TimeSpan.FromSeconds(2));
        _ = EventQueue.TryPush(new LoadingFinished(_levels.Length));
    }
}

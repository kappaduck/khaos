// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;

namespace KappaDuck.Khaos.Tests.Fixtures;

internal sealed class AsyncDisposableGame : Game2D, IAsyncDisposable
{
    public AsyncDisposableGame(Action<AsyncDisposableGame> created) : base(320, 180) => created(this);

    internal bool Disposed { get; private set; }

    public ValueTask DisposeAsync()
    {
        Disposed = true;
        return ValueTask.CompletedTask;
    }

    protected internal override void Draw(Canvas canvas, in Frame frame) => Exit();
}

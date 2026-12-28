// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class GameThreadTests
{
    [Test]
    public async Task ThrowIfNotCurrentShouldPassBeforeTheGameStarts()
    {
        await Assert.That(GameThread.ThrowIfNotCurrent)
                    .ThrowsNothing();
    }

    [Test]
    public async Task ThrowIfNotCurrentShouldPassOnTheGameThread()
    {
        await Assert.That(OnGameThread)
                    .ThrowsNothing();

        static void OnGameThread()
        {
            GameThread.Enter();

            try
            {
                GameThread.ThrowIfNotCurrent();
            }
            finally
            {
                GameThread.Leave();
            }
        }
    }

    [Test]
    public async Task ThrowIfNotCurrentShouldThrowOnAnotherThread()
    {
        await Assert.That(static () => OtherThread.Call(GameThread.ThrowIfNotCurrent))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("Khaos runs the game on one thread. Call this from the methods of your game, such as Initialize, Update or Draw, not from Task.Run or after an await that left the game's thread.");
    }
}

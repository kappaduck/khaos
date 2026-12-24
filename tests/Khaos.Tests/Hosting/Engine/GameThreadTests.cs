// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class GameThreadTests
{
    [Test]
    public async Task ThrowIfElsewhereShouldPassBeforeTheGameStarts()
    {
        await Assert.That(GameThread.ThrowIfElsewhere).ThrowsNothing();
    }

    [Test]
    public async Task ThrowIfElsewhereShouldPassOnTheGameThread()
    {
        await Assert.That(OnTheGameThread).ThrowsNothing();

        static void OnTheGameThread()
        {
            GameThread.Enter();

            try
            {
                GameThread.ThrowIfElsewhere();
            }
            finally
            {
                GameThread.Leave();
            }
        }
    }

    [Test]
    public async Task ThrowIfElsewhereShouldThrowOnAnotherThread()
    {
        await Assert.That(static () => OtherThread.Call(GameThread.ThrowIfElsewhere))
                    .Throws<InvalidOperationException>()
                    .WithMessage("Khaos runs the game on one thread. Call this from the methods of your game, such as Initialize, Update or Draw, not from Task.Run or after an await that left the game's thread.");
    }

    [Test]
    public async Task IsCheckedShouldBeTrueWhenTheGameSetsNoSwitch()
    {
        await GameThread.IsChecked.Should().BeTrue();
    }
}

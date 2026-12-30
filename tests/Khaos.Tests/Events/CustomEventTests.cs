// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Interop.SDL.Primitives;

namespace KappaDuck.Khaos.Tests.Events;

[NotInParallel(Sequential.Engine)]
internal sealed class CustomEventTests
{
    [Test]
    public async Task IsShouldReturnFalseForAnotherPayloadType()
    {
        CustomEvent e = Waiting(new CoinCollected(5));

        bool matched = e.Is<DoorOpened>();

        await matched.Should().BeFalse();
    }

    [Test]
    public async Task IsShouldReturnTrueForThePayloadTypeItCarries()
    {
        CustomEvent e = Waiting(new CoinCollected(5));

        bool matched = e.Is<CoinCollected>();

        await matched.Should().BeTrue();
    }

    [Test]
    public async Task TryGetShouldGiveThePayloadItCarries()
    {
        CustomEvent e = Waiting(new BossDefeated(7));

        _ = e.TryGet(out BossDefeated payload);

        await payload.Should().BeEqualTo(new BossDefeated(7));
    }

    [Test]
    public async Task TryGetShouldReturnFalseForAnotherPayloadType()
    {
        CustomEvent e = Waiting(new BossDefeated(7));

        bool read = e.TryGet(out CoinCollected _);

        await read.Should().BeFalse();
    }

    [Test]
    public async Task TryGetShouldReturnFalseForAnEventKeptAfterOnEvent()
    {
        Mock<Game2D> game = Game2D.Mock(1280, 720);
        CustomEvent kept = default;

        game.OnEvent(Any()).Callback(received => kept = received.TryGetValue(out CustomEvent e) ? e : default);

        using RunningLoop loop = TestEngine.Start(game);

        _ = EventQueue.TryPush(new ChestOpened(1));
        _ = SDLEvents.DispatchCustomEvents(loop);

        bool read = kept.TryGet(out ChestOpened _);

        await read.Should().BeFalse();
    }

    [Test]
    public async Task TryGetShouldReturnFalseForTheDefaultEvent()
    {
        CustomEvent e = default;

        bool read = e.TryGet(out CoinCollected _);

        await read.Should().BeFalse();
    }

    [Test]
    public async Task IsShouldReturnFalseForTheDefaultEvent()
    {
        CustomEvent e = default;

        bool carries = e.Is<CoinCollected>();

        await carries.Should().BeFalse();
    }

    [Test]
    public async Task ToStringShouldGiveThePayloadItCarries()
    {
        CustomEvent e = Waiting(new CoinCollected(5));

        string text = e.ToString();

        await text.Should().BeEqualTo("CoinCollected { Value = 5 }");
    }

    [Test]
    public async Task ToStringShouldGiveAnEmptyCustomEventOnceThePayloadIsReleased()
    {
        CustomEvent e = Waiting(new CoinCollected(5));
        e.Release();

        string text = e.ToString();

        await text.Should().BeEqualTo("CustomEvent { }");
    }

    [Test]
    public async Task ReleaseShouldDoNothingForTheDefaultEvent()
    {
        CustomEvent e = default;

        await Assert.That(e.Release)
                    .ThrowsNothing();
    }

    [Test]
    public async Task ToStringShouldGiveAnEmptyCustomEventForTheDefaultEvent()
    {
        CustomEvent e = default;

        string text = e.ToString();

        await text.Should().BeEqualTo("CustomEvent { }");
    }

    private static CustomEvent Waiting<T>(T payload) where T : struct
    {
        CustomEventSlots<T> slots = CustomEventSlots<T>.GetOrRegister();
        _ = slots.TryAdd(in payload, out int code);

        SDL_UserEvent native = new(slots.Type, code);
        return new CustomEvent(in native);
    }

    private readonly record struct BossDefeated(int Level);

    private readonly record struct ChestOpened(int Gold);

    private readonly record struct CoinCollected(int Value);

    private readonly record struct DoorOpened(int Room);
}

// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Interop.SDL.Primitives;

namespace KappaDuck.Khaos.Tests.Events.Internals;

internal sealed class CustomEventSlotsTests
{
    private const SDL_EventType Type = SDL_EventType.User;

    [Test]
    public async Task ReleaseAllShouldFreeEverySlot()
    {
        CustomEventSlots<Score> slots = new(Type, 2);
        _ = slots.TryAdd(new Score(1), out _);
        _ = slots.TryAdd(new Score(2), out _);

        slots.ReleaseAll();

        await slots.TryAdd(new Score(3), out _).Should().BeTrue();
    }

    [Test]
    public async Task ReleaseShouldFreeTheSlot()
    {
        CustomEventSlots<Score> slots = new(Type, 1);
        _ = slots.TryAdd(new Score(1), out int code);

        slots.Release(code);

        await slots.TryAdd(new Score(2), out _).Should().BeTrue();
    }

    [Test]
    public async Task ReleaseShouldIgnoreTheCodeOfAnEarlierUse()
    {
        CustomEventSlots<Score> slots = new(Type, 1);
        _ = slots.TryAdd(new Score(1), out int earlier);
        slots.Release(earlier);
        _ = slots.TryAdd(new Score(2), out int current);

        slots.Release(earlier);

        await slots.TryRead(current, out _).Should().BeTrue();
    }

    [Test]
    public async Task TryAddShouldReturnFalseWhenEverySlotIsTaken()
    {
        CustomEventSlots<Score> slots = new(Type, 1);
        _ = slots.TryAdd(new Score(1), out _);

        bool added = slots.TryAdd(new Score(2), out _);

        await added.Should().BeFalse();
    }

    [Test]
    public async Task TryReadShouldGiveThePayloadItWasGiven()
    {
        CustomEventSlots<Score> slots = new(Type, 4);
        _ = slots.TryAdd(new Score(42), out int code);

        _ = slots.TryRead(code, out Score payload);

        await payload.Should().BeEqualTo(new Score(42));
    }

    [Test]
    public async Task TryReadShouldReturnFalseForACodeOutsideTheSlots()
    {
        CustomEventSlots<Score> slots = new(Type, 1);

        bool read = slots.TryRead(5, out _);

        await read.Should().BeFalse();
    }

    [Test]
    public async Task TryReadShouldReturnFalseForTheCodeOfAnEarlierUse()
    {
        CustomEventSlots<Score> slots = new(Type, 1);
        _ = slots.TryAdd(new Score(1), out int earlier);
        slots.Release(earlier);
        _ = slots.TryAdd(new Score(2), out _);

        bool read = slots.TryRead(earlier, out _);

        await read.Should().BeFalse();
    }

    [Test]
    public async Task TryReadShouldReturnFalseOnceTheSlotIsReleased()
    {
        CustomEventSlots<Score> slots = new(Type, 1);
        _ = slots.TryAdd(new Score(1), out int code);
        slots.Release(code);

        bool read = slots.TryRead(code, out _);

        await read.Should().BeFalse();
    }

    [Test]
    public async Task GetOrRegisterShouldGiveTheSameSlotsEveryTime()
    {
        CustomEventSlots<Acorn> first = CustomEventSlots<Acorn>.GetOrRegister();

        CustomEventSlots<Acorn> second = CustomEventSlots<Acorn>.GetOrRegister();

        await second.Should().BeSameReferenceAs(first);
    }

    [Test]
    public async Task GetOrRegisterShouldGiveSixteenSlotsByDefault()
    {
        CustomEventSlots<Pinecone> slots = CustomEventSlots<Pinecone>.GetOrRegister();

        await slots.Capacity.Should().BeEqualTo(16);
    }

    [Test]
    public async Task TryGetOwnerShouldGiveTheSlotsOfItsType()
    {
        CustomEventSlots<Mushroom> registered = CustomEventSlots<Mushroom>.GetOrRegister();

        _ = CustomEventSlots<Mushroom>.TryGetOwner(registered.Type, out CustomEventSlots<Mushroom>? owner);

        await owner.Should().BeSameReferenceAs(registered);
    }

    [Test]
    public async Task TryGetOwnerShouldReturnFalseForTheTypeOfAnotherPayload()
    {
        _ = CustomEventSlots<Feather>.GetOrRegister();
        CustomEventSlots<Pebble> other = CustomEventSlots<Pebble>.GetOrRegister();

        bool owned = CustomEventSlots<Feather>.TryGetOwner(other.Type, out _);

        await owned.Should().BeFalse();
    }

    [Test]
    public async Task TryGetOwnerShouldReturnFalseBeforeTheFirstPush()
    {
        bool owned = CustomEventSlots<Twig>.TryGetOwner(Type, out _);

        await owned.Should().BeFalse();
    }

    private readonly record struct Acorn(int Size);

    private readonly record struct Feather(int Length);

    private readonly record struct Mushroom(int Spots);

    private readonly record struct Pebble(int Weight);

    private readonly record struct Pinecone(int Scales);

    private readonly record struct Score(int Points);

    private readonly record struct Twig(int Length);
}

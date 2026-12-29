// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Interop.SDL.Marshalling;
using KappaDuck.Khaos.Tests.Helpers.Assertions;
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Interop.SDL.Marshalling;

internal sealed class OwnedBufferTests
{
    [Test]
    public async Task LengthShouldBeTheLengthItWasGiven()
    {
        int* memory = SDLMemory.Copy([7, 8, 9]);
        using OwnedBuffer<int> buffer = unsafe (new OwnedBuffer<int>(memory, 3));

        await buffer.Length.Should().BeEqualTo(3);
    }

    [Test]
    public async Task LengthShouldBe0WhenThePointerIsNull()
    {
        using OwnedBuffer<int> buffer = unsafe (new OwnedBuffer<int>(null, 5));

        await buffer.Length.Should().BeZero();
    }

    [Test]
    public async Task SpanShouldExposeTheNativeElements()
    {
        int[] expected = [1, 2, 3, 4, 5];
        int* native = SDLMemory.Copy(expected);

        using OwnedBuffer<int> buffer = unsafe (new OwnedBuffer<int>(native, expected.Length));

        int[] values = buffer.Span.ToArray();

        await values.Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task SpanShouldBeEmptyWhenTheNativeArrayIsEmpty()
    {
        int* memory = SDLMemory.Copy<int>([]);
        using OwnedBuffer<int> buffer = unsafe (new OwnedBuffer<int>(memory, 0));

        await buffer.Span.IsEmpty.Should().BeTrue();
    }

    [Test]
    public async Task SpanShouldBeEmptyWhenThePointerIsNullWhateverTheLength()
    {
        using OwnedBuffer<int> buffer = unsafe (new OwnedBuffer<int>(null, 5));

        await buffer.Span.IsEmpty.Should().BeTrue();
    }

    [Test]
    public async Task IndexerShouldReadTheElementAtThatIndex()
    {
        int* native = SDLMemory.Copy([7, 8, 9]);
        using OwnedBuffer<int> buffer = unsafe (new OwnedBuffer<int>(native, 3));

        int value = buffer[1];

        await value.Should().BeEqualTo(8);
    }

    [Test]
    public async Task IndexerShouldRejectAnIndexPastTheEnd()
    {
        await Assert.That(static () =>
        {
            int* native = SDLMemory.Copy([7, 8, 9]);
            using OwnedBuffer<int> buffer = unsafe (new OwnedBuffer<int>(native, 3));

            _ = buffer[3];
        }).ThrowsExactly<IndexOutOfRangeException>();
    }

    [Test]
    public async Task GetEnumeratorShouldVisitEveryElementInOrder()
    {
        int[] expected = [7, 8, 9];
        int* native = SDLMemory.Copy(expected);

        using OwnedBuffer<int> buffer = unsafe (new OwnedBuffer<int>(native, expected.Length));

        List<int> visited = [];

        foreach (int value in buffer)
            visited.Add(value);

        await visited.Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task DisposeShouldFreeTheNativeElements()
    {
        using SDLAllocationScope allocations = SDLAllocations.Track();

        int* native = SDLMemory.Copy([7, 8, 9]);
        OwnedBuffer<int> buffer = unsafe (new OwnedBuffer<int>(native, 3));

        buffer.Dispose();

        await allocations.Should().BeFreed();
    }

    [Test]
    public async Task ConstructorShouldRejectANegativeLength()
    {
        await Assert.That(static () =>
        {
            int* native = SDLMemory.Copy([1, 2, 3]);
            using OwnedBuffer<int> buffer = unsafe (new OwnedBuffer<int>(native, -1));
        }).ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task ConstructorShouldFreeThePointerItRejects()
    {
        using SDLAllocationScope allocations = SDLAllocations.Track();

        await Assert.That(static () =>
        {
            int* native = SDLMemory.Copy([1, 2, 3]);
            using OwnedBuffer<int> buffer = unsafe (new OwnedBuffer<int>(native, -1));
        }).ThrowsExactly<ArgumentOutOfRangeException>();

        await allocations.Should().BeFreed();
    }

    [Test]
    public async Task ConstructorShouldRejectANegativeLengthWhenThePointerIsNull()
    {
        await Assert.That(static () =>
        {
            using OwnedBuffer<int> buffer = unsafe (new OwnedBuffer<int>(null, -1));
        }).ThrowsExactly<ArgumentOutOfRangeException>();
    }
}

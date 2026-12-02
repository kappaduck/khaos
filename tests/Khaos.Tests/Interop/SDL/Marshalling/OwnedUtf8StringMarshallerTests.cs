// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Marshalling;
using KappaDuck.Khaos.Tests.Helpers.Assertions;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace KappaDuck.Khaos.Tests.Interop.SDL.Marshalling;

internal sealed partial class OwnedUtf8StringMarshallerTests
{
    [Test]
    public async Task ConvertToManagedShouldDecodeAStringThatSDLAllocated()
    {
        byte* bytes = SDLMemory.Copy("Khaos é\0"u8);

        string? text = unsafe (OwnedUtf8StringMarshaller.ConvertToManaged(bytes));
        unsafe
        {
            OwnedUtf8StringMarshaller.Free(bytes);
        }

        await text.Should().BeEqualTo("Khaos é");
    }

    [Test]
    public async Task ConvertToManagedShouldReturnNullWhenThePointerIsNull()
    {
        string? text = unsafe (OwnedUtf8StringMarshaller.ConvertToManaged(null));

        await text.Should().BeNull();
    }

    [Test]
    public async Task ConvertToManagedShouldDecodeAStringThatSDLDuplicated()
    {
        string? text = Duplicate("Khaos é");

        await text.Should().BeEqualTo("Khaos é");
    }

    [Test]
    public async Task FreeShouldFreeTheStringThatSDLAllocated()
    {
        using SDLAllocationScope allocations = SDLAllocations.Track();

        byte* bytes = SDLMemory.Copy("Khaos é\0"u8);
        unsafe
        {
            OwnedUtf8StringMarshaller.Free(bytes);
        }

        await allocations.Should().BeFreed();
    }

    [Test]
    public async Task ReturnShouldFreeTheStringThatSDLDuplicated()
    {
        using SDLAllocationScope allocations = SDLAllocations.Track();

        _ = Duplicate("Khaos é");

        await allocations.Should().BeFreed();
    }

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_strdup", StringMarshalling = StringMarshalling.Utf8)]
    [return: MarshalUsing(typeof(OwnedUtf8StringMarshaller))]
    private static safe partial string? Duplicate(string text);
}

// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Marshalling;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace KappaDuck.Khaos.Tests.Helpers.Native;

internal static partial class SDLGamepad
{
    internal static bool HasMappingFor(string guid) => GetGamepadMappingForGUID(StringToGUID(guid)) is not null;

    internal static string PlatformName() => GetPlatform() ?? string.Empty;

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetGamepadMappingForGUID")]
    [return: MarshalUsing(typeof(OwnedUtf8StringMarshaller))]
    private static safe partial string? GetGamepadMappingForGUID(Guid guid);

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetPlatform")]
    [return: MarshalUsing(typeof(BorrowedUtf8StringMarshaller))]
    private static safe partial string? GetPlatform();

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_StringToGUID", StringMarshalling = StringMarshalling.Utf8)]
    private static safe partial Guid StringToGUID(string guid);

    [StructLayout(LayoutKind.Sequential)]
    private readonly struct Guid
    {
        private readonly ulong _low;
        private readonly ulong _high;
    }
}

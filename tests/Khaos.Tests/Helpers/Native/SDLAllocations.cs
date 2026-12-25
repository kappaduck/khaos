// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Interop.SDL;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace KappaDuck.Khaos.Tests.Helpers.Native;

internal static partial class SDLAllocations
{
    private static readonly AsyncLocal<SDLAllocationScope?> _current = new();
    private static readonly Lock _installation = new();
    private static readonly ConcurrentDictionary<nint, SDLAllocationCount> _owners = new();

    private static bool _installed;
    private static delegate* unmanaged[Cdecl]<nuint, nuint, void*> _calloc;
    private static delegate* unmanaged[Cdecl]<void*, void> _free;
    private static delegate* unmanaged[Cdecl]<nuint, void*> _malloc;
    private static delegate* unmanaged[Cdecl]<void*, nuint, void*> _realloc;

    internal static SDLAllocationScope Track()
    {
        if (_current.Value is not null)
            throw new InvalidOperationException("This test already tracks its SDL allocations: dispose its scope first.");

        Install();

        SDLAllocationScope scope = new();
        _current.Value = scope;

        return scope;
    }

    [After(TestSession)]
    public static void Uninstall()
    {
        lock (_installation)
        {
            if (!_installed)
                return;

            unsafe
            {
                if (!SetMemoryFunctions(_malloc, _calloc, _realloc, _free))
                    throw new InvalidOperationException("SDL_SetMemoryFunctions refused to restore SDL's allocator.");
            }

            _installed = false;
        }
    }

    internal static void End(SDLAllocationScope scope)
    {
        if (_current.Value == scope)
            _current.Value = null;

        foreach (KeyValuePair<nint, SDLAllocationCount> owned in _owners)
        {
            if (owned.Value == scope.Count)
                _ = _owners.TryRemove(owned);
        }
    }

    private static void Install()
    {
        lock (_installation)
        {
            if (_installed)
                return;

            GetOriginalMemoryFunctions(out _malloc, out _calloc, out _realloc, out _free);

            unsafe
            {
                if (!SetMemoryFunctions(&Malloc, &Calloc, &Realloc, &Free))
                    throw new InvalidOperationException("SDL_SetMemoryFunctions refused the tracking allocator.");
            }

            _installed = true;
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void* Malloc(nuint size)
    {
        void* memory;

        unsafe
        {
            memory = _malloc(size);
        }

        Own(memory);
        return memory;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void* Calloc(nuint count, nuint size)
    {
        void* memory;

        unsafe
        {
            memory = _calloc(count, size);
        }

        Own(memory);
        return memory;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void* Realloc(void* memory, nuint size)
    {
        SDLAllocationCount? owner = null;

        if (memory is not null)
            _ = _owners.TryRemove((nint)memory, out owner);

        void* resized;

        unsafe
        {
            resized = _realloc(memory, size);
        }

        if (resized is null)
        {
            if (owner is not null)
                _owners[(nint)memory] = owner;

            return null;
        }

        if (memory is null)
        {
            Own(resized);
        }
        else if (owner is not null)
        {
            _owners[(nint)resized] = owner;
        }

        return resized;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void Free(void* memory)
    {
        if (memory is not null && _owners.TryRemove((nint)memory, out SDLAllocationCount? owner))
            owner.Freed();

        unsafe
        {
            _free(memory);
        }
    }

    private static void Own(void* memory)
    {
        SDLAllocationScope? scope = _current.Value;

        if (memory is null || scope is null)
            return;

        _owners[(nint)memory] = scope.Count;
        scope.Count.Allocated();
    }

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetOriginalMemoryFunctions")]
    private static safe partial void GetOriginalMemoryFunctions(
        out delegate* unmanaged[Cdecl]<nuint, void*> malloc,
        out delegate* unmanaged[Cdecl]<nuint, nuint, void*> calloc,
        out delegate* unmanaged[Cdecl]<void*, nuint, void*> realloc,
        out delegate* unmanaged[Cdecl]<void*, void> free);

    /// <safety>
    /// <paramref name="malloc"/>, <paramref name="calloc"/>, <paramref name="realloc"/> and <paramref name="free"/>
    /// must be null together, or behave like the C functions they replace and stay valid until the original ones are
    /// restored.
    /// SDL must hold no allocation that <paramref name="free"/> cannot release.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_SetMemoryFunctions")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static unsafe partial bool SetMemoryFunctions(
        delegate* unmanaged[Cdecl]<nuint, void*> malloc,
        delegate* unmanaged[Cdecl]<nuint, nuint, void*> calloc,
        delegate* unmanaged[Cdecl]<void*, nuint, void*> realloc,
        delegate* unmanaged[Cdecl]<void*, void> free);
}

// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Interop.SDL.Marshalling;

[CustomMarshaller(typeof(string), MarshalMode.ManagedToUnmanagedOut, typeof(OwnedUtf8StringMarshaller))]
internal static class OwnedUtf8StringMarshaller
{
    /// <safety>
    /// <paramref name="unmanaged"/> must be null or a null-terminated UTF-8 string.
    /// </safety>
    public static unsafe string? ConvertToManaged(byte* unmanaged) => unsafe (Utf8StringMarshaller.ConvertToManaged(unmanaged));

    /// <safety>
    /// <paramref name="unmanaged"/> must be null or a string SDL allocated for the caller to free, not freed yet.
    /// Nothing uses <paramref name="unmanaged"/> once this returns.
    /// </safety>
    public static unsafe void Free(byte* unmanaged)
    {
        unsafe
        {
            SDL3.Free(unmanaged);
        }
    }
}

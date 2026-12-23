// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Interop.SDL.Marshalling;

[CustomMarshaller(typeof(string), MarshalMode.ManagedToUnmanagedOut, typeof(BorrowedUtf8StringMarshaller))]
internal static class BorrowedUtf8StringMarshaller
{
    /// <safety>
    /// <paramref name="unmanaged"/> must be null or a null-terminated UTF-8 string.
    /// </safety>
    public static unsafe string? ConvertToManaged(byte* unmanaged) => unsafe (Utf8StringMarshaller.ConvertToManaged(unmanaged));
}

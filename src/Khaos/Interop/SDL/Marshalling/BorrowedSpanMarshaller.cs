// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Interop.SDL.Marshalling;

[ContiguousCollectionMarshaller]
[CustomMarshaller(typeof(ReadOnlySpan<>), MarshalMode.ManagedToUnmanagedOut, typeof(BorrowedSpanMarshaller<,>))]
internal static class BorrowedSpanMarshaller<T, TUnmanagedElement> where T : unmanaged where TUnmanagedElement : unmanaged
{
    /// <safety>
    /// <paramref name="unmanaged"/> must be null, or <paramref name="numElements"/> elements SDL keeps valid for as
    /// long as the span is read.
    /// </safety>
    public static unsafe ReadOnlySpan<T> AllocateContainerForManagedElements(TUnmanagedElement* unmanaged, int numElements)
    {
        if (sizeof(T) != sizeof(TUnmanagedElement))
            throw new InvalidOperationException($"A borrowed span reads the native memory as it is, so {typeof(T).Name} must have the size of {typeof(TUnmanagedElement).Name}.");

        if (unmanaged is null)
            return [];

        return unsafe (new ReadOnlySpan<T>(unmanaged, numElements));
    }

    public static Span<T> GetManagedValuesDestination(ReadOnlySpan<T> _) => [];

    public static ReadOnlySpan<TUnmanagedElement> GetUnmanagedValuesSource(TUnmanagedElement* _, int _1) => [];
}

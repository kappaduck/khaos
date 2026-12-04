// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Interop.SDL.Marshalling;

[ContiguousCollectionMarshaller]
[CustomMarshaller(typeof(OwnedBuffer<>), MarshalMode.ManagedToUnmanagedOut, typeof(OwnedBufferMarshaller<,>))]
internal static class OwnedBufferMarshaller<T, TUnmanagedElement> where T : unmanaged where TUnmanagedElement : unmanaged
{
    /// <safety>
    /// <paramref name="unmanaged"/> must be null, or <paramref name="numElements"/> elements SDL allocated for the
    /// caller to free.
    /// The buffer it returns becomes their only owner: nothing else frees or uses them.
    /// </safety>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe OwnedBuffer<T> AllocateContainerForManagedElements(TUnmanagedElement* unmanaged, int numElements)
    {
        if (sizeof(T) != sizeof(TUnmanagedElement))
        {
            unsafe
            {
                FreeAndThrows(unmanaged);
            }
        }

        return unsafe (new OwnedBuffer<T>((T*)unmanaged, numElements));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Span<T> GetManagedValuesDestination(in OwnedBuffer<T> _) => [];

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlySpan<TUnmanagedElement> GetUnmanagedValuesSource(TUnmanagedElement* _, int _1) => [];

    /// <safety>
    /// <paramref name="unmanaged"/> must be null, or memory SDL allocated that nothing else frees or uses.
    /// </safety>
    [DoesNotReturn]
    private static unsafe void FreeAndThrows(TUnmanagedElement* unmanaged)
    {
        unsafe
        {
            SDL3.Free(unmanaged);
        }

        throw new InvalidOperationException($"An owned buffer reads the native memory as it is, so {typeof(T).Name} must have the size of {typeof(TUnmanagedElement).Name}.");
    }
}

// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Interop.SDL.Marshalling;

[NonCopyable]
internal readonly ref struct OwnedBuffer<T> : IDisposable where T : unmanaged
{
    private readonly T* _pointer;

    /// <safety>
    /// <paramref name="pointer"/> must be null, or <paramref name="length"/> elements SDL allocated for the caller to
    /// free.
    /// The buffer becomes their only owner and frees them in Dispose: nothing else frees or uses them.
    /// </safety>
    internal unsafe OwnedBuffer(T* pointer, int length)
    {
        if (length < 0)
        {
            unsafe
            {
                FreeAndThrows(pointer, length);
            }
        }

        _pointer = pointer;
        Length = pointer is null ? 0 : length;
    }

    internal int Length { get; }

    [UnscopedRef]
    internal ReadOnlySpan<T> Span => SpanOf(in this);

    internal T this[int index] => Span[index];

    public void Dispose()
    {
        unsafe
        {
            SDL3.Free(_pointer);
        }
    }

    [UnscopedRef]
    public ReadOnlySpan<T>.Enumerator GetEnumerator() => Span.GetEnumerator();

    /// <safety>
    /// <paramref name="pointer"/> must be null, or memory SDL allocated that nothing else frees or uses.
    /// </safety>
    [DoesNotReturn]
    private static unsafe void FreeAndThrows(T* pointer, int length)
    {
        unsafe
        {
            SDL3.Free(pointer);
        }

        throw new ArgumentOutOfRangeException(nameof(length), length, "An owned buffer cannot have a negative length.");
    }

    private static ReadOnlySpan<T> SpanOf(in OwnedBuffer<T> owner)
    {
        if (owner._pointer is null)
            return [];

        return unsafe (new ReadOnlySpan<T>(owner._pointer, owner.Length));
    }
}

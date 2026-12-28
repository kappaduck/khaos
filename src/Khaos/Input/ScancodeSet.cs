// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input;

[InlineArray(Words)]
internal struct ScancodeSet
{
    private const int BitsPerWord = 64;
    private const int Words = 8;

    internal const int Capacity = Words * BitsPerWord;

    private ulong _word;

    internal void Add(Scancode code)
    {
        if (IsInRange(code))
            this[WordOf(code)] |= BitOf(code);
    }

    internal void Clear() => ((Span<ulong>)this).Clear();

    internal readonly bool Contains(Scancode code) => IsInRange(code) && (this[WordOf(code)] & BitOf(code)) != 0;

    internal void Remove(Scancode code)
    {
        if (IsInRange(code))
            this[WordOf(code)] &= ~BitOf(code);
    }

    private static ulong BitOf(Scancode code) => 1UL << ((int)code % BitsPerWord);

    private static bool IsInRange(Scancode code) => (uint)code < Capacity;

    private static int WordOf(Scancode code) => (int)code / BitsPerWord;
}

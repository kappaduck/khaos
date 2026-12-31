// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Analyzers.Hosting.Helpers;

internal sealed class MemberSet(int count)
{
    private const int BitsPerWord = 64;

    private readonly ulong[] _words = new ulong[(count + BitsPerWord - 1) / BitsPerWord];

    internal static MemberSet Full(int count)
    {
        MemberSet full = new(count);

        for (int i = 0; i < full._words.Length; i++)
            full._words[i] = ulong.MaxValue;

        return full;
    }

    internal void Add(int member) => _words[member / BitsPerWord] |= 1UL << (member % BitsPerWord);

    internal bool Contains(int member) => (_words[member / BitsPerWord] & (1UL << (member % BitsPerWord))) != 0;

    internal MemberSet Copy()
    {
        MemberSet copy = new(_words.Length * BitsPerWord);
        _words.CopyTo(copy._words, 0);

        return copy;
    }

    internal void IntersectWith(MemberSet other)
    {
        for (int i = 0; i < _words.Length; i++)
            _words[i] &= other._words[i];
    }

    internal bool IsSameAs(MemberSet other) => _words.AsSpan().SequenceEqual(other._words);

    internal void UnionWith(MemberSet other)
    {
        for (int i = 0; i < _words.Length; i++)
            _words[i] |= other._words[i];
    }

    internal void UnionWithout(MemberSet other, MemberSet known)
    {
        for (int i = 0; i < _words.Length; i++)
            _words[i] |= other._words[i] & ~known._words[i];
    }
}

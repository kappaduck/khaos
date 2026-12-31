// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Analyzers.Hosting.Helpers;

internal sealed record FirstUse(MemberSet Given, MemberSet ReadBefore)
{
    internal static FirstUse None(int members) => new(new MemberSet(members), new MemberSet(members));
}

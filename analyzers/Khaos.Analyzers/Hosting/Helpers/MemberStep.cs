// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Analyzers.Hosting.Helpers;

internal readonly record struct MemberStep(int Member, bool Gives, FirstUse? Called)
{
    internal static MemberStep Call(FirstUse called) => new(0, false, called);

    internal static MemberStep Give(int member) => new(member, true, null);

    internal static MemberStep Read(int member) => new(member, false, null);
}

// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Hosting.Engine;

[Flags]
internal enum PauseCause
{
    None = 0,
    Minimized = 1,
    Hidden = 2,
    Occluded = 4
}

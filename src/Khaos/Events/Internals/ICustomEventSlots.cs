// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Events.Internals;

internal interface ICustomEventSlots
{
    string? Describe(int code);

    void Release(int code);

    void ReleaseAll();
}

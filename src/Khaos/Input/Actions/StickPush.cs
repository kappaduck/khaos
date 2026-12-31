// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input.Actions;

internal struct StickPush
{
    private PushDirection _direction;

    internal readonly int Direction => _direction.Way;

    internal double SinceInFrame { get; set; }

    internal double SinceInStep { get; set; }

    internal int StepInFrame { get; set; }

    internal int StepInStep { get; set; }

    internal bool Move(float value) => _direction.Move(value) && Direction != 0;
}

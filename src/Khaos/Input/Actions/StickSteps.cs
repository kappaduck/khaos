// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;

namespace KappaDuck.Khaos.Input.Actions;

internal sealed class StickSteps(int slots, int sticks)
{
    private readonly ulong[] _steppedInFrame = new ulong[slots];
    private readonly ulong[] _steppedInStep = new ulong[slots];
    private readonly StickPush[] _x = new StickPush[slots * sticks];
    private readonly StickPush[] _y = new StickPush[slots * sticks];

    internal void BeginFrame(ActionClock clock)
    {
        for (int slot = 0; slot < slots; slot++)
        {
            for (ulong stepped = _steppedInFrame[slot]; stepped != 0; stepped &= stepped - 1)
            {
                int place = PlaceOf(slot, BitOperations.TrailingZeroCount(stepped));

                if (_x[place].StepInFrame != 0)
                    _x[place].SinceInFrame = clock.Now;

                if (_y[place].StepInFrame != 0)
                    _y[place].SinceInFrame = clock.Now;
            }
        }
    }

    internal void BeginStep(ActionClock clock)
    {
        for (int slot = 0; slot < slots; slot++)
        {
            for (ulong stepped = _steppedInStep[slot]; stepped != 0; stepped &= stepped - 1)
            {
                int place = PlaceOf(slot, BitOperations.TrailingZeroCount(stepped));

                if (_x[place].StepInStep != 0)
                    _x[place].SinceInStep = clock.Now;

                if (_y[place].StepInStep != 0)
                    _y[place].SinceInStep = clock.Now;
            }
        }
    }

    internal void EndFrame()
    {
        for (int slot = 0; slot < slots; slot++)
        {
            for (ulong stepped = _steppedInFrame[slot]; stepped != 0; stepped &= stepped - 1)
            {
                int place = PlaceOf(slot, BitOperations.TrailingZeroCount(stepped));

                _x[place].StepInFrame = 0;
                _y[place].StepInFrame = 0;
            }

            _steppedInFrame[slot] = 0;
        }
    }

    internal void EndStep()
    {
        for (int slot = 0; slot < slots; slot++)
        {
            for (ulong stepped = _steppedInStep[slot]; stepped != 0; stepped &= stepped - 1)
            {
                int place = PlaceOf(slot, BitOperations.TrailingZeroCount(stepped));

                _x[place].StepInStep = 0;
                _y[place].StepInStep = 0;
            }

            _steppedInStep[slot] = 0;
        }
    }

    internal void Forget()
    {
        EndFrame();
        EndStep();
    }

    internal void Move(int slot, int stick, Vector2 value, bool counts, ActionClock frame, ActionClock step)
    {
        int place = PlaceOf(slot, stick);

        bool pushed = Move(ref _x[place], value.X, counts, frame, step);
        pushed |= Move(ref _y[place], value.Y, counts, frame, step);

        if (!pushed || !counts)
            return;

        _steppedInFrame[slot] |= 1UL << stick;
        _steppedInStep[slot] |= 1UL << stick;
    }

    internal InputStep StepInFrame(int slot, int stick) => new(_x[PlaceOf(slot, stick)].StepInFrame, _y[PlaceOf(slot, stick)].StepInFrame);

    internal InputStep StepInFrame(int slot, int stick, float interval, ActionClock clock)
    {
        ref readonly StickPush x = ref _x[PlaceOf(slot, stick)];
        ref readonly StickPush y = ref _y[PlaceOf(slot, stick)];

        return new InputStep(
            Repeated(x.StepInFrame, x.Direction, x.SinceInFrame, interval, clock),
            Repeated(y.StepInFrame, y.Direction, y.SinceInFrame, interval, clock));
    }

    internal InputStep StepInStep(int slot, int stick) => new(_x[PlaceOf(slot, stick)].StepInStep, _y[PlaceOf(slot, stick)].StepInStep);

    internal InputStep StepInStep(int slot, int stick, float interval, ActionClock clock)
    {
        ref readonly StickPush x = ref _x[PlaceOf(slot, stick)];
        ref readonly StickPush y = ref _y[PlaceOf(slot, stick)];

        return new InputStep(
            Repeated(x.StepInStep, x.Direction, x.SinceInStep, interval, clock),
            Repeated(y.StepInStep, y.Direction, y.SinceInStep, interval, clock));
    }

    private int PlaceOf(int slot, int stick) => (slot * sticks) + stick;

    private static bool Move(ref StickPush push, float value, bool counts, ActionClock frame, ActionClock step)
    {
        if (!push.Move(value))
            return false;

        push.SinceInFrame = frame.Now;
        push.SinceInStep = step.Now;

        if (counts)
        {
            push.StepInFrame = push.Direction;
            push.StepInStep = push.Direction;
        }

        return true;
    }

    private static int Repeated(int step, int direction, double since, float interval, ActionClock clock)
    {
        if (step != 0 || direction == 0)
            return step;

        return clock.Reaches(since, interval) ? direction : 0;
    }
}

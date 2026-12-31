// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input.Gamepads;

internal struct CurrentRumble
{
    private const double RenewalSeconds = 30d;

    private RumbleEffect _effect;
    private double _elapsed;
    private bool _playing;

    private bool _mustSend;
    private MotorStrengths _sent;
    private double _sentAt;

    private readonly bool IsRenewalDue => _elapsed - _sentAt >= RenewalSeconds;

    internal void SendAgain() => _mustSend = true;

    internal void Start(in RumbleEffect effect)
    {
        _effect = effect;
        _elapsed = 0d;
        _playing = true;

        _mustSend = true;
    }

    internal void Stop() => _playing = false;

    internal bool TryAdvance(float seconds, out MotorCommand command)
    {
        command = MotorCommand.Stop;

        if (!_playing)
            return false;

        _elapsed += seconds;

        if (_elapsed >= _effect.Seconds)
        {
            _playing = false;
            return true;
        }

        MotorStrengths strengths = _effect.StrengthsAt(_elapsed);

        if (!_mustSend && !IsRenewalDue && !strengths.IsFarFrom(_sent))
            return false;

        _mustSend = false;
        _sent = strengths;
        _sentAt = _elapsed;

        command = MotorCommand.For(strengths, TimeSpan.FromSeconds(_effect.Seconds - _elapsed));
        return true;
    }
}

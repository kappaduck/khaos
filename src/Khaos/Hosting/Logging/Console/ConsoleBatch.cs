// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Hosting.Logging.Console;

internal sealed class ConsoleBatch(int capacity)
{
    private readonly char[] _text = new char[capacity];
    private readonly Lock _lock = new();

    private int _length;
    private TextWriter _writer = TextWriter.Null;

    internal void Add(TextWriter writer, ReadOnlySpan<char> line)
    {
        lock (_lock)
        {
            if (!ReferenceEquals(writer, _writer) || line.Length > _text.Length - _length)
                WriteOut();

            if (line.Length > _text.Length)
            {
                writer.Write(line);
                return;
            }

            line.CopyTo(_text.AsSpan(_length));

            _length += line.Length;
            _writer = writer;
        }
    }

    internal void Flush()
    {
        lock (_lock)
            WriteOut();
    }

    private void WriteOut()
    {
        if (_length == 0)
            return;

        ReadOnlySpan<char> text = _text.AsSpan(0, _length);

        _length = 0;
        _writer.Write(text);
    }
}

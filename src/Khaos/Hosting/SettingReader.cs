// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.Globalization;

namespace KappaDuck.Khaos.Hosting;

internal abstract class SettingReader<TOptions>(IConfigurationSection section) where TOptions : class
{
    protected const string Number = "a number, such as 0.5";

    private readonly List<string> _failures = [];

    protected IConfigurationSection Section { get; } = section;

    internal void ApplyTo(TOptions options)
    {
        Bind(options);

        if (_failures.Count > 0)
            throw new OptionsValidationException(Options.DefaultName, typeof(TOptions), _failures);
    }

    protected abstract void Bind(TOptions options);

    protected void Fail(string failure) => _failures.Add(failure);

    protected bool ReadBoolean(string key, bool current)
    {
        if (!TryGetValue(key, out string? value))
            return current;

        return bool.TryParse(value, out bool result) ? result : Refuse(key, value, "true or false", current);
    }

    protected TEnum ReadEnum<TEnum>(string key, TEnum current) where TEnum : struct, Enum
    {
        if (!TryGetValue(key, out string? value))
            return current;

        if (!value.Contains(',', StringComparison.Ordinal) && Enum.TryParse(value, true, out TEnum result) && Enum.IsDefined(result))
            return result;

        string[] names = Enum.GetNames<TEnum>();
        return Refuse(key, value, $"{string.Join(", ", names[..^1])} or {names[^1]}", current);
    }

    protected int ReadInteger(string key, int current)
    {
        if (!TryGetValue(key, out string? value))
            return current;

        return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result)
            ? result
            : Refuse(key, value, "a whole number", current);
    }

    protected float ReadSingle(string key, float current)
    {
        if (!TryGetValue(key, out string? value))
            return current;

        return float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float result)
            ? result
            : Refuse(key, value, Number, current);
    }

    [return: NotNullIfNotNull(nameof(current))]
    protected string? ReadText(string key, string? current) => Section[key] ?? current;

    protected T Refuse<T>(string key, string value, string expected, T current)
    {
        Fail($"The setting {ConfigurationPath.Combine(Section.Path, key)} must be {expected}, but it is '{value}'");
        return current;
    }

    protected bool TryGetValue(string key, [NotNullWhen(true)] out string? value)
    {
        value = Section[key];
        return !string.IsNullOrEmpty(value);
    }
}

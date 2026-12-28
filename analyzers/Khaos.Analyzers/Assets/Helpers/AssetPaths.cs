// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Text;

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal static class AssetPaths
{
    internal const string GameName = "Assets";
    internal const string Root = "assets";

    private static readonly HashSet<string> _libraryMembers =
    [
        with(StringComparer.Ordinal),
        "Load",
        "LoadAsync",
        nameof(Equals),
        nameof(GetHashCode),
        nameof(GetType),
        nameof(ReferenceEquals),
        nameof(ToString)
    ];

    internal static bool IsGameName(string name) => string.Equals(name, GameName, StringComparison.Ordinal);

    internal static bool IsTakenByTheLibrary(string name) => _libraryMembers.Contains(name);

    internal static bool IsIn(string path, string folder)
        => path.Length > folder.Length && path[folder.Length] == '/' && path.StartsWith(folder, StringComparison.Ordinal);

    internal static bool IsNamedBy(string path, string folder, IReadOnlyCollection<string> folders)
        => IsIn(path, folder) && !folders.Any(other => other.Length > folder.Length && IsIn(path, other));

    internal static string? Normalize(string? path)
    {
        if (path is null)
            return null;

        string normalized = path.Replace('\\', '/').TrimEnd('/');
        bool inAssets = string.Equals(normalized, Root, StringComparison.Ordinal) || IsIn(normalized, Root);

        return inAssets && normalized.Split('/').All(static part => part is not ("" or "." or "..")) ? normalized : null;
    }

    internal static string? NameOf(string text)
    {
        StringBuilder name = new(text.Length);
        bool starts = true;

        foreach (char character in text.Normalize())
        {
            if (!char.IsLetterOrDigit(character))
            {
                starts = true;
                continue;
            }

            name.Append(starts ? char.ToUpperInvariant(character) : character);
            starts = false;
        }

        if (name.Length == 0)
            return null;

        return char.IsDigit(name[0]) ? $"_{name}" : name.ToString();
    }
}

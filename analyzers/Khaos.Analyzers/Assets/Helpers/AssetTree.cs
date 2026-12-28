// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal sealed class AssetTree
{
    private const string TypePrefix = "Folder";

    private readonly HashSet<AssetConflict> _conflicts = [];
    private readonly Dictionary<string, AssetFolder?> _folders = [with(StringComparer.Ordinal)];
    private readonly Dictionary<string, string> _images = [with(StringComparer.Ordinal)];

    private AssetTree(AssetClass @class)
    {
        Qualifier = @class.Namespace is null ? "global::" : $"{@class.Namespace}.";
        Root = new AssetFolder(@class.Name, @class.Name, @class.Name, @class.Folder);
    }

    internal IEnumerable<AssetConflict> Conflicts => _conflicts;

    internal string Qualifier { get; }

    internal AssetFolder Root { get; }

    internal static AssetTree Create(AssetClassFiles files)
    {
        AssetTree tree = new(files.Class);

        AssetPlaceholder[] planned = files.Class.Placeholders.AsSpan().ToArray();

        if (planned.Length > 0)
        {
            foreach (AssetSource image in files.Files.AsSpan().ToArray().Where(static file => file.Kind.IsImage))
                tree.AddImage(image.Path);
        }

        IEnumerable<AssetFile> placeholders = planned
            .Where(placeholder => tree.ImageOf(placeholder.Path) is null)
            .Select(static placeholder => new AssetFile(string.Empty, placeholder.Path, AssetKind.Image(Path.GetExtension(placeholder.Path)), placeholder));

        IEnumerable<AssetFile> named = files.Files.AsSpan().ToArray().Select(static file => new AssetFile(string.Empty, file.Path, file.Kind, null));

        foreach (AssetFile file in named.Concat(placeholders).OrderBy(static file => file.Path, StringComparer.Ordinal))
            tree.Add(file);

        return tree;
    }

    internal IEnumerable<AssetFolder> AllFolders()
    {
        Stack<AssetFolder> folders = new();
        folders.Push(Root);

        while (folders.Count > 0)
        {
            AssetFolder folder = folders.Pop();
            yield return folder;

            for (int i = folder.Folders.Count - 1; i >= 0; i--)
                folders.Push(folder.Folders[i]);
        }
    }

    internal AssetFolder? FolderOf(INamedTypeSymbol type) => AllFolders().FirstOrDefault(folder => string.Equals(folder.TypeName, type.Name, StringComparison.Ordinal));

    internal string? FullNameOf(string path)
    {
        return AllFolders()
            .SelectMany(static folder => folder.Files.Select(file => (file.Path, Name: $"{folder.FullName}.{file.Name}")))
            .Where(file => string.Equals(file.Path, path, StringComparison.Ordinal))
            .Select(static file => file.Name)
            .FirstOrDefault();
    }

    internal string? ImageOf(string placeholder) => NamesOf(placeholder) is { } names && _images.TryGetValue(names, out string? path) ? path : null;

    private static string? NamesOf(string image)
    {
        string?[] names = [.. image[..^Path.GetExtension(image).Length].Split('/').Select(static part => AssetPaths.NameOf(part))];

        return Array.Exists(names, static name => name is null) ? null : string.Join(".", names);
    }

    private void AddImage(string path)
    {
        if (NamesOf(path) is { } names && !_images.ContainsKey(names))
            _images.Add(names, path);
    }

    private void Add(AssetFile file)
    {
        int slash = file.Path.LastIndexOf('/');

        if (AssetPaths.NameOf(file.Path[(slash + 1)..^file.Kind.Extension.Length]) is not { } name)
            return;

        if (FolderAt(file.Path[..slash]) is { } folder && TryName(folder, name, file.Path))
            folder.Files.Add(file with { Name = name });
    }

    private AssetFolder? FolderAt(string path)
    {
        if (string.Equals(path, Root.Path, StringComparison.Ordinal))
            return Root;

        if (_folders.TryGetValue(path, out AssetFolder? known))
            return known;

        AssetFolder? folder = Open(path);
        _folders.Add(path, folder);

        return folder;
    }

    private AssetFolder? Open(string path)
    {
        int slash = path.LastIndexOf('/');

        if (AssetPaths.NameOf(path[(slash + 1)..]) is not { } name || FolderAt(path[..slash]) is not { } parent || !TryName(parent, name, path))
            return null;

        string prefix = ReferenceEquals(parent, Root) ? TypePrefix : parent.TypeName;
        AssetFolder folder = new(name, $"{prefix}_{name}", $"{parent.FullName}.{name}", path);

        parent.Folders.Add(folder);
        return folder;
    }

    private bool IsTakenByTheClass(string name)
        => string.Equals(name, Root.Name, StringComparison.Ordinal) || (AssetPaths.IsGameName(Root.Name) && AssetPaths.IsTakenByTheLibrary(name));

    private bool TryName(AssetFolder folder, string name, string path)
    {
        if (ReferenceEquals(folder, Root) && IsTakenByTheClass(name))
        {
            _conflicts.Add(new AssetConflict(path, name, null));
            return false;
        }

        if (folder.TryTake(name, path, out string owner))
            return true;

        _conflicts.Add(new AssetConflict(path, name, owner));
        return false;
    }
}

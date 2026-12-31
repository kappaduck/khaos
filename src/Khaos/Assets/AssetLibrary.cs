// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Runtime.ExceptionServices;

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// Loads the files of your game, and keeps what each one gives so it is loaded only once.
/// </summary>
/// <remarks>
/// Use it from <c>Initialize</c> or later, through <see cref="Game2D.Assets"/> or by asking for it in a constructor.
/// Khaos releases everything it loaded when the game exits.
/// </remarks>
public sealed partial class AssetLibrary
{
    private readonly Dictionary<(object Loader, string Path), object> _files = [];
    private readonly Dictionary<string, Texture> _paths = [];
    private readonly List<IDisposable> _replaced = [];
    private readonly Dictionary<string, Texture> _textures = [];

    private ChangedAssetQueue? _changedAssets;
    private ILogger _logger = NullLogger.Instance;
    private Renderer? _renderer;
    private string _root = string.Empty;
    private bool _unloaded;

    internal AssetLibrary()
    {
    }

    /// <summary>
    /// Loads a file of the game, or returns what is already loaded from it.
    /// </summary>
    /// <typeparam name="T">What the file gives.</typeparam>
    /// <param name="asset">The name of the file, such as <c>Assets.Sprites.Duck</c>.</param>
    /// <returns>What the file gives, shared by everything that loads the same file.</returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="asset"/> names no file, or its path is a full path or goes out of the folder of the game.
    /// </exception>
    /// <exception cref="InvalidOperationException">The game has not reached <c>Initialize</c> yet, or it has exited.</exception>
    /// <exception cref="AssetLoadException">
    /// The file is missing, its upper and lower case differ from the path on Windows, or Khaos cannot read it.
    /// </exception>
    /// <exception cref="PlatformException">The graphics card could not hold the image.</exception>
    public T Load<T>(Asset<T> asset) where T : class
    {
        if (asset.Path.Length == 0)
            throw new ArgumentException("The asset names no file. Name one, such as Asset.Image(\"assets/sprites/ball.png\").", nameof(asset));

        GameThread.ThrowIfNotCurrent();

        Renderer renderer = _renderer ?? throw new InvalidOperationException(_unloaded
            ? "The assets are gone: the game has exited."
            : "The assets are not ready yet. Load them from Initialize or later.");

        return asset.Loader is { } loader
            ? LoadFile(asset.Path, loader)
            : (T)(object)LoadTexture(renderer, asset.Path, asset.Placeholder);
    }

    internal void Follow(ChangedAssetQueue queue) => _changedAssets = queue;

    internal void Ready(Renderer renderer, string root, ILogger logger)
    {
        _renderer = renderer;
        _root = root;
        _logger = logger;
    }

    internal void Refresh()
    {
        if (!DiagnosticsFeature.IsSupported || _changedAssets is not { Pending: true } queue || _renderer is not { } renderer)
            return;

        foreach (ChangedAsset asset in queue.TakeQuiet())
            Refresh(renderer, queue, asset);
    }

    internal void Reload()
    {
        if (_renderer is not { } renderer)
            return;

        foreach (Texture texture in _textures.Values)
            texture.Reload(renderer);
    }

    internal void Unload()
    {
        foreach (Texture texture in _textures.Values)
            texture.Unload();

        IDisposable[] disposables = [.. _files.Values.OfType<IDisposable>().Concat(_replaced).Distinct(ReferenceEqualityComparer.Instance).Cast<IDisposable>()];

        _files.Clear();
        _paths.Clear();
        _replaced.Clear();
        _textures.Clear();
        _renderer = null;
        _unloaded = true;

        DisposeAll(disposables);
    }

    private void Refresh(Renderer renderer, ChangedAssetQueue queue, ChangedAsset asset)
    {
        string copy = Path.Combine(_root, asset.Key);

        (object Loader, string Path)[] names = [.. _files.Keys.Where(name => string.Equals(KeyOf(name.Path), asset.Key, StringComparison.Ordinal))];
        bool loaded = _textures.TryGetValue(asset.Key, out Texture? texture) || names.Length > 0;

        if (!File.Exists(asset.File) || (!loaded && !File.Exists(copy)))
            return;

        try
        {
            _ = Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
            File.Copy(asset.File, copy, true);

            texture?.Reload(renderer);
        }
        catch (IOException) when (queue.TryAgain(asset))
        {
            return;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or KhaosException)
        {
            NotLoadedAgain(_logger, asset.Key, exception.Message);
            return;
        }

        foreach ((object Loader, string Path) name in names)
        {
            if (_files.Remove(name, out object? replaced) && replaced is IDisposable disposable)
                _replaced.Add(disposable);
        }

        if (loaded)
            LoadedAgain(_logger, asset.Key);
    }

    private static void DisposeAll(IDisposable[] disposables)
    {
        ExceptionDispatchInfo? failure = null;

        foreach (IDisposable disposable in disposables)
        {
            try
            {
                disposable.Dispose();
            }
            catch (Exception exception)
            {
                failure ??= ExceptionDispatchInfo.Capture(exception);
            }
        }

        failure?.Throw();
    }

    private T LoadFile<T>(string path, IAssetLoader<T> loader) where T : class
    {
        if (_files.TryGetValue((loader, path), out object? loaded))
            return (T)loaded;

        string key = KeyOf(path);

        if (!_files.TryGetValue((loader, key), out loaded))
        {
            loaded = Read(key, loader);
            _files.Add((loader, key), loaded);
        }

        _files[(loader, path)] = loaded;

        return (T)loaded;
    }

    private Texture LoadTexture(Renderer renderer, string path, SizeI placeholder)
    {
        if (_paths.TryGetValue(path, out Texture? texture))
            return texture;

        string key = KeyOf(path);

        if (!_textures.TryGetValue(key, out texture))
        {
            texture = Load(renderer, key, placeholder);
            _textures.Add(key, texture);
        }

        _paths.Add(path, texture);

        return texture;
    }

    private Texture Load(Renderer renderer, string key, SizeI placeholder)
    {
        string file = Path.Combine(_root, key);

        if (!placeholder.IsEmpty && !File.Exists(file))
        {
            PlaceholderShown(_logger, key, placeholder.Width, placeholder.Height);
            return Texture.CreatePlaceholder(renderer, _root, key, placeholder);
        }

        ThrowIfNamedDifferently(key, file);

        try
        {
            return Texture.Load(renderer, _root, key);
        }
        catch (AssetLoadException exception) when (!File.Exists(file))
        {
            throw NotFound(key, file, exception);
        }
    }

    private string KeyOf(string path)
    {
        if (Path.IsPathRooted(path))
            throw new ArgumentException($"The path '{path}' is a full path, which works only on this computer. Write it from the folder of the game, such as assets/sprites/ball.png.", nameof(path));

        if (LeavesGameFolder(path))
            throw new ArgumentException($"The path '{path}' goes out of the folder of the game, which works only on this computer. Write it from the folder of the game, such as assets/sprites/ball.png.", nameof(path));

        string file = Path.GetFullPath(path.Replace('\\', '/'), _root);

        return Path.GetRelativePath(_root, file).Replace('\\', '/');
    }

    private static bool LeavesGameFolder(ReadOnlySpan<char> path)
    {
        int depth = 0;

        foreach (Range range in path.SplitAny('/', '\\'))
        {
            ReadOnlySpan<char> part = path[range];

            if (part is "..")
            {
                depth--;
            }
            else if (part is not ("" or "."))
            {
                depth++;
            }

            if (depth < 0)
                return true;
        }

        return false;
    }

    private T Read<T>(string key, IAssetLoader<T> loader) where T : class
    {
        string file = Path.Combine(_root, key);

        using FileStream content = Open(key, file);
        ThrowIfNamedDifferently(key, file);

        try
        {
            return loader.Load(content) ?? throw new InvalidOperationException("The loader gave nothing.");
        }
        catch (Exception exception)
        {
            throw new AssetLoadException(key, $"The file '{key}' could not be read by {loader.GetType().Name}: {exception.Message}", exception);
        }
    }

    private FileStream Open(string key, string file)
    {
        try
        {
            return File.OpenRead(file);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            throw NotFound(key, file, exception);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new AssetLoadException(key, $"The file '{key}' could not be opened: {exception.Message}", exception);
        }
    }

    private AssetLoadException NotFound(string key, string file, Exception cause)
    {
        string message = $"The file '{key}' was not found in '{_root}'.";
        return new AssetLoadException(key, message, new FileNotFoundException(message, file, cause));
    }

    private void ThrowIfNamedDifferently(string key, string file)
    {
        if (!DiagnosticsFeature.IsSupported || !OperatingSystem.IsWindows() || NameOnDisk(key) is not { } name)
            return;

        string message = $"The file '{key}' is named '{name}' on the disk. Linux and the browser see the difference, so write the path as on the disk.";
        throw new AssetLoadException(key, message, new FileNotFoundException(message, file));
    }

    private string? NameOnDisk(string key)
    {
        string folder = _root;
        string name = string.Empty;

        foreach (Range range in key.AsSpan().Split('/'))
        {
            string stored = StoredNameOf(folder, key[range]);

            name = name.Length == 0 ? stored : $"{name}/{stored}";
            folder = Path.Combine(folder, stored);
        }

        return string.Equals(name, key, StringComparison.Ordinal) ? null : name;
    }

    private static string StoredNameOf(string folder, string part)
    {
        if (!Directory.Exists(folder))
            return part;

        foreach (string entry in Directory.EnumerateFileSystemEntries(folder, part))
        {
            string name = Path.GetFileName(entry);

            if (string.Equals(name, part, StringComparison.OrdinalIgnoreCase))
                return name;
        }

        return part;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "{Path} changed, so the game uses the new one.")]
    private static partial void LoadedAgain(ILogger logger, string path);

    [LoggerMessage(Level = LogLevel.Warning, Message = "{Path} changed, but the game keeps the old one. {Reason}")]
    private static partial void NotLoadedAgain(ILogger logger, string path, string reason);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The image {Path} is not there yet, so the game shows a placeholder of {Width} × {Height}.")]
    private static partial void PlaceholderShown(ILogger logger, string path, int width, int height);
}

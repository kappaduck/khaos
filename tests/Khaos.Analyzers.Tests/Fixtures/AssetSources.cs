// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Analyzers.Tests.Fixtures;

internal static class AssetSources
{
    internal const string Names = """
        using KappaDuck.Khaos.Assets;

        namespace Meadow;

        [AssetFolder("assets")]
        internal static partial class Assets;
        """;

    internal const string Framework = """
        using System;
        using System.Diagnostics;
        using System.IO;

        namespace KappaDuck.Khaos.Graphics.Rendering
        {
            public sealed class Texture;
        }

        namespace KappaDuck.Khaos.Assets
        {
            using KappaDuck.Khaos.Graphics.Rendering;

            [AttributeUsage(AttributeTargets.Class, Inherited = false)]
            [Conditional("KHAOS_ASSETS_METADATA")]
            public sealed class AssetFolderAttribute(string path) : Attribute
            {
                public string Path { get; } = path;
            }

            [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
            [Conditional("KHAOS_ASSETS_METADATA")]
            public sealed class PlaceholderImageAttribute(string path, int width, int height) : Attribute
            {
                public int Height { get; } = height;
                public string Path { get; } = path;
                public int Width { get; } = width;
            }

            [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
            [Conditional("KHAOS_ASSETS_METADATA")]
            public sealed class KeepAssetAttribute(string path) : Attribute
            {
                public string Path { get; } = path;
            }

            public readonly struct Asset<T> where T : class
            {
                public string Path => string.Empty;
            }

            public static class Asset
            {
                public static Asset<T> Custom<T, TLoader>(string path) where T : class where TLoader : class, IAssetLoader<T>, new() => default;
                public static Asset<Texture> Image(string path) => default;
                public static Asset<Texture> PlaceholderImage(string path, int width, int height) => default;
                public static Asset<string> Text(string path) => default;
            }

            public interface IAssetLoader<T> where T : class
            {
                T Load(Stream file);
            }

            [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
            [Conditional("KHAOS_ASSETS_METADATA")]
            public sealed class AssetLoaderAttribute(string extension) : Attribute
            {
                public string Extension { get; } = extension;
            }

            public sealed class AssetLibrary
            {
                public T Load<T>(Asset<T> asset) where T : class => null!;
            }
        }
        """;

    internal const string Game = """
        using KappaDuck.Khaos.Assets;

        namespace KappaDuck.Khaos;

        public abstract class Game2D
        {
            public AssetLibrary Assets { get; } = new();

            protected abstract void Initialize();
        }
        """;

    internal const string LevelLoader = """
        using KappaDuck.Khaos.Assets;
        using System.IO;

        namespace Meadow;

        internal sealed class Level;

        [AssetLoader(".level.json")]
        [AssetLoader(".pond")]
        internal sealed class LevelLoader : IAssetLoader<Level>
        {
            public Level Load(Stream file) => new();
        }
        """;

    internal static string InGame(string body, string members = "") => $$"""
        using KappaDuck.Khaos;
        using KappaDuck.Khaos.Assets;
        using KappaDuck.Khaos.Graphics.Rendering;

        namespace Meadow;

        internal sealed class MeadowGame : Game2D
        {
            {{members}}

            protected override void Initialize()
            {
                {{body}}
            }
        }
        """;

    internal static string Using(string body) => $$"""
        using KappaDuck.Khaos.Assets;
        using KappaDuck.Khaos.Graphics.Rendering;

        namespace Meadow;

        internal static class Usage
        {
            internal static void Use(AssetLibrary assets)
            {
                {{body}}
            }
        }
        """;
}

// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Tools.Actions;
using System.Text.RegularExpressions;

namespace KappaDuck.Khaos.Tools.Packages;

public static partial class TemplateCheck
{
    private const string DashedName = "my-pond";
    private const string GameName = "KhaosTemplate";

    public static IReadOnlyList<string> Platforms { get; } = ["both", "desktop", "browser"];

    public static IReadOnlyList<string> Readmes { get; } = ["readme.md", "assets/nuget/readme.md"];

    private static IReadOnlyList<GameVariant> Variants { get; } =
    [
        new(DashedName, "both", "--title", "Ducks & \"Geese\" <3"),
        new("Quiet", "both", "--empty"),
        new("Native", "desktop", "--aot")
    ];

    public static async Task<int> RunAsync(IReadOnlyList<string> platforms)
    {
        ArgumentNullException.ThrowIfNull(platforms);

        string suffix = LocalFeed.SuffixOf("ci");

        string work = Path.Combine(Path.GetTempPath(), "khaos-template-check", suffix);
        string feed = Path.Combine(work, "feed");
        string hive = Path.Combine(work, "hive");

        Dictionary<string, string> packages = new() { ["NUGET_PACKAGES"] = Path.Combine(work, "packages") };

        Console.WriteLine($"Working in {work}");

        PackedTemplate? template = await LocalFeed.PackAsync(feed, suffix);

        if (template is null)
            return Script.Failed;

        int exitCode = await Processes.RunAsync("dotnet", "new", "install", template.Path, "--debug:custom-hive", hive);

        if (exitCode != 0)
            return exitCode;

        foreach (string platform in platforms)
        {
            string game = Path.Combine(work, platform, GameName);

            exitCode = await CreateGameAsync(GameName, game, platform, template.Version, hive, feed);

            if (exitCode != 0)
                return exitCode;

            exitCode = await Processes.RunAsync(packages, "dotnet", "build", game);

            if (exitCode != 0)
            {
                GitHubActions.Error($"The '{platform}' game of the template does not build.");
                return exitCode;
            }

            if (!HasNoHelloWorld(game))
            {
                GitHubActions.Error($"The '{platform}' game still prints \"Hello, Khaos!\" instead of running a game.");
                return Script.Failed;
            }
        }

        if (platforms.Count == Platforms.Count)
        {
            foreach (GameVariant variant in Variants)
            {
                string game = Path.Combine(work, "variants", variant.Name);

                exitCode = await CreateGameAsync(variant.Name, game, variant.Platform, template.Version, hive, feed, variant.Options);

                if (exitCode != 0)
                    return exitCode;

                exitCode = await Processes.RunAsync(packages, "dotnet", "build", game);

                if (exitCode != 0)
                {
                    GitHubActions.Error($"The game '{variant.Name}' of the template, with {string.Join(' ', variant.Options)}, does not build.");
                    return exitCode;
                }
            }

            exitCode = await PublishAsync(Path.Combine(work, "variants", DashedName), DashedName, packages);

            if (exitCode != 0)
                return exitCode;
        }

        foreach (string readme in Readmes)
        {
            IReadOnlyList<UsageSample>? samples = UsageSamples.Parse(await File.ReadAllTextAsync(readme));

            if (samples is null)
            {
                GitHubActions.Error($"Each csharp block under '## Usage' in '{readme}' starts with the path it belongs to (// Pong/PongGame.cs).");
                return Script.Failed;
            }

            string name = samples[0].Path.Split('/')[0];
            string game = Path.Combine(work, "readme", readme.Replace('/', '-'), name);

            exitCode = await CreateGameAsync(name, game, "both", template.Version, hive, feed);

            if (exitCode != 0)
                return exitCode;

            foreach (UsageSample sample in samples)
                await File.WriteAllTextAsync(Path.Combine(game, sample.Path), sample.Code);

            AddBall(Path.Combine(game, name, "assets"));

            exitCode = await Processes.RunAsync(packages, "dotnet", "build", Path.Combine(game, $"{name}.Desktop"));

            if (exitCode != 0)
            {
                GitHubActions.Error($"The sample under '## Usage' in '{readme}' does not build.");
                return exitCode;
            }
        }

        Console.WriteLine($"The template {template.Version} creates and builds: {string.Join(", ", platforms)}, and the samples of {string.Join(", ", Readmes)}.");
        return 0;
    }

    private static void AddBall(string assets)
    {
        string sprites = Path.Combine(assets, "sprites");

        _ = Directory.CreateDirectory(sprites);
        File.Copy(Path.Combine(assets, "kosmos.png"), Path.Combine(sprites, "ball.png"));
    }

    private static async Task<int> CreateGameAsync(string name, string game, string platform, string version, string hive, string feed, params string[] options)
    {
        string[] arguments = ["new", "khaos", "--name", name, "--output", game, "--platform", platform, "--khaos-version", version, "--debug:custom-hive", hive, .. options];
        int exitCode = await Processes.RunAsync("dotnet", arguments);

        if (exitCode == 0)
            await File.WriteAllTextAsync(Path.Combine(game, "nuget.config"), LocalFeed.NuGetConfig(feed));

        return exitCode;
    }

    private static async Task<int> PublishAsync(string game, string name, Dictionary<string, string> packages)
    {
        int exitCode = await Processes.RunAsync(packages, "dotnet", "publish", game, "--configuration", "Release");

        if (exitCode != 0)
        {
            GitHubActions.Error($"The game '{name}' of the template does not publish.");
            return exitCode;
        }

        string executable = OperatingSystem.IsWindows() ? $"{name}.exe" : name;

        foreach ((string app, string file) in new[] { ($"{name}.Desktop", executable), ($"{name}.Web", $"{name}.zip") })
        {
            string release = Path.Combine(game, app, "bin", "Release");

            if (Directory.EnumerateFiles(release, file, SearchOption.AllDirectories).Any())
                continue;

            GitHubActions.Error($"Publishing '{app}' made no '{file}'.");
            return Script.Failed;
        }

        return 0;
    }

    private static bool HasNoHelloWorld(string game)
        => Directory.EnumerateFiles(game, "Program.cs", SearchOption.AllDirectories).All(static file => !HelloWorld.IsMatch(File.ReadAllText(file)));

    [GeneratedRegex("Hello, Khaos!", RegexOptions.CultureInvariant, 1000)]
    private static partial Regex HelloWorld { get; }

    private sealed record GameVariant(string Name, string Platform, params string[] Options);
}

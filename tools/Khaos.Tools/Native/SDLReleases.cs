// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Tools.Actions;
using System.Diagnostics.CodeAnalysis;

namespace KappaDuck.Khaos.Tools.Native;

public static class SDLReleases
{
    private const string TagPrefix = "release-";

    public static async Task<Version?> LatestStableAsync(HttpClient http, SDLLibrary library)
    {
        ArgumentNullException.ThrowIfNull(http);
        ArgumentNullException.ThrowIfNull(library);

        using HttpResponseMessage response = await http.GetAsync(new Uri($"repos/libsdl-org/{library.Repository}/releases?per_page=100", UriKind.Relative));

        await GitHubApi.ThrowIfFailedAsync(response, $"libsdl-org/{library.Repository}");

        GitHubRelease[]? releases = await response.Content.ReadFromJsonAsync(JsonContext.Default.GitHubReleaseArray);
        Version? latest = null;

        foreach (GitHubRelease release in releases ?? [])
        {
            if (release.Draft || release.Prerelease || !TryParseTag(release.Tag, out Version? version))
                continue;

            if (latest is null || version > latest)
                latest = version;
        }

        return latest;
    }

    private static bool TryParseTag([NotNullWhen(true)] string? tag, [NotNullWhen(true)] out Version? version)
    {
        version = null;

        if (tag?.StartsWith(TagPrefix, StringComparison.Ordinal) != true)
            return false;

        return Version.TryParse(tag[TagPrefix.Length..], out version);
    }
}

// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Net.Http.Headers;

namespace KappaDuck.Khaos.Tools.Actions;

public static class GitHubApi
{
    private static readonly Uri _root = new("https://api.github.com/");

    public static HttpClient Create(string product, string? token)
    {
        HttpClient http = new() { BaseAddress = _root, Timeout = TimeSpan.FromSeconds(30) };

        http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        http.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(product, "1.0"));
        http.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2026-03-10");

        if (!string.IsNullOrEmpty(token))
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return http;
    }

    internal static async Task ThrowIfFailedAsync(HttpResponseMessage response, string target)
    {
        if (response.IsSuccessStatusCode)
            return;

        string reason = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException($"GitHub returned {(int)response.StatusCode} for {target}: {reason}");
    }
}

// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Tools.Actions;
using System.Net.Http.Headers;

namespace KappaDuck.Khaos.Tools.Tests.Actions;

internal sealed class GitHubApiTests
{
    [Test]
    public async Task CreateShouldCallTheGitHubApi()
    {
        using HttpClient http = GitHubApi.Create("khaos-tests", "secret");

        await http.BaseAddress.Should().BeEqualTo(new Uri("https://api.github.com/"));
    }

    [Test]
    public async Task CreateShouldSendTheToken()
    {
        using HttpClient http = GitHubApi.Create("khaos-tests", "secret");

        await http.DefaultRequestHeaders.Authorization.Should().BeEqualTo(new AuthenticationHeaderValue("Bearer", "secret"));
    }

    [Test]
    public async Task CreateShouldCallWithoutATokenWhenItHasNone()
    {
        using HttpClient http = GitHubApi.Create("khaos-tests", token: null);

        await http.DefaultRequestHeaders.Authorization.Should().BeNull();
    }
}

// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Tools.Mutation;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using TUnit.Assertions.Enums;
using TUnit.Mocks.Http;

namespace KappaDuck.Khaos.Tools.Tests.Mutation;

internal sealed class MutationChecksTests : IDisposable
{
    private const string Repository = "kappaduck/khaos";
    private const string HeadSha = "4d5e6f";
    private const string RepositoryRoot = "/work/duck";
    private const string CheckRuns = "/repos/kappaduck/khaos/check-runs";
    private const string SurvivorOverTwoLines = """
        { "mutatorName": "Block removal mutation", "location": { "start": { "line": 10, "column": 5 }, "end": { "line": 11, "column": 6 } }, "status": "Survived" }
        """;

    private static readonly JsonSerializerOptions _indented = new() { WriteIndented = true };

    private readonly MockHttpClient _http = Mock.HttpClient("https://api.github.com");
    private readonly Workspace _workspace = Workspace.Empty();

    public MutationChecksTests()
    {
        _http.Handler.OnPost(CheckRuns).RespondWithJson("""{ "id": 42 }""");
        _http.Handler.OnRequest(static r => r.Method(HttpMethod.Patch).Path($"{CheckRuns}/42")).RespondWithJson("""{ "id": 42 }""");
    }

    public void Dispose()
    {
        _workspace.Dispose();
        _http.Dispose();
    }

    [Test]
    public async Task PublishAsyncShouldCreateTheCheckRunWithTheMutantsOfEveryReport()
    {
        string other = _workspace.Write("analyzers/mutation-report.json", ReportOf(SurvivorOverTwoLines));

        await MutationChecks.PublishAsync(_http, Repository, HeadSha, RepositoryRoot, [Workspace.DataPath("Mutation/mutation-report.json"), other]);

        await Verify(Indented(_http.Handler.Requests[0].Body));
    }

    [Test]
    public async Task PublishAsyncShouldReturnTheNumberOfMutantsPublished()
    {
        int published = await MutationChecks.PublishAsync(_http, Repository, HeadSha, RepositoryRoot, [Workspace.DataPath("Mutation/mutation-report.json")]);

        await published.Should().BeEqualTo(2);
    }

    [Test]
    public async Task PublishAsyncShouldSendTheMutantsBeyondFiftyInUpdatesOfTheCheckRun()
    {
        string report = _workspace.Write("analyzers/mutation-report.json", ReportOf([.. Enumerable.Range(1, 120).Select(Survivor)]));

        await MutationChecks.PublishAsync(_http, Repository, HeadSha, RepositoryRoot, [report]);

        await _http.Handler.Requests.Select(static r => (r.Method.Method, AnnotationsIn(r.Body))).Should()
            .BeEquivalentTo([("POST", 50), ("PATCH", 50), ("PATCH", 20)], EqualityComparer<(string, int)>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task PublishAsyncShouldSucceedWithoutAMutantToPublish()
    {
        string report = _workspace.Write("analyzers/mutation-report.json", ReportOf());

        await MutationChecks.PublishAsync(_http, Repository, HeadSha, RepositoryRoot, [report]);

        await Verify(Indented(_http.Handler.Requests[0].Body));
    }

    [Test]
    public async Task PublishAsyncShouldRefuseAnErrorOfGitHub()
    {
        using MockHttpClient forbidden = Mock.HttpClient("https://api.github.com");
        forbidden.Handler.OnPost(CheckRuns).Respond(HttpStatusCode.Forbidden);

        await Assert.That(async () => await MutationChecks.PublishAsync(forbidden, Repository, HeadSha, RepositoryRoot, [Workspace.DataPath("Mutation/mutation-report.json")]))
            .ThrowsExactly<HttpRequestException>();
    }

    private static string Survivor(int line) => $$"""
        { "mutatorName": "Statement mutation", "replacement": ";", "location": { "start": { "line": {{line}}, "column": 9 }, "end": { "line": {{line}}, "column": 20 } }, "status": "Survived" }
        """;

    private static string ReportOf(params ReadOnlySpan<string> mutants) => $$"""
        { "projectRoot": "/work/duck/analyzers/Khaos.Analyzers", "files": { "/work/duck/analyzers/Khaos.Analyzers/Rule.cs": { "mutants": [{{string.Join(", ", mutants.ToArray())}}] } } }
        """;

    private static int AnnotationsIn(string? body) => JsonNode.Parse(body!)!["output"]!["annotations"]!.AsArray().Count;

    private static string Indented(string? body) => JsonNode.Parse(body!)!.ToJsonString(_indented);
}

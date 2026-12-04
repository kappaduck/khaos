// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Tools.Actions;

namespace KappaDuck.Khaos.Tools.Mutation;

public static class MutationChecks
{
    private const int AnnotationsPerRequest = 50;
    private const string Summary = "The mutants of the changed code that no test detected, on their lines in Files changed. They never fail the pull request.";

    public const string Name = "Surviving mutants";

    public static async Task<int> PublishAsync(HttpClient http, string repository, string head, string root, IEnumerable<string> reports)
    {
        List<MutantAnnotation> annotations = [.. reports.SelectMany(report => MutantAnnotation.Of(MutationReport.Load(report), root))];
        int survived = annotations.Count(static annotation => annotation.AnnotationLevel == MutantAnnotation.Warning);

        string title = annotations.Count == 0 ? "No surviving mutant" : $"{survived} surviving, {annotations.Count - survived} not covered";
        MutantAnnotation[][] batches = annotations.Count == 0 ? [[]] : [.. annotations.Chunk(AnnotationsPerRequest)];

        CheckRunCreation creation = new(Name, head, "completed", annotations.Count == 0 ? "success" : "neutral", new CheckRunOutput(title, Summary, batches[0]));
        string checkRuns = $"repos/{repository}/check-runs";

        using HttpResponseMessage created = await http.PostAsJsonAsync(checkRuns, creation, CheckRunJsonContext.Default.CheckRunCreation);
        await GitHubApi.ThrowIfFailedAsync(created, $"POST {checkRuns}");

        CheckRun run = await created.Content.ReadFromJsonAsync(CheckRunJsonContext.Default.CheckRun)
            ?? throw new HttpRequestException($"GitHub returned no check run for POST {checkRuns}.");

        for (int i = 1; i < batches.Length; i++)
        {
            CheckRunUpdate update = new(new CheckRunOutput(title, Summary, batches[i]));

            using HttpResponseMessage updated = await http.PatchAsJsonAsync($"{checkRuns}/{run.Id}", update, CheckRunJsonContext.Default.CheckRunUpdate);
            await GitHubApi.ThrowIfFailedAsync(updated, $"PATCH {checkRuns}/{run.Id}");
        }

        return annotations.Count;
    }
}

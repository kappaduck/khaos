// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Text.Json;

namespace KappaDuck.Khaos.Tools.Mutation;

internal sealed record MutationReport(string ProjectRoot, Dictionary<string, MutatedFile> Files)
{
    public string Project => Path.GetFileName(Path.TrimEndingDirectorySeparator(ProjectRoot));

    public static MutationReport Load(string path)
    {
        using FileStream stream = File.OpenRead(path);

        return JsonSerializer.Deserialize(stream, JsonContext.Default.MutationReport)
            ?? throw new JsonException($"'{path}' holds no mutation report.");
    }

    public string PathInProject(string file) => Path.GetRelativePath(ProjectRoot, file).Replace('\\', '/');
}

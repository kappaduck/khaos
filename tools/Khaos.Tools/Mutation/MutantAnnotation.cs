// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Tools.Mutation;

internal sealed record MutantAnnotation(string Path, int StartLine, int EndLine, int? StartColumn, int? EndColumn, string AnnotationLevel, string Title, string Message)
{
    public const string Warning = "warning";
    public const string Notice = "notice";

    public static List<MutantAnnotation> Of(MutationReport report, string repositoryRoot)
    {
        List<MutantAnnotation> annotations = [];

        foreach ((string file, MutatedFile content) in report.Files)
        {
            string path = System.IO.Path.GetRelativePath(repositoryRoot, file).Replace('\\', '/');

            foreach (Mutant mutant in content.Mutants)
            {
                if (mutant.Status is MutantStatus.Survived or MutantStatus.NoCoverage)
                    annotations.Add(From(path, mutant));
            }
        }

        annotations.Sort(static (left, right) =>
        {
            int byPath = string.CompareOrdinal(left.Path, right.Path);
            return byPath != 0 ? byPath : (left.StartLine, left.StartColumn ?? 0).CompareTo((right.StartLine, right.StartColumn ?? 0));
        });

        return annotations;
    }

    private static MutantAnnotation From(string path, Mutant mutant)
    {
        MutantPosition start = mutant.Location.Start;
        MutantPosition end = mutant.Location.End;
        bool oneLine = start.Line == end.Line;

        string level;
        string title;
        string message;

        if (mutant.Status == MutantStatus.Survived)
        {
            level = Warning;
            title = "Mutant survived";
            message = mutant.Replacement is null
                ? $"{mutant.MutatorName}, and every test still passed."
                : $"{mutant.MutatorName}: replaced with {mutant.Replacement}, and every test still passed.";
        }
        else
        {
            level = Notice;
            title = "Mutant not covered";
            message = $"{mutant.MutatorName}: no test runs this code.";
        }

        return new MutantAnnotation(path, start.Line, end.Line, oneLine ? start.Column : null, oneLine ? end.Column : null, level, title, message);
    }
}

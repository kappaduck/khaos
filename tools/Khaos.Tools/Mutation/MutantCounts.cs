// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Tools.Mutation;

internal readonly record struct MutantCounts(int Killed, int Timeout, int Survived, int NoCoverage)
{
    public int Detected => Killed + Timeout;

    public int Valid => Detected + Survived + NoCoverage;

    public double Score => Detected * 100.0 / Valid;

    public static MutantCounts operator +(MutantCounts left, MutantCounts right)
        => new(left.Killed + right.Killed, left.Timeout + right.Timeout, left.Survived + right.Survived, left.NoCoverage + right.NoCoverage);

    public static MutantCounts Of(ReadOnlySpan<Mutant> mutants)
    {
        int killed = 0;
        int timeout = 0;
        int survived = 0;
        int noCoverage = 0;

        foreach (Mutant mutant in mutants)
        {
            switch (mutant.Status)
            {
                case MutantStatus.Killed:
                    killed++;
                    break;
                case MutantStatus.Timeout:
                    timeout++;
                    break;
                case MutantStatus.Survived:
                    survived++;
                    break;
                case MutantStatus.NoCoverage:
                    noCoverage++;
                    break;
            }
        }

        return new MutantCounts(killed, timeout, survived, noCoverage);
    }
}

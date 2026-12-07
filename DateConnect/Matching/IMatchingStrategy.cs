using System;

using DateConnect.Matching;

namespace DateConnect.Matching
{
    public interface IMatchingStrategy
    {
        // Calculates how compatible the two profiles are and returns the score breakdown.
        CompatibilityResult Calculate(
            MatchProfile firstProfile,
            MatchProfile secondProfile);
    }
}

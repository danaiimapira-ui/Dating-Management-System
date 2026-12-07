
using Microsoft.ML.Data;

namespace DateConnect.MachineLearning
{
    // Stores the compatibility information used to train the ML.NET model.
    public class MatchTrainingData
    {
        // Compatibility score for shared interests.
        public float InterestScore { get; set; }

        // Compatibility score for age preferences.
        public float AgeScore { get; set; }

        // Compatibility score for biography similarity.
        public float BioScore { get; set; }

        // Compatibility score for location.
        public float LocationScore { get; set; }

        // True means Like; false means Pass.
        [ColumnName("Label")]
        public bool Liked { get; set; }
    }
}

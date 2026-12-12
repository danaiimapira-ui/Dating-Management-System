
using Microsoft.ML.Data;

namespace DateConnect.MachineLearning
{
    // Stores the compatibility information used to train the ML.NET model.
    public class MatchTrainingData
    {
        public float InterestScore { get; set; }
        public float AgeScore { get; set; }
        public float BioScore { get; set; }
        public float LocationScore { get; set; }
        [ColumnName("Label")]
        public bool Liked { get; set; }
    }
}

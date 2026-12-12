
using Microsoft.ML.Data;

namespace DateConnect.MachineLearning
{
    // Stores the prediction produced by the ML.NET model.
    public class MatchPrediction
    {
        [ColumnName("PredictedLabel")]
        public bool PredictedLike { get; set; }
        public float Probability { get; set; }
        public float Score { get; set; }
    }
}

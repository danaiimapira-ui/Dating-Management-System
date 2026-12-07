
using Microsoft.ML.Data;

namespace DateConnect.MachineLearning
{
    // Stores the prediction produced by the ML.NET model.
    public class MatchPrediction
    {
        // The predicted result: Like or Pass.
        [ColumnName("PredictedLabel")]
        public bool PredictedLike { get; set; }

        // The probability that the user will Like the profile.
        public float Probability { get; set; }

        // The raw prediction score calculated by the model.
        public float Score { get; set; }
    }
}

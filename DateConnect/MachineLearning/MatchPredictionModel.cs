
using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace DateConnect.MachineLearning
{
    // Trains, saves, loads and uses the shared Like/Pass prediction model.
    internal class MatchPredictionModel
    {
        private readonly MLContext mlContext;

        private ITransformer? trainedModel;
        private DataViewSchema? modelInputSchema;

        // Stores the evaluation results after training.
        public BinaryClassificationMetrics? Metrics { get; private set; }

        // Indicates whether a model has been trained or loaded successfully.
        public bool IsTrained
        {
            get { return trainedModel != null; }
        }

        public MatchPredictionModel()
        {
            mlContext = new MLContext(seed: 1);
        }

        // Gets the location of the shared model file in the project.
        private string GetModelFilePath()
        {
            string projectFolder = Path.GetFullPath(
                Path.Combine(
                    AppContext.BaseDirectory,
                    "..",
                    "..",
                    ".."));

            return Path.Combine(
                projectFolder,
                "MachineLearning",
                "TrainedMatchModel.zip");
        }

        // Checks the data, trains the model and evaluates its performance.
        public bool TryTrain(
            List<MatchTrainingData> trainingData,
            out string message)
        {
            if (trainingData == null || trainingData.Count < 50)
            {
                message = "At least 50 historical decisions are required.";
                return false;
            }

            int likeCount = 0;
            int passCount = 0;

            foreach (MatchTrainingData record in trainingData)
            {
                if (record.Liked)
                    likeCount++;
                else
                    passCount++;
            }

            if (likeCount < 10 || passCount < 10)
            {
                message = "At least 10 Like and 10 Pass decisions are required.";
                return false;
            }

            IDataView dataView =
                mlContext.Data.LoadFromEnumerable(trainingData);

            var splitData = mlContext.Data.TrainTestSplit(
                dataView,
                testFraction: 0.2,
                seed: 1);

            int trainingLikes = 0;
            int trainingPasses = 0;
            int testingLikes = 0;
            int testingPasses = 0;

            List<MatchTrainingData> trainingRecords =
                new List<MatchTrainingData>(
                    mlContext.Data.CreateEnumerable<MatchTrainingData>(
                        splitData.TrainSet,
                        reuseRowObject: false));

            List<MatchTrainingData> testingRecords =
                new List<MatchTrainingData>(
                    mlContext.Data.CreateEnumerable<MatchTrainingData>(
                        splitData.TestSet,
                        reuseRowObject: false));

            foreach (MatchTrainingData record in trainingRecords)
            {
                if (record.Liked) trainingLikes++;
                else trainingPasses++;
            }

            foreach (MatchTrainingData record in testingRecords)
            {
                if (record.Liked) testingLikes++;
                else testingPasses++;
            }

            if (trainingLikes == 0 || trainingPasses == 0 ||
                testingLikes == 0 || testingPasses == 0)
            {
                message =
                    "The training or testing set does not contain both Like and Pass examples. Collect more decisions and try again.";

                return false;
            }

            var pipeline = mlContext.Transforms.Concatenate(
                "Features",
                nameof(MatchTrainingData.InterestScore),
                nameof(MatchTrainingData.AgeScore),
                nameof(MatchTrainingData.BioScore),
                nameof(MatchTrainingData.LocationScore))
                .Append(
                    mlContext.BinaryClassification.Trainers
                        .SdcaLogisticRegression(
                            labelColumnName: "Label",
                            featureColumnName: "Features"));

            ITransformer model = pipeline.Fit(splitData.TrainSet);

            IDataView predictions =
                model.Transform(splitData.TestSet);

            BinaryClassificationMetrics evaluation =
                mlContext.BinaryClassification.Evaluate(
                    predictions,
                    labelColumnName: "Label");

            trainedModel = model;
            modelInputSchema = splitData.TrainSet.Schema;
            Metrics = evaluation;

            message =
                "Model trained successfully.\n" +
                "Accuracy: " + evaluation.Accuracy.ToString("P2") + "\n" +
                "AUC: " + evaluation.AreaUnderRocCurve.ToString("P2") + "\n" +
                "F1 Score: " + evaluation.F1Score.ToString("P2");

            // Save the model after successful training.
            if (SaveModel(out string saveMessage))
            {
                message += "\n" + saveMessage;
            }
            else
            {
                message += "\nWarning: " + saveMessage;
            }

            return true;
        }

        // Saves the trained model to the project folder.
        public bool SaveModel(out string message)
        {
            if (trainedModel == null || modelInputSchema == null)
            {
                message = "There is no trained model available to save.";
                return false;
            }

            try
            {
                string modelFilePath = GetModelFilePath();

                string? modelDirectory =
                    Path.GetDirectoryName(modelFilePath);

                if (!string.IsNullOrEmpty(modelDirectory))
                {
                    Directory.CreateDirectory(modelDirectory);
                }

                mlContext.Model.Save(
                    trainedModel,
                    modelInputSchema,
                    modelFilePath);

                message = "Model saved successfully:\n" + modelFilePath;
                return true;
            }
            catch (Exception ex)
            {
                message = "Unable to save the model: " + ex.Message;
                return false;
            }
        }

        // Loads an existing trained model from the project folder.
        public bool LoadModel(out string message)
        {
            try
            {
                string modelFilePath = GetModelFilePath();

                if (!File.Exists(modelFilePath))
                {
                    message = "No saved model was found. The existing weighted matching strategy can be used instead.";
                    return false;
                }

                ITransformer loadedModel =
                    mlContext.Model.Load(
                        modelFilePath,
                        out DataViewSchema modelSchema);

                trainedModel = loadedModel;
                modelInputSchema = modelSchema;

                message = "Saved ML.NET model loaded successfully.";
                return true;
            }
            catch (Exception ex)
            {
                message = "Unable to load the saved model: " + ex.Message;
                return false;
            }
        }
        // Attempts to predict whether a candidate is likely to receive a Like. Returns false instead of allowing a prediction error to crash matching.
        public bool TryPredict( MatchTrainingData input, out MatchPrediction? prediction, out string message)
        {
            prediction = null;

            // Check whether a model is available.
            if (trainedModel == null)
            {
                message = "No trained ML.NET model is available.";
                return false;
            }

            // Check whether the input is valid.
            if (input == null)
            {
                message = "ML.NET prediction input is missing.";
                return false;
            }

            try
            {
                PredictionEngine<MatchTrainingData, MatchPrediction>
                    predictionEngine =
                        mlContext.Model.CreatePredictionEngine
                            <MatchTrainingData, MatchPrediction>(
                                trainedModel);

                prediction = predictionEngine.Predict(input);

                message = "Prediction completed successfully.";
                return true;
            }
            catch (Exception ex)
            {
                prediction = null;
                message = "ML.NET prediction failed: " + ex.Message;
                return false;
            }
        }

        // Retains the original Predict method for existing callers, such as the development Test ML button.
        public MatchPrediction Predict(MatchTrainingData input)
        {
            if (TryPredict(
                input,
                out MatchPrediction? prediction,
                out string message)
                && prediction != null)
            {
                return prediction;
            }

            throw new InvalidOperationException(message);
        }
    }
}

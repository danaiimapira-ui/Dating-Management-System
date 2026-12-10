
using DateConnect.Matching;
using Microsoft.ML;
using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using DateConnect.Data;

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

        // Gets the location of the last successful training checkpoint.
        private string GetCheckpointFilePath()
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
                "LastTrainedActionID.txt");
        }

        // Reads the ActionID included in the last successful training.
        private int ReadLastTrainedActionId()
        {
            string checkpointFilePath = GetCheckpointFilePath();

            if (!File.Exists(checkpointFilePath))
            {
                return 0;
            }

            string savedValue = File.ReadAllText(checkpointFilePath);

            if (int.TryParse(savedValue, out int lastTrainedActionId))
            {
                return lastTrainedActionId;
            }

            return 0;
        }

        // Saves the highest ActionID included in successful training.
        private bool SaveLastTrainedActionId(
            int latestActionId,
            out string message)
        {
            try
            {
                string checkpointFilePath = GetCheckpointFilePath();

                string? directory =
                    Path.GetDirectoryName(checkpointFilePath);

                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllText(
                    checkpointFilePath,
                    latestActionId.ToString());

                message = "Training checkpoint saved successfully.";
                return true;
            }
            catch (Exception ex)
            {
                message = "Unable to save training checkpoint: " + ex.Message;
                return false;
            }
        }

        // Checks whether enough new decisions exist for ML.NET retraining.
        public async Task<(bool ShouldRetrain, string Message)> ShouldRetrainAsync(
            MatchRepository repository)
        {
            int latestActionId =
                await repository.GetLatestActionIdAsync();

            string checkpointFilePath = GetCheckpointFilePath();

            if (!File.Exists(checkpointFilePath))
            {
                // Check whether a saved model already exists on disk.
                if (File.Exists(GetModelFilePath()))
                {
                    if (!SaveLastTrainedActionId(
                        latestActionId,
                        out string saveMessage))
                    {
                        return (false, saveMessage);
                    }

                    return (false,
                        "Initial checkpoint created. Waiting for 100 new decisions.");
                }

                return (true, "Initial ML.NET training can proceed.");
            }

            int lastTrainedActionId = ReadLastTrainedActionId();

            int newActionCount =
                await repository.CountNewActionsAsync(lastTrainedActionId);

            if (newActionCount < 100)
            {
                return (false,
                    "Waiting for more decisions. New decisions: " +
                    newActionCount + "/100.");
            }

            return (true,
                "Retraining threshold reached. New decisions: " +
                newActionCount + ".");
        }

        // Runs the complete scheduled ML.NET retraining process.
        public async Task<(bool Success, string Message)>
            TryRunScheduledRetrainingAsync(MatchRepository repository)
        {
            try
            {
                // Check whether retraining is required.
                var check = await ShouldRetrainAsync(repository);

                if (!check.ShouldRetrain)
                {
                    return (false, check.Message);
                }

                // Capture the latest ID before loading training data.
                // Any decisions added afterwards will be counted next time.
                int latestActionId =
                    await repository.GetLatestActionIdAsync();

                // Load all historical training data, not just new decisions.
                List<MatchTrainingData> trainingData =
                    await repository.LoadTrainingDataAsync();

                // Train and evaluate the candidate model.
                if (!TryTrain(trainingData, out string trainingMessage))
                {
                    return (false, trainingMessage);
                }

                // Update the checkpoint only after successful training and saving.
                if (!SaveLastTrainedActionId(
                    latestActionId,
                    out string checkpointMessage))
                {
                    return (false,
                        trainingMessage + Environment.NewLine +
                        "Warning: " + checkpointMessage);
                }

                return (true,
                    trainingMessage + Environment.NewLine +
                    checkpointMessage);
            }
            catch (Exception ex)
            {
                return (false,
                    "Scheduled ML.NET retraining failed: " + ex.Message);
            }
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

            int trainingLikes = 0;
            int trainingPasses = 0;
            int testingLikes = 0;
            int testingPasses = 0;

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
                    "The training or testing set does not contain both Like and Pass examples.";

                return false;
            }

            // Builds the ML.NET training pipeline.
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

            // Trains a candidate model without replacing the existing model.
            ITransformer candidateModel =
                pipeline.Fit(splitData.TrainSet);

            IDataView candidatePredictions =
                candidateModel.Transform(splitData.TestSet);

            BinaryClassificationMetrics candidateMetrics =
                mlContext.BinaryClassification.Evaluate(
                    candidatePredictions,
                    labelColumnName: "Label");

            // Compare against the existing model using the same test data.
            if (trainedModel != null)
            {
                IDataView existingPredictions =
                    trainedModel.Transform(splitData.TestSet);

                BinaryClassificationMetrics existingMetrics =
                    mlContext.BinaryClassification.Evaluate(
                        existingPredictions,
                        labelColumnName: "Label");

                if (candidateMetrics.AreaUnderRocCurve <
                        existingMetrics.AreaUnderRocCurve ||
                    candidateMetrics.F1Score < existingMetrics.F1Score)
                {
                    message =
                        "New model rejected because its performance is lower.\n\n" +
                        "EXISTING MODEL:\n" +
                        "AUC: " + existingMetrics.AreaUnderRocCurve.ToString("P2") + "\n" +
                        "F1: " + existingMetrics.F1Score.ToString("P2") + "\n\n" +
                        "NEW MODEL:\n" +
                        "AUC: " + candidateMetrics.AreaUnderRocCurve.ToString("P2") + "\n" +
                        "F1: " + candidateMetrics.F1Score.ToString("P2") + "\n\n" +
                        "The existing model has been kept.";

                    return false;
                }
            }

            // Save the candidate before changing the active model.
            if (!SaveCandidateModel(
                candidateModel,
                splitData.TrainSet.Schema,
                out string saveMessage))
            {
                message =
                    "New model could not be saved.\n" +
                    saveMessage +
                    "\nThe existing model has been kept.";

                return false;
            }

            // Activate the new model only after successful saving.
            trainedModel = candidateModel;
            modelInputSchema = splitData.TrainSet.Schema;
            Metrics = candidateMetrics;

            message =
                "New model trained, evaluated and accepted successfully.\n\n" +
                "Accuracy: " + candidateMetrics.Accuracy.ToString("P2") + "\n" +
                "AUC: " + candidateMetrics.AreaUnderRocCurve.ToString("P2") + "\n" +
                "F1 Score: " + candidateMetrics.F1Score.ToString("P2") + "\n\n" +

                "LIKE PREDICTIONS:\n" +
                "Positive Precision: " + candidateMetrics.PositivePrecision.ToString("P2") + "\n" +
                "Positive Recall: " + candidateMetrics.PositiveRecall.ToString("P2") + "\n\n" +

                "DISLIKE PREDICTIONS:\n" +
                "Negative Precision: " + candidateMetrics.NegativePrecision.ToString("P2") + "\n" +
                "Negative Recall: " + candidateMetrics.NegativeRecall.ToString("P2") +
                "\n\n" + saveMessage;

            return true;
        }


        // Saves a candidate model without risking the existing saved model.
        private bool SaveCandidateModel(
            ITransformer candidateModel,
            DataViewSchema candidateSchema,
            out string message)
        {
            string modelFilePath = GetModelFilePath();
            string temporaryFilePath = modelFilePath + ".tmp";
            string backupFilePath = modelFilePath + ".bak";

            try
            {
                string? modelDirectory =
                    Path.GetDirectoryName(modelFilePath);

                if (!string.IsNullOrEmpty(modelDirectory))
                {
                    Directory.CreateDirectory(modelDirectory);
                }

                // Save the candidate to a temporary file first.
                mlContext.Model.Save(
                    candidateModel,
                    candidateSchema,
                    temporaryFilePath);

                // Keep a backup of the current model before replacing it.
                if (File.Exists(modelFilePath))
                {
                    File.Copy(
                        modelFilePath,
                        backupFilePath,
                        overwrite: true);
                }

                // Replace the saved model only after the candidate is saved.
                File.Move(
                    temporaryFilePath,
                    modelFilePath,
                    overwrite: true);

                message =
                    "New model saved successfully:\n" + modelFilePath;

                return true;
            }
            catch (Exception ex)
            {
                message =
                    "Unable to save the candidate model: " + ex.Message;

                return false;
            }
            finally
            {
                // Remove an unfinished temporary file.
                if (File.Exists(temporaryFilePath))
                {
                    try
                    {
                        File.Delete(temporaryFilePath);
                    }
                    catch
                    {
                        // Temporary file cleanup can be attempted later.
                    }
                }
            }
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

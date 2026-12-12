using DateConnect.Data;
using Microsoft.ML;
using Microsoft.ML.Calibrators;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DateConnect
{
    // Predicts which users are likely to leave using logistic regression
    public class ChurnPredictor
    {
        private const int MinimumUsersPerClass = 5;
        public const int FoldCount = 5;
        public const int RecentDays = 30;
        public const int ThisWeekDays = 7;
        public const double HighRiskLevel = 0.7;
        public const double MediumRiskLevel = 0.4;

        private static readonly string[] FeatureNames =
        {
            nameof(ChurnFeatures.DaysSinceLastActivity),
            nameof(ChurnFeatures.LikesLast30Days),
            nameof(ChurnFeatures.MessagesLast30Days),
            nameof(ChurnFeatures.ActivityChange),
            nameof(ChurnFeatures.UnansweredChats),
            nameof(ChurnFeatures.Matches),
            nameof(ChurnFeatures.ProfileCompleteness),
            nameof(ChurnFeatures.Age),
            nameof(ChurnFeatures.AccountAgeDays)
        };

        private static readonly string[] HighWarningTexts =
        {
            "Long time since last activity",
            "Many likes sent",
            "Many messages sent",
            "Activity rising",
            "Ignoring chats",
            "Many matches",
            "Complete profiles",
            "Older users",
            "Older accounts"
        };

        private static readonly string[] LowWarningTexts =
        {
            "Recent activity",
            "Few likes sent",
            "Few messages sent",
            "Activity dropping",
            "Replies to chats",
            "Few matches",
            "Incomplete profiles",
            "Younger users",
            "Newer accounts"
        };

        public string Message { get; private set; } = "";
        public int TrainingCount { get; private set; }
        public int LeftCount { get; private set; }
        public int LeftOutCount { get; private set; }
        public double Accuracy { get; private set; }
        public double AreaUnderCurve { get; private set; }
        public double F1Score { get; private set; }
        public DateTime LastRun { get; private set; }
        public List<UserRisk> UsersAtRisk { get; private set; } = new List<UserRisk>();
        public List<WarningSign> WarningSigns { get; private set; } = new List<WarningSign>();

        public int HighRiskCount => UsersAtRisk.Count(user => user.Probability >= HighRiskLevel);
        public int MediumRiskCount => UsersAtRisk.Count(user => user.Probability >= MediumRiskLevel && user.Probability < HighRiskLevel);
        public int LowRiskCount => UsersAtRisk.Count(user => user.Probability < MediumRiskLevel);

        // Trains the model and predicts the risk of users leaving
        public bool Run()
        {
            List<ChurnFeatures> users;

            try
            {
                users = LoadChurnFeatures();
            }
            catch (Exception)
            {
                Message = "Could not load users from the database.";
                return false;
            }

            TrainingCount = users.Count;
            LeftCount = users.Count(user => user.Left);
            int stayedCount = users.Count - LeftCount;

            if (LeftCount < MinimumUsersPerClass || stayedCount < MinimumUsersPerClass)
            {
                Message = "Not enough data yet. Churn prediction needs at least " + MinimumUsersPerClass +
                          " active and " + MinimumUsersPerClass + " deactivated users with activity.";
                return false;
            }

            MLContext mlContext = new MLContext(seed: 1);

            CrossValidate(mlContext, users);

            var finalModel = TrainModel(mlContext, Balance(users));

            float[] weights = finalModel.LastTransformer.Model.SubModel.Weights.ToArray();
            WarningSigns = BuildWarningSigns(weights);

            List<ChurnFeatures> activeUsers = users.Where(user => !user.Left).ToList();
            IDataView activeData = mlContext.Data.LoadFromEnumerable(activeUsers);
            List<ChurnOutput> outputs = mlContext.Data
                .CreateEnumerable<ChurnOutput>(finalModel.Transform(activeData), reuseRowObject: false)
                .ToList();

            double averageMessages = users.Average(user => user.MessagesLast30Days);
            List<UserRisk> risks = new List<UserRisk>();

            for (int index = 0; index < activeUsers.Count; index++)
            {
                UserRisk risk = new UserRisk();
                risk.Username = activeUsers[index].Username;
                risk.Probability = outputs[index].Probability;
                risk.DaysSinceLastActivity = (int)activeUsers[index].DaysSinceLastActivity;
                risk.Reason = GetReason(activeUsers[index], averageMessages);
                risks.Add(risk);
            }

            UsersAtRisk = risks.OrderByDescending(risk => risk.Probability).ToList();
            LastRun = DateTime.Now;
            Message = "";
            return true;
        }

        // Trains the model using logistic regression
        private TransformerChain<BinaryPredictionTransformer<CalibratedModelParametersBase<LinearBinaryModelParameters, PlattCalibrator>>>
            TrainModel(MLContext mlContext, List<ChurnFeatures> trainingUsers)
        {
            var pipeline = mlContext.Transforms.Concatenate("Features", FeatureNames)
                .Append(mlContext.Transforms.NormalizeMinMax("Features"))
                .Append(mlContext.BinaryClassification.Trainers.LbfgsLogisticRegression(
                    labelColumnName: nameof(ChurnFeatures.Left),
                    featureColumnName: "Features"));

            return pipeline.Fit(mlContext.Data.LoadFromEnumerable(trainingUsers));
        }

        // Evaluates the model using five-fold cross-validation
        private void CrossValidate(MLContext mlContext, List<ChurnFeatures> users)
        {
            List<ChurnFeatures>[] folds = new List<ChurnFeatures>[FoldCount];

            for (int index = 0; index < FoldCount; index++)
            {
                folds[index] = new List<ChurnFeatures>();
            }

            Random random = new Random(1);
            List<ChurnFeatures> leavers = users.Where(user => user.Left).OrderBy(user => random.Next()).ToList();
            List<ChurnFeatures> stayers = users.Where(user => !user.Left).OrderBy(user => random.Next()).ToList();

            for (int index = 0; index < leavers.Count; index++)
            {
                folds[index % FoldCount].Add(leavers[index]);
            }

            for (int index = 0; index < stayers.Count; index++)
            {
                folds[index % FoldCount].Add(stayers[index]);
            }

            List<double> accuracies = new List<double>();
            List<double> areasUnderCurve = new List<double>();
            List<double> f1Scores = new List<double>();

            for (int testFold = 0; testFold < FoldCount; testFold++)
            {
                List<ChurnFeatures> trainingUsers = new List<ChurnFeatures>();

                for (int fold = 0; fold < FoldCount; fold++)
                {
                    if (fold != testFold)
                    {
                        trainingUsers.AddRange(folds[fold]);
                    }
                }

                try
                {
                    var foldModel = TrainModel(mlContext, Balance(trainingUsers));
                    IDataView testData = mlContext.Data.LoadFromEnumerable(folds[testFold]);
                    CalibratedBinaryClassificationMetrics metrics = mlContext.BinaryClassification.Evaluate(
                        foldModel.Transform(testData), labelColumnName: nameof(ChurnFeatures.Left));

                    accuracies.Add(metrics.Accuracy);
                    areasUnderCurve.Add(metrics.AreaUnderRocCurve);
                    f1Scores.Add(metrics.F1Score);
                }
                catch (Exception)
                {
                }
            }

            Accuracy = accuracies.Count > 0 ? accuracies.Average() : double.NaN;
            AreaUnderCurve = areasUnderCurve.Count > 0 ? areasUnderCurve.Average() : double.NaN;
            F1Score = f1Scores.Count > 0 ? f1Scores.Average() : double.NaN;
        }

        // Balances the training data by duplicating users who left when needed
        private static List<ChurnFeatures> Balance(List<ChurnFeatures> trainingUsers)
        {
            List<ChurnFeatures> leavers = trainingUsers.Where(user => user.Left).ToList();
            int stayedCount = trainingUsers.Count - leavers.Count;
            List<ChurnFeatures> balancedUsers = new List<ChurnFeatures>(trainingUsers);

            if (leavers.Count == 0)
            {
                return balancedUsers;
            }

            int leaverCount = leavers.Count;
            int index = 0;

            while (leaverCount < stayedCount)
            {
                balancedUsers.Add(leavers[index % leavers.Count]);
                leaverCount++;
                index++;
            }

            return balancedUsers;
        }

        // Identifies the five strongest warning signs based on the model weights
        private static List<WarningSign> BuildWarningSigns(float[] weights)
        {
            float biggestWeight = weights.Max(weight => Math.Abs(weight));

            if (biggestWeight == 0)
            {
                biggestWeight = 1;
            }

            List<WarningSign> signs = new List<WarningSign>();

            for (int index = 0; index < weights.Length && index < FeatureNames.Length; index++)
            {
                WarningSign sign = new WarningSign();
                sign.Text = weights[index] > 0 ? HighWarningTexts[index] : LowWarningTexts[index];
                sign.Strength = Math.Abs(weights[index]) / biggestWeight;

                if (sign.Strength >= 0.66)
                {
                    sign.StrengthText = "strong";
                }
                else if (sign.Strength >= 0.33)
                {
                    sign.StrengthText = "medium";
                }
                else
                {
                    sign.StrengthText = "weak";
                }

                signs.Add(sign);
            }

            return signs.OrderByDescending(sign => sign.Strength).Take(5).ToList();
        }

        // Provides a possible reason why a user may leave
        private static string GetReason(ChurnFeatures user, double averageMessages)
        {
            if (user.DaysSinceLastActivity >= 21)
            {
                return "No activity in " + (int)user.DaysSinceLastActivity + " days";
            }

            if (user.UnansweredChats >= 2)
            {
                return "Ignoring " + (int)user.UnansweredChats + " chats";
            }

            if (user.Matches == 0)
            {
                return "No matches yet";
            }

            if (user.ActivityChange < 0 && user.ThisWeekActivity == 0)
            {
                return "Activity dropped this week";
            }

            if (user.MessagesLast30Days == 0)
            {
                return "No messages in " + RecentDays + " days";
            }

            if (user.LikesLast30Days == 0)
            {
                return "No likes in " + RecentDays + " days";
            }

            if (user.MessagesLast30Days < averageMessages / 2)
            {
                return "Messaging less than most";
            }

            return "Activity is slowing down";
        }

        // Collects user data from the database for churn prediction
        private List<ChurnFeatures> LoadChurnFeatures()
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                DateTime now = DateTime.Now;

                var accounts = databaseContext.UserAccounts
                    .Where(account => account.Role == "User")
                    .Select(account => new { account.UserID, account.Username, account.AccountStatus, account.RegisteredAt })
                    .ToList();

                var profiles = databaseContext.Profiles
                    .Select(profile => new
                    {
                        profile.ProfileID,
                        profile.UserID,
                        profile.Age,
                        HasBio = profile.Bio != null && profile.Bio != "",
                        HasInterests = profile.Interests != null && profile.Interests != "",
                        HasPicture = profile.ProfilePictureData != null
                    })
                    .ToList();

                Dictionary<int, int> ages = new Dictionary<int, int>();
                Dictionary<int, int> completeness = new Dictionary<int, int>();
                Dictionary<int, int> userIDsByProfile = new Dictionary<int, int>();

                Dictionary<int, int> photoCounts = databaseContext.ProfilePhotos
                    .GroupBy(photo => photo.UserID)
                    .Select(group => new { UserID = group.Key, Total = group.Count() })
                    .ToDictionary(item => item.UserID, item => item.Total);

                foreach (var profile in profiles)
                {
                    ages[profile.UserID] = profile.Age;
                    userIDsByProfile[profile.ProfileID] = profile.UserID;

                    int score = 0;
                    score += profile.HasBio ? 1 : 0;
                    score += profile.HasInterests ? 1 : 0;
                    score += profile.HasPicture || photoCounts.GetValueOrDefault(profile.UserID) > 0 ? 1 : 0;
                    completeness[profile.UserID] = score;
                }

                Dictionary<string, DateTime> deactivationDates = databaseContext.ActivityLogs
                    .Where(log => log.Action == "Deactivated")
                    .GroupBy(log => log.Username)
                    .Select(group => new { Username = group.Key, LastDate = group.Max(log => log.ActionAt) })
                    .ToDictionary(item => item.Username, item => item.LastDate);

                var likes = databaseContext.MatchActions
                    .Where(action => action.Action == "like")
                    .Select(action => new { action.UserID, action.ActionAt })
                    .ToList();

                var messages = databaseContext.Messages
                    .Select(message => new { message.SenderID, message.ReceiverID, message.SentAt })
                    .ToList();

                var matches = databaseContext.Matches
                    .Select(match => new { match.Profile1ID, match.Profile2ID })
                    .ToList();

                Dictionary<int, List<DateTime>> likeDates = new Dictionary<int, List<DateTime>>();

                foreach (var like in likes)
                {
                    if (!likeDates.ContainsKey(like.UserID))
                    {
                        likeDates[like.UserID] = new List<DateTime>();
                    }

                    likeDates[like.UserID].Add(like.ActionAt);
                }

                Dictionary<int, List<DateTime>> sentDates = new Dictionary<int, List<DateTime>>();
                Dictionary<int, List<KeyValuePair<int, DateTime>>> sentTo = new Dictionary<int, List<KeyValuePair<int, DateTime>>>();
                Dictionary<int, List<KeyValuePair<int, DateTime>>> receivedFrom = new Dictionary<int, List<KeyValuePair<int, DateTime>>>();

                foreach (var message in messages)
                {
                    if (!sentDates.ContainsKey(message.SenderID))
                    {
                        sentDates[message.SenderID] = new List<DateTime>();
                        sentTo[message.SenderID] = new List<KeyValuePair<int, DateTime>>();
                    }

                    sentDates[message.SenderID].Add(message.SentAt);
                    sentTo[message.SenderID].Add(new KeyValuePair<int, DateTime>(message.ReceiverID, message.SentAt));

                    if (!receivedFrom.ContainsKey(message.ReceiverID))
                    {
                        receivedFrom[message.ReceiverID] = new List<KeyValuePair<int, DateTime>>();
                    }

                    receivedFrom[message.ReceiverID].Add(new KeyValuePair<int, DateTime>(message.SenderID, message.SentAt));
                }

                Dictionary<int, int> matchCounts = new Dictionary<int, int>();

                foreach (var match in matches)
                {
                    if (userIDsByProfile.TryGetValue(match.Profile1ID, out int firstUserID))
                    {
                        matchCounts[firstUserID] = matchCounts.GetValueOrDefault(firstUserID) + 1;
                    }

                    if (userIDsByProfile.TryGetValue(match.Profile2ID, out int secondUserID))
                    {
                        matchCounts[secondUserID] = matchCounts.GetValueOrDefault(secondUserID) + 1;
                    }
                }

                List<ChurnFeatures> users = new List<ChurnFeatures>();
                int leftOut = 0;

                foreach (var account in accounts)
                {
                    if (!ages.ContainsKey(account.UserID))
                    {
                        continue;
                    }

                    bool left = account.AccountStatus == "Deactivated";
                    DateTime referenceDate = now;

                    if (left)
                    {
                        if (!deactivationDates.TryGetValue(account.Username, out referenceDate))
                        {
                            leftOut++;
                            continue;
                        }
                    }

                    List<DateTime> userLikes = likeDates.GetValueOrDefault(account.UserID, new List<DateTime>())
                        .Where(date => date <= referenceDate).ToList();
                    List<DateTime> userMessages = sentDates.GetValueOrDefault(account.UserID, new List<DateTime>())
                        .Where(date => date <= referenceDate).ToList();

                    if (userLikes.Count == 0 && userMessages.Count == 0)
                    {
                        leftOut++;
                        continue;
                    }

                    DateTime lastActivity = userLikes.Concat(userMessages).Max();
                    DateTime recentStart = referenceDate.AddDays(-RecentDays);
                    DateTime thisWeekStart = referenceDate.AddDays(-ThisWeekDays);
                    DateTime earlierStart = thisWeekStart.AddDays(-RecentDays);

                    List<DateTime> allActivity = userLikes.Concat(userMessages).ToList();
                    int thisWeekActivity = allActivity.Count(date => date > thisWeekStart);
                    int earlierActivity = allActivity.Count(date => date > earlierStart && date <= thisWeekStart);

                    HashSet<int> peopleWritingToUser = new HashSet<int>(
                        receivedFrom.GetValueOrDefault(account.UserID, new List<KeyValuePair<int, DateTime>>())
                            .Where(message => message.Value > recentStart && message.Value <= referenceDate)
                            .Select(message => message.Key));

                    HashSet<int> peopleUserWroteTo = new HashSet<int>(
                        sentTo.GetValueOrDefault(account.UserID, new List<KeyValuePair<int, DateTime>>())
                            .Where(message => message.Value > recentStart && message.Value <= referenceDate)
                            .Select(message => message.Key));

                    ChurnFeatures features = new ChurnFeatures();
                    features.UserID = account.UserID;
                    features.Username = account.Username;
                    features.Left = left;
                    features.DaysSinceLastActivity = (float)(referenceDate - lastActivity).TotalDays;
                    features.LikesLast30Days = userLikes.Count(date => date > recentStart);
                    features.MessagesLast30Days = userMessages.Count(date => date > recentStart);
                    features.ThisWeekActivity = thisWeekActivity;
                    features.ActivityChange = thisWeekActivity * (RecentDays / (float)ThisWeekDays) - earlierActivity;
                    features.UnansweredChats = peopleWritingToUser.Count(person => !peopleUserWroteTo.Contains(person));
                    features.Matches = matchCounts.GetValueOrDefault(account.UserID);
                    features.ProfileCompleteness = completeness.GetValueOrDefault(account.UserID);
                    features.Age = ages[account.UserID];
                    features.AccountAgeDays = (float)Math.Max(0, (referenceDate - account.RegisteredAt).TotalDays);
                    users.Add(features);
                }

                LeftOutCount = leftOut;
                return users;
            }
        }
    }

    // Stores user data used to train the model
    public class ChurnFeatures
    {
        public int UserID { get; set; }
        public string Username { get; set; } = "";
        public bool Left { get; set; }
        public float DaysSinceLastActivity { get; set; }
        public float LikesLast30Days { get; set; }
        public float MessagesLast30Days { get; set; }
        public float ThisWeekActivity { get; set; }
        public float ActivityChange { get; set; }
        public float UnansweredChats { get; set; }
        public float Matches { get; set; }
        public float ProfileCompleteness { get; set; }
        public float Age { get; set; }
        public float AccountAgeDays { get; set; }
    }

    // Stores the prediction results from the model
    public class ChurnOutput
    {
        [ColumnName("PredictedLabel")]
        public bool PredictedLeft { get; set; }

        public float Probability { get; set; }
    }

    // Stores the predicted risk and possible reason for each user
    public class UserRisk
    {
        public string Username { get; set; } = "";
        public double Probability { get; set; }
        public int DaysSinceLastActivity { get; set; }
        public string Reason { get; set; } = "";
    }

    // Stores each warning sign and its strength
    public class WarningSign
    {
        public string Text { get; set; } = "";
        public double Strength { get; set; }
        public string StrengthText { get; set; } = "";
    }
}
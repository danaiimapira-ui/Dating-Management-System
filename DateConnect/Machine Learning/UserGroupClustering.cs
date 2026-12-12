using DateConnect.Data;
using Microsoft.ML;
using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DateConnect
{
    // Groups users based on their activity and profile information
    public class UserGroupClustering
    {
        private const int MinimumUsers = 6;
        public const int RecentDays = 30;

        public string Message { get; private set; } = "";
        public int UserCount { get; private set; }
        public double DaviesBouldinIndex { get; private set; }
        public double AverageDistance { get; private set; }
        public DateTime LastRun { get; private set; }

        // Groups users based on age, photos, likes and messages using K-Means clustering
        public List<UserGroup> FindGroups(int groupCount)
        {
            List<UserFeatures> users;

            try
            {
                users = LoadUserFeatures();
            }
            catch (Exception)
            {
                Message = "Could not load users from the database.";
                return new List<UserGroup>();
            }

            UserCount = users.Count;

            if (users.Count < MinimumUsers)
            {
                Message = "Not enough users yet. User groups appear once there are at least " +
                          MinimumUsers + " profiles (currently " + users.Count + ").";
                return new List<UserGroup>();
            }

            MLContext mlContext = new MLContext(seed: 1);
            IDataView trainingData = mlContext.Data.LoadFromEnumerable(users);

            IEstimator<ITransformer> pipeline = mlContext.Transforms.Concatenate("Features",
                    nameof(UserFeatures.Age),
                    nameof(UserFeatures.ScaledPhotos),
                    nameof(UserFeatures.ScaledLikesSent),
                    nameof(UserFeatures.ScaledMessagesSent))
                .Append(mlContext.Transforms.NormalizeMinMax("Features"))
                .Append(mlContext.Clustering.Trainers.KMeans("Features", numberOfClusters: groupCount));

            ITransformer model = pipeline.Fit(trainingData);
            IDataView predictions = model.Transform(trainingData);

            ClusteringMetrics metrics = mlContext.Clustering.Evaluate(predictions,
                scoreColumnName: "Score",
                featureColumnName: "Features");

            DaviesBouldinIndex = metrics.DaviesBouldinIndex;
            AverageDistance = metrics.AverageDistance;

            List<GroupPrediction> groupNumbers = mlContext.Data
                .CreateEnumerable<GroupPrediction>(predictions, reuseRowObject: false)
                .ToList();

            Dictionary<uint, List<UserFeatures>> usersByGroup = new Dictionary<uint, List<UserFeatures>>();

            for (int index = 0; index < users.Count; index++)
            {
                uint groupNumber = groupNumbers[index].GroupNumber;

                if (!usersByGroup.ContainsKey(groupNumber))
                {
                    usersByGroup[groupNumber] = new List<UserFeatures>();
                }

                usersByGroup[groupNumber].Add(users[index]);
            }

            List<UserGroup> groups = new List<UserGroup>();

            foreach (List<UserFeatures> groupUsers in usersByGroup.Values)
            {
                UserGroup group = new UserGroup();
                group.Members = groupUsers;
                group.Count = groupUsers.Count;
                group.AverageAge = groupUsers.Average(user => user.Age);
                group.AveragePhotos = groupUsers.Average(user => user.Photos);
                group.AverageLikesSent = groupUsers.Average(user => user.LikesSent);
                group.AverageMessagesSent = groupUsers.Average(user => user.MessagesSent);
                groups.Add(group);
            }

            groups = groups
                .OrderByDescending(group => group.AverageLikesSent + group.AverageMessagesSent)
                .ToList();

            string[] names = GetGroupNames(groups.Count);

            for (int index = 0; index < groups.Count; index++)
            {
                groups[index].Name = names[index];
            }

            AddDescriptions(groups, users);

            LastRun = DateTime.Now;
            Message = "";
            return groups;
        }

        // Gives each group a name from most to least active
        private static string[] GetGroupNames(int groupCount)
        {
            if (groupCount == 2)
            {
                return new string[] { "Active users", "Quiet users" };
            }

            if (groupCount == 3)
            {
                return new string[] { "Most active", "Moderately active", "Quiet users" };
            }

            if (groupCount == 4)
            {
                return new string[] { "Very active", "Active", "Occasional", "Quiet users" };
            }

            if (groupCount == 5)
            {
                return new string[] { "Very active", "Active", "Moderately active", "Occasional", "Quiet users" };
            }

            string[] names = new string[groupCount];

            for (int index = 0; index < groupCount; index++)
            {
                names[index] = "Group " + (index + 1);
            }

            return names;
        }

        // Describes each group by comparing its averages with the overall user averages
        private static void AddDescriptions(List<UserGroup> groups, List<UserFeatures> users)
        {
            double averageAge = users.Average(user => user.Age);
            double averagePhotos = users.Average(user => user.Photos);
            double averageLikes = users.Average(user => user.LikesSent);
            double averageMessages = users.Average(user => user.MessagesSent);

            foreach (UserGroup group in groups)
            {
                List<string> parts = new List<string>();

                if (group.AverageAge <= averageAge - 3)
                {
                    parts.Add("younger");
                }
                else if (group.AverageAge >= averageAge + 3)
                {
                    parts.Add("older");
                }

                if (group.AverageMessagesSent >= averageMessages * 1.5 && group.AverageMessagesSent >= 1)
                {
                    parts.Add("very chatty");
                }
                else if (group.AverageMessagesSent <= averageMessages * 0.5)
                {
                    parts.Add("rarely messages");
                }

                if (group.AverageLikesSent >= averageLikes * 1.5 && group.AverageLikesSent >= 1)
                {
                    parts.Add("likes a lot");
                }
                else if (group.AverageLikesSent <= averageLikes * 0.5)
                {
                    parts.Add("rarely likes");
                }

                if (group.AveragePhotos >= averagePhotos * 1.5 && group.AveragePhotos >= 1)
                {
                    parts.Add("many photos");
                }

                if (parts.Count == 0)
                {
                    parts.Add("average activity");
                }

                string description = string.Join(", ", parts);
                group.Description = char.ToUpper(description[0]) + description.Substring(1);
            }
        }

        // Collects each user's age, photos, likes and messages from the database
        private List<UserFeatures> LoadUserFeatures()
        {
            using (DateConnectDbContext databaseContext = new DateConnectDbContext())
            {
                DateTime recentStart = DateTime.Now.AddDays(-RecentDays);

                var accounts = databaseContext.UserAccounts
                    .Where(account => account.Role == "User")
                    .Select(account => new { account.UserID, account.Username, account.AccountStatus })
                    .ToList();

                Dictionary<int, int> ages = databaseContext.Profiles
                    .Select(profile => new { profile.UserID, profile.Age })
                    .ToList()
                    .GroupBy(profile => profile.UserID)
                    .ToDictionary(group => group.Key, group => group.First().Age);

                Dictionary<int, int> photoCounts = databaseContext.ProfilePhotos
                    .GroupBy(photo => photo.UserID)
                    .Select(group => new { UserID = group.Key, Total = group.Count() })
                    .ToDictionary(item => item.UserID, item => item.Total);

                Dictionary<int, int> likeCounts = databaseContext.MatchActions
                    .Where(action => action.Action == "like" && action.ActionAt >= recentStart)
                    .GroupBy(action => action.UserID)
                    .Select(group => new { UserID = group.Key, Total = group.Count() })
                    .ToDictionary(item => item.UserID, item => item.Total);

                Dictionary<int, int> messageCounts = databaseContext.Messages
                    .Where(message => message.SentAt >= recentStart)
                    .GroupBy(message => message.SenderID)
                    .Select(group => new { UserID = group.Key, Total = group.Count() })
                    .ToDictionary(item => item.UserID, item => item.Total);

                List<UserFeatures> users = new List<UserFeatures>();

                foreach (var account in accounts)
                {
                    if (!ages.ContainsKey(account.UserID))
                    {
                        continue;
                    }

                    UserFeatures features = new UserFeatures();
                    features.UserID = account.UserID;
                    features.Username = account.Username;
                    features.AccountStatus = account.AccountStatus;
                    features.Age = ages[account.UserID];
                    features.Photos = photoCounts.GetValueOrDefault(account.UserID);
                    features.LikesSent = likeCounts.GetValueOrDefault(account.UserID);
                    features.MessagesSent = messageCounts.GetValueOrDefault(account.UserID);
                    features.ScaledPhotos = (float)Math.Log(1 + features.Photos);
                    features.ScaledLikesSent = (float)Math.Log(1 + features.LikesSent);
                    features.ScaledMessagesSent = (float)Math.Log(1 + features.MessagesSent);
                    users.Add(features);
                }

                return users;
            }
        }
    }

    // Stores user data for clustering
    public class UserFeatures
    {
        public int UserID { get; set; }
        public string Username { get; set; } = "";
        public string AccountStatus { get; set; } = "";
        public float Age { get; set; }
        public float Photos { get; set; }
        public float LikesSent { get; set; }
        public float MessagesSent { get; set; }
        public float ScaledPhotos { get; set; }
        public float ScaledLikesSent { get; set; }
        public float ScaledMessagesSent { get; set; }
    }

    // Stores the group number the model assigns to a user
    public class GroupPrediction
    {
        [ColumnName("PredictedLabel")]
        public uint GroupNumber { get; set; }
    }

    // Stores group data, members and average values
    public class UserGroup
    {
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int Count { get; set; }
        public double AverageAge { get; set; }
        public double AveragePhotos { get; set; }
        public double AverageLikesSent { get; set; }
        public double AverageMessagesSent { get; set; }
        public List<UserFeatures> Members { get; set; } = new List<UserFeatures>();
    }
}
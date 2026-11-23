using System;
using Microsoft.Data.SqlClient;

namespace DateConnect.Data
{
    public class DecisionManager
    {
        // Database connection string
        private readonly string connectionString = @"Server=localhost;Database=DateConnectDB;Integrated Security=True;TrustServerCertificate=True;";

        // Saves a user's decision and checks for a mutual match
        public bool RecordDecision(int fromProfileID, int toProfileID, string decision)
        {
            if (fromProfileID == toProfileID)
                throw new ArgumentException("You cannot like your own profile.");

            if (decision != "LIKE" && decision != "DISLIKE")
                throw new ArgumentException("Invalid decision.");
            
            using SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();

            // Start a transaction for the database changes
            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                int fromUserID;
                int toUserID;

                string getUserIDs = @"
                    SELECT UserID
                    FROM dbo.Profiles
                    WHERE ProfileID = @ProfileID";

                using (SqlCommand command = new SqlCommand(getUserIDs, connection, transaction))
                {
                    command.Parameters.AddWithValue("@ProfileID", fromProfileID);
                    object? fromResult = command.ExecuteScalar();

                    if (fromResult == null)
                        throw new ArgumentException("The current profile does not exist.");

                    fromUserID = Convert.ToInt32(fromResult);

                    command.Parameters["@ProfileID"].Value = toProfileID;
                    object? toResult = command.ExecuteScalar();

                    if (toResult == null)
                        throw new ArgumentException("The selected profile does not exist.");

                    toUserID = Convert.ToInt32(toResult);
                }

                // Save a new decision or update an existing one
                string saveDecision = @"
                     IF EXISTS (
                        SELECT 1 FROM dbo.MatchActions
                        WHERE UserID = @FromID AND TargetUserID = @ToID
                    )
                        UPDATE dbo.MatchActions
                        SET Action = @Decision, ActionAt = GETDATE()
                        WHERE UserID = @FromID AND TargetUserID = @ToID
                    ELSE
                        INSERT INTO dbo.MatchActions (UserID, TargetUserID, Action)
                        VALUES (@FromID, @ToID, @Decision)";


                using (SqlCommand command = new SqlCommand(saveDecision, connection, transaction))
                {
                    command.Parameters.AddWithValue("@FromID", fromUserID);
                    command.Parameters.AddWithValue("@ToID", toUserID);
                    command.Parameters.AddWithValue("@Decision", decision);
                    command.ExecuteNonQuery();
                }

                bool mutualMatch = false;

                if (decision == "LIKE")
                {
                    // Check whether the other user has also liked this profile
                    string checkQuery = @"
                        SELECT COUNT(*) FROM dbo.MatchActions
                        WHERE UserID = @ToID
                        AND TargetUserID = @FromID
                        AND Action = 'LIKE'";

                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection, transaction))
                    {
                        checkCommand.Parameters.AddWithValue("@FromID", fromUserID);
                        checkCommand.Parameters.AddWithValue("@ToID", toUserID);

                        mutualMatch = (int)checkCommand.ExecuteScalar()! > 0;
                    }

                    if (mutualMatch)
                    {
                        // Create a match if one does not already exist
                        int firstID = Math.Min(fromProfileID, toProfileID);
                        int secondID = Math.Max(fromProfileID, toProfileID);

                        string matchQuery = @"
                            If NOT EXISTS (
                                SELECT 1 FROM dbo.Matches
                                WHERE Profile1ID = @First AND Profile2ID = @Second
                            )                                        
                                INSERT INTO dbo.Matches (Profile1ID, Profile2ID)
                                VALUES (@First, @Second)";

                        using (SqlCommand matchCommand = new SqlCommand(matchQuery, connection, transaction))
                        {
                            matchCommand.Parameters.AddWithValue("@First", firstID);
                            matchCommand.Parameters.AddWithValue("@Second", secondID);

                            matchCommand.ExecuteNonQuery();
                        }
                    }
                }

                // Save the changes or undo them if an error occurs
                transaction.Commit();

                return mutualMatch;
            }
            catch
            {
                transaction.Rollback();
                throw;
                
            }
        }
    }
}

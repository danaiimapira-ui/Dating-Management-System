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

            if (decision != "Like" && decision != "Dislike" && decision != "Skip")
                throw new ArgumentException("Invalid decision.");
            
            using SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();

            // Start a transaction for the database changes
            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                // Save a new decision or update an existing one
                string saveDecision = @"
                    If EXISTS (
                        SELECT 1 FROM dbo.LikeDecisions 
                        WHERE FromProfileID = @FromID AND ToProfileID = @ToID
                    )
                    
                        UPDATE dbo.LikeDecisions SET Decision = @Decision
                        WHERE FROMProfileID = @FromID AND ToProfileID = @ToID
                    
                    ELSE 
                        INSERT INTO dbo.LikeDecisions (FROMProfileID, ToProfileID, Decision)
                        VALUES (@FromID, @ToID, @Decision)";


                using (SqlCommand command = new SqlCommand(saveDecision, connection, transaction))
                {
                    command.Parameters.AddWithValue("@FromID", fromProfileID);
                    command.Parameters.AddWithValue("@ToID", toProfileID);
                    command.Parameters.AddWithValue("@Decision", decision);
                    command.ExecuteNonQuery();
                }

                bool mutualMatch = false;

                if (decision == "Like")
                {
                    // Check whether the other user has also liked this profile
                    string checkQuery = @"
                        SELECT COUNT(*) FROM dbo.LikeDecisions 
                        WHERE FromProfileID = @ToID AND ToProfileID = @FromID AND Decision = 'Like'";

                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection, transaction))
                    {
                        checkCommand.Parameters.AddWithValue("@FromID", fromProfileID);
                        checkCommand.Parameters.AddWithValue("@ToID", toProfileID);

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

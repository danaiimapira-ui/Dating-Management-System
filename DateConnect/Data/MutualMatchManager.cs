using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using DateConnect.Models;
using System.Drawing;
using System.IO;

namespace DateConnect.Data
{
    public class MutualMatchManager
    {
        // Database connection string
        private readonly string connectionString = @"Server=localhost;Database=DateConnectDB;Integrated Security=True;TrustServerCertificate=True;";

        public List<DatingProfile> GetMatches(int profileID)
        {
            // Stores the profiles matched with the current user
            List<DatingProfile> matches = new List<DatingProfile>();

            // Open a connection to the database
            using SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();

            // Retrieves matches where the current profile is either Profile1ID or Profile2ID
            string query = @"
                SELECT dbo.Profiles.ProfileID, dbo.Profiles.Name, dbo.Profiles.Age, 
                dbo.Profiles.Gender, dbo.Profiles.Location, dbo.Profiles.Interests, 
                dbo.Profiles.Bio, dbo.Profiles.ProfilePicture, dbo.Profiles.MinPreferredAge, dbo.Profiles.MaxPreferredAge
                FROM dbo.Matches 
                INNER JOIN dbo.Profiles ON dbo.Profiles.ProfileID = dbo.Matches.Profile2ID
                WHERE dbo.Matches.Profile1ID = @ID
                
                UNION ALL
                    
                SELECT dbo.Profiles.ProfileID, dbo.Profiles.Name, dbo.Profiles.Age, 
                dbo.Profiles.Gender, dbo.Profiles.Location, dbo.Profiles.Interests, 
                dbo.Profiles.Bio, dbo.Profiles.ProfilePicture ,dbo.Profiles.MinPreferredAge, dbo.Profiles.MaxPreferredAge
                FROM dbo.Matches 
                INNER JOIN dbo.Profiles ON dbo.Profiles.ProfileID = dbo.Matches.Profile1ID
                WHERE dbo.Matches.Profile2ID = @ID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", profileID);

            // Read the matching profiles returned by the query
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read()) 
            {
                matches.Add(new DatingProfile
                {
                    ProfileID = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Age = reader.GetInt32(2),
                    Gender = reader.GetString(3),
                    Location = reader.GetString(4),
                    Interests = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    Bio = reader.IsDBNull(6) ? "" : reader.GetString(6),
                    ProfilePicture = reader.IsDBNull(7)? null : GetProfilePicture((byte[])reader[7]),
                    MinPreferredAge = reader.GetInt32(8),
                    MaxPreferredAge = reader.GetInt32(9),
                });
            }
            // Return the list of matching profiles
            return matches;
        }

        private Image GetProfilePicture(byte[] imageData)
        {
            using (MemoryStream stream = new MemoryStream(imageData))
            {
                using (Image image = Image.FromStream(stream))
                {
                    return new Bitmap(image);
                }
            }
        }

        public void Unmatch(int currentProfileID, int matchedProfileID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    int currentUserID;
                    int matchedUserID;

                    string getUserIDs = @"
                        SELECT UserID
                        FROM dbo.Profiles
                        WHERE ProfileID = @ProfileID";

                    using (SqlCommand command = new SqlCommand(getUserIDs, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@ProfileID", currentProfileID);
                        currentUserID = (int)command.ExecuteScalar()!;

                        command.Parameters["@ProfileID"].Value = matchedProfileID;
                        matchedUserID = (int)command.ExecuteScalar()!;
                    }

                    string deleteMatches = @"
                        DELETE FROM dbo.Matches
                        WHERE (Profile1ID = @CurrentID AND Profile2ID = @MatchedID)
                        OR (Profile1ID = @MatchedID AND Profile2ID = @CurrentID)";

                    using (SqlCommand command = new SqlCommand(deleteMatches, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@CurrentID", currentProfileID);
                        command.Parameters.AddWithValue("@MatchedID", matchedProfileID);
                        command.ExecuteNonQuery();
                    }

                    string deleteActions = @"
                        DELETE FROM dbo.MatchActions
                        WHERE (UserID = @CurrentUserID AND TargetUserID = @MatchedUserID)
                        OR (UserID = @MatchedUserID AND TargetUserID = @CurrentUserID)";

                    using (SqlCommand command = new SqlCommand(deleteActions, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@CurrentUserID", currentUserID);
                        command.Parameters.AddWithValue("@MatchedUserID", matchedUserID);
                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }    
        }
    }
}

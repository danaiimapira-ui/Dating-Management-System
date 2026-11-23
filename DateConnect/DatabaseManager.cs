using DateConnect.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace DateConnect
{
    public class DatabaseManager
    {
        // Connection details for the SQL Server database
        private readonly string connectionString = @"Server=localhost;Database=DateConnectDB;Integrated Security=True;TrustServerCertificate=True;";

        // Create and return a database connection
        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // Check whether the database connection is working
        public bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        // Retrieve all dating profiles from the database
        public List<DatingProfile> GetAllProfiles()
        {
            List<DatingProfile> profiles = new List<DatingProfile>();

            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                // Select the profile details from the Profiles table
                string query = "SELECT ProfileID, Name, Age, Gender, Location, Interests FROM Profiles";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    // Read each database record and create a DatingProfile object
                    while (reader.Read())
                    {
                        DatingProfile profile = new DatingProfile
                        {
                            ProfileID = Convert.ToInt32(reader["ProfileID"]),
                            Name = reader["Name"].ToString() ?? "",
                            Age = Convert.ToInt32(reader["Age"]),
                            Gender = reader["Gender"].ToString() ?? "",
                            Location = reader["Location"].ToString() ?? "",
                            Interests = reader["Interests"].ToString() ?? ""
                        };

                        profiles.Add(profile);
                    }
                }
            }

            // Return the list of retrieved profiles
            return profiles;
        }

        public List<DatingProfile> GetUndecidedProfiles(int fromUserID)
        {
            List<DatingProfile> profiles = new List<DatingProfile>();

            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT ProfileID, Name, Age, Gender, Location, Interests, MinPreferredAge, MaxPreferredAge
                    FROM dbo.Profiles
                    WHERE UserID <> @FromUserID
                        AND UserID NOT IN (
                            SELECT TargetUserID
                            FROM dbo.MatchActions
                            WHERE UserID = @FromUserID
                        )
                        AND Age >= (
                            SELECT MinPreferredAge
                            FROM dbo.Profiles
                            WHERE UserID = @FromUserID
                        )
                        AND Age <= (
                            SELECT MaxPreferredAge
                            FROM dbo.Profiles
                            WHERE UserID = @FromUserID
                        )
                        AND (
                            SELECT Age
                            FROM dbo.Profiles
                            WHERE UserID = @FromUserID
                        ) BETWEEN MinPreferredAge AND MaxPreferredAge;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FromUserID", fromUserID);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DatingProfile profile = new DatingProfile
                            {
                                ProfileID = Convert.ToInt32(reader["ProfileID"]),
                                Name = reader["Name"].ToString() ?? "",
                                Age = Convert.ToInt32(reader["Age"]),
                                Gender = reader["Gender"].ToString() ?? "",
                                Location = reader["Location"].ToString() ?? "",
                                Interests = reader["Interests"].ToString() ?? "",
                                MinPreferredAge = Convert.ToInt32(reader["MinPreferredAge"]),
                                MaxPreferredAge = Convert.ToInt32(reader["MaxPreferredAge"])
                            };
                            profiles.Add(profile);
                        }
                    }
                }
            }
            return profiles;
        }

        public bool HasDecision(int fromUserID, int targetUserID)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT COUNT(*)
                    FROM dbo.MatchActions
                    WHERE UserID = @FromUserID
                    AND TargetUserID = @TargetUserID;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FromUserID", fromUserID);
                    command.Parameters.AddWithValue("@TargetUserID", targetUserID);

                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }
    }
}

using System;
using DateConnect.DataStructures;
using Microsoft.Data.SqlClient; 


namespace DateConnect.Matching
{
    public class MatchAction
    {
        public int TargetUserId;
        public bool Liked;
    }

    // Reads and writes profiles and like/pass actions in SQL Server for the matching engine.
    public class MatchRepository
    {
        private readonly string connectionString;

        public MatchRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string is required.");
            this.connectionString = connectionString;
        }

        private const string ProfileColumns =
            "SELECT ProfileTable.UserID, ProfileTable.Name, ProfileTable.Age, ProfileTable.Interests, ProfileTable.Bio, " + 
            "ProfileTable.MinPreferredAge, ProfileTable.MaxPreferredAge, " +  
            "COALESCE(LocationTable.Name, NULLIF(ProfileTable.Location, '')), LocationTable.Latitude, LocationTable.Longitude " + 
            "FROM Profiles AS ProfileTable LEFT JOIN Locations AS LocationTable ON LocationTable.LocationID = ProfileTable.LocationID";

        // Turns the current row of the reader into a MatchProfile, using safe defaults for NULL columns.
        private static MatchProfile ReadProfile(SqlDataReader reader)  
        {
            MatchProfile profile = new MatchProfile(); 
            profile.UserId = reader.GetInt32(0);
            profile.Name = reader.IsDBNull(1) ? "" : reader.GetString(1);
            profile.Age = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
            profile.Interests = reader.IsDBNull(3) ? "" : reader.GetString(3);
            profile.Bio = reader.IsDBNull(4) ? "" : reader.GetString(4);
            profile.MinAgePref = reader.IsDBNull(5) ? 0 : reader.GetInt32(5);
            profile.MaxAgePref = reader.IsDBNull(6) ? 0 : reader.GetInt32(6);
            profile.IsActive = true;                  
            profile.LastActive = DateTime.MinValue;    
            profile.LocationName = reader.IsDBNull(7) ? "" : reader.GetString(7);
            if (!reader.IsDBNull(8) && !reader.IsDBNull(9))
            {
                profile.Latitude = Convert.ToDouble(reader.GetDecimal(8));
                profile.Longitude = Convert.ToDouble(reader.GetDecimal(9));
            }
            return profile;
        }

        // Returns the logged-in user's profile, or null if they have not created one.
        public MatchProfile? LoadProfile(int userId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))  
            using (SqlCommand command = new SqlCommand(ProfileColumns + " WHERE ProfileTable.UserID = @UserId", connection))  
            {
                command.Parameters.AddWithValue("@UserId", userId);  
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())  
                {
                    return reader.Read() ? ReadProfile(reader) : null;
                }
            }
        }

        // Returns every profile; the engine itself removes the viewer and already-seen users.
        public DynamicArray<MatchProfile> LoadAllProfiles()
        {
            DynamicArray<MatchProfile> allProfiles = new DynamicArray<MatchProfile>(); 
            using (SqlConnection connection = new SqlConnection(connectionString)) 
            using (SqlCommand command = new SqlCommand(ProfileColumns, connection))  
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())  
                {
                    while (reader.Read()) allProfiles.Add(ReadProfile(reader));
                }
            }
            return allProfiles;
        }

        // Returns the past likes/passes of this user, oldest first.
        public DynamicArray<MatchAction> LoadActions(int userId)
        {
            DynamicArray<MatchAction> actions = new DynamicArray<MatchAction>();  
            using (SqlConnection connection = new SqlConnection(connectionString))  
            using (SqlCommand command = new SqlCommand(  
                "SELECT TargetUserID, Action FROM MatchActions WHERE UserID = @UserId ORDER BY ActionAt, ActionID", connection))  
            {
                command.Parameters.AddWithValue("@UserId", userId);  
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())  
                {
                    while (reader.Read())
                    {
                        MatchAction action = new MatchAction();  
                        action.TargetUserId = reader.GetInt32(0);
                        action.Liked = reader.GetString(1) == "LIKE";
                        actions.Add(action);
                    }
                }
            }
            return actions;
        }

        // Saves a like or pass, updating the existing row if this user already acted on the target.
        public void SaveAction(int userId, int targetUserId, bool liked)
        {
            if (userId == targetUserId) throw new ArgumentException("Cannot act on yourself.");
            const string saveQuery =  
                "IF EXISTS (SELECT 1 FROM MatchActions WHERE UserID = @UserId AND TargetUserID = @TargetUserId) " +  
                "  UPDATE MatchActions SET Action = @Action, ActionAt = GETDATE() WHERE UserID = @UserId AND TargetUserID = @TargetUserId " +  
                "ELSE " +
                "  INSERT INTO MatchActions (UserID, TargetUserID, Action) VALUES (@UserId, @TargetUserId, @Action)"; 
            using (SqlConnection connection = new SqlConnection(connectionString))  
            using (SqlCommand command = new SqlCommand(saveQuery, connection))  
            {
                command.Parameters.AddWithValue("@UserId", userId);  
                command.Parameters.AddWithValue("@TargetUserId", targetUserId);  
                command.Parameters.AddWithValue("@Action", liked ? "LIKE" : "PASS");  
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        // Deletes all of this user's likes/passes; used by the Start / Reset button so the learning can be demoed again.
        public void ClearActions(int userId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString)) 
            using (SqlCommand command = new SqlCommand("DELETE FROM MatchActions WHERE UserID = @UserId", connection))  
            {
                command.Parameters.AddWithValue("@UserId", userId);  
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}

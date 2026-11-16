using System;
using DateConnect.DataStructures;
using Microsoft.Data.SqlClient;

namespace DateConnect.Matching
{
    ///One past like/pass, used to rebuild the learning when the user comes back.<
    public class MatchAction
    {
        public int TargetUserId;
        public bool Liked;
    }

    /// The repository handles all database access for the matching engine, including reading profiles and past actions, and saving new actions.
    public class MatchRepository
    {
        // Connection string to the database, used for all queries.
        private readonly string connectionString;

        /// Initializes the repository with a connection string to the database.
        public MatchRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string is required.");
            this.connectionString = connectionString;
        }

        /// SQL query to read the public profile columns, plus location name and coordinates if available.
        private const string ProfileColumns =
            "SELECT p.UserID, p.Name, p.Age, p.Interests, p.Bio, p.MinPreferredAge, p.MaxPreferredAge, " +
            "l.Name, l.Latitude, l.Longitude " +
            "FROM Profiles p LEFT JOIN Locations l ON l.LocationID = p.LocationID";

        /// Reads a profile from the current row of a SqlDataReader. Returns null if the row is empty.
        private static MatchProfile ReadProfile(SqlDataReader r)
        {
            MatchProfile p = new MatchProfile();
            p.UserId = r.GetInt32(0);
            p.Name = r.IsDBNull(1) ? "" : r.GetString(1);
            p.Age = r.IsDBNull(2) ? 0 : r.GetInt32(2);
            p.Interests = r.IsDBNull(3) ? "" : r.GetString(3);
            p.Bio = r.IsDBNull(4) ? "" : r.GetString(4);
            p.MinAgePref = r.IsDBNull(5) ? 0 : r.GetInt32(5);
            p.MaxAgePref = r.IsDBNull(6) ? 0 : r.GetInt32(6);
            p.IsActive = true;                   
            p.LastActive = DateTime.MinValue;    D
            p.LocationName = r.IsDBNull(7) ? "" : r.GetString(7);
            if (!r.IsDBNull(8) && !r.IsDBNull(9))
            {
                p.Latitude = Convert.ToDouble(r.GetDecimal(8));
                p.Longitude = Convert.ToDouble(r.GetDecimal(9));
            }
            return p;
        }

        ///The logged-in user's profile, or null if they have not created one.
        public MatchProfile LoadProfile(int userId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(ProfileColumns + " WHERE p.UserID = @u", conn))
            {
                cmd.Parameters.AddWithValue("@u", userId);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    return r.Read() ? ReadProfile(r) : null;
                }
            }
        }

        ///Every profile (the engine itself removes the viewer, already-seen users, etc.).
        public DynamicArray<MatchProfile> LoadAllProfiles()
        {
            DynamicArray<MatchProfile> all = new DynamicArray<MatchProfile>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(ProfileColumns, conn))
            {
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read()) all.Add(ReadProfile(r));
                }
            }
            return all;
        }

        ///Past likes/passes of this user, oldest first.
        public DynamicArray<MatchAction> LoadActions(int userId)
        {
            DynamicArray<MatchAction> list = new DynamicArray<MatchAction>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TargetUserID, Action FROM MatchActions WHERE UserID = @u ORDER BY ActionAt, ActionID", conn))
            {
                cmd.Parameters.AddWithValue("@u", userId);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        MatchAction a = new MatchAction();
                        a.TargetUserId = r.GetInt32(0);
                        a.Liked = r.GetString(1) == "LIKE";
                        list.Add(a);
                    }
                }
            }
            return list;
        }

        /// Saves a like or pass for the user. If they already acted on that target, it is updated.
        public void SaveAction(int userId, int targetUserId, bool liked)
        {
            if (userId == targetUserId) throw new ArgumentException("Cannot act on yourself.");
            const string sql =
                "IF EXISTS (SELECT 1 FROM MatchActions WHERE UserID = @u AND TargetUserID = @t) " +
                "  UPDATE MatchActions SET Action = @a, ActionAt = GETDATE() WHERE UserID = @u AND TargetUserID = @t " +
                "ELSE " +
                "  INSERT INTO MatchActions (UserID, TargetUserID, Action) VALUES (@u, @t, @a)";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@u", userId);
                cmd.Parameters.AddWithValue("@t", targetUserId);
                cmd.Parameters.AddWithValue("@a", liked ? "LIKE" : "PASS");
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// Used by the Start / Reset button so you can demo the learning again.
        public void ClearActions(int userId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM MatchActions WHERE UserID = @u", conn))
            {
                cmd.Parameters.AddWithValue("@u", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
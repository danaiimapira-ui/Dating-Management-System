using DateConnect.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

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

        // Retrieves profiles that match the user's age preferences and have not been decided on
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

        // Retrieves the user's chat list, including the latest message and unread message count
        public DataTable GetChatList(int userID)
        {
            DataTable chatList = new DataTable();

            string query = @"
                SELECT Profiles.UserID, Profiles.Name, LatestMessage.MessageText,
                LatestMessage.SentAt, LatestMessage.SenderID, LatestMessage.IsRead,

                ( 
                    SELECT COUNT (*)
                    FROM Messages
                    WHERE Messages.SenderID = ChatPartners.OtherUserID
                    AND Messages.ReceiverID = @UserID
                    AND Messages.IsRead = 0
                ) AS UnreadCount

                FROM 
                (
                    SELECT ReceiverID AS OtherUserID
                    FROM Messages
                    WHERE SenderID = @UserID

                    UNION

                    SELECT SenderID AS OtherUserID
                    FROM Messages
                    WHERE ReceiverID = @UserID

                ) AS ChatPartners

                INNER JOIN Profiles ON Profiles.UserID = ChatPartners.OtherUserID

                INNER JOIN Messages AS LatestMessage ON LatestMessage.MessageID = 
                (
                    SELECT TOP 1 Messages.MessageID FROM Messages
                    WHERE 
                        (Messages.SenderID = @UserID AND Messages.ReceiverID = ChatPartners.OtherUserID)

                        OR
                    
                        (Messages.SenderID = ChatPartners.OtherUserID AND Messages.ReceiverID = @UserID)

                    ORDER BY Messages.SentAt DESC, Messages.MessageID DESC
                )

                ORDER BY LatestMessage.SentAt DESC;";

            using (SqlConnection connection = GetConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(chatList);
                    }
                }
            }

            return chatList;
        }

        // Marks incoming messages from a selected contact as read
        public void MarkMessagesAsRead(int currentUserID, int otherUserID)
        {
            string query = @"
                UPDATE Messages SET IsRead = 1 
                WHERE SenderID = @OtherUserID 
                AND ReceiverID = @CurrentUserID 
                AND IsRead = 0";

            using (SqlConnection connection = GetConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CurrentUserID", currentUserID);
                    command.Parameters.AddWithValue("@OtherUserID", otherUserID);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        // Retrieves all messages exchanged between two users in chronological order
        public DataTable GetConversation(int currentUserID, int otherUserID)
        {
            DataTable conversation = new DataTable();

            string query = @"
                SELECT MessageID, MessageText, SentAt, IsRead, SenderID, ReceiverID         
                FROM Messages
                WHERE 
                        (SenderID = @CurrentUserID AND ReceiverID = @OtherUserID)

                        OR
                    
                        (SenderID = @OtherUserID AND ReceiverID = @CurrentUserID)


                ORDER BY SentAt ASC, MessageID ASC;";

            using (SqlConnection connection = GetConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CurrentUserID", currentUserID);
                    command.Parameters.AddWithValue("@OtherUserID", otherUserID);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(conversation);
                    }
                }
            }

            return conversation;
        }

        // Saves a new message between two users in the database
        public void SendMessage(int senderID, int receiverID, string messageText)
        {
            string query = @"
                INSERT INTO Messages (SenderID, ReceiverID, MessageText)
                VALUES (@SenderID, @ReceiverID, @MessageText);";

            using (SqlConnection connection = GetConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SenderID", senderID);
                    command.Parameters.AddWithValue("@ReceiverID", receiverID);
                    command.Parameters.AddWithValue("@MessageText", messageText);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }


        // Saves a user's search, even when no profiles match
        public void SaveSearchHistory(
            int userID,
            string searchText,
            int? age,
            string gender,
            string location,
            string interests)
        {
            string query = @"
        INSERT INTO SearchHistory
        (UserID, SearchText, Age, Gender, Location, Interests)
        VALUES
        (@UserID, @SearchText, @Age, @Gender, @Location, @Interests);";

            using (SqlConnection connection = GetConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);

                    command.Parameters.AddWithValue("@SearchText",
                        string.IsNullOrWhiteSpace(searchText) ? DBNull.Value : (object)searchText);

                    command.Parameters.AddWithValue("@Age",
                        age.HasValue ? (object)age.Value : DBNull.Value);

                    command.Parameters.AddWithValue("@Gender",
                        string.IsNullOrWhiteSpace(gender) || gender == "Any"
                        ? DBNull.Value : (object)gender);

                    command.Parameters.AddWithValue("@Location",
                        string.IsNullOrWhiteSpace(location) ? DBNull.Value : (object)location);

                    command.Parameters.AddWithValue("@Interests",
                        string.IsNullOrWhiteSpace(interests) ? DBNull.Value : (object)interests);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        // Retrieves the search history of a specific user
        public DataTable GetSearchHistory(int userID)
        {
            DataTable history = new DataTable();

            string query = @"
        SELECT SearchHistoryID, SearchText, Age, Gender,
               Location, Interests, SearchDate
        FROM SearchHistory
        WHERE UserID = @UserID
        ORDER BY SearchDate DESC;";

            using (SqlConnection connection = GetConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(history);
                    }
                }
            }

            return history;
        }

    }
}
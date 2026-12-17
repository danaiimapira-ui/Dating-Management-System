using DateConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace DateConnect.Data
{
    // Manages database access and entity configurations using Entity Framework Core.
    public class DateConnectDbContext : DbContext
    {
        // Represents the database tables used by the application.
        public DbSet<DatingProfile> Profiles { get; set; }
        public DbSet<ProfileGenderPreference> ProfileGenderPreferences { get; set; }
        public DbSet<LikeDislikeDecision> MatchActions { get; set; }
        public DbSet<UserAccount> UserAccounts { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<ProfilePhoto> ProfilePhotos { get; set; }
        public DbSet<Match> Matches { get; set; }
        public DbSet<DateConnect.Models.Message> Messages { get; set; }
        public DbSet<ChatbotMessage> ChatbotMessages { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }
        public DbSet<SearchHistory> SearchHistories { get; set; }
        public DbSet<MatchRequest> MatchRequests { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        public DbSet<ProfileView> ProfileViews { get; set; }
        public DbSet<SearchHistorySettings> SearchHistorySettings { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<BlockedUser> BlockedUsers { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<PostLike> PostLikes { get; set; }
        public DbSet<PostComment> PostComments { get; set; }
        public DbSet<GameSession> GameSessions { get; set; }

        // Configures the connection to the SQL Server database.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=localhost;Database=DateConnectDB;Integrated Security=True;TrustServerCertificate=True;");
        }

        // Defines table mappings, primary keys, relationships and database constraints.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configures profile details and ensures each user has only one profile.
            modelBuilder.Entity<DatingProfile>(entity =>
            {
                entity.ToTable("Profiles");

                entity.HasKey(datingProfile => datingProfile.ProfileID);

                entity.Property(datingProfile => datingProfile.ProfileID)
                      .ValueGeneratedOnAdd();

                entity.HasIndex(datingProfile => datingProfile.UserID)
                      .IsUnique();

                entity.Property(datingProfile => datingProfile.Interests)
                      .IsRequired(false);

                entity.Property(datingProfile => datingProfile.Bio)
                      .IsRequired(false);

                entity.Property(datingProfile => datingProfile.ProfilePictureData)
                      .HasColumnName("ProfilePicture")
                      .IsRequired(false);

                entity.Property(datingProfile => datingProfile.Location)
                      .IsRequired();

                // Excludes properties that are not mapped to columns in the Profiles table.
                entity.Ignore(datingProfile => datingProfile.ProfilePicture);
                entity.Ignore(datingProfile => datingProfile.Username);
                entity.Ignore(datingProfile => datingProfile.Email);
                entity.Ignore(datingProfile => datingProfile.RegisteredAt);
                entity.Ignore(datingProfile => datingProfile.AccountStatus);
                entity.Ignore(datingProfile => datingProfile.MatchedAt);
            });

            // Configures gender preferences and prevents duplicate preferences per user.
            modelBuilder.Entity<ProfileGenderPreference>(entity =>
            {
                entity.ToTable("ProfileGenderPreferences");

                entity.HasKey(preference => preference.PreferenceID);

                entity.Property(preference => preference.PreferenceID)
                    .ValueGeneratedOnAdd();

                entity.Property(preference => preference.PreferredGender)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.HasIndex(preference => new
                {
                    preference.UserID,
                    preference.PreferredGender
                }).IsUnique();

                entity.HasOne<UserAccount>()
                    .WithMany()
                    .HasForeignKey(preference => preference.UserID)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configures mutual matches and records when each match is created.
            modelBuilder.Entity<Match>(entity =>
            {
                entity.ToTable("Matches");

                entity.HasKey(match => match.MatchID);

                entity.Property(match => match.MatchID)
                      .ValueGeneratedOnAdd();

                entity.Property(match => match.MatchedAt)
                      .HasDefaultValueSql("SYSUTCDATETIME()")
                      .IsRequired(false);

                // Prevents duplicate matches with the same ordered pair of profile IDs.
                entity.HasIndex(match => new
                {
                    match.Profile1ID,
                    match.Profile2ID
                }).IsUnique();
            });

            // Stores one like or dislike decision per user and target user.
            modelBuilder.Entity<LikeDislikeDecision>(entity =>
            {
                entity.ToTable("MatchActions");

                entity.HasKey(likeDislikeDecision => likeDislikeDecision.ActionID);

                entity.Property(likeDislikeDecision => likeDislikeDecision.ActionID)
                      .ValueGeneratedOnAdd();

                entity.Property(likeDislikeDecision => likeDislikeDecision.Action)
                      .HasMaxLength(7)
                      .IsRequired();

                entity.HasIndex(likeDislikeDecision => new
                {
                    likeDislikeDecision.UserID,
                    likeDislikeDecision.TargetUserID
                }).IsUnique();
            });

            // Configures match requests, their status and sender-receiver relationships.
            modelBuilder.Entity<MatchRequest>(entity =>
            {
                entity.ToTable("MatchRequests");

                entity.HasKey(request => request.RequestID);

                entity.Property(request => request.RequestID)
                    .ValueGeneratedOnAdd();

                entity.Property(request => request.Status)
                    .HasMaxLength(10)
                    .IsRequired()
                    .HasDefaultValue("PENDING");

                entity.Property(request => request.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasOne<UserAccount>()
                    .WithMany()
                    .HasForeignKey(request => request.SenderUserID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<UserAccount>()
                    .WithMany()
                    .HasForeignKey(request => request.ReceiverUserID)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(request => new
                {
                    request.ReceiverUserID,
                    request.Status
                });
            });

            // Configures user notifications and sets new notifications as unread.
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.ToTable("Notifications");

                entity.HasKey(notification => notification.NotificationID);

                entity.Property(notification => notification.NotificationID)
                    .ValueGeneratedOnAdd();

                entity.Property(notification => notification.Title)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(notification => notification.Message)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(notification => notification.NotificationType)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(notification => notification.IsRead)
                    .HasDefaultValue(false);

                entity.Property(notification => notification.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasOne<UserAccount>()
                    .WithMany()
                    .HasForeignKey(notification => notification.UserID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(notification => new
                {
                    notification.UserID,
                    notification.IsRead
                });
            });

            // Configures user accounts and ensures usernames and email addresses are unique.
            modelBuilder.Entity<UserAccount>(entity =>
            {
                entity.ToTable("UserAccounts");

                entity.HasKey(userAccount => userAccount.UserID);

                entity.Property(userAccount => userAccount.UserID)
                      .ValueGeneratedOnAdd();

                entity.Property(userAccount => userAccount.Username)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(userAccount => userAccount.Email)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(userAccount => userAccount.Password)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(userAccount => userAccount.Role)
                      .HasMaxLength(10)
                      .IsRequired();

                entity.Property(userAccount => userAccount.RegisteredAt)
                      .IsRequired();

                entity.Property(userAccount => userAccount.AccountStatus)
                      .HasMaxLength(12)
                      .IsRequired();

                entity.HasIndex(userAccount => userAccount.Username)
                      .IsUnique();

                entity.HasIndex(userAccount => userAccount.Email)
                      .IsUnique();
            });

            // Configures location names, districts and geographical coordinates.
            modelBuilder.Entity<Location>(entity =>
            {
                entity.ToTable("Locations");

                entity.HasKey(location => location.LocationID);

                entity.Property(location => location.LocationID)
                      .ValueGeneratedOnAdd();

                entity.Property(location => location.Name)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(location => location.District)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(location => location.Latitude).HasPrecision(9, 6);

                entity.Property(location => location.Longitude).HasPrecision(9, 6);
            });

            // Stores profile photos as binary data with their upload dates.
            modelBuilder.Entity<ProfilePhoto>(entity =>
            {
                entity.ToTable("ProfilePhotos");

                entity.HasKey(photo => photo.PhotoID);

                entity.Property(photo => photo.PhotoID)
                    .ValueGeneratedOnAdd();

                entity.Property(photo => photo.Photo)
                    .IsRequired()
                    .HasColumnType("varbinary(max)");

                entity.Property(photo => photo.UploadedAt)
                    .HasDefaultValueSql("GETDATE()");

                entity.Property(photo => photo.UserID)
                    .IsRequired();
            });

            // Configures messages, sender and receiver IDs, sending time and read status.
            modelBuilder.Entity<DateConnect.Models.Message>(entity =>
            {
                entity.ToTable("Messages");

                entity.HasKey(message => message.MessageID);

                entity.Property(message => message.MessageID)
                    .ValueGeneratedOnAdd();

                entity.Property(message => message.MessageText)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(message => message.SentAt)
                    .HasDefaultValueSql("GETDATE()");

                entity.Property(message => message.IsRead)
                    .HasDefaultValue(false);

                entity.Property(message => message.SenderID)
                    .IsRequired();

                entity.Property(message => message.ReceiverID)
                    .IsRequired();
            });

            // Configures chatbot messages, message types and answer sources.
            modelBuilder.Entity<ChatbotMessage>(entity =>
            {
                entity.ToTable("ChatbotMessages");

                entity.HasKey(message => message.ChatbotMessageID);

                entity.Property(message => message.ChatbotMessageID)
                    .ValueGeneratedOnAdd();

                entity.Property(message => message.MessageText)
                    .IsRequired();

                entity.Property(message => message.MessageType)
                    .IsRequired();

                entity.Property(message => message.AnswerSource);

                entity.Property(message => message.UserID)
                    .IsRequired();
            });

            // Configures activity logs to record usernames and actions.
            modelBuilder.Entity<ActivityLog>(entity =>
            {
                entity.ToTable("ActivityLog");

                entity.HasKey(logEntry => logEntry.LogID);

                entity.Property(logEntry => logEntry.LogID)
                    .ValueGeneratedOnAdd();

                entity.Property(logEntry => logEntry.Username)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(logEntry => logEntry.Action)
                    .HasMaxLength(20)
                    .IsRequired();
            });

            // Configures search history and automatically records the search date.
            modelBuilder.Entity<SearchHistory>(entity =>
            {
                entity.ToTable("SearchHistory");

                entity.HasKey(history => history.SearchHistoryID);

                entity.Property(history => history.SearchHistoryID)
                    .ValueGeneratedOnAdd();

                entity.Property(history => history.SearchDate)
                    .HasDefaultValueSql("GETDATE()");
            });

            // Records profile views and the time each profile was viewed.
            modelBuilder.Entity<ProfileView>(entity =>
            {
                entity.ToTable("ProfileViews");

                entity.HasKey(view => view.ProfileViewID);

                entity.Property(view => view.ProfileViewID)
                    .ValueGeneratedOnAdd();

                entity.Property(view => view.ViewedAt)
                    .HasDefaultValueSql("GETDATE()");
            });

            // Uses the existing user ID as the primary key for search history settings.
            modelBuilder.Entity<SearchHistorySettings>(entity =>
            {
                entity.ToTable("SearchHistorySettings");

                entity.HasKey(settings => settings.UserID);

                entity.Property(settings => settings.UserID)
                    .ValueGeneratedNever();
            });

            // Configures user reports, including the reason, details and status.
            modelBuilder.Entity<Report>(entity =>
            {
                entity.ToTable("Reports");

                entity.HasKey(report => report.ReportID);

                entity.Property(report => report.ReportID)
                    .ValueGeneratedOnAdd();

                entity.Property(report => report.Reason)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(report => report.Details)
                    .HasMaxLength(500)
                    .IsRequired(false);

                entity.Property(report => report.Status)
                    .HasMaxLength(10)
                    .IsRequired();

                entity.Property(report => report.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");
            });

            // Records blocked users and prevents duplicate block entries.
            modelBuilder.Entity<BlockedUser>(entity =>
            {
                entity.ToTable("BlockedUsers");

                entity.HasKey(block => block.BlockID);

                entity.Property(block => block.BlockID)
                    .ValueGeneratedOnAdd();

                entity.Property(block => block.BlockedAt)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasIndex(block => new
                {
                    block.BlockerUserID,
                    block.BlockedUserID
                }).IsUnique();
            });

            // Configures posts with optional text and photos.
            modelBuilder.Entity<Post>(entity =>
            {
                entity.ToTable("Posts");

                entity.HasKey(post => post.PostID);

                entity.Property(post => post.PostID)
                    .ValueGeneratedOnAdd();

                entity.Property(post => post.PostText)
                    .HasMaxLength(300)
                    .IsRequired(false);

                entity.Property(post => post.Photo)
                    .IsRequired(false);

                entity.Property(post => post.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");
            });

            // Prevents a user from liking the same post more than once.
            modelBuilder.Entity<PostLike>(entity =>
            {
                entity.ToTable("PostLikes");

                entity.HasKey(postLike => postLike.PostLikeID);

                entity.Property(postLike => postLike.PostLikeID)
                    .ValueGeneratedOnAdd();

                entity.Property(postLike => postLike.LikedAt)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasIndex(postLike => new
                {
                    postLike.PostID,
                    postLike.UserID
                }).IsUnique();
            });

            // Configures post comments and their relationships with posts and users.
            modelBuilder.Entity<PostComment>(entity =>
            {
                entity.ToTable("PostComments");

                entity.HasKey(comment => comment.CommentID);

                entity.Property(comment => comment.CommentID)
                    .ValueGeneratedOnAdd();

                entity.Property(comment => comment.CommentText)
                    .HasMaxLength(300)
                    .IsRequired();

                entity.Property(comment => comment.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasOne<Post>()
                    .WithMany()
                    .HasForeignKey(comment => comment.PostID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<UserAccount>()
                    .WithMany()
                    .HasForeignKey(comment => comment.UserID)
                    .OnDelete(DeleteBehavior.NoAction);

                // Links replies to their parent comments.
                entity.HasOne<PostComment>()
                    .WithMany()
                    .HasForeignKey(comment => comment.ParentCommentID)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(comment => new
                {
                    comment.PostID,
                    comment.CreatedAt
                });
            });

            // Configures game sessions, player answers and game status.
            modelBuilder.Entity<GameSession>(entity =>
            {
                entity.ToTable("GameSessions");

                entity.HasKey(session => session.GameSessionID);

                entity.Property(session => session.GameSessionID)
                    .ValueGeneratedOnAdd();

                entity.Property(session => session.GameType)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(session => session.QuestionIDs)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(session => session.Player1Answers)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(session => session.Player2Answers)
                    .HasMaxLength(100)
                    .IsRequired(false);

                entity.Property(session => session.Status)
                    .HasMaxLength(12)
                    .IsRequired();

                entity.Property(session => session.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasOne<UserAccount>()
                    .WithMany()
                    .HasForeignKey(session => session.Player1UserID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<UserAccount>()
                    .WithMany()
                    .HasForeignKey(session => session.Player2UserID)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(session => new
                {
                    session.Player2UserID,
                    session.Status
                });
            });
        }
    }
}
IF DB_ID('DateConnectDB') IS NULL
    CREATE DATABASE DateConnectDB;
GO

USE DateConnectDB;
GO

IF OBJECT_ID('dbo.UserAccounts', 'U') IS NULL
CREATE TABLE UserAccounts (
	UserID INT IDENTITY(1,1) PRIMARY KEY,
	Username VARCHAR(50) NOT NULL UNIQUE,
	Email VARCHAR(255) NOT NULL UNIQUE,
	Password VARCHAR(255) NOT NULL
);

IF OBJECT_ID('dbo.Locations', 'U') IS NULL
CREATE TABLE Locations (
	LocationID INT IDENTITY(1,1) PRIMARY KEY,
	Name VARCHAR(100) NOT NULL UNIQUE,
	District VARCHAR(50) NOT NULL,
	Latitude DECIMAL(9,6) NOT NULL CHECK (Latitude BETWEEN -90 AND 90),
	Longitude DECIMAL(9,6) NOT NULL CHECK (Longitude BETWEEN -180 AND 180)
);
IF COL_LENGTH('dbo.UserAccounts', 'Role') IS NULL
ALTER TABLE UserAccounts
ADD Role VARCHAR(10) NOT NULL
	CONSTRAINT DF_UserAccounts_Role DEFAULT 'User' WITH VALUES;

IF COL_LENGTH('dbo.UserAccounts', 'RegisteredAt') IS NULL
ALTER TABLE UserAccounts
ADD RegisteredAt DATETIME NOT NULL
	CONSTRAINT DF_UserAccounts_RegisteredAt DEFAULT GETDATE() WITH VALUES;

IF COL_LENGTH('dbo.UserAccounts', 'AccountStatus') IS NULL
ALTER TABLE UserAccounts
ADD AccountStatus VARCHAR(12) NOT NULL
	CONSTRAINT DF_UserAccounts_AccountStatus DEFAULT 'Active' WITH VALUES;
GO

IF OBJECT_ID('dbo.Profiles', 'U') IS NULL
CREATE TABLE Profiles (
	ProfileID INT IDENTITY(1,1) PRIMARY KEY,
	Name VARCHAR(100) NOT NULL,
	Age INT NOT NULL CHECK (Age >= 18 AND Age <= 100),
	Gender VARCHAR(20) NOT NULL,
	Location VARCHAR(100) NOT NULL,
	LocationID INT NOT NULL,
	Interests VARCHAR(500),
	Bio VARCHAR(500),
	ProfilePicture VARBINARY(MAX) NULL,
	MinPreferredAge INT NOT NULL DEFAULT 18 CHECK (MinPreferredAge >= 18),
	MaxPreferredAge INT NOT NULL DEFAULT 100 CHECK (MaxPreferredAge <= 100),
	UserID INT NOT NULL UNIQUE,
	CONSTRAINT FK_Profiles_UserAccounts FOREIGN KEY (UserID) REFERENCES UserAccounts(UserID),
	CONSTRAINT FK_Profiles_Locations FOREIGN KEY (LocationID) REFERENCES Locations(LocationID),
	CONSTRAINT CK_Profiles_PreferredAge CHECK (MinPreferredAge <= MaxPreferredAge)
);

IF OBJECT_ID('dbo.ProfilePhotos', 'U') IS NULL
CREATE TABLE ProfilePhotos (
	PhotoID INT IDENTITY(1,1) PRIMARY KEY,
	Photo VARBINARY(MAX) NOT NULL,
	UploadedAt DATETIME NOT NULL DEFAULT GETDATE(),
	UserID INT NOT NULL,
	CONSTRAINT FK_ProfilePhotos_UserAccounts FOREIGN KEY (UserID) REFERENCES UserAccounts(UserID) ON DELETE CASCADE
);

IF COL_LENGTH('dbo.ProfilePhotos', 'IsFavourite') IS NULL
ALTER TABLE dbo.ProfilePhotos
ADD IsFavourite BIT NOT NULL
	CONSTRAINT DF_ProfilePhotos_IsFavourite DEFAULT 0 WITH VALUES;

IF OBJECT_ID('dbo.Matches', 'U') IS NULL
CREATE TABLE Matches (
    MatchID INT IDENTITY(1,1) PRIMARY KEY,
    Profile1ID INT NOT NULL,
    Profile2ID INT NOT NULL,
    MatchedAt DATETIME2 NULL
    CONSTRAINT DF_Matches_MatchedAt DEFAULT SYSUTCDATETIME(),

    CONSTRAINT FK_Matches_Profile1 FOREIGN KEY (Profile1ID) REFERENCES Profiles(ProfileID) ON DELETE CASCADE,
    CONSTRAINT FK_Matches_Profile2 FOREIGN KEY (Profile2ID) REFERENCES Profiles(ProfileID),

    CONSTRAINT UQ_Matches UNIQUE (Profile1ID, Profile2ID),
    CONSTRAINT CK_Matches_DifferentProfiles CHECK (Profile1ID < Profile2ID)
);

IF OBJECT_ID('dbo.Messages', 'U') IS NULL
CREATE TABLE Messages (
	MessageID INT IDENTITY(1,1) PRIMARY KEY,
	MessageText NVARCHAR(500) NOT NULL,
	SentAt DATETIME NOT NULL DEFAULT GETDATE(),
	IsRead BIT NOT NULL DEFAULT 0,
	SenderID INT NOT NULL,
	ReceiverID INT NOT NULL,
	CONSTRAINT FK_Messages_Sender FOREIGN KEY (SenderID) REFERENCES UserAccounts(UserID),
	CONSTRAINT FK_Messages_Receiver FOREIGN KEY (ReceiverID) REFERENCES UserAccounts(UserID)
);

IF OBJECT_ID('dbo.MatchActions', 'U') IS NULL
CREATE TABLE MatchActions (
	ActionID INT IDENTITY(1,1) PRIMARY KEY,
	Action VARCHAR(7) NOT NULL CHECK (Action IN ('LIKE', 'DISLIKE')),
	ActionAt DATETIME NOT NULL DEFAULT GETDATE(),
	UserID INT NOT NULL,
	TargetUserID INT NOT NULL,
	CONSTRAINT UQ_MatchActions UNIQUE (UserID, TargetUserID),
	CONSTRAINT FK_MatchActions_UserAccounts FOREIGN KEY (UserID) REFERENCES UserAccounts(UserID) ON DELETE CASCADE,
	CONSTRAINT FK_MatchActions_TargetUserAccounts FOREIGN KEY (TargetUserID) REFERENCES UserAccounts(UserID)
);

IF OBJECT_ID('dbo.ChatbotMessages', 'U') IS NULL
CREATE TABLE ChatbotMessages (
	ChatbotMessageID INT IDENTITY(1,1) PRIMARY KEY,
	MessageText NVARCHAR(MAX) NOT NULL,
	MessageType VARCHAR(10) NOT NULL,
	AnswerSource NVARCHAR(50) NOT NULL DEFAULT '',
	SentAt DATETIME NOT NULL DEFAULT GETDATE(),
	UserID INT NOT NULL,
	CONSTRAINT FK_ChatbotMessages_UserAccounts FOREIGN KEY (UserID) REFERENCES UserAccounts(UserID) ON DELETE CASCADE
);


IF OBJECT_ID('dbo.ActivityLog', 'U') IS NULL
CREATE TABLE ActivityLog (
	LogID INT IDENTITY(1,1) PRIMARY KEY,
	Username VARCHAR(50) NOT NULL,
	Action VARCHAR(20) NOT NULL,
	ActionAt DATETIME NOT NULL DEFAULT GETDATE()
);

IF NOT EXISTS (SELECT 1 FROM UserAccounts WHERE Role = 'Admin')
INSERT INTO UserAccounts (Username, Email, Password, Role, RegisteredAt, AccountStatus)
VALUES ('admin', 'admin@dateconnect.com', 'PBKDF2-SHA256:600000:+bWWQxA8w/ciJdyauBBUJA==:Rv+sePmRbms9mNbYbPbzchiE0VJqgKWlgDY4fM5OzbI=', 'Admin', GETDATE(), 'Active');

IF OBJECT_ID('dbo.SearchHistory', 'U') IS NULL
CREATE TABLE SearchHistory
(
    SearchHistoryID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    SearchText NVARCHAR(255) NULL,
    Age INT NULL,
    Gender NVARCHAR(20) NULL,
    Location NVARCHAR(100) NULL,
    Interests NVARCHAR(255) NULL,
    SearchDate DATETIME NOT NULL DEFAULT GETDATE(),
	CONSTRAINT FK_SearchHistory_UserAccounts FOREIGN KEY (UserID) REFERENCES UserAccounts(UserID) ON DELETE CASCADE
);

IF OBJECT_ID('dbo.ProfileGenderPreferences', 'U') IS NULL
CREATE TABLE ProfileGenderPreferences
(
    PreferenceID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    PreferredGender NVARCHAR(20) NOT NULL,

    CONSTRAINT FK_ProfileGenderPreferences_UserAccounts
        FOREIGN KEY (UserID)
        REFERENCES UserAccounts(UserID)
        ON DELETE CASCADE,

    CONSTRAINT UQ_ProfileGenderPreferences
        UNIQUE (UserID, PreferredGender)
);

IF OBJECT_ID('dbo.MatchRequests', 'U') IS NULL
CREATE TABLE MatchRequests (
    RequestID INT IDENTITY(1,1) PRIMARY KEY,
    SenderUserID INT NOT NULL,
    ReceiverUserID INT NOT NULL,
    Status VARCHAR(10) NOT NULL DEFAULT 'PENDING'
        CHECK (Status IN ('PENDING', 'ACCEPTED', 'REJECTED')),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    RespondedAt DATETIME NULL,
    CONSTRAINT CK_MatchRequests_DifferentUsers
        CHECK (SenderUserID <> ReceiverUserID),
    CONSTRAINT FK_MatchRequests_SenderUserAccounts
        FOREIGN KEY (SenderUserID) REFERENCES UserAccounts(UserID) ON DELETE CASCADE,
    CONSTRAINT FK_MatchRequests_ReceiverUserAccounts
        FOREIGN KEY (ReceiverUserID) REFERENCES UserAccounts(UserID)
);


IF OBJECT_ID('dbo.Notifications', 'U') IS NULL
CREATE TABLE Notifications (
    NotificationID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    Title NVARCHAR(100) NOT NULL,
    Message NVARCHAR(500) NOT NULL,
    NotificationType VARCHAR(20) NOT NULL
                CHECK (NotificationType IN ('LIKE', 'MATCH', 'MATCH_FAILED', 'MESSAGE', 'ACCOUNT', 'COMMENT', 'REPLY', 'GAME_INVITE', 'GAME_RESULT')),
    RelatedUserID INT NULL,
    IsRead BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Notifications_UserAccounts
        FOREIGN KEY (UserID)
        REFERENCES UserAccounts(UserID) ON DELETE CASCADE,

    CONSTRAINT FK_Notifications_RelatedUserAccounts
        FOREIGN KEY (RelatedUserID)
        REFERENCES UserAccounts(UserID) ON DELETE NO ACTION
);
IF OBJECT_ID('dbo.ProfileViews', 'U') IS NULL
CREATE TABLE ProfileViews
(
    ProfileViewID   INT IDENTITY(1,1) PRIMARY KEY,
    ViewerUserID    INT NOT NULL,                       
    ViewedProfileID INT NOT NULL,                       
    ViewedAt        DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_ProfileViews_Viewer  FOREIGN KEY (ViewerUserID)    REFERENCES UserAccounts(UserID) ON DELETE CASCADE,
    CONSTRAINT FK_ProfileViews_Profile FOREIGN KEY (ViewedProfileID) REFERENCES Profiles(ProfileID)  ON DELETE CASCADE
);

IF OBJECT_ID('dbo.SearchHistorySettings', 'U') IS NULL
CREATE TABLE SearchHistorySettings
(
    UserID               INT NOT NULL PRIMARY KEY,      
    SaveHistory          BIT NOT NULL DEFAULT 1,
    AutoClearAfter30Days BIT NOT NULL DEFAULT 0,
    UpdatedAt            DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_SearchHistorySettings_UserAccounts FOREIGN KEY (UserID) REFERENCES UserAccounts(UserID) ON DELETE CASCADE
);

IF OBJECT_ID('dbo.Reports', 'U') IS NULL
CREATE TABLE Reports
(
    ReportID       INT IDENTITY(1,1) PRIMARY KEY,
    ReporterUserID INT NOT NULL,
    ReportedUserID INT NOT NULL,
    Reason         VARCHAR(50) NOT NULL,
    Details        NVARCHAR(500) NULL,
    Status         VARCHAR(10) NOT NULL DEFAULT 'PENDING'
                   CHECK (Status IN ('PENDING', 'BANNED', 'DISMISSED')),
    CreatedAt      DATETIME NOT NULL DEFAULT GETDATE(),
    ReviewedAt     DATETIME NULL,
    CONSTRAINT CK_Reports_DifferentUsers CHECK (ReporterUserID <> ReportedUserID),
    CONSTRAINT FK_Reports_Reporter FOREIGN KEY (ReporterUserID) REFERENCES UserAccounts(UserID) ON DELETE CASCADE,
    CONSTRAINT FK_Reports_Reported FOREIGN KEY (ReportedUserID) REFERENCES UserAccounts(UserID)
);

IF OBJECT_ID('dbo.BlockedUsers', 'U') IS NULL
CREATE TABLE BlockedUsers
(
    BlockID       INT IDENTITY(1,1) PRIMARY KEY,
    BlockerUserID INT NOT NULL,
    BlockedUserID INT NOT NULL,
    BlockedAt     DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_BlockedUsers UNIQUE (BlockerUserID, BlockedUserID),
    CONSTRAINT CK_BlockedUsers_DifferentUsers CHECK (BlockerUserID <> BlockedUserID),
    CONSTRAINT FK_BlockedUsers_Blocker FOREIGN KEY (BlockerUserID) REFERENCES UserAccounts(UserID) ON DELETE CASCADE,
    CONSTRAINT FK_BlockedUsers_Blocked FOREIGN KEY (BlockedUserID) REFERENCES UserAccounts(UserID)
);

IF OBJECT_ID('dbo.Posts', 'U') IS NULL
CREATE TABLE Posts
(
    PostID    INT IDENTITY(1,1) PRIMARY KEY,
    UserID    INT NOT NULL,
    PostText  NVARCHAR(300) NULL,
    Photo     VARBINARY(MAX) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_Posts_HasContent CHECK (PostText IS NOT NULL OR Photo IS NOT NULL),
    CONSTRAINT FK_Posts_UserAccounts FOREIGN KEY (UserID) REFERENCES UserAccounts(UserID) ON DELETE CASCADE
);

IF OBJECT_ID('dbo.PostLikes', 'U') IS NULL
CREATE TABLE PostLikes
(
    PostLikeID INT IDENTITY(1,1) PRIMARY KEY,
    PostID     INT NOT NULL,
    UserID     INT NOT NULL,
    LikedAt    DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_PostLikes UNIQUE (PostID, UserID),
    CONSTRAINT FK_PostLikes_Posts FOREIGN KEY (PostID) REFERENCES Posts(PostID) ON DELETE CASCADE,
    CONSTRAINT FK_PostLikes_UserAccounts FOREIGN KEY (UserID) REFERENCES UserAccounts(UserID)
);

IF OBJECT_ID('dbo.PostComments', 'U') IS NULL
CREATE TABLE PostComments
(
    CommentID       INT IDENTITY(1,1) PRIMARY KEY,
    PostID          INT NOT NULL,
    UserID          INT NOT NULL,
    ParentCommentID INT NULL,
    CommentText     NVARCHAR(300) NOT NULL,
    CreatedAt       DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_PostComments_HasText CHECK (LEN(LTRIM(RTRIM(CommentText))) > 0),
    CONSTRAINT FK_PostComments_Posts FOREIGN KEY (PostID) REFERENCES Posts(PostID) ON DELETE CASCADE,
    CONSTRAINT FK_PostComments_UserAccounts FOREIGN KEY (UserID) REFERENCES UserAccounts(UserID),
    CONSTRAINT FK_PostComments_Parent FOREIGN KEY (ParentCommentID) REFERENCES PostComments(CommentID)
);

IF OBJECT_ID('dbo.GameSessions', 'U') IS NULL
CREATE TABLE GameSessions
(
    GameSessionID  INT IDENTITY(1,1) PRIMARY KEY,
    GameType       VARCHAR(20) NOT NULL CHECK (GameType IN ('ThisOrThat', 'Compatibility', 'WouldYouRather', 'NeverHaveIEver')),
    Player1UserID  INT NOT NULL,
    Player2UserID  INT NOT NULL,
    QuestionIDs    VARCHAR(100) NOT NULL,
    Player1Answers VARCHAR(100) NOT NULL,
    Player2Answers VARCHAR(100) NULL,
    Status         VARCHAR(12) NOT NULL DEFAULT 'Waiting' CHECK (Status IN ('Waiting', 'Completed')),
    CreatedAt      DATETIME NOT NULL DEFAULT GETDATE(),
    CompletedAt    DATETIME NULL,
    CONSTRAINT CK_GameSessions_DifferentPlayers CHECK (Player1UserID <> Player2UserID),
    CONSTRAINT FK_GameSessions_Player1 FOREIGN KEY (Player1UserID) REFERENCES UserAccounts(UserID) ON DELETE CASCADE,
    CONSTRAINT FK_GameSessions_Player2 FOREIGN KEY (Player2UserID) REFERENCES UserAccounts(UserID)
);
GO

DECLARE @NotificationTypeConstraint NVARCHAR(200);

SELECT @NotificationTypeConstraint = name
FROM sys.check_constraints
WHERE parent_object_id = OBJECT_ID('dbo.Notifications')
  AND definition LIKE '%NotificationType%'
  AND definition NOT LIKE '%GAME_RESULT%';

IF @NotificationTypeConstraint IS NOT NULL
BEGIN
    EXEC('ALTER TABLE dbo.Notifications DROP CONSTRAINT ' + @NotificationTypeConstraint);

    ALTER TABLE dbo.Notifications
    ADD CONSTRAINT CK_Notifications_NotificationType
    CHECK (NotificationType IN ('LIKE', 'MATCH', 'MATCH_FAILED', 'MESSAGE', 'ACCOUNT', 'COMMENT', 'REPLY', 'GAME_INVITE', 'GAME_RESULT'));
END
GO

IF COL_LENGTH('dbo.Notifications', 'RelatedPostID') IS NULL
ALTER TABLE dbo.Notifications ADD RelatedPostID INT NULL;
GO

DECLARE @GameTypeConstraint NVARCHAR(200);

SELECT @GameTypeConstraint = name
FROM sys.check_constraints
WHERE parent_object_id = OBJECT_ID('dbo.GameSessions')
  AND definition LIKE '%GameType%'
  AND definition NOT LIKE '%NeverHaveIEver%';

IF @GameTypeConstraint IS NOT NULL
BEGIN
    EXEC('ALTER TABLE dbo.GameSessions DROP CONSTRAINT ' + @GameTypeConstraint);

    ALTER TABLE dbo.GameSessions
    ADD CONSTRAINT CK_GameSessions_GameType
    CHECK (GameType IN ('ThisOrThat', 'Compatibility', 'WouldYouRather', 'NeverHaveIEver'));
END
GO

IF COL_LENGTH('dbo.Notifications', 'RelatedGameID') IS NULL
ALTER TABLE dbo.Notifications ADD RelatedGameID INT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_GameSessions_Player2_Status'
                 AND object_id = OBJECT_ID('dbo.GameSessions'))
EXEC('CREATE INDEX IX_GameSessions_Player2_Status ON GameSessions (Player2UserID, Status)');
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_PostComments_Post_CreatedAt'
                 AND object_id = OBJECT_ID('dbo.PostComments'))
EXEC('CREATE INDEX IX_PostComments_Post_CreatedAt ON PostComments (PostID, CreatedAt)');
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_ProfileViews_Viewer_ViewedAt'
                 AND object_id = OBJECT_ID('dbo.ProfileViews'))
EXEC('CREATE INDEX IX_ProfileViews_Viewer_ViewedAt ON ProfileViews (ViewerUserID, ViewedAt DESC)');
GO
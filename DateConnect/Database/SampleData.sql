/*
    Dating Management System
    Sample Data File
    Purpose: Testing Search Users functionality
*/

USE DateConnectDB;
IF OBJECT_ID('tempdb..#SampleUsers') IS NOT NULL
    DROP TABLE #SampleUsers;
GO

SET NOCOUNT ON;

CREATE TABLE #SampleUsers
(
    Username VARCHAR(50),
    Email VARCHAR(255),
    [Password] VARCHAR(255),
    [Name] VARCHAR(100),
    Age INT,
    Gender VARCHAR(20),
    Location VARCHAR(100),
    Interests VARCHAR(500),
    Bio VARCHAR(500),
    MinPreferredAge INT,
    MaxPreferredAge INT
);

INSERT INTO #SampleUsers
(
    Username, Email, [Password], [Name],
    Age, Gender, [Location], Interests,
    Bio, MinPreferredAge, MaxPreferredAge
)
VALUES

('poppy.j', 'poppy.j@example.test', 'TEST_PASSWORD',
 'Poppy Balfour', 23, 'Female', 'Flic en Flac',
 'Reading, Photography, Travelling',
 'Usually reading a book or planning my next trip.',
 22, 30),

('cas_27', 'cas.27@example.test', 'TEST_PASSWORD',
 'Casteel DaNeer', 27, 'Male', 'Grand Baie',
 'Fitness, Music, Cooking',
 'Gym in the morning, good food in the evening. Pretty laid back.',
 23, 32),

('seraa_x', 'seraa_x@example.test', 'TEST_PASSWORD',
 'Sera Mierel', 24, 'Female', 'Curepipe',
 'Fitness, Adventure, Swimming',
 'Independent, competitive and always up for something new.',
 22, 30),

('nyk.official', 'nyk.official@example.test', 'TEST_PASSWORD',
 'Nyktos Aios', 30, 'Male', 'Ebene',
 'Reading, History, Music',
 'Not much of a talker until you get to know me.',
 25, 34),

('kierann', 'kierann@example.test', 'TEST_PASSWORD',
 'Kieran Contou', 28, 'Male', 'Quatre Bornes',
 'Gaming, Football, Travelling',
 'Good humour is a requirement. I take food very seriously.',
 24, 33),

('robert.l', 'robert.l@example.test', 'TEST_PASSWORD',
 'Robert Langdon', 35, 'Male', 'Moka',
 'History, Art, Architecture',
 'Museums, coffee and conversations that go on for hours.',
 28, 42),

('kat.sol', 'kat.sol@example.test', 'TEST_PASSWORD',
 'Katherine Solomon', 29, 'Female', 'Port Louis',
 'Psychology, Science, Reading',
 'Curious mind, ambitious goals and a soft spot for coffee.',
 25, 36),

('ody_08', 'ody_08@example.test', 'TEST_PASSWORD',
 'Odysseus King', 32, 'Male', 'Flic en Flac',
 'Sailing, Travelling, Hiking',
 'I rarely stay in one place for too long.',
 27, 40),

('pennyj', 'pennyj@example.test', 'TEST_PASSWORD',
 'Penelope James', 28, 'Female', 'Rose Hill',
 'Cooking, Reading, Gardening',
 'Sunday cooking, good books and peaceful evenings.',
 25, 35),

('athena.c', 'athena.c@example.test', 'TEST_PASSWORD',
 'Athena Clarke', 26, 'Female', 'Grand Baie',
 'Chess, Technology, Art',
 'Competitive at board games. Very competitive actually.',
 24, 33),

('jayden.m', 'jayden.m@example.test', 'TEST_PASSWORD',
 'Jayden Morris', 25, 'Male', 'Quatre Bornes',
 'Basketball, Music, Gaming',
 'Music always playing. Usually watching basketball.',
 22, 30),

('amie_22', 'amie_22@example.test', 'TEST_PASSWORD',
 'Amelia Carter', 22, 'Female', 'Curepipe',
 'Fashion, Photography, Dancing',
 'Always taking pictures and finding new places to eat.',
 21, 28),

('liam.t', 'liam.t@example.test', 'TEST_PASSWORD',
 'Liam Thomas', 31, 'Male', 'Rose Hill',
 'Football, Fitness, Movies',
 'Football weekends and spontaneous road trips.',
 26, 36),

('zoe.b', 'zoe.b@example.test', 'TEST_PASSWORD',
 'Zoe Bennett', 27, 'Female', 'Ebene',
 'Technology, Anime, Gaming',
 'Introvert until you mention my favourite anime.',
 24, 33),

('marcus.r', 'marcus.r@example.test', 'TEST_PASSWORD',
 'Marcus Reed', 29, 'Male', 'Port Louis',
 'Photography, Travelling, Food',
 'Looking for the next beautiful place to photograph.',
 25, 35);

SELECT * FROM #SampleUsers;

-- Insert sample accounts into UserAccounts

INSERT INTO dbo.UserAccounts
(
    Username,
    Email,
    Password
)
SELECT
    s.Username,
    s.Email,
    s.Password
FROM #SampleUsers s
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.UserAccounts u
    WHERE u.Username = s.Username
);

-- Insert sample profiles into Profiles

INSERT INTO dbo.Profiles
(
    Name,
    Age,
    Gender,
    Location,
    Interests,
    Bio,
    MinPreferredAge,
    MaxPreferredAge,
    UserID
)
SELECT
    s.Name,
    s.Age,
    s.Gender,
    s.Location,
    s.Interests,
    s.Bio,
    s.MinPreferredAge,
    s.MaxPreferredAge,
    u.UserID
FROM #SampleUsers s
INNER JOIN dbo.UserAccounts u
    ON s.Username = u.Username
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Profiles p
    WHERE p.UserID = u.UserID
);

-- Verify inserted sample profiles

SELECT
    p.ProfileID,
    p.Name,
    p.Age,
    p.Gender,
    p.Location,
    p.Interests,
    u.Username
FROM dbo.Profiles p
INNER JOIN dbo.UserAccounts u
    ON p.UserID = u.UserID
WHERE u.Username IN
(
    SELECT Username
    FROM #SampleUsers
);
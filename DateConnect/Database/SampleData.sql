USE DateConnectDB;
GO

SET NOCOUNT ON;

IF OBJECT_ID('tempdb..#SampleUsers') IS NOT NULL
    DROP TABLE #SampleUsers;
GO

CREATE TABLE #SampleUsers
(
    Username VARCHAR(50),
    Email VARCHAR(255),
    [Password] VARCHAR(255),
    [Name] VARCHAR(100),
    Age INT,
    Gender VARCHAR(20),
    LocationID INT,
    Interests VARCHAR(500),
    Bio VARCHAR(500),
    MinPreferredAge INT,
    MaxPreferredAge INT
);

INSERT INTO #SampleUsers
(
    Username,
    Email,
    [Password],
    [Name],
    Age,
    Gender,
    LocationID,
    Interests,
    Bio,
    MinPreferredAge,
    MaxPreferredAge
)
VALUES
('poppy.j', 'poppy.j@example.test', 'TEST_PASSWORD', 'Poppy Balfour', 23, 'Female', 21, 'Reading, Photography, Travelling', 'Usually reading a book or planning my next trip.', 22, 30),
('cas_27', 'cas.27@example.test', 'TEST_PASSWORD', 'Casteel DaNeer', 27, 'Male', 4, 'Fitness, Music, Cooking', 'Gym in the morning, good food in the evening. Pretty laid back.', 23, 32),
('seraa_x', 'seraa_x@example.test', 'TEST_PASSWORD', 'Sera Mierel', 24, 'Female', 34, 'Fitness, Adventure, Swimming', 'Independent, competitive and always up for something new.', 22, 30),
('nyk.official', 'nyk.official@example.test', 'TEST_PASSWORD', 'Nyktos Aios', 30, 'Male', 24, 'Reading, History, Music', 'Not much of a talker until you get to know me.', 25, 34),
('kierann', 'kierann@example.test', 'TEST_PASSWORD', 'Kieran Contou', 28, 'Male', 29, 'Gaming, Football, Travelling', 'Good humour is a requirement. I take food very seriously.', 24, 33),
('robert.l', 'robert.l@example.test', 'TEST_PASSWORD', 'Robert Langdon', 35, 'Male', 1, 'History, Art, Architecture', 'Museums, coffee and conversations that go on for hours.', 28, 42),
('kat.sol', 'kat.sol@example.test', 'TEST_PASSWORD', 'Katherine Solomon', 29, 'Female', 1, 'Psychology, Science, Reading', 'Curious mind, ambitious goals and a soft spot for coffee.', 25, 36),
('ody_08', 'ody_08@example.test', 'TEST_PASSWORD', 'Odysseus King', 32, 'Male', 18, 'Sailing, Travelling, Hiking', 'I rarely stay in one place for too long.', 27, 40),
('pennyj', 'pennyj@example.test', 'TEST_PASSWORD', 'Penelope James', 28, 'Female', 28, 'Cooking, Reading, Gardening', 'Sunday cooking, good books and peaceful evenings.', 25, 35),
('athena.c', 'athena.c@example.test', 'TEST_PASSWORD', 'Athena Clarke', 26, 'Female', 4, 'Chess, Technology, Art', 'Competitive at board games. Very competitive actually.', 24, 33),
('jayden.m', 'jayden.m@example.test', 'TEST_PASSWORD', 'Jayden Morris', 25, 'Male', 29, 'Basketball, Music, Gaming', 'Music always playing. Usually watching basketball.', 22, 30),
('amie_22', 'amie_22@example.test', 'TEST_PASSWORD', 'Amelia Carter', 22, 'Female', 34, 'Fashion, Photography, Dancing', 'Always taking pictures and finding new places to eat.', 21, 28),
('liam.t', 'liam.t@example.test', 'TEST_PASSWORD', 'Liam Thomas', 31, 'Male', 28, 'Football, Fitness, Movies', 'Football weekends and spontaneous road trips.', 26, 36),
('zoe.b', 'zoe.b@example.test', 'TEST_PASSWORD', 'Zoe Bennett', 27, 'Female', 24, 'Technology, Anime, Gaming', 'Introvert until you mention my favourite anime.', 24, 33),
('marcus.r', 'marcus.r@example.test', 'TEST_PASSWORD', 'Marcus Reed', 29, 'Male', 1, 'Photography, Travelling, Food', 'Looking for the next beautiful place to photograph.', 25, 35),
('ella.m', 'ella.m@example.test', 'TEST_PASSWORD', 'Ella Mitchell', 21, 'Female', 21, 'Dancing, Fashion, Music', 'Always looking for new music and little adventures.', 20, 27),
('noah.k', 'noah.k@example.test', 'TEST_PASSWORD', 'Noah King', 33, 'Male', 6, 'Running, Cooking, Football', 'Early morning runs and trying new recipes.', 28, 39),
('sophia.r', 'sophia.r@example.test', 'TEST_PASSWORD', 'Sophia Rivers', 26, 'Female', 8, 'Yoga, Reading, Travel', 'Quiet weekends, beach sunsets and good conversations.', 24, 34),
('ethan.w', 'ethan.w@example.test', 'TEST_PASSWORD', 'Ethan Williams', 24, 'Male', 31, 'Gaming, Technology, Movies', 'Tech enthusiast and amateur movie critic.', 22, 30),
('mia.c', 'mia.c@example.test', 'TEST_PASSWORD', 'Mia Collins', 30, 'Female', 20, 'Hiking, Photography, Nature', 'Happiest outdoors with a camera in hand.', 27, 38),
('oliver.j', 'oliver.j@example.test', 'TEST_PASSWORD', 'Oliver James', 28, 'Male', 25, 'Swimming, Fitness, Music', 'Keeping active and discovering new places.', 24, 34),
('isla.p', 'isla.p@example.test', 'TEST_PASSWORD', 'Isla Parker', 25, 'Female', 12, 'Cooking, Baking, Art', 'I bake when I am happy and when I am stressed.', 23, 32),
('lucas.d', 'lucas.d@example.test', 'TEST_PASSWORD', 'Lucas Davis', 36, 'Male', 35, 'Business, Travel, Reading', 'Ambitious, curious and always learning.', 30, 43),
('ava.b', 'ava.b@example.test', 'TEST_PASSWORD', 'Ava Brooks', 23, 'Female', 27, 'Fitness, Dancing, Fashion', 'Gym sessions and spontaneous nights out.', 21, 30),
('mason.t', 'mason.t@example.test', 'TEST_PASSWORD', 'Mason Turner', 27, 'Male', 22, 'Football, Cooking, Gaming', 'Football fan who believes food brings people together.', 24, 33),
('grace.h', 'grace.h@example.test', 'TEST_PASSWORD', 'Grace Hall', 32, 'Female', 3, 'Reading, Gardening, Travelling', 'Slow mornings, plants and meaningful conversations.', 28, 40),
('daniel.f', 'daniel.f@example.test', 'TEST_PASSWORD', 'Daniel Foster', 22, 'Male', 33, 'Music, Basketball, Photography', 'Usually listening to music or taking pictures.', 20, 28),
('lily.a', 'lily.a@example.test', 'TEST_PASSWORD', 'Lily Anderson', 29, 'Female', 14, 'Swimming, Cooking, Hiking', 'Beach lover and enthusiastic home cook.', 25, 36),
('henry.m', 'henry.m@example.test', 'TEST_PASSWORD', 'Henry Martin', 34, 'Male', 10, 'History, Travel, Architecture', 'Exploring historic places whenever I get the chance.', 29, 42),
('chloe.w', 'chloe.w@example.test', 'TEST_PASSWORD', 'Chloe Wilson', 24, 'Female', 30, 'Movies, Fashion, Reading', 'Romantic comedies and finding the perfect outfit.', 22, 31),
('sebastian.g', 'sebastian.g@example.test', 'TEST_PASSWORD', 'Sebastian Gray', 31, 'Male', 7, 'Cycling, Fitness, Technology', 'Cycling enthusiast and software developer.', 27, 38),
('ruby.s', 'ruby.s@example.test', 'TEST_PASSWORD', 'Ruby Sinclair', 27, 'Female', 19, 'Art, Music, Travelling', 'Art galleries, live music and weekend trips.', 24, 34),
('isaac.b', 'isaac.b@example.test', 'TEST_PASSWORD', 'Isaac Bennett', 26, 'Male', 2, 'Football, Reading, Fitness', 'A little competitive but always good company.', 23, 32),
('freya.l', 'freya.l@example.test', 'TEST_PASSWORD', 'Freya Lewis', 35, 'Female', 17, 'Nature, Hiking, Photography', 'Mountains, waterfalls and quiet places.', 30, 43),
('adam.c', 'adam.c@example.test', 'TEST_PASSWORD', 'Adam Cooper', 29, 'Male', 32, 'Cooking, Music, Travelling', 'I enjoy cooking for friends and discovering new food.', 25, 36),
('layla.n', 'layla.n@example.test', 'TEST_PASSWORD', 'Layla Nelson', 22, 'Female', 5, 'Dancing, Music, Fitness', 'Dance classes are my favourite way to unwind.', 20, 29),
('gabriel.p', 'gabriel.p@example.test', 'TEST_PASSWORD', 'Gabriel Price', 38, 'Male', 11, 'Business, Golf, Travelling', 'Enjoying life, building businesses and exploring.', 32, 45),
('hannah.d', 'hannah.d@example.test', 'TEST_PASSWORD', 'Hannah Davis', 28, 'Female', 23, 'Photography, Reading, Coffee', 'Coffee shops and capturing everyday moments.', 25, 35),
('theo.r', 'theo.r@example.test', 'TEST_PASSWORD', 'Theo Robinson', 25, 'Male', 26, 'Gaming, Basketball, Movies', 'Competitive gamer and weekend basketball player.', 22, 31),
('amelia.f', 'amelia.f@example.test', 'TEST_PASSWORD', 'Amelia Foster', 33, 'Female', 15, 'Cooking, Travel, Gardening', 'Love trying new recipes and visiting new countries.', 28, 40),
('benjamin.h', 'benjamin.h@example.test', 'TEST_PASSWORD', 'Benjamin Harris', 23, 'Male', 9, 'Music, Football, Swimming', 'Always up for a game or a beach day.', 21, 30),
('scarlett.j', 'scarlett.j@example.test', 'TEST_PASSWORD', 'Scarlett James', 31, 'Female', 16, 'Art, History, Reading', 'Museums, old architecture and thoughtful discussions.', 27, 38),
('elijah.m', 'elijah.m@example.test', 'TEST_PASSWORD', 'Elijah Moore', 28, 'Male', 13, 'Fitness, Travelling, Photography', 'Collecting memories and passport stamps.', 24, 35),
('violet.k', 'violet.k@example.test', 'TEST_PASSWORD', 'Violet Knight', 26, 'Female', 1002, 'Writing, Music, Coffee', 'Writer, coffee drinker and lover of rainy days.', 23, 33),
('charles.b', 'charles.b@example.test', 'TEST_PASSWORD', 'Charles Bailey', 40, 'Male', 18, 'Sailing, History, Travel', 'Enjoying the outdoors and learning something new.', 34, 48),
('nina.t', 'nina.t@example.test', 'TEST_PASSWORD', 'Nina Taylor', 20, 'Female', 21, 'Fashion, Music, Photography', 'Finding inspiration in everyday life.', 20, 26),
('ryan.s', 'ryan.s@example.test', 'TEST_PASSWORD', 'Ryan Scott', 30, 'Male', 29, 'Technology, Football, Cooking', 'Tech professional who enjoys cooking after work.', 26, 37),
('eva.m', 'eva.m@example.test', 'TEST_PASSWORD', 'Eva Morgan', 34, 'Female', 4, 'Travel, Fitness, Reading', 'Always planning the next adventure.', 29, 42),
('julian.c', 'julian.c@example.test', 'TEST_PASSWORD', 'Julian Clarke', 27, 'Male', 34, 'Art, Music, Gaming', 'Creative mind with a competitive side.', 24, 34),
('elena.g', 'elena.g@example.test', 'TEST_PASSWORD', 'Elena Gilbert', 24, 'Female', 21, 'Medicine, Reading, Travelling', 'Family means everything to me. Always trying to do the right thing.', 22, 30),
('damon.s', 'damon.s@example.test', 'TEST_PASSWORD', 'Damon Salvatore', 29, 'Male', 4, 'Whiskey, Music, Travelling', 'Sarcastic, spontaneous and probably the most interesting person you will meet.', 23, 32),
('stefan.s', 'stefan.s@example.test', 'TEST_PASSWORD', 'Stefan Salvatore', 27, 'Male', 28, 'Reading, History, Music', 'Old-fashioned romantic who appreciates the quieter things in life.', 23, 32),
('bonnie.b', 'bonnie.b@example.test', 'TEST_PASSWORD', 'Bonnie Bennett', 25, 'Female', 24, 'Psychology, Nature, Cooking', 'Independent, loyal and always there for the people I love.', 23, 32),
('caroline.f', 'caroline.f@example.test', 'TEST_PASSWORD', 'Caroline Forbes', 24, 'Female', 29, 'Fashion, Fitness, Planning', 'Organised, ambitious and always have a plan.', 22, 30),
('katherine.p', 'katherine.p@example.test', 'TEST_PASSWORD', 'Katherine Pierce', 28, 'Female', 1, 'Fashion, Travelling, Photography', 'I know what I want and I rarely settle for less.', 25, 35),
('jeremy.g', 'jeremy.g@example.test', 'TEST_PASSWORD', 'Jeremy Gilbert', 23, 'Male', 31, 'Art, Gaming, Music', 'Creative soul who enjoys late nights and good company.', 21, 29),
('enzo.s', 'enzo.s@example.test', 'TEST_PASSWORD', 'Lorenzo St. John', 30, 'Male', 8, 'Music, History, Travelling', 'A gentleman with a complicated past and excellent taste in music.', 25, 36),
('alaric.s', 'alaric.s@example.test', 'TEST_PASSWORD', 'Alaric Saltzman', 35, 'Male', 27, 'History, Teaching, Coffee', 'History enthusiast, researcher and lover of meaningful conversations.', 30, 42),
('kai.p', 'kai.p@example.test', 'TEST_PASSWORD', 'Kai Parker', 27, 'Male', 6, 'Gaming, Technology, Music', 'Competitive, clever and always looking for a challenge.', 23, 32),
('tyler.l', 'tyler.l@example.test', 'TEST_PASSWORD', 'Tyler Lockwood', 26, 'Male', 22, 'Football, Fitness, Adventure', 'Sporty, adventurous and always up for a challenge.', 22, 31),
('lexi.b', 'lexi.b@example.test', 'TEST_PASSWORD', 'Lexi Branson', 28, 'Female', 33, 'Music, Travelling, Dancing', 'Life is too short not to enjoy every moment.', 24, 35),
('niklaus.m', 'niklaus.m@example.test', 'TEST_PASSWORD', 'Niklaus Mikaelson', 32, 'Male', 18, 'Painting, History, Art', 'Artist at heart. Passionate about everything I do.', 27, 40),
('elijah.mikaelson', 'elijah.mikaelson@example.test', 'TEST_PASSWORD', 'Elijah Mikaelson', 34, 'Male', 1, 'Reading, Classical Music, History', 'I value loyalty, honesty and a well-made suit.', 28, 42),
('rebekah.m', 'rebekah.m@example.test', 'TEST_PASSWORD', 'Rebekah Mikaelson', 26, 'Female', 4, 'Fashion, Shopping, Travelling', 'Looking for adventure, romance and a little excitement.', 23, 34),
('hayley.m', 'hayley.m@example.test', 'TEST_PASSWORD', 'Hayley Marshall', 25, 'Female', 20, 'Fitness, Nature, Adventure', 'Strong-minded, protective and happiest outdoors.', 22, 32),
('marcel.g', 'marcel.g@example.test', 'TEST_PASSWORD', 'Marcel Gerard', 29, 'Male', 1, 'Music, Business, Nightlife', 'Ambitious with a soft spot for good music and good people.', 25, 36),
('davina.c', 'davina.c@example.test', 'TEST_PASSWORD', 'Davina Claire', 22, 'Female', 21, 'Music, Art, Reading', 'Quiet until you get to know me. Very protective of my friends.', 20, 28),
('freya.m', 'freya.m@example.test', 'TEST_PASSWORD', 'Freya Mikaelson', 30, 'Female', 24, 'Science, Reading, Travelling', 'Curious mind, independent spirit and always learning.', 26, 38),
('camille.o', 'camille.o@example.test', 'TEST_PASSWORD', 'Camille O''Connell', 27, 'Female', 28, 'Psychology, Writing, Coffee', 'I enjoy understanding people and hearing their stories.', 24, 34),
('kol.m', 'kol.m@example.test', 'TEST_PASSWORD', 'Kol Mikaelson', 28, 'Male', 7, 'History, Magic, Adventure', 'A little unpredictable but never boring.', 23, 34),
('amaia.o', 'amaia.o@example.test', 'TEST_PASSWORD', 'Amaia Olaberria', 23, 'Female', 34, 'Swimming, Fitness, Leadership', 'Competitive by nature and always pushing myself to improve.', 21, 29),
('zoe.m', 'zoe.m@example.test', 'TEST_PASSWORD', 'Zoe Moral', 22, 'Female', 29, 'Athletics, Adventure, Music', 'Independent, adventurous and never afraid of a new challenge.', 20, 28),
('nuria.b', 'nuria.b@example.test', 'TEST_PASSWORD', 'Núria Borges', 23, 'Female', 21, 'Swimming, Photography, Travelling', 'Calm, thoughtful and happiest around the water.', 21, 30),
('roque.p', 'roque.p@example.test', 'TEST_PASSWORD', 'Roque Pérez', 25, 'Male', 27, 'Rugby, Fitness, Music', 'Sport is my passion but I always make time for friends.', 22, 32),
('cristian.d', 'cristian.d@example.test', 'TEST_PASSWORD', 'Cristian Delallave', 24, 'Male', 8, 'Rugby, Fitness, Travelling', 'Driven, competitive and always working towards my goals.', 21, 30),
('renata.a', 'renata.a@example.test', 'TEST_PASSWORD', 'Renata Aguilera', 22, 'Female', 32, 'Athletics, Running, Reading', 'Focused on my goals and always looking for ways to improve.', 20, 28),
('fatima.a', 'fatima.a@example.test', 'TEST_PASSWORD', 'Fátima Amazian', 23, 'Female', 35, 'Swimming, Fashion, Music', 'Creative, confident and passionate about what I do.', 21, 30),
('charlie.l', 'charlie.l@example.test', 'TEST_PASSWORD', 'Charlie Lago', 24, 'Male', 10, 'Rugby, Gaming, Music', 'Easygoing, competitive and always ready for a laugh.', 21, 31),
('sebas.s', 'sebas.s@example.test', 'TEST_PASSWORD', 'Sebas Sendón', 25, 'Male', 14, 'Rugby, Fitness, Gaming', 'I enjoy competition and never back down from a challenge.', 22, 32),
('yumeko.j', 'yumeko.j@example.test', 'TEST_PASSWORD', 'Yumeko Jabami', 23, 'Female', 30, 'Gaming, Psychology, Strategy', 'I love a challenge, calculated risks and discovering what makes people tick.', 21, 30);

INSERT INTO UserAccounts
(
    Username,
    Email,
    [Password]
)
SELECT
    s.Username,
    s.Email,
    s.[Password]
FROM #SampleUsers s
WHERE NOT EXISTS
(
    SELECT 1
    FROM UserAccounts u
    WHERE u.Username = s.Username
       OR u.Email = s.Email
);


INSERT INTO Profiles
(
    [Name],
    Age,
    Gender,
    Location,
    LocationID,
    Interests,
    Bio,
    MinPreferredAge,
    MaxPreferredAge,
    UserID
)
SELECT
    s.[Name],
    s.Age,
    s.Gender,
    l.Name,
    s.LocationID,
    s.Interests,
    s.Bio,
    s.MinPreferredAge,
    s.MaxPreferredAge,
    u.UserID
FROM #SampleUsers s
INNER JOIN UserAccounts u
    ON u.Username = s.Username
INNER JOIN Locations l
    ON l.LocationID = s.LocationID
WHERE NOT EXISTS
(
    SELECT 1
    FROM Profiles p
    WHERE p.UserID = u.UserID
);



INSERT INTO ProfileGenderPreferences (UserID, PreferredGender)
SELECT
    u.UserID,
    g.PreferredGender
FROM UserAccounts u
INNER JOIN Profiles p
    ON p.UserID = u.UserID
INNER JOIN #SampleUsers s
    ON s.Username = u.Username
CROSS APPLY
(
    SELECT TOP (1 + ABS(CHECKSUM(NEWID()) % 4))
        PreferenceOptions.PreferredGender
    FROM (VALUES
        ('Male'),
        ('Female'),
        ('Other'),
        ('Prefer not to say')
    ) AS PreferenceOptions(PreferredGender)
    ORDER BY NEWID()
) g
WHERE NOT EXISTS
(
    SELECT 1
    FROM ProfileGenderPreferences existing
    WHERE existing.UserID = u.UserID
      AND existing.PreferredGender = g.PreferredGender
);

SELECT COUNT(*) AS TotalSampleUsers
FROM #SampleUsers;

SELECT
    u.Username,
    p.Name,
    p.Age,
    p.Gender,
    l.Name AS Location,
    p.Interests,
    p.Bio
FROM Profiles p
INNER JOIN UserAccounts u
    ON p.UserID = u.UserID
INNER JOIN Locations l
    ON p.LocationID = l.LocationID
INNER JOIN #SampleUsers s
    ON s.Username = u.Username
ORDER BY p.ProfileID;



DROP TABLE #SampleUsers;

GO
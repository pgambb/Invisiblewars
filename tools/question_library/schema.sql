-- Applied once, inside the same transaction as the initial Unity import.
CREATE SCHEMA Trivia
GO
CREATE TABLE Trivia.Banks (
 BankName nvarchar(160) PRIMARY KEY
);
CREATE TABLE Trivia.Questions (
 QuestionId nvarchar(128) COLLATE Latin1_General_100_BIN2 PRIMARY KEY,
 Prompt nvarchar(2000) NOT NULL CHECK (LEN(TRIM(Prompt))>0),
 ScriptureReference nvarchar(200) NOT NULL,
 Translation nvarchar(40) NOT NULL DEFAULT 'KJV',
 Explanation nvarchar(max) NOT NULL DEFAULT '',
 Difficulty tinyint NOT NULL CHECK(Difficulty BETWEEN 0 AND 3),
 QuestionFormat tinyint NOT NULL CHECK(QuestionFormat BETWEEN 0 AND 3),
 Approved bit NOT NULL DEFAULT 0,
 CorrectAnswerId nvarchar(128) COLLATE Latin1_General_100_BIN2 NOT NULL DEFAULT '',
 Revision rowversion
);
CREATE TABLE Trivia.Answers (
 QuestionId nvarchar(128) COLLATE Latin1_General_100_BIN2 REFERENCES Trivia.Questions,
 AnswerId nvarchar(128) COLLATE Latin1_General_100_BIN2,
 AnswerText nvarchar(1000) NOT NULL CHECK(LEN(TRIM(AnswerText))>0),
 Position tinyint NOT NULL CHECK (Position BETWEEN 1 AND 7),
 VersePosition tinyint NULL CHECK (VersePosition BETWEEN 1 AND 5),
 PRIMARY KEY(QuestionId,AnswerId), UNIQUE(QuestionId,Position)
);
CREATE UNIQUE INDEX VerseOrder ON Trivia.Answers(QuestionId,VersePosition) WHERE VersePosition IS NOT NULL;
CREATE TABLE Trivia.QuestionBanks (
 BankName nvarchar(160) REFERENCES Trivia.Banks,
 QuestionId nvarchar(128) COLLATE Latin1_General_100_BIN2 REFERENCES Trivia.Questions,
 Position int NOT NULL CHECK (Position>0),
 PRIMARY KEY(BankName,QuestionId), UNIQUE(BankName,Position)
);
CREATE TABLE Trivia.Equivalencies (
 QuestionId nvarchar(128) COLLATE Latin1_General_100_BIN2 PRIMARY KEY REFERENCES Trivia.Questions,
 ConceptId nvarchar(200) COLLATE Latin1_General_100_BIN2 NOT NULL CHECK(LEN(TRIM(ConceptId))>0),
 Position int NOT NULL CHECK(Position>0),
 UNIQUE(ConceptId,Position)
);
CREATE TABLE Trivia.QuestionTopics (
 QuestionId nvarchar(128) COLLATE Latin1_General_100_BIN2 REFERENCES Trivia.Questions,
 Topic nvarchar(120) NOT NULL,
 PRIMARY KEY(QuestionId,Topic)
);
CREATE TABLE Trivia.Reviews (
 ReviewId bigint IDENTITY PRIMARY KEY,
 QuestionId nvarchar(128) COLLATE Latin1_General_100_BIN2 NOT NULL REFERENCES Trivia.Questions,
 ReviewedUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
 Reviewer sysname NOT NULL DEFAULT ORIGINAL_LOGIN(),
 Approved bit NOT NULL,
 Notes nvarchar(1000) NOT NULL,
 CardJson nvarchar(max) NOT NULL CHECK(ISJSON(CardJson)=1)
);
CREATE TABLE Trivia.Releases (
 ReleaseId int IDENTITY PRIMARY KEY,
 PublishedUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
 Publisher sysname NOT NULL DEFAULT ORIGINAL_LOGIN(),
 CardCount int NOT NULL,
 Snapshot nvarchar(max) NOT NULL CHECK(ISJSON(Snapshot)=1)
);
CREATE TABLE Trivia.PlaytestTotals (
 SourceRun nvarchar(128) NOT NULL,
 QuestionId nvarchar(128) COLLATE Latin1_General_100_BIN2 REFERENCES Trivia.Questions,
 Shown int NOT NULL, Correct int NOT NULL, Incorrect int NOT NULL, TimedOut int NOT NULL,
 PRIMARY KEY(SourceRun,QuestionId)
);
GO
CREATE VIEW Trivia.Coverage AS
SELECT b.BankName,CHOOSE(q.Difficulty+1,'Easy','Medium','Hard','Very Hard') AS Tier,
 SUM(CASE WHEN q.Approved=1 AND q.QuestionFormat<>1 THEN 1 ELSE 0 END) AS Regular,
 SUM(CASE WHEN q.Approved=1 AND q.QuestionFormat=1 THEN 1 ELSE 0 END) AS TrueFalse,
 SUM(CASE WHEN q.Approved=0 THEN 1 ELSE 0 END) AS Drafts
FROM Trivia.QuestionBanks b JOIN Trivia.Questions q ON q.QuestionId=b.QuestionId
GROUP BY b.BankName,q.Difficulty
GO
CREATE VIEW Trivia.QuestionStatistics AS
SELECT QuestionId, SUM(Shown) AS Shown, SUM(Correct) AS Correct, SUM(Incorrect) AS Incorrect,
 SUM(TimedOut) AS TimedOut, CAST(100.0*SUM(Correct)/NULLIF(SUM(Correct+Incorrect+TimedOut),0) AS decimal(5,2)) AS Accuracy
FROM Trivia.PlaytestTotals GROUP BY QuestionId
GO
CREATE VIEW Trivia.Catalog AS
SELECT b.BankName,b.Position,q.QuestionId,q.Prompt,q.ScriptureReference,q.Translation,
 CHOOSE(q.Difficulty+1,'Easy','Medium','Hard','Very Hard') AS Tier,
 CHOOSE(q.QuestionFormat+1,'Multiple choice','True or false','Complete verse','Book order') AS Kind,
 q.Approved, a.AnswerText AS CorrectAnswer, q.Explanation, e.ConceptId
FROM Trivia.Questions q JOIN Trivia.QuestionBanks b ON b.QuestionId=q.QuestionId
LEFT JOIN Trivia.Answers a ON a.QuestionId=q.QuestionId AND a.AnswerId=q.CorrectAnswerId
LEFT JOIN Trivia.Equivalencies e ON e.QuestionId=q.QuestionId
GO
CREATE TRIGGER Trivia.StableIdentity ON Trivia.Questions AFTER UPDATE AS
BEGIN
 IF UPDATE(QuestionId) THROW 51000, 'Question IDs are permanent. Create a new draft for a different question.', 1;
END

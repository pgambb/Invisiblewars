USE [InvisibleWars];
GO
-- Select one block in the VS Code SQL editor and run it.
SELECT * FROM Trivia.Coverage ORDER BY BankName, Tier;

-- All approved questions for a board and tier, in bank order.
SELECT * FROM Trivia.Catalog
WHERE BankName=N'Genesis Prototype Questions' AND Tier=N'Hard' AND Approved=1
ORDER BY Position;

-- The most recent draft for each question. An older approved revision can remain live.
WITH Ranked AS (
 SELECT *, ROW_NUMBER() OVER(PARTITION BY QuestionId ORDER BY ReviewId DESC) AS rn
 FROM Trivia.Reviews
)
SELECT QuestionId, ReviewedUtc, Reviewer, JSON_VALUE(CardJson,'$.prompt') AS ProposedPrompt,
 JSON_VALUE(CardJson,'$.scriptureReference') AS Verse, CardJson
FROM Ranked WHERE rn=1 AND Approved=0;

-- Compare questions that use the same Scripture reference.
SELECT a.ScriptureReference, a.QuestionId, a.Prompt, b.QuestionId AS CompareId, b.Prompt AS ComparePrompt
FROM Trivia.Questions a JOIN Trivia.Questions b ON b.QuestionId>a.QuestionId
 AND b.ScriptureReference=a.ScriptureReference
ORDER BY a.ScriptureReference;

-- Linked questions count as the same concept in campaign history.
SELECT e.ConceptId, q.QuestionId, q.Prompt, q.ScriptureReference
FROM Trivia.Equivalencies e JOIN Trivia.Questions q ON e.QuestionId=q.QuestionId
ORDER BY e.ConceptId,e.Position;

-- Answers and verse sequence for one card.
SELECT a.*, IIF(a.AnswerId=q.CorrectAnswerId,1,0) AS CorrectChoice
FROM Trivia.Answers a JOIN Trivia.Questions q ON q.QuestionId=a.QuestionId
WHERE q.QuestionId=N'eden-verse-1-1' ORDER BY a.Position;

SELECT TOP (50) q.Prompt,s.*
FROM Trivia.QuestionStatistics s JOIN Trivia.Questions q ON q.QuestionId=s.QuestionId
ORDER BY s.Shown DESC;
SELECT ReleaseId,PublishedUtc,Publisher,CardCount FROM Trivia.Releases ORDER BY ReleaseId DESC;


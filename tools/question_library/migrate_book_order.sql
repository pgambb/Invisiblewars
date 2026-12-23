-- Additive format migration. Never rerun schema.sql against an existing library.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @constraint sysname;
SELECT @constraint=name FROM sys.check_constraints
WHERE parent_object_id=OBJECT_ID('Trivia.Questions') AND definition LIKE '%QuestionFormat%';
IF @constraint IS NULL THROW 50000, 'QuestionFormat constraint not found; inspect schema.', 1;
DECLARE @ddl nvarchar(max)=N'ALTER TABLE Trivia.Questions DROP CONSTRAINT '+QUOTENAME(@constraint);
EXEC sp_executesql @ddl;
ALTER TABLE Trivia.Questions WITH CHECK ADD CONSTRAINT CK_Trivia_QuestionFormat CHECK(QuestionFormat BETWEEN 0 AND 3);
SELECT @constraint=name FROM sys.check_constraints
WHERE parent_object_id=OBJECT_ID('Trivia.Answers') AND definition LIKE '%VersePosition%';
IF @constraint IS NULL THROW 50000, 'VersePosition constraint not found; inspect schema.', 1;
SET @ddl=N'ALTER TABLE Trivia.Answers DROP CONSTRAINT '+QUOTENAME(@constraint);
EXEC sp_executesql @ddl;
ALTER TABLE Trivia.Answers WITH CHECK ADD CONSTRAINT CK_Trivia_OrderingPosition CHECK(VersePosition BETWEEN 1 AND 5);
EXEC(N'ALTER VIEW Trivia.Catalog AS
SELECT b.BankName,b.Position,q.QuestionId,q.Prompt,q.ScriptureReference,q.Translation,
 CHOOSE(q.Difficulty+1,''Easy'',''Medium'',''Hard'',''Very Hard'') AS Tier,
 CHOOSE(q.QuestionFormat+1,''Multiple choice'',''True or false'',''Complete verse'',''Book order'') AS Kind,
 q.Approved, a.AnswerText AS CorrectAnswer, q.Explanation, e.ConceptId
FROM Trivia.Questions q JOIN Trivia.QuestionBanks b ON b.QuestionId=q.QuestionId
LEFT JOIN Trivia.Answers a ON a.QuestionId=q.QuestionId AND a.AnswerId=q.CorrectAnswerId
LEFT JOIN Trivia.Equivalencies e ON e.QuestionId=q.QuestionId');
COMMIT;

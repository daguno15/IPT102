CREATE PROCEDURE [dbo].[UpdateStudent]
	 @Id INT,
    @StudentId NVARCHAR(50),
    @FullName NVARCHAR(100),
    @Course NVARCHAR(100),
    @YearLevel INT
AS
BEGIN
    UPDATE Students
    SET StudentId = @StudentId,
        FullName = @FullName,
        Course = @Course,
        YearLevel = @YearLevel
    WHERE Id = @Id
END

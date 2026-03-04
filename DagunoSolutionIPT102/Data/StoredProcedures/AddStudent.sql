CREATE PROCEDURE [dbo].[AddStudent]
	@StudentId NVARCHAR(50),
    @FullName NVARCHAR(100),
    @Course NVARCHAR(100),
    @YearLevel INT
AS
BEGIN
    INSERT INTO Students (StudentId, FullName, Course, YearLevel)
    VALUES (@StudentId, @FullName, @Course, @YearLevel)
END

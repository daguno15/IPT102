CREATE PROCEDURE [dbo].[SearchStudents]
	@Keyword NVARCHAR(100)
AS
BEGIN
    SELECT * FROM Students
    WHERE StudentId LIKE '%' + @Keyword + '%'
       OR FullName LIKE '%' + @Keyword + '%'
       OR Course LIKE '%' + @Keyword + '%'
    ORDER BY Id DESC
END
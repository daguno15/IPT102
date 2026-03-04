CREATE PROCEDURE [dbo].[GetAllStudents]
	AS
BEGIN
    SELECT * FROM Students
    ORDER BY Id DESC
END
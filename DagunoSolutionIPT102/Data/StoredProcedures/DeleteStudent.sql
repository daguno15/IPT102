CREATE PROCEDURE [dbo].[DeleteStudent]
	@Id INT
AS
BEGIN
    DELETE FROM Students
    WHERE Id = @Id
END
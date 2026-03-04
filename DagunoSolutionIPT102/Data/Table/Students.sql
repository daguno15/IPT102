CREATE TABLE [dbo].[Students]
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    StudentId NVARCHAR(50) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Course NVARCHAR(100) NOT NULL,
    YearLevel INT NOT NULL
);
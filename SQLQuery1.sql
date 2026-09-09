CREATE DATABASE CodeB
GO

USE CodeB;
GO

CREATE TABLE Students
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Age INT NOT NULL
);

INSERT INTO Students (Name, Age)
VALUES
('Ali', 20),
('Leyla', 21),
('Murad', 19);

SELECT * FROM Students
CREATE DATABASE StudyPlannerDB;
GO

USE StudyPlannerDB;
GO

CREATE TABLE Users (
    UserId       INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(64) NOT NULL
);

CREATE TABLE Tasks (
    TaskId      INT IDENTITY(1,1) PRIMARY KEY,
    UserId      INT NOT NULL REFERENCES Users(UserId) ON DELETE CASCADE,
    Category    NVARCHAR(20) NOT NULL CHECK (Category IN ('Activity', 'Project', 'Assignment')),
    Name        NVARCHAR(100) NOT NULL,
    Subject     NVARCHAR(100) NULL,
    Deadline    DATE NOT NULL,
    IsCompleted BIT NOT NULL DEFAULT 0,
    Note        NVARCHAR(MAX) NULL
);

CREATE TABLE ReviewItems (
    ReviewId   INT IDENTITY(1,1) PRIMARY KEY,
    UserId     INT NOT NULL REFERENCES Users(UserId) ON DELETE CASCADE,
    Type       NVARCHAR(10) NOT NULL CHECK (Type IN ('Quiz', 'Exam')),
    Topic      NVARCHAR(100) NOT NULL,
    Subject    NVARCHAR(100) NULL,
    ReviewDate DATE NOT NULL,
    Notes      NVARCHAR(MAX) NULL
);

CREATE INDEX IX_Tasks_User_Category ON Tasks(UserId, Category);
CREATE INDEX IX_Reviews_User_Type   ON ReviewItems(UserId, Type);
GO

USE StudyPlannerDB;
SELECT * FROM Users;

USE StudyPlannerDB;
SELECT name AS TableName FROM sys.tables;
SELECT name AS IndexName FROM sys.indexes WHERE name LIKE 'IX_%';

USE StudyPlannerDB;
SELECT TaskId, Name, IsCompleted FROM Tasks WHERE Category = 'Activity';
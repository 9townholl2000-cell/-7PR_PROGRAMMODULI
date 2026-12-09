USE CulturalCenter;
GO
IF OBJECT_ID('dbo.LoginHistory') IS NULL
CREATE TABLE dbo.LoginHistory (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    UserLogin   NVARCHAR(60)  NOT NULL,
    AttemptTime DATETIME      NOT NULL,
    IsSuccess   BIT           NOT NULL,
    FailReason  NVARCHAR(200) NULL
);
GO

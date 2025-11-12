
IF DB_ID('DocumentManagementDB') IS NULL
BEGIN
    CREATE DATABASE [DocumentManagementDB];
END
GO

USE [DocumentManagementDB];
GO



--===================
-- Table: Documents
--===================
IF OBJECT_ID('dbo.Documents','U') IS NULL
BEGIN
    CREATE TABLE dbo.Documents
    (
        DocumentId       INT IDENTITY(1,1) PRIMARY KEY,
        Title            NVARCHAR(200)     NOT NULL,
        Description      NVARCHAR(MAX)     NULL,
        AccessType       NVARCHAR(20)      NOT NULL
            CONSTRAINT CK_Documents_AccessType
            CHECK (AccessType IN (N'Public',N'Private',N'Restricted')),
        FileName         NVARCHAR(260)     NOT NULL,
        ContentType      NVARCHAR(128)     NOT NULL,
        SizeBytes        BIGINT            NOT NULL
            CONSTRAINT CK_Documents_SizeBytes
            CHECK (SizeBytes BETWEEN 0 AND 10485760), 
        UploadedBy       NVARCHAR(128)     NOT NULL,
        CreatedDate      DATETIME2(3)      NOT NULL DEFAULT SYSUTCDATETIME(),
        LastModifiedDate DATETIME2(3)      NOT NULL DEFAULT SYSUTCDATETIME()
    );

    CREATE INDEX IX_Documents_Title           ON dbo.Documents(Title);
    CREATE INDEX IX_Documents_ContentType     ON dbo.Documents(ContentType);
    CREATE INDEX IX_Documents_CreatedDateDesc ON dbo.Documents(CreatedDate DESC, DocumentId DESC);
END
GO

--================
--Tags
--================
IF OBJECT_ID('dbo.Tags','U') IS NULL
BEGIN
    CREATE TABLE dbo.Tags
    (
        TagId   INT IDENTITY(1,1) PRIMARY KEY,
        TagName NVARCHAR(100) NOT NULL
            CONSTRAINT UQ_Tags_TagName UNIQUE
    );
END
GO

--================
-- DocumentTags
--================
IF OBJECT_ID('dbo.DocumentTags','U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentTags
    (
        DocumentId INT NOT NULL,
        TagId      INT NOT NULL,
        AddedBy    NVARCHAR(128) NULL,
        AddedAt    DATETIME2(3)  NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT PK_DocumentTags PRIMARY KEY (DocumentId, TagId),
        CONSTRAINT FK_DocumentTags_Doc FOREIGN KEY (DocumentId)
            REFERENCES dbo.Documents(DocumentId) ON DELETE CASCADE,
        CONSTRAINT FK_DocumentTags_Tag FOREIGN KEY (TagId)
            REFERENCES dbo.Tags(TagId) ON DELETE CASCADE
    );
    CREATE INDEX IX_DocumentTags_TagId ON dbo.DocumentTags(TagId);
END
GO

--======================
-- Table: DocumentShares
--======================
IF OBJECT_ID('dbo.DocumentShares','U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentShares
    (
        ShareId     INT IDENTITY(1,1) PRIMARY KEY,
        DocumentId  INT            NOT NULL,
        UserId      NVARCHAR(128)  NOT NULL,
        AccessLevel NVARCHAR(10)   NOT NULL
            CONSTRAINT CK_DocumentShares_AccessLevel
            CHECK (AccessLevel IN (N'Read',N'Write')),
        ExpiresAt   DATETIME2(3)   NULL,
        CreatedAt   DATETIME2(3)   NOT NULL DEFAULT SYSUTCDATETIME(),
        CreatedBy   NVARCHAR(128)  NOT NULL,
        CONSTRAINT FK_DocumentShares_Doc FOREIGN KEY (DocumentId)
            REFERENCES dbo.Documents(DocumentId) ON DELETE CASCADE
    );
    
    CREATE UNIQUE INDEX UX_DocumentShares_Doc_User
        ON dbo.DocumentShares(DocumentId, UserId);
    CREATE INDEX IX_DocumentShares_UserId   ON dbo.DocumentShares(UserId);
    CREATE INDEX IX_DocumentShares_Expires  ON dbo.DocumentShares(ExpiresAt) WHERE ExpiresAt IS NOT NULL;
END
GO


--======================
-- Table: AuditLogs
--======================
IF OBJECT_ID('dbo.AuditLogs','U') IS NULL
BEGIN
    CREATE TABLE dbo.AuditLogs
    (
        LogId        BIGINT IDENTITY(1,1) PRIMARY KEY,
        OccurredAt   DATETIME2(3)   NOT NULL DEFAULT SYSUTCDATETIME(),
        UserId       NVARCHAR(128)  NULL,
        Action       NVARCHAR(64)   NOT NULL,  
        EntityType   NVARCHAR(32)   NOT NULL,  
        EntityId     NVARCHAR(128)  NOT NULL,  
        Summary      NVARCHAR(4000) NULL,
        IpAddress    NVARCHAR(64)   NULL,
        UserAgent    NVARCHAR(256)  NULL
    );
    CREATE INDEX IX_AuditLogs_Entity    ON dbo.AuditLogs(EntityType, EntityId);
    CREATE INDEX IX_AuditLogs_Recent    ON dbo.AuditLogs(OccurredAt DESC, LogId DESC);
    CREATE INDEX IX_AuditLogs_User_Time ON dbo.AuditLogs(UserId, OccurredAt DESC);
END
GO

CREATE TABLE [dbo].[ErrorLog] (
    [ErrorLogId]  INT            IDENTITY (1, 1) NOT NULL,
    [ErrorTypeId] INT            NULL,
    [UserId]      INT            NULL,
    [Source]      VARCHAR (50)   NULL,
    [Method]      VARCHAR (50)   NULL,
    [Messages]    NVARCHAR (MAX) NULL,
    [ErrorDate]   DATETIME       NULL
);


CREATE TABLE [dbo].[ActivityLog] (
    [ActivityId]  INT            IDENTITY (1, 1) NOT NULL,
    [Description] NVARCHAR (MAX) NULL,
    [Section]     NVARCHAR (50)  NULL,
    [Page]        NVARCHAR (500) NULL,
    [User]        INT            NULL,
    [Timestamp]   DATETIME       CONSTRAINT [DF_ActivityLog_Timestamp] DEFAULT (getdate()) NULL,
    CONSTRAINT [PK_ActivityLog] PRIMARY KEY CLUSTERED ([ActivityId] ASC)
);


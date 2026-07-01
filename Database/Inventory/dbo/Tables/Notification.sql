CREATE TABLE [dbo].[Notification] (
    [ID]               INT            IDENTITY (1, 1) NOT NULL,
    [AlertTypeID]      INT            NOT NULL,
    [AlertStatusID]    INT            NOT NULL,
    [Message]          VARCHAR (1000) NOT NULL,
    [IsViewed]         BIT            CONSTRAINT [DF_Notification_IsViewed] DEFAULT ((0)) NULL,
    [RefId]            INT            NULL,
    [CreatedBy]        INT            NULL,
    [CreatedTimeStamp] DATETIME       CONSTRAINT [DF_Notification_CreatedTimeStamp] DEFAULT (getdate()) NOT NULL,
    [DeletedBy]        INT            NULL,
    [DeletedTimeStamp] DATETIME       CONSTRAINT [DF_Notification_DeletedTimeStamp] DEFAULT (getdate()) NOT NULL,
    CONSTRAINT [PK_Notification] PRIMARY KEY CLUSTERED ([ID] ASC)
);


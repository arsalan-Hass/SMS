CREATE TABLE [dbo].[Project] (
    [ProjectId]     INT            IDENTITY (1, 1) NOT NULL,
    [ProjectCode]   NVARCHAR (50)  NOT NULL,
    [Title]         NVARCHAR (200) NOT NULL,
    [Descriptions]  NVARCHAR (500) NOT NULL,
    [StartDate]     DATE           NOT NULL,
    [TentativeDate] DATE           NULL,
    [CreatedBy]     INT            NOT NULL,
    [CreatedDate]   DATETIME       NOT NULL,
    [ModifiedBy]    INT            NULL,
    [ModifiedDate]  DATETIME       NULL,
    [IsDeleted]     BIT            NOT NULL,
    CONSTRAINT [PK_Project] PRIMARY KEY CLUSTERED ([ProjectId] ASC)
);


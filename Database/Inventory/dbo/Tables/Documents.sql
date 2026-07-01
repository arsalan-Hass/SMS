CREATE TABLE [dbo].[Documents] (
    [DocumentId]  INT             IDENTITY (1, 1) NOT NULL,
    [Entity]      NVARCHAR (50)   NOT NULL,
    [EntityId]    INT             NOT NULL,
    [Title]       NVARCHAR (150)  NOT NULL,
    [Description] NVARCHAR (150)  NOT NULL,
    [Path]        NVARCHAR (1000) NOT NULL,
    [CreatedBy]   INT             NOT NULL,
    [CreatedDate] DATETIME        NOT NULL,
    [IsDeleted]   BIT             NOT NULL,
    CONSTRAINT [PK_Documents] PRIMARY KEY CLUSTERED ([DocumentId] ASC)
);


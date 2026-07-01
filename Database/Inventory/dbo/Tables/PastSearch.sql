CREATE TABLE [dbo].[PastSearch] (
    [PastSearchID] INT            IDENTITY (1, 1) NOT NULL,
    [Entity]       NVARCHAR (100) NULL,
    [Keyword]      NVARCHAR (100) NULL,
    [SearchedBy]   VARCHAR (100)  NULL,
    [SearchedDate] DATETIME       CONSTRAINT [DF_PastSearch_SearchedDate] DEFAULT (getdate()) NULL
);


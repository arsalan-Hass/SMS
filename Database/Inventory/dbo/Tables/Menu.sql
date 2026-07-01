CREATE TABLE [dbo].[Menu] (
    [MenuID]      INT            IDENTITY (1, 1) NOT NULL,
    [MenuTitle]   VARCHAR (50)   NOT NULL,
    [Description] VARCHAR (150)  NULL,
    [Status]      VARCHAR (50)   NOT NULL,
    [SortOrder]   INT            NULL,
    [UMenuTitle]  NVARCHAR (150) NULL,
    CONSTRAINT [PK_Menu] PRIMARY KEY CLUSTERED ([MenuID] ASC)
);




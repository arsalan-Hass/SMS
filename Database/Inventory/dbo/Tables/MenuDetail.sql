CREATE TABLE [dbo].[MenuDetail] (
    [DetailID]    INT            IDENTITY (1, 1) NOT NULL,
    [MenuID]      INT            NOT NULL,
    [Title]       VARCHAR (50)   NOT NULL,
    [Description] VARCHAR (150)  NULL,
    [FormID]      INT            NULL,
    [SortOrder]   INT            NULL,
    [MenuType]    INT            NULL,
    [MenuRef]     INT            NULL,
    [UTitle]      NVARCHAR (150) NULL,
    CONSTRAINT [PK_MenuDetail] PRIMARY KEY CLUSTERED ([DetailID] ASC),
    CONSTRAINT [FK_MenuDetail_Forms] FOREIGN KEY ([FormID]) REFERENCES [dbo].[Forms] ([FormID]),
    CONSTRAINT [FK_MenuDetail_Menu] FOREIGN KEY ([MenuID]) REFERENCES [dbo].[Menu] ([MenuID])
);




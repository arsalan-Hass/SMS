CREATE TABLE [dbo].[ItemSubType] (
    [ItemSubTypeId]   INT            IDENTITY (1, 1) NOT NULL,
    [ItemTypeId]      INT            NOT NULL,
    [ItemSubTypeCode] NVARCHAR (50)  NOT NULL,
    [Title]           NVARCHAR (200) NOT NULL,
    [Description]     NVARCHAR (500) NOT NULL,
    [CreatedBy]       INT            NOT NULL,
    [CreatedDate]     DATETIME       NOT NULL,
    [ModifiedBy]      INT            NULL,
    [ModifiedDate]    DATETIME       NULL,
    [IsDeleted]       BIT            NOT NULL,
    CONSTRAINT [PK_ItemSubType] PRIMARY KEY CLUSTERED ([ItemSubTypeId] ASC),
    CONSTRAINT [FK_ItemSubType_ItemType] FOREIGN KEY ([ItemTypeId]) REFERENCES [dbo].[ItemType] ([ItemTypeId])
);


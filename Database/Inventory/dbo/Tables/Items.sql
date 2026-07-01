CREATE TABLE [dbo].[Items] (
    [ID]                  INT            IDENTITY (1, 1) NOT NULL,
    [ItemName_en]         NVARCHAR (200) NOT NULL,
    [ItemName_ur]         NVARCHAR (200) NOT NULL,
    [ItemCode]            NVARCHAR (200) NOT NULL,
    [CreatedBy]           INT            NULL,
    [CreatedDate]         DATETIME       NULL,
    [ModifiedBy]          INT            NULL,
    [ModifiedDate]        DATETIME       NULL,
    [Price]               DECIMAL (5, 2) NULL,
    [UnitMeasures]        NVARCHAR (200) NULL,
    [UnitQuantity]        INT            NULL,
    [ProjectID]           INT            NULL,
    [Status]              NVARCHAR (50)  NULL,
    [IsDeleted]           BIT            NULL,
    [ItemTypeId]          INT            NULL,
    [ItemSubTypeId]       INT            NULL,
    [ItemInStock]         INT            NULL,
    [LastUpdateUnitPrice] DECIMAL (5, 2) NULL,
    [LastReceivedDate]    DATETIME       NULL,
    [DepartmentID]        INT            NULL,
    CONSTRAINT [PK_Items] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_Items_Items] FOREIGN KEY ([ItemTypeId]) REFERENCES [dbo].[ItemType] ([ItemTypeId]),
    CONSTRAINT [FK_Items_ItemSubType] FOREIGN KEY ([ItemSubTypeId]) REFERENCES [dbo].[ItemSubType] ([ItemSubTypeId])
);






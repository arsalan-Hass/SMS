CREATE TABLE [dbo].[Units] (
    [UnitId]       INT            IDENTITY (1, 1) NOT NULL,
    [UnitCode]     NVARCHAR (50)  NOT NULL,
    [Title]        NVARCHAR (200) NULL,
    [Description]  NVARCHAR (500) NOT NULL,
    [CreatedBy]    INT            NULL,
    [CreatedDate]  DATETIME       NULL,
    [ModifiedBy]   INT            NULL,
    [ModifiedDate] DATETIME       NULL,
    [IsDeleted]    BIT            NULL,
    CONSTRAINT [PK_Units] PRIMARY KEY CLUSTERED ([UnitId] ASC)
);


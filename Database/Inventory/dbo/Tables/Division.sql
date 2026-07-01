CREATE TABLE [dbo].[Division] (
    [DivisionId]   INT            IDENTITY (1, 1) NOT NULL,
    [DivisionCode] NVARCHAR (50)  NOT NULL,
    [UnitId]       INT            NOT NULL,
    [Title]        NVARCHAR (200) NOT NULL,
    [Description]  NVARCHAR (500) NOT NULL,
    [CreatedBy]    INT            NULL,
    [CreatedDate]  DATETIME       NULL,
    [ModifiedBy]   INT            NULL,
    [ModifiedDate] DATETIME       NULL,
    [IsDeleted]    BIT            NULL,
    CONSTRAINT [PK_Division] PRIMARY KEY CLUSTERED ([DivisionId] ASC),
    CONSTRAINT [FK_Division_Units] FOREIGN KEY ([UnitId]) REFERENCES [dbo].[Units] ([UnitId])
);


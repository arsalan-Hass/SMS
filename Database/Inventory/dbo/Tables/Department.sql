CREATE TABLE [dbo].[Department] (
    [DepartmentId]   INT            IDENTITY (1, 1) NOT NULL,
    [DepartmentCode] NVARCHAR (50)  NOT NULL,
    [Title]          NVARCHAR (200) NOT NULL,
    [Description]    NVARCHAR (200) NOT NULL,
    [UnitId]         INT            NULL,
    [DivisionId]     INT            NULL,
    [CreatedBy]      INT            NULL,
    [CreatedDate]    DATETIME       NULL,
    [ModifiedBy]     INT            NULL,
    [ModifiedDate]   DATETIME       NULL,
    [IsDeleted]      BIT            NULL,
    CONSTRAINT [PK_Department] PRIMARY KEY CLUSTERED ([DepartmentId] ASC),
    CONSTRAINT [FK_Department_Division] FOREIGN KEY ([DivisionId]) REFERENCES [dbo].[Division] ([DivisionId]),
    CONSTRAINT [FK_Department_Units] FOREIGN KEY ([UnitId]) REFERENCES [dbo].[Units] ([UnitId])
);


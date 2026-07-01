CREATE TABLE [dbo].[Section] (
    [SectionId]    INT            IDENTITY (1, 1) NOT NULL,
    [SectionCode]  NVARCHAR (50)  NOT NULL,
    [DepartmentId] INT            NOT NULL,
    [Title]        NVARCHAR (200) NOT NULL,
    [Description]  NVARCHAR (500) NOT NULL,
    [CreatedBy]    INT            NULL,
    [CreatedDate]  DATETIME       NULL,
    [ModifiedBy]   INT            NULL,
    [ModifiedDate] DATETIME       NULL,
    [IsDeleted]    BIT            NULL,
    CONSTRAINT [PK_Section] PRIMARY KEY CLUSTERED ([SectionId] ASC),
    CONSTRAINT [FK_Section_Department] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Department] ([DepartmentId])
);


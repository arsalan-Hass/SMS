CREATE TABLE [dbo].[JobTitle] (
    [JobTitleId]   INT            IDENTITY (1, 1) NOT NULL,
    [DepartmentId] INT            NOT NULL,
    [JobCode]      NVARCHAR (50)  NOT NULL,
    [Title]        NVARCHAR (150) NOT NULL,
    [Description]  NVARCHAR (150) NOT NULL,
    [CreatedBy]    INT            NOT NULL,
    [CreatedDate]  DATETIME       NOT NULL,
    [ModifiedBy]   INT            NULL,
    [ModifiedDate] DATETIME       NULL,
    [IsDeleted]    BIT            NOT NULL,
    CONSTRAINT [PK_JobTitle] PRIMARY KEY CLUSTERED ([JobTitleId] ASC),
    CONSTRAINT [FK_JobTitle_Department] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Department] ([DepartmentId])
);


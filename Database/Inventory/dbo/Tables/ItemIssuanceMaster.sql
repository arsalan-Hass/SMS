CREATE TABLE [dbo].[ItemIssuanceMaster] (
    [ItemIssuanceMasterId] INT            IDENTITY (1, 1) NOT NULL,
    [RequestNumber]        NVARCHAR (50)  NOT NULL,
    [CreatedDate]          DATETIME       NOT NULL,
    [CreatedBy]            INT            NOT NULL,
    [IssueTo]              INT            NULL,
    [DepartmentID]         INT            NULL,
    [Explanation]          NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_ItemIssuanceMaster] PRIMARY KEY CLUSTERED ([ItemIssuanceMasterId] ASC),
    CONSTRAINT [FK_ItemIssuanceMaster_Department] FOREIGN KEY ([DepartmentID]) REFERENCES [dbo].[Department] ([DepartmentId])
);






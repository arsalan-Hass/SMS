CREATE TABLE [dbo].[IssuanceReturn] (
    [IssuanceReturnID] INT  IDENTITY (1, 1) NOT NULL,
    [ItemId]           INT  NOT NULL,
    [DepartmentId]     INT  NOT NULL,
    [ReturnBy]         INT  NOT NULL,
    [ReturnQuantity]   INT  NOT NULL,
    [IssuanceCode]     INT  NULL,
    [CreatedBy]        INT  NOT NULL,
    [CreatedDate]      DATE NOT NULL,
    CONSTRAINT [PK_IssuanceReturn] PRIMARY KEY CLUSTERED ([IssuanceReturnID] ASC),
    CONSTRAINT [FK_IssuanceReturn_Department] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Department] ([DepartmentId]),
    CONSTRAINT [FK_IssuanceReturn_Employee] FOREIGN KEY ([ReturnBy]) REFERENCES [dbo].[Employee] ([EmployeeId]),
    CONSTRAINT [FK_IssuanceReturn_Items] FOREIGN KEY ([ItemId]) REFERENCES [dbo].[Items] ([ID])
);


CREATE TABLE [dbo].[ItemIssuance] (
    [ItemIssuanceID]       INT          IDENTITY (1, 1) NOT NULL,
    [ItemIssuanceMasterId] INT          NULL,
    [ItemID]               INT          NOT NULL,
    [Quantity]             INT          NOT NULL,
    [UnitMeasures]         VARCHAR (50) NULL,
    [IssueBy]              INT          NOT NULL,
    [IssuedTo]             INT          NOT NULL,
    [IssueDate]            DATETIME     NOT NULL,
    CONSTRAINT [PK_ItemIssuance] PRIMARY KEY CLUSTERED ([ItemIssuanceID] ASC),
    CONSTRAINT [FK_ItemIssuance_Employee] FOREIGN KEY ([IssuedTo]) REFERENCES [dbo].[Employee] ([EmployeeId]),
    CONSTRAINT [FK_ItemIssuance_ItemIssuanceMaster] FOREIGN KEY ([ItemIssuanceMasterId]) REFERENCES [dbo].[ItemIssuanceMaster] ([ItemIssuanceMasterId]),
    CONSTRAINT [FK_ItemIssuance_Items] FOREIGN KEY ([ItemID]) REFERENCES [dbo].[Items] ([ID]),
    CONSTRAINT [FK_ItemIssuance_Users] FOREIGN KEY ([IssueBy]) REFERENCES [dbo].[Users] ([UserID])
);






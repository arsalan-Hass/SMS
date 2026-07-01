CREATE TABLE [dbo].[PurchaseOrderMaster] (
    [PurchaseOrderMasterID] INT            IDENTITY (1, 1) NOT NULL,
    [RequestNumber]         VARCHAR (50)   NOT NULL,
    [DepartmentId]          INT            NULL,
    [Status]                INT            NOT NULL,
    [RequestBy]             INT            NOT NULL,
    [VerifiedBy]            INT            NULL,
    [ApprovedBy]            INT            NULL,
    [ReceivedBy]            INT            NULL,
    [MergeOrderID]          VARCHAR (50)   NULL,
    [CreatedBy]             INT            NOT NULL,
    [MergeOrderUser]        NVARCHAR (MAX) NULL,
    [CreatedDate]           DATETIME       NOT NULL,
    [ModifiedBy]            INT            NULL,
    [ModifiedDate]          DATETIME       NULL,
    [SupplierId]            INT            NULL,
    CONSTRAINT [PK_PurchaseOrderMaster] PRIMARY KEY CLUSTERED ([PurchaseOrderMasterID] ASC),
    CONSTRAINT [FK_PurchaseOrderMaster_Department] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Department] ([DepartmentId])
);






CREATE TABLE [dbo].[PurchaseOrderDetail] (
    [PurchaseOrderDetailId] INT             IDENTITY (1, 1) NOT NULL,
    [PurchaseOrderMasterID] INT             NOT NULL,
    [ItemId]                INT             NOT NULL,
    [Rate]                  DECIMAL (18, 6) NOT NULL,
    [RequestQuantity]       INT             NOT NULL,
    [AcceptedQuantity]      INT             NULL,
    [ItemStatus]            VARCHAR (50)    NULL,
    [ApprovedQuantity]      INT             NULL,
    [RecievedQuantity]      INT             NULL,
    [ActualRateByUnit]      DECIMAL (18, 6) NULL,
    [ItemPayableAmount]     DECIMAL (18, 6) NULL,
    [ItemRecievedBy]        INT             NULL,
    [ItemRecievedDate]      DATETIME        NULL,
    CONSTRAINT [PK_PurchaseOrderDetail] PRIMARY KEY CLUSTERED ([PurchaseOrderDetailId] ASC),
    CONSTRAINT [FK_PurchaseOrderDetail_Items] FOREIGN KEY ([ItemId]) REFERENCES [dbo].[Items] ([ID]),
    CONSTRAINT [FK_PurchaseOrderDetail_PurchaseOrderMaster] FOREIGN KEY ([PurchaseOrderMasterID]) REFERENCES [dbo].[PurchaseOrderMaster] ([PurchaseOrderMasterID])
);


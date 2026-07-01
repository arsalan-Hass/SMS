CREATE Procedure [dbo].[GetAllPendingOrderDetail]
AS 
BEGIN

select POD.PurchaseOrderDetailId,
POD.PurchaseOrderMasterID,
POD.RequestQuantity,
POD.ApprovedQuantity,
i.ItemName_en +' '+ '('+ ItemName_ur +')' As Name,
i.Price as 'Rate',
POD.ItemId,
POD.ItemStatus
 from PurchaseOrderDetail POD
inner join Items I on I.ID = POD.ItemId
where POD.ItemStatus = 1
END
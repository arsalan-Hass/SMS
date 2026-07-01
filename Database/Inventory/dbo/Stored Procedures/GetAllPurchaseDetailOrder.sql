CREATE Procedure [dbo].[GetAllPurchaseDetailOrder]
AS 
BEGIN

select POD.PurchaseOrderDetailId,
POD.PurchaseOrderMasterID,
(case when POD.RecievedQuantity is null then POD.ApprovedQuantity else POD.RecievedQuantity end) as 'RequestQuantity',
POD.ApprovedQuantity,
i.ItemName_en +' '+ '('+ ItemName_ur +')' As Name,
i.Price as Rate,
POD.ItemId,
POD.ItemStatus
 from PurchaseOrderDetail POD
inner join Items I on I.ID = POD.ItemId

End
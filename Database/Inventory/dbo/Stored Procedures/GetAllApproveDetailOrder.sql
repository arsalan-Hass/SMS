CREATE Procedure [dbo].[GetAllApproveDetailOrder]
@ID varchar(100)
AS 
BEGIN

select 
		 
		sum(POD.ApprovedQuantity) as 'ApprovedQuantity',
		sum(POD.RecievedQuantity) as 'ReceivedQuantity' ,
		
		i.ItemName_en +' '+ '('+ ItemName_ur +')' As Name,
		i.Price as 'Rate',
		(case when i.LastUpdateUnitPrice is null then i.Price else i.LastUpdateUnitPrice end) as 'NewRate',
		POD.ItemId
		 from PurchaseOrderDetail POD
		inner join Items I on I.ID = POD.ItemId
		where POD.PurchaseOrderMasterID in (
				select PurchaseOrderMasterID from PurchaseOrderMaster
				where MergeOrderID = @ID
		) and POD.ItemStatus = 2
		group by POD.ItemId,i.Price,i.ItemName_en ,i.ItemName_ur,i.LastUpdateUnitPrice


End
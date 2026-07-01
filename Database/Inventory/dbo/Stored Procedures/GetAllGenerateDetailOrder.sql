CREATE Procedure [dbo].[GetAllGenerateDetailOrder]
@MergeID as nvarchar(100)
AS 
BEGIN

select 
		sum(POD.ApprovedQuantity) as ApprovedQuantity,
		sum(POD.RequestQuantity) as RequestQuantity,
		i.ItemName_en +' '+ '('+ i.ItemName_ur +')' As Name,
		POD.Rate,
		POD.ItemId

		from PurchaseOrderDetail  POD
		inner join Items I on I.ID = POD.ItemId
		where PurchaseOrderMasterID in (
				select PurchaseOrderMasterID from PurchaseOrderMaster
				where MergeOrderID = @MergeID
		)and (POD.ItemStatus = 2 or POD.ItemStatus = 1)

		group by ItemId,Rate,i.ItemName_en ,i.ItemName_ur,POD.Rate,POD.ItemId


End

select * from PurchaseOrderDetail where PurchaseOrderMasterID in (select PurchaseOrderMasterID from PurchaseOrderMaster where MergeOrderID = 'MRG-00005')
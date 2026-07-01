CREATE Procedure [dbo].[GetAllPaymentDetailOrder] --2061

@ID varchar(100)
AS 
BEGIN

select *,(Rate *  ApprovedQuantity) as 'ItemTotal' from(
select 
		sum(POD.RequestQuantity) as 'RequestQuantity',
		case when sum(POD.RecievedQuantity) IS NULL then sum(POD.ApprovedQuantity) else sum(POD.RecievedQuantity) end  as 'ApprovedQuantity' ,
		i.ItemName_en +' '+ '('+ ItemName_ur +')' As Name,
		i.Price as 'Rate',
		
		POD.ItemId
		 from PurchaseOrderDetail POD
		inner join Items I on I.ID = POD.ItemId
		where POD.PurchaseOrderMasterID in (
				select PurchaseOrderMasterID from PurchaseOrderMaster
				where MergeOrderID = @ID
		) and POD.ItemStatus = 4
		group by POD.ItemId,i.Price,i.ItemName_en ,i.ItemName_ur
		) as Result
End
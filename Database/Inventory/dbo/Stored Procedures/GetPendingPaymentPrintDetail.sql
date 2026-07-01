CREATE Procedure [dbo].[GetPendingPaymentPrintDetail]
@OrderID varchar(100)
As
Declare @ItemStatus as varchar(100)
Declare @OrderStatus as varchar(100)

Begin
set @ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Received ') 
set @OrderStatus = (select [Values] from LookupType where [Type]  = 'PurchaseOrderStatus' and [Text] = 'Received Order') 


select
			POM.MergeOrderID as 'RequestNumber',
			cast(POM.ModifiedDate as date) as 'OrderDate',
			--e.FirstName +' '+ e.LastName as Name,
			POM.MergeOrderUser  as 'RequestBy',
			u.FirstName +' '+ u.LastName as 'ApprovedBy',
			sum(i.Price *  (case when POD.RecievedQuantity is null then POD.ApprovedQuantity else POD.RecievedQuantity end)) as 'TotalAmountItems',
			sum((case when POD.ApprovedQuantity is null then POD.RequestQuantity else POD.ApprovedQuantity end)) as 'ApprovedQuantity',
			sum((case when POD.RecievedQuantity is null then POD.ApprovedQuantity else POD.RecievedQuantity end)) as 'RecievedQuantity',
			s.CompanyName as 'Supplier',
			i.ItemName_en +'('+ i.ItemName_ur +')' as 'Items',
			i.Price as 'Rate',
			i.ID as 'ItemId',
			
			us.FirstName +' '+ us.LastName as 'ReceivedBy',
			(select sum(Quantity) from 
					(select sum(i.Price * case when pd.RecievedQuantity is null then pd.ApprovedQuantity else pd.RecievedQuantity end) as 'Quantity' from PurchaseOrderMaster pm 
					inner join PurchaseOrderDetail pd on pd.PurchaseOrderMasterID = pm.PurchaseOrderMasterID
					inner join Items i on pd.ItemId = i.ID
					where pm.PurchaseOrderMasterID in (select PurchaseOrderMasterID from PurchaseOrderMaster where MergeOrderID = @OrderID) and (pd.ItemStatus  = @ItemStatus)
					group by pm.PurchaseOrderMasterID) as Result) as 'OrderTotal'
			from PurchaseOrderMaster POM 

			inner join PurchaseOrderDetail POD on POD.PurchaseOrderMasterID = POM.PurchaseOrderMasterID
			inner join Employee e on  POM.RequestBy = e.EmployeeId
			left join Supplier s on POM.SupplierId = s.ID
			left join Users u on POM.ApprovedBy = u.UserID
			left join Items i on POD.ItemId = i.ID
			left join Users us  on us.UserID = POM.ReceivedBy

			where POM.[Status] = @OrderStatus and POM.MergeOrderID = @OrderID and POD.ItemStatus = @ItemStatus
			group by POM.MergeOrderID, POM.ModifiedDate,s.CompanyName,POM.MergeOrderUser,u.FirstName,u.LastName,i.ItemName_en,i.ItemName_ur,us.FirstName,us.LastName,i.ID,i.Price


End
CREATE procedure [dbo].[GetTopReceipt]
As
Begin
select * from (
		select top 5 
		POM.MergeOrderID,
		POM.ModifiedDate,
		sum(i.Price * case when POD.RecievedQuantity is null then POD.ApprovedQuantity else POD.RecievedQuantity end) as 'Total' ,
		sum(case when POD.RecievedQuantity is null then POD.ApprovedQuantity else POD.RecievedQuantity end) as 'TotalQuantity'
		from PurchaseOrderMaster POM 
		inner join PurchaseOrderDetail POD on POD.PurchaseOrderMasterID = POM.PurchaseOrderMasterID
		inner join Items i on POD.ItemId = i.id
		where POM.[Status] = 4 and POD.ItemStatus = 4
		group by POM.MergeOrderID, POM.ModifiedDate
		order by POM.ModifiedDate desc) 
	as Result
	order by Result.Total desc

End
CREATE Procedure [dbo].[GetTopPendingOrders]
 As 
 Begin
select top 5 ModifiedDate,MergeOrderID,OrderStatus,Total from(
		select Top 5 
				POM.ModifiedDate,
				POM.RequestNumber as MergeOrderID ,
				lk.[Text] as OrderStatus,
				sum(i.Price * case when POD.RecievedQuantity is null then POD.ApprovedQuantity else POD.RecievedQuantity end) as 'Total'
				from PurchaseOrderMaster POM 
				inner join PurchaseOrderDetail POD on POD.PurchaseOrderMasterID = POM.PurchaseOrderMasterID
				inner join Items i on POD.ItemId = i.id
				left join LookupType lk on cast(POM.[Status] as varchar)  = lk.[Values]
				where lk.[Type] like 'purchase%' and POM.[Status]not in (3,4,6) and POM.MergeOrderID is null
				group by POM.RequestNumber,POM.ModifiedDate,lk.[Text]
				order by POM.ModifiedDate desc
				
Union
		
				select Top 5 
				POM.ModifiedDate,
				POM.MergeOrderID ,
				lk.[Text] as OrderStatus,
				sum(i.Price * case when POD.RecievedQuantity is null then POD.ApprovedQuantity else POD.RecievedQuantity end) as 'Total'
				from PurchaseOrderMaster POM 
				inner join PurchaseOrderDetail POD on POD.PurchaseOrderMasterID = POM.PurchaseOrderMasterID
				inner join Items i on POD.ItemId = i.id
				left join LookupType lk on cast(POM.[Status] as varchar)  = lk.[Values]
				where lk.[Type] like 'purchase%' and POM.[Status]not in (3,4,6) and POM.MergeOrderID is not null
				group by POM.MergeOrderID,POM.ModifiedDate,lk.[Text] 
				order by POM.ModifiedDate desc
			
			
				)
				 as MasterResult
				 order by MasterResult.Total desc
End
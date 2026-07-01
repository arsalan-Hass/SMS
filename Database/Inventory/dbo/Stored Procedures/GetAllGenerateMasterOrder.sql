CREATE Procedure [dbo].[GetAllGenerateMasterOrder]
AS 
BEGIN

select

 POM.MergeOrderID,
POM.ModifiedDate,
--e.FirstName +' '+ e.LastName as Name,
POM.MergeOrderUser as 'RequestBy',
sum(i.Price *  (case when POD.ApprovedQuantity is null then POD.RequestQuantity else POD.ApprovedQuantity end)) as Total,
s.CompanyName as 'Supplier'
from PurchaseOrderMaster POM 

inner join PurchaseOrderDetail POD on POD.PurchaseOrderMasterID = POM.PurchaseOrderMasterID
inner join Employee e on  POM.RequestBy = e.EmployeeId
left join Supplier s on POM.SupplierId = s.ID
inner join Items i on POD.ItemId = i.ID

where POM.[Status] = 7 and POM.MergeOrderID is not null and POD.ItemStatus <> 3
group by POM.MergeOrderID, POM.ModifiedDate,s.CompanyName,POM.MergeOrderUser
order by POM.ModifiedDate desc

End
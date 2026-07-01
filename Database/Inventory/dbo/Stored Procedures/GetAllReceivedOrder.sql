CREATE Procedure [dbo].[GetAllReceivedOrder]
AS 
BEGIN


select

 POM.MergeOrderID,
POM.ModifiedDate,
--e.FirstName +' '+ e.LastName as Name,
POM.MergeOrderUser as 'RequestBy',
ur.FirstName +' '+ ur.LastName as 'ReceivedBy',
sum(i.Price *  (case when POD.RecievedQuantity is null then POD.ApprovedQuantity else POD.RecievedQuantity end)) as Total,
s.CompanyName as 'Supplier',
u.FirstName +' '+ u.LastName as 'ApprovedBy'

from PurchaseOrderMaster POM 

inner join PurchaseOrderDetail POD on POD.PurchaseOrderMasterID = POM.PurchaseOrderMasterID
inner join Employee e on  POM.RequestBy = e.EmployeeId
left join [Users] u on POM.ApprovedBy = u.UserID
left join Supplier s on POM.SupplierId = s.ID
inner join Users ur on POM.ReceivedBy = ur.UserID
inner join Items i on POD.ItemId = i.ID

where (POM.[Status] = 5 and POD.ItemStatus = 4) and POM.MergeOrderID is not null
group by POM.MergeOrderID, POM.ModifiedDate,s.CompanyName,POM.MergeOrderUser,u.FirstName,u.LastName,ur.FirstName, ur.LastName
order by POM.ModifiedDate desc

End
CREATE Procedure [dbo].[GetAllPurchaseMasterOrder]
AS 
BEGIN

select POM.PurchaseOrderMasterID,

 POM.RequestNumber,
POM.CreatedDate,
e.FirstName +' '+ e.LastName as Name,
sum(i.Price *  (case when POD.ApprovedQuantity is null then POD.RequestQuantity else POD.ApprovedQuantity end)) as Total,
s.CompanyName as 'Supplier',
d.Title as 'Department'
from PurchaseOrderMaster POM 

inner join PurchaseOrderDetail POD on POD.PurchaseOrderMasterID = POM.PurchaseOrderMasterID
inner join Employee e on  POM.RequestBy = e.EmployeeId
left join Supplier s on POM.SupplierId = s.ID
left join Department d on POM.DepartmentId = d.DepartmentId
inner join Items i on POD.ItemId = i.id

where POM.Status = 1 
group by POM.PurchaseOrderMasterID, POM.RequestNumber,e.FirstName,e.LastName, POM.CreatedDate,s.CompanyName,d.Title
order by POM.CreatedDate desc

End
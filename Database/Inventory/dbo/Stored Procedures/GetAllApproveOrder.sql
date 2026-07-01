CREATE Procedure [dbo].[GetAllApproveOrder]
AS 
BEGIN

	select

	 POM.MergeOrderID,
	POM.ModifiedDate,
	POM.MergeOrderUser as 'RequestBy',
	sum(i.Price *  (case when POD.RecievedQuantity is null then POD.ApprovedQuantity else POD.RecievedQuantity end)) as Total,
	s.CompanyName as 'Supplier',
	u.FirstName +' '+ u.LastName as 'ApprovedBy'

	from PurchaseOrderMaster POM 

	inner join PurchaseOrderDetail POD on POD.PurchaseOrderMasterID = POM.PurchaseOrderMasterID
	inner join Employee e on  POM.RequestBy = e.EmployeeId
	left join [Users] u on POM.ApprovedBy = u.UserID
	left join Supplier s on POM.SupplierId = s.ID
	left join Items i on POD.ItemId = i.ID

	where (POM.[Status] = 2 and POD.ItemStatus= 2) and POM.MergeOrderID is not null
	group by POM.MergeOrderID, POM.ModifiedDate,s.CompanyName,POM.MergeOrderUser,u.FirstName,u.LastName
	order by POM.ModifiedDate desc

End
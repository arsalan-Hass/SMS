CREATE procedure [dbo].[OrderSummaryReport]
@Type varchar(50),
@Search nvarchar(max),
@Quantity nvarchar(50)
As 
Begin
if @Type = 'Search'
	Begin
		DECLARE @QUERY NVARCHAR(MAX)
Set @QUERY='
select 
pm.RequestNumber,
case when pm.MergeOrderID is null then ''N/A'' else pm.MergeOrderID end as ''MergeNo'',
cast(pm.CreatedDate as date) as OrderDate,
(e.FirstName +'' ''+ e.LastName)as RequestBy,
case when pm.ApprovedBy is null then ''N/A'' else (u.FirstName +'' ''+ u.LastName) end as ApprovedBy,
(case when pm.SupplierId is null then ''N/A'' else s.ContactPerson end) as Supplier,
(select count(*) from PurchaseOrderDetail POD where pm.PurchaseOrderMasterID = POD.PurchaseOrderMasterID) as TotalItem,
(select sum(i.Price * '+@Quantity+') from PurchaseOrderDetail p 
inner join Items i on p.ItemId = i.ID
where pm.PurchaseOrderMasterID = p.PurchaseOrderMasterID and p.ItemStatus <> 3
group by p.PurchaseOrderMasterID) as TotalCost
from PurchaseOrderMaster pm
inner join PurchaseOrderDetail pd on pm.PurchaseOrderMasterID = pd.PurchaseOrderMasterID
inner join Employee e on pm.RequestBy = e.EmployeeId
left join Users u on pm.ApprovedBy = u.UserID
left join Supplier s on pm.SupplierId = s.ID

@Search
group by pm.RequestNumber,pm.CreatedDate,e.FirstName,e.LastName,u.FirstName,u.LastName,pm.PurchaseOrderMasterID,s.ContactPerson,pm.SupplierId, pm.ApprovedBy,pm.MergeOrderID
order by pm.CreatedDate desc'

if CHARINDEX('@Search',@QUERY) > 0
			BEGIN
			--set @QUERY = (SELECT REPLACE(@QUERY,'@Quantity',@Quantity)); 
			set @QUERY = (SELECT REPLACE(@QUERY,'@Search',@Search));
			END
		EXEC (@QUERY)
End
Else
	Begin
		select 
pm.RequestNumber,
case when pm.MergeOrderID is null then 'N/A' else pm.MergeOrderID end as 'MergeNo',
cast(pm.CreatedDate as date) as OrderDate,
(e.FirstName +' '+ e.LastName)as RequestBy,
(u.FirstName +' '+ u.LastName) as ApprovedBy,
(case when pm.SupplierId is null then 'N/A' else s.ContactPerson end) as Supplier,
(select count(*) from PurchaseOrderDetail POD where pm.PurchaseOrderMasterID = POD.PurchaseOrderMasterID) as TotalItem,
(select sum(i.Price * p.RequestQuantity) from PurchaseOrderDetail p
inner join Items i on p.ItemId = i.ID
where pm.PurchaseOrderMasterID = p.PurchaseOrderMasterID and p.ItemStatus <> 3
group by p.PurchaseOrderMasterID) as TotalCost
from PurchaseOrderMaster pm
inner join PurchaseOrderDetail pd on pm.PurchaseOrderMasterID = pd.PurchaseOrderMasterID
inner join Employee e on pm.RequestBy = e.EmployeeId
inner join Users u on pm.ApprovedBy = u.UserID
left join Supplier s on pm.SupplierId = s.ID

where pm.[Status]= 2 
group by pm.RequestNumber,pm.CreatedDate,e.FirstName,e.LastName,u.FirstName,u.LastName,pm.PurchaseOrderMasterID,s.ContactPerson,pm.SupplierId,pm.MergeOrderID
order by pm.CreatedDate desc

	End
End
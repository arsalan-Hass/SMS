CREATE Procedure [dbo].[OrderDetailReport]
@Type varchar(50),
@Search nvarchar(max),
@Quantity nvarchar(50)
As 
Begin
if @Type = 'Search'
	Begin
		DECLARE @QUERY NVARCHAR(MAX)
Set @QUERY='select 
pm.RequestNumber,
case when pm.MergeOrderID is null then ''N/A'' else pm.MergeOrderID end as ''MergeNo'',
cast(pm.CreatedDate as date) as OrderDate,
(e.FirstName +'' ''+ e.LastName)as RequestBy,
case when pm.ApprovedBy is null then ''N/A'' else (u.FirstName +'' ''+ u.LastName) end as ''ApprovedBy'',
i.ItemName_en,
i.ItemName_ur,
i.Price,
case when pd.ApprovedQuantity is null then pd.RequestQuantity else pd.ApprovedQuantity end as RequestQuantity,
(@Quantity * i.Price)  as TotalPrice

from PurchaseOrderMaster pm
inner join PurchaseOrderDetail pd on pm.PurchaseOrderMasterID = pd.PurchaseOrderMasterID
inner join Employee e on pm.RequestBy = e.EmployeeId
left join Users u on pm.ApprovedBy = u.UserID
inner join Items i on pd.ItemId = i.ID
@Search and pd.ItemStatus <> 3'
if CHARINDEX('@Search',@QUERY) > 0
			BEGIN
			set @QUERY = (SELECT REPLACE(@QUERY,'@Quantity',@Quantity)); 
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
i.ItemName_en,
i.ItemName_ur,
i.Price,
case when pd.ApprovedQuantity is null then pd.RequestQuantity else pd.ApprovedQuantity end as RequestQuantity,
(pd.RequestQuantity * i.Price)  as TotalPrice

from PurchaseOrderMaster pm
inner join PurchaseOrderDetail pd on pm.PurchaseOrderMasterID = pd.PurchaseOrderMasterID
inner join Employee e on pm.RequestBy = e.EmployeeId
inner join Users u on pm.ApprovedBy = u.UserID
inner join Items i on pd.ItemId = i.ID
where pm.[Status] = 2 and pd.ItemStatus <> 3
	End
End
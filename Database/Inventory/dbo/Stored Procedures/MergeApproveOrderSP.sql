CREATE Procedure [dbo].[MergeApproveOrderSP]
@OrderId as nvarchar(Max),
@UserId int
As
Declare @MergeId as varchar(50)
Declare @Numbers AS Nvarchar(MAX) 
Begin
if (CHARINDEX(',',@OrderId) > 0)
Begin
	set @MergeId =  'PO-'+(SELECT right('0000'+ltrim(str((count(distinct(MergeOrderID)))+1 )),5 ) from PurchaseOrderMaster )
End


	UPDATE PurchaseOrderMaster set PurchaseOrderMaster.[Status] = (select [Values] from LookupType where [Type]  = 'PurchaseOrderStatus' and [Text] = 'Generate Order') 
		,ModifiedDate = CAST(GETDATE() as datetime)
		,ModifiedBy =  @UserId
		,ApprovedBy = @UserId
		,MergeOrderID = case when (@MergeId is null) then 'PO-'+(SELECT right('0000'+ltrim(str((count(distinct(MergeOrderID)))+1 )),5 ) from PurchaseOrderMaster ) else @MergeId end 
		where PurchaseOrderMasterID in (select * from SplitString(@OrderId,','))
		update PurchaseOrderDetail set ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Pending')
		,ItemRecievedBy = @UserId
		,ItemRecievedDate = CAST(GETDATE() as datetime)
		where PurchaseOrderDetailId in (select PurchaseOrderDetailId from PurchaseOrderDetail where PurchaseOrderMasterID in (select * from SplitString(@OrderId,',')) and ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Pending')) 
		
		SELECT  @Numbers = COALESCE(@Numbers + ', ', '') + (e.FirstName +' '+ e.LastName) 
		FROM    PurchaseOrderMaster pm
		inner join Employee e on  pm.RequestBy = e.EmployeeId where PurchaseOrderMasterID in (
		select PurchaseOrderMasterID from PurchaseOrderMaster where MergeOrderID = @MergeId)

		update PurchaseOrderMaster set MergeOrderUser = (SELECT @Numbers)
		where MergeOrderID = @MergeId
End
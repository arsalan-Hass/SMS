
CREATE PROCEDURE [dbo].[UpdateMasterStatus]


@Status varchar(50),
@ID varchar(100),
@UserId int,
@OutputStatus varchar(50) output 


AS

BEGIN
Declare @NoOfRecord int
Declare @RecordCount int
Declare @ItemId int
Declare @ItemStatus int
Declare @MasterId int
IF (@Status = 'Approve') 
BEGIN
	
		UPDATE PurchaseOrderMaster set PurchaseOrderMaster.[Status] = (select [Values] from LookupType where [Type]  = 'PurchaseOrderStatus' and [Text] = 'Generate Order') 
		,ModifiedDate = CAST(GETDATE() as datetime)
		,ModifiedBy =  @UserId
		,ApprovedBy = @UserId
		,MergeOrderID = 'PO-'+(SELECT right('0000'+ltrim(str((count(distinct(MergeOrderID)))+1 )),5 ) from PurchaseOrderMaster)
		,MergeOrderUser = (select FirstName +' '+ LastName from Employee where EmployeeId = RequestBy)
		where PurchaseOrderMasterID = cast(@ID as int)
		update PurchaseOrderDetail set ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Pending')
		,ItemRecievedBy = @UserId
		,ItemRecievedDate = CAST(GETDATE() as datetime)
		where PurchaseOrderDetailId in (select PurchaseOrderDetailId from PurchaseOrderDetail where PurchaseOrderMasterID = cast(@ID as int) and ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Pending')) 
		
		SET @OutputStatus = @Status
	
		--RETURN @OutputStatus
END
ELSE IF (@Status = 'Generate') 
BEGIN
	
		UPDATE PurchaseOrderMaster set PurchaseOrderMaster.[Status] = (select [Values] from LookupType where [Type]  = 'PurchaseOrderStatus' and [Text] = 'Approved for Purchase') 
		,ModifiedDate = CAST(GETDATE() as datetime)
		,ModifiedBy =  @UserId
		,ApprovedBy = @UserId
		where MergeOrderID = @ID
		update PurchaseOrderDetail set ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Accepted')
		,ItemRecievedBy = @UserId
		,ItemRecievedDate = CAST(GETDATE() as datetime)
		where PurchaseOrderDetailId in (select PurchaseOrderDetailId from PurchaseOrderDetail where PurchaseOrderMasterID in (select PurchaseOrderMasterID from PurchaseOrderMaster where MergeOrderID = @ID)) and ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Pending') 
		
		SET @OutputStatus = @Status
	
		--RETURN @OutputStatus
END
ELSE IF (@Status = 'Received') 
BEGIN
	SET @NoOfRecord = 1
	SET @RecordCount  = (select count(*) as ItemsCount from PurchaseOrderDetail where PurchaseOrderMasterID in (select PurchaseOrderMasterID from PurchaseOrderMaster where MergeOrderID = @ID))
	
	WHILE @NoOfRecord <= @RecordCount
		BEGIN
			SET @MasterId = (select PurchaseOrderMasterID from (select PurchaseOrderMasterID,ROW_NUMBER() over(order by MergeOrderID) as RowNo 
							 from PurchaseOrderMaster where MergeOrderID = @ID) as MergeResult
							 where MergeResult.RowNo = @NoOfRecord)
			SET @ItemId = (select ItemId from (select ItemId,ROW_NUMBER() OVER(order by ItemId) as RowNo from PurchaseOrderDetail where PurchaseOrderMasterID in (select PurchaseOrderMasterID from PurchaseOrderMaster where MergeOrderID = @ID)) as Result where Result.RowNo = @NoOfRecord)
			
			SET @ItemStatus = (select ItemStatus from (select ItemId,ItemStatus,ROW_NUMBER() OVER(order by ItemId) as RowNo from PurchaseOrderDetail where PurchaseOrderMasterID in (select PurchaseOrderMasterID from PurchaseOrderMaster where MergeOrderID = @ID)) as Result where Result.RowNo = @NoOfRecord)
			
			IF @ItemStatus = 2
				BEGIN
				update Items set ItemInStock = (ItemInStock + (select (case when RecievedQuantity is null then ApprovedQuantity else RecievedQuantity end) as Quantity from PurchaseOrderDetail where PurchaseOrderMasterID = @MasterId and ItemId = @ItemId)) where ID = @ItemId
				END
	ELSE
		BEGIN
			SET @ItemStatus = 2
		END
		SET @NoOfRecord = @NoOfRecord + 1;
	End
	
		UPDATE PurchaseOrderMaster set PurchaseOrderMaster.[Status] = (select [Values] from LookupType where [Type]  = 'PurchaseOrderStatus' and [Text] = 'Received Order') 
		,ModifiedDate = CAST(GETDATE() as datetime)
		,ModifiedBy =  @UserId
		,ReceivedBy = @UserId
		WHERE PurchaseOrderMasterID in (select PurchaseOrderMasterID from PurchaseOrderMaster where MergeOrderID = @ID)
		update PurchaseOrderDetail set ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Received')
		,ItemRecievedBy = @UserId
		,ItemRecievedDate = CAST(GETDATE() as datetime)
		where PurchaseOrderDetailId in (select PurchaseOrderDetailId from PurchaseOrderDetail where PurchaseOrderMasterID in (select PurchaseOrderMasterID from PurchaseOrderMaster where MergeOrderID = @ID) and ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Accepted')) 
		
		SET @OutputStatus = @Status
		--RETURN @OutputStatus
END
ELSE IF (@Status = 'Payment') 
BEGIN
	UPDATE PurchaseOrderMaster set PurchaseOrderMaster.[Status] = (select [Values] from LookupType where [Type]  = 'PurchaseOrderStatus' and [Text] = 'Approved for Payment') 
	,ModifiedDate = CAST(GETDATE() as datetime)
	,ModifiedBy =  @UserId
	WHERE PurchaseOrderMasterID in (select PurchaseOrderMasterID from PurchaseOrderMaster where MergeOrderID = @ID)
	SET @OutputStatus = @Status
	--RETURN @OutputStatus
END
ELSE IF (@Status = 'PendingOrder') 
BEGIN
	UPDATE PurchaseOrderMaster set PurchaseOrderMaster.[Status] = (select [Values] from LookupType where [Type]  = 'PurchaseOrderStatus' and [Text] = 'Approval Pending') 
	,ModifiedDate = CAST(GETDATE() as datetime)
	,ModifiedBy =  @UserId
	WHERE PurchaseOrderMasterID = cast(@ID as int)

	update PurchaseOrderDetail set
		RecievedQuantity = ApprovedQuantity
		where PurchaseOrderDetailId in (select PurchaseOrderDetailId from PurchaseOrderDetail where PurchaseOrderMasterID = cast(@ID as int) and ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Pending')) 
		

	SET @OutputStatus = @Status
	--RETURN @OutputStatus
END
ELSE IF (@Status = 'Delete') 
BEGIN
	Delete from PurchaseOrderDetail
	WHERE PurchaseOrderMasterID = cast(@ID as int)
	
	Delete from PurchaseOrderMaster
	WHERE PurchaseOrderMasterID = cast(@ID as int)
	SET @OutputStatus = @Status

	--RETURN @OutputStatus
END
ElSE 
BEGIN
	UPDATE PurchaseOrderMaster set PurchaseOrderMaster.[Status] = (select [Values] from LookupType where [Type]  = 'PurchaseOrderStatus' and [Text] = 'Reject')
	,ModifiedDate = CAST(GETDATE() as datetime)
	,ModifiedBy =  @UserId
	WHERE PurchaseOrderMasterID = cast(@ID as int) 
	SET @OutputStatus = @Status
	--RETURN @OutputStatus
END
END
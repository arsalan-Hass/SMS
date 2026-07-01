CREATE PROCEDURE [dbo].[UpdateItemStatus]


@Status varchar(50),
@ID int,
@UserId int,
@ItemId int,
@OutputStatus nvarchar(50) output 
AS

BEGIN


IF (@Status = 'Accepted')
BEGIN
	UPDATE PurchaseOrderDetail set ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Accepted') 
	WHERE PurchaseOrderDetailId= @ID
	SET @OutputStatus = @Status
	--RETURN @OutputStatus
END
ELSE IF (@Status = 'Received')
BEGIN
	UPDATE PurchaseOrderDetail set ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Received') 
	,ItemRecievedDate = CAST(GETDATE() as datetime)
	,ItemRecievedBy =  @UserId
	WHERE PurchaseOrderDetailId= @ID

	UPDATE Items set ItemInStock = ItemInStock + cast((select ApprovedQuantity from PurchaseOrderDetail where ItemId = @ItemId and PurchaseOrderDetailId = @ID) as int)
	,LastReceivedDate = GETDATE() 
	where ID = @ItemId
	SET @OutputStatus = @Status
	--RETURN @OutputStatus
END
ELSE IF (@Status = 'Pending')
BEGIN
	UPDATE PurchaseOrderDetail set ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Pending') 
	WHERE PurchaseOrderDetailId= @ID
	SET @OutputStatus = @Status
	--RETURN @OutputStatus
END
ElSE 
BEGIN
	UPDATE PurchaseOrderDetail set ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Rejected')
	WHERE PurchaseOrderDetailId = @ID 
	SET @OutputStatus = @Status
	--RETURN @OutputStatus
END
END
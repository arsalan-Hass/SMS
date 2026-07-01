CREATE Procedure [dbo].[SavePurchase_Order] 
	 
	@RequestNumber varchar(50), 
	@DepartmentId int, 
	@Status int, 
	@RequestBy int,
	@VerifiedBy int,
	@ApprovedBy int,
	@CreatedBy int, 
	@CreatedDate datetime,
	@ModifiedBy int,
	@ModifiedDate datetime,
	@ItemId int,
	@Rate Decimal(18,6),
	@RequestQuantity int,
	@AcceptedQuantity int,
	@ItemStatus varchar(50),
	@ApprovedQuantity int,
	@RecievedQuantity int,
	@ActualRateByUnit Decimal(18,6),
	@ItemPayableAmount Decimal(18,6),
	@ItemRecievedBy int,
	@ItemRecievedDate datetime,
	@SupplierId int,
	@Type varchar(50),
	@OutputId INT OUTPUT



As

Begin

	IF not exists(select RequestNumber from PurchaseOrderMaster where RequestNumber = @RequestNumber)
		BEGIN
		set @Status =  (select [Values] from LookupType where Type  = 'PurchaseOrderStatus' and [Text] = 'Pending Order')
			INSERT Into [dbo].[PurchaseOrderMaster]
				(RequestNumber , DepartmentId , [Status] , RequestBy , VerifiedBy , ApprovedBy , CreatedBy , CreatedDate  ,ModifiedBy ,ModifiedDate, SupplierId )
			Values
				(@RequestNumber, @DepartmentId, @Status, @RequestBy, @VerifiedBy, @ApprovedBy, @CreatedBy, @CreatedDate,@ModifiedBy,@ModifiedDate, @SupplierId) 
				Declare @PurchaseMasterOrderID_ INT
				SELECT @PurchaseMasterOrderID_ = SCOPE_IDENTITY()
				

			---Add PurchaseOrderDetail
			set @ItemStatus =(select  [Values] from LookupType where Type  = 'ItemStatus'  and [Text] = 'Pending')
			INSERT INTO PurchaseOrderDetail
				(PurchaseOrderMasterID  , ItemId  , Rate  , RequestQuantity  , AcceptedQuantity  , ItemStatus  , ApprovedQuantity  , RecievedQuantity   ,ActualRateByUnit  ,ItemPayableAmount, ItemRecievedBy, ItemRecievedDate)
			Values
				(@PurchaseMasterOrderID_, @ItemId, @Rate, @RequestQuantity, @AcceptedQuantity, @ItemStatus, @RequestQuantity, @RecievedQuantity, @ActualRateByUnit, @ItemPayableAmount, @ItemRecievedBy, @ItemRecievedDate) 
		
		SET @OutputId = @PurchaseMasterOrderID_
		RETURN @OutputId

		END

	ELSE

		BEGIN
		Declare @ID_ varchar(20)
		Set @ID_ = (select PurchaseOrderMasterID from PurchaseOrderMaster where RequestNumber = @RequestNumber)
		Set @ItemStatus =(select  [Values] from LookupType where Type  = 'ItemStatus'  and [Text] = 'Pending')
		INSERT INTO PurchaseOrderDetail
				(PurchaseOrderMasterID  , ItemId  , Rate  , RequestQuantity  , AcceptedQuantity  , ItemStatus  , ApprovedQuantity  , RecievedQuantity   ,ActualRateByUnit  ,ItemPayableAmount, ItemRecievedBy, ItemRecievedDate)
			Values
				(@ID_, @ItemId, @Rate, @RequestQuantity, @AcceptedQuantity, @ItemStatus, @RequestQuantity, @RecievedQuantity, @ActualRateByUnit, @ItemPayableAmount, @ItemRecievedBy, @ItemRecievedDate ) 
		
		if @Type = 'Edit'
			update PurchaseOrderMaster set SupplierId = @SupplierId where PurchaseOrderMasterID = @ID_

		SET @OutputId = @ID_
		RETURN @OutputId
		END

End
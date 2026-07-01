CREATE Procedure [dbo].[SaveIssuanceItem] 
	 
	@RequestNumber varchar(50),
	@IssueBy int, 
	@IssueTo int, 
	@CreatedDate datetime,
	@ItemId int,
	@RequestQuantity int,
	@DepartmentId int,
	@UnitMeasures varchar(50),
	@Explanation nvarchar(50),
	@OutputId INT OUTPUT

As

Begin

	IF not exists(select RequestNumber from ItemIssuanceMaster where RequestNumber = @RequestNumber)
		BEGIN
			INSERT Into [dbo].[ItemIssuanceMaster]
				(RequestNumber , CreatedBy , IssueTo, DepartmentID, CreatedDate,Explanation)
			Values
				(@RequestNumber, @IssueBy, @IssueTo, @DepartmentId, @CreatedDate,@Explanation) 
				Declare @IssuanceItemMasterID_ INT
				SELECT @IssuanceItemMasterID_ = SCOPE_IDENTITY()
				

			---Add IssuanceItem
		
			INSERT INTO ItemIssuance
				(ItemIssuanceMasterId, ItemID, IssueBy, IssuedTo, Quantity, UnitMeasures,IssueDate)
			Values
				(@IssuanceItemMasterID_, @ItemId, @IssueBy, @IssueTo ,@RequestQuantity, @UnitMeasures,@CreatedDate ) 

			Update Items set ItemInStock = ItemInStock - @RequestQuantity where ID = @ItemId
		SET @OutputId = @IssuanceItemMasterID_
		RETURN @OutputId

		END

	ELSE

		BEGIN
		Declare @ID_ varchar(20)
		Set @ID_ = (select ItemIssuanceMasterId from ItemIssuanceMaster where RequestNumber = @RequestNumber)
		INSERT INTO ItemIssuance
				(ItemIssuanceMasterId, ItemID, IssueBy, IssuedTo, Quantity, UnitMeasures,IssueDate)
				Values
				(@ID_,  @ItemId, @IssueBy, @IssueTo ,@RequestQuantity, @UnitMeasures,@CreatedDate ) 

		 Update Items set ItemInStock = ItemInStock - @RequestQuantity where ID = @ItemId

		 Update ItemIssuanceMaster set Explanation = @Explanation where ItemIssuanceMasterId = @ID_

		SET @OutputId = @ID_
		RETURN @OutputId
		END

End
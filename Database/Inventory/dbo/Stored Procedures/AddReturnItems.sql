
CREATE Procedure AddReturnItems
@ItemId as int,
@DptId as int,
@ReturnBy as int,
@Quantity as int,
@IssuanceCode as int,
@UserID as int
As
Begin

Insert into IssuanceReturn (ItemId,DepartmentId,ReturnBy,ReturnQuantity,IssuanceCode, CreatedBy, CreatedDate)
values(@ItemId, @DptId, @ReturnBy, @Quantity, @IssuanceCode,@UserID, getdate())

update Items set ItemInStock = (case when ItemInStock is null then @Quantity else (ItemInStock + @Quantity) end ) where ID = @ItemId

End
CREATE Procedure UpdateReceivedQuanity
@UnitId as int,
@Quantity as varchar(50),
@UnitPrice as varchar(50),
@MergeOrderID as varchar(100)
As
Begin

		if(@UnitPrice <> '')
		Begin
			update Items set LastUpdateUnitPrice = Price , Price = @UnitPrice where ID = @UnitId
		End
		if(@Quantity <> '')
		Begin
DECLARE @ItemID INT
	   ,@RQuantity INT
	   ,@MID INT
          
      --DECLARE AND SET COUNTER.
      DECLARE @Counter INT
      SET @Counter = 1
 
      --DECLARE THE CURSOR FOR A QUERY.
      DECLARE OrderCursor_ CURSOR READ_ONLY
      FOR
     select PurchaseOrderMasterID,ItemId,RecievedQuantity from PurchaseOrderDetail where PurchaseOrderMasterID 
	 in(select PurchaseOrderMasterID from PurchaseOrderMaster where MergeOrderID = @MergeOrderID) and ItemId = @UnitId
 
      --OPEN CURSOR.
      OPEN OrderCursor_

      --FETCH THE RECORD INTO THE VARIABLES.
      FETCH NEXT FROM OrderCursor_ INTO
		@MID, @ItemID, @RQuantity
 
      --LOOP UNTIL RECORDS ARE AVAILABLE.
      WHILE @@FETCH_STATUS = 0
      BEGIN
        IF(@Counter = 1)
		   BEGIN
		   update PurchaseOrderDetail set RecievedQuantity = @Quantity where PurchaseOrderMasterID = @MID and ItemId = @ItemID
			END
		ELSE
		   BEGIN
 			update PurchaseOrderDetail set RecievedQuantity = 0 where PurchaseOrderMasterID = @MID and ItemId = @ItemID
		   END
		   
             --INCREMENT COUNTER.
             SET @Counter = @Counter + 1
 
             --FETCH THE NEXT RECORD INTO THE VARIABLES.
      FETCH NEXT FROM OrderCursor_ INTO
     @MID,@ItemID,@RQuantity
 
      END

 
      --CLOSE THE CURSOR.
      CLOSE OrderCursor_
      DEALLOCATE OrderCursor_

	  END

End

CREATE FUNCTION  [dbo].[ProductPriceCalculate] 
(
	
	 @ProductID int
)
RETURNS NVARCHAR(MAX)
AS
BEGIN


	  DECLARE @Counter INT,
	  @result decimal(18,6),
	    @TDSPMonthly decimal(18,6), @TDSPKWH decimal(18,6) ,@TDSPKVA decimal(18,6),    
		@PCFORMID     int,
		@PCFORMValue   decimal(18,6),
		@PCFORMPRICING   nvarchar(50),
		@KWHRate decimal(18,6),
		@AvgPrice decimal(18,6),
		@query NVARCHAR(MAX),
	    @pricingcol_ NVARCHAR(MAX),
		@UtilityId int,
		@CustomerTypeId int,
		@ProductCategoryTypeId int

	   select  @CustomerTypeId=p.CustomerTypeId , @UtilityId=p.UtilityId,@ProductCategoryTypeId=p.ProductCategoryTypeId from  product P where ProductId=@ProductID
	   select  @TDSPMonthly=t.PasThrMonthly, @TDSPKWH=t.PasThrPerKwh from TdspCharges t where UtilityID=@UtilityId  AND TabId=4 AND TduTypeId=@CustomerTypeId
	   set @query=(SELECT CategoryFormula from ProductCategory where ProductCategoryTypeID=@CustomerTypeId AND CategoryValue=@ProductCategoryTypeId)

		
		
		


      SET @Counter = 1
	  DECLARE pointer_ CURSOR READ_ONLY
      FOR
      SELECT 

		C.PCFormID,
        c.FieldValue,
        m.PricingColID 
	
	  FROM 
      ProductPricing C
      inner join ProductCategoryForm CM on c.PCFormID = cm.PCFormID
      inner join ProductCategoryMaster m on cm.ProductCategoryMasterID = m.ProductCPK
      where c.ProductId = @ProductID


      --OPEN CURSOR.
      OPEN pointer_
	  FETCH NEXT FROM pointer_ INTO
	  @PCFORMID     ,
	  @PCFORMValue  ,
	  @PCFORMPRICING

	  WHILE @@FETCH_STATUS = 0
	  
	  
	  BEGIN
	 --KWHEnergyCharge | IndexedEneryRate  | AdditionalEnergyRate

	 if CHARINDEX('@'+@PCFORMPRICING,@query) > 0
			BEGIN
			set @pricingcol_ ='';
			if(@PCFORMPRICING ='KWHEnergyCharge')
			BEGIN
				set @pricingcol_ ='KWHEnergyCharge_'+cast(@PCFORMValue as varchar);
			END

			if(@PCFORMPRICING ='IndexedEneryRate')
			BEGIN
				
				set @pricingcol_ ='IndexedEneryRate_'+cast(@PCFORMValue as varchar);
			END

			if(@PCFORMPRICING ='AdditionalEnergyRate')
			BEGIN
				set @pricingcol_ ='AdditionalEnergyRate_'+cast(@PCFORMValue as varchar);
			END

			if(@pricingcol_ ='')
			BEGIN
				set @pricingcol_ =@PCFORMValue;
			END

		    set @query = (SELECT REPLACE(@query,'@'+@PCFORMPRICING,@pricingcol_)); 
		    
			END
		  
	  SET @Counter = @Counter + 1
 
           
	  FETCH NEXT FROM pointer_ INTO
      
	   @PCFORMID     ,
	   @PCFORMValue  ,
	   @PCFORMPRICING   
	   
	   END    

	  CLOSE pointer_
      DEALLOCATE pointer_

	
			
	   if CHARINDEX('@TDSPMonthly',@query) > 0
			BEGIN
		    set @query = (SELECT REPLACE(@query,'@TDSPMonthly',@TDSPMonthly)); 
	  END

	   if CHARINDEX('@TDSPKWH',@query) > 0
			BEGIN
		    set @query = (SELECT REPLACE(@query,'@TDSPKWH',@TDSPKWH)); 
	  END
	    if CHARINDEX('@result=',@query) > 0
			BEGIN
		    set @query = (SELECT REPLACE(@query,'@result=','')); 
	  END
	   if CHARINDEX('SELECT',@query) > 0
			BEGIN
		    set @query = (SELECT REPLACE(@query,'SELECT','')); 
	  END
	   if CHARINDEX('@AvePrice',@query) > 0
			BEGIN
		    set @query = (SELECT REPLACE(@query,'@AvePrice','AvePrice')); 
	  END
	     -- @result decimal(18,6),
		-- set @AvgPrice= (SELECT REPLACE(@query,'@AvePrice', @Avg1 )); 
		--  exec sp_execute @AvgPrice, N'@result decimal(18,6) output', @result = @result out
		--  set @KWHRate = (select @result)

	RETURN @query

END

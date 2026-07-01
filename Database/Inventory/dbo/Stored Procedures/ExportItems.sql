

CREATE procedure [dbo].[ExportItems]
@Type varchar(50),
@Search nvarchar(max)
As
Begin
if @Type = 'Search'
	Begin
		DECLARE @QUERY NVARCHAR(MAX)
		Set @QUERY='select i.ItemName_en,i.ItemName_ur,i.ItemInStock,i.Price,i.UnitMeasures ,it.Title as ItemType,ist.Title as ItemSubType from Items i 
		inner join ItemType it on i.ItemTypeId = it.ItemTypeId
		inner join ItemSubType ist on i.ItemSubTypeId = ist.ItemSubTypeId
		@Search'
		if CHARINDEX('@Search',@QUERY) > 0
			BEGIN
			set @QUERY = (SELECT REPLACE(@QUERY,'@Search',@Search)); 
			END
		EXEC (@QUERY)
	End
Else
	Begin
		select i.ItemName_en,i.ItemName_ur,i.ItemInStock,i.Price,i.UnitMeasures ,it.Title as ItemType,ist.Title as ItemSubType from Items i 
		inner join ItemType it on i.ItemTypeId = it.ItemTypeId
		inner join ItemSubType ist on i.ItemSubTypeId = ist.ItemSubTypeId
	End
End
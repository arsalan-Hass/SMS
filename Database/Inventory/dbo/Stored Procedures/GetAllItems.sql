

CREATE PROCEDURE [dbo].[GetAllItems]

AS
BEGIN

	SELECT 
		It.ID,
		It.ItemCode,
		It.ItemName_en +' '+'('+It.ItemName_ur +')' as 'ItemName',
		It.Price,
		It.UnitMeasures,
		It.CreatedDate,
		It.CreatedBy,
		It.ModifiedBy,
		It.ModifiedDate,
		It.[Status],
		It.ItemTypeId,
		It.ItemSubTypeId,
		u.UserLoginID
			
		FROM Items It 
		inner join Users U on u.UserID = it.CreatedBy 

		where It.IsDeleted = 0
	
END
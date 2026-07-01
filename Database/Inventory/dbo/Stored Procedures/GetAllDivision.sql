  

	  
CREATE PROCEDURE [dbo].[GetAllDivision]

AS
BEGIN

	select D.DivisionId
      ,D.DivisionCode
      ,D.UnitId
      ,D.Title
      ,D.Description
      ,D.CreatedBy
      ,D.CreatedDate
      ,D.ModifiedBy
      ,D.ModifiedDate
      ,D.IsDeleted
	  ,un.Title As 'UnitName'
	  ,u.UserLoginID
	  from Division D
	  inner join Units un on D.UnitId = un.UnitId
	  inner join Users u on D.CreatedBy = u.UserID
	  where D.IsDeleted = 0
	
END
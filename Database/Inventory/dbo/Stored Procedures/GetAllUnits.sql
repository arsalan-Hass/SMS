 CREATE PROCEDURE [dbo].[GetAllUnits]

AS
BEGIN

	SELECT 
		un.[UnitId]
      ,un.[UnitCode]
      ,un.[Title]
      ,un.[Description]
      ,un.[CreatedBy]
      ,un.[CreatedDate]
      ,un.[ModifiedBy]
      ,un.[ModifiedDate]
      ,un.[IsDeleted]
	  ,U.UserLoginID

		FROM Units un 
		inner join Users U on u.UserID = un.CreatedBy 

		where un.IsDeleted = 0
	
END
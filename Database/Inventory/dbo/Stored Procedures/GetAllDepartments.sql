 Create PROCEDURE [dbo].[GetAllDepartments]

AS
BEGIN

	SELECT 
		D.[DepartmentId]
      ,D.[DepartmentCode]
      ,D.[Title]
      ,D.[Description]
      ,D.[CreatedBy]
      ,D.[CreatedDate]
      ,D.[ModifiedBy]
      ,D.[ModifiedDate]
      ,D.[IsDeleted]
	  ,U.UserLoginID

		FROM [Department] D 
		inner join Users U on u.UserID = D.CreatedBy 

		where D.IsDeleted = 0
	
END
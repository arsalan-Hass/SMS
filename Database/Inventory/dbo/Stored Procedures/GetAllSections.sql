

CREATE PROCEDURE [dbo].[GetAllSections]

AS
BEGIN

	SELECT 
		s.SectionId
      ,s.SectionCode
      ,s.DepartmentId
      ,s.Title
      ,s.Description
      ,s.CreatedBy
      ,s.CreatedDate
      ,s.ModifiedBy
      ,s.ModifiedDate
      ,s.IsDeleted
	  ,U.UserLoginID
	  ,D.Title As 'DepartName'
			
		FROM Section s
		inner join Department D on D.DepartmentId = s.DepartmentId 
		inner join Users U on u.UserID = s.CreatedBy 

		where s.IsDeleted = 0
	
END
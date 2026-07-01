CREATE Procedure [dbo].[GetAllJobTitle]
AS 
 Begin
SELECT jt.[JobTitleId]
      ,jt.[DepartmentId]
      ,jt.[JobCode]
      ,jt.[Title]
      ,jt.[Description]
      ,jt.[CreatedBy]
      ,jt.[CreatedDate]
      ,jt.[ModifiedBy]
      ,jt.[ModifiedDate]
	  ,jt.[IsDeleted]
	  ,dep.Title as 'DepartName'
	  ,u.UserLoginID
  FROM [JobTitle] jt
  inner join Users u on jt.CreatedBy = u.UserID
  inner join Department dep on jt.DepartmentId = dep.DepartmentId

  where jt.IsDeleted = 0 
  End
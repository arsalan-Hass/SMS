
CREATE Procedure [dbo].[GetAllEmployees]
As
Begin

select
         e.EmployeeId
        ,e.EmployeeCode
        ,e.FirstName + ' ' + e.LastName AS 'Name'
        ,un.Title +' '+'->'+' '+ div.Title AS 'Location'
        ,Dep.Title As 'Department'
        ,u.UserLoginID
        ,e.CreatedDate
		,e.[Email]
      ,e.NIC
      ,e.Phone
      ,e.Mobile
      ,e.[Address]
      ,e.UnitId
      ,e.DivisionId
      ,e.DepartmentId
      ,e.CreatedBy
      ,e.ModifiedBy
      ,e.ModifiedDate
      ,e.IsDeleted
      ,e.JobTitleId

        from Employee e

        inner join Units un on e.UnitId = un.UnitId
        inner join Division div on e.DivisionId =  div.DivisionId
        inner join Department Dep on e.DepartmentId  = Dep.DepartmentId 
        inner join Users u on u.UserID  = e.CreatedBy

		where e.IsDeleted = 0
End
CREATE procedure [dbo].[GetRefrenceByEmployee]
@EmpId int
As
Begin
select 
e.EmployeeId,
e.FirstName +' '+ e.LastName as 'EmployeeName',
u.UnitId,
u.Title As 'UnitTitle',
d.DivisionId,
d.Title As 'DivisionTitle',
de.DepartmentId,
de.Title As 'DepartTitle',
j.JobTitleId,
j.Title As 'JobTitle'
from employee e
left join Units u on e.UnitId = u.UnitId
left join Division d on e.DivisionId= d.DivisionId
left join Department de on e.DepartmentId= de.DepartmentId
left join JobTitle j on e.JobTitleId= j.JobTitleId
where e.EmployeeId = @EmpId
End
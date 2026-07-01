
CREATE procedure [dbo].[ReportEmployeer]
@Type varchar(50),
@Search nvarchar(max)
As
Begin
if @Type = 'Search'
	Begin
		DECLARE @QUERY NVARCHAR(MAX)
		Set @QUERY='select 
					e.EmployeeCode, 
					e.FirstName +'' ''+ e.LastName as EmployeeName , 
					dep.Title as Department,
					j.Title as Job,
					e.NIC as NIC,
					e.Phone,
					e.Mobile
					
					from Employee e
					inner join Units u on e.UnitId = u.UnitId
					inner join JobTitle j on e.JobTitleId = j.JobTitleId
					inner join Department dep on e.DepartmentId = dep.DepartmentId
					@Search'
		if CHARINDEX('@Search',@QUERY) > 0
			BEGIN
			set @QUERY = (SELECT REPLACE(@QUERY,'@Search',@Search)); 
			END
		EXEC (@QUERY)
	End
Else
	Begin
		select 
				e.EmployeeCode, 
				e.FirstName +' '+ e.LastName as EmployeeName , 
				dep.Title as Department,
				j.Title as Job,
				e.NIC as NIC,
				e.Phone,
				e.Mobile
				
				from Employee e
				inner join Units u on e.UnitId = u.UnitId
				inner join JobTitle j on e.JobTitleId = j.JobTitleId
				inner join Department dep on e.DepartmentId = dep.DepartmentId
	End
End
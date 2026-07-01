CREATE PROCEDURE [dbo].[GetAllItemIssuanceMaster]
@Search nvarchar(max)
AS
BEGIN
DECLARE @QUERY NVARCHAR(MAX)
		Set @QUERY='select 
			IM.ItemIssuanceMasterId,
			IM.RequestNumber,
			u.FirstName +'' ''+u.LastName as ''IssuedBy'',
			emp.FirstName +'' ''+ emp.LastName as ''IssuedTo'',
			d.Title as Department,
			IM.Explanation,
			IM.CreatedDate
			from ItemIssuanceMaster IM 
			inner join Users u on IM.CreatedBy = u.UserID
			inner join Employee emp on IM.IssueTo = emp.EmployeeId
			left join Department d on IM.DepartmentID = d.DepartmentId
			@Search
			order by IM.CreatedDate desc'
 if CHARINDEX('@Search',@QUERY) > 0
			BEGIN
			set @QUERY = (SELECT REPLACE(@QUERY,'@Search',@Search)); 
			END
		Exec (@QUERY)
 END
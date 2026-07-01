
CREATE procedure [dbo].IssuanceReport
@Type varchar(50),
@Search nvarchar(max)
As
Begin
if @Type = 'Search'
	Begin
		DECLARE @QUERY NVARCHAR(MAX)
		Set @QUERY='select 
					i.ItemName_en,
					i.ItemName_ur,
					ii.Quantity,
					e.FirstName +'' ''+ e.LastName as IssuedTo,
					u.FirstName +'' ''+ u.LastName as IssuedBy,
					cast(ii.IssueDate as date) as IssuedDate
					 from ItemIssuance ii
					inner join Items i on ii.ItemID = i.ID
					inner join Employee e on ii.IssuedTo = e.EmployeeId
					inner join Users u on ii.IssueBy = u.UserID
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
			i.ItemName_en,
			i.ItemName_ur,
			ii.Quantity,
			e.FirstName +' '+ e.LastName as IssuedTo,
			u.FirstName +' '+ u.LastName as IssuedBy,
			cast(ii.IssueDate as date) as IssuedDate
			 from ItemIssuance ii
			inner join Items i on ii.ItemID = i.ID
			inner join Employee e on ii.IssuedTo = e.EmployeeId
			inner join Users u on ii.IssueBy = u.UserID
	End
End
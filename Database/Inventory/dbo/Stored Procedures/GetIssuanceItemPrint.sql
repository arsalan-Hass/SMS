CREATE Procedure GetIssuanceItemPrint --1
@IssuanceID as int
As
Begin
		select 
			ii.ItemIssuanceID,
			ii.ItemIssuanceMasterId,
			i.ItemName_en as 'ItemEng',
			i.ItemName_ur as 'ItemUrdu',
			i.Price,
			ii.Quantity,
			e.FirstName +' '+ e.LastName as 'IssuedTo',
			u.FirstName +' '+ u.LastName as 'IssuedBy',
			ii.IssueDate,
			im.RequestNumber,
			d.Title as 'Department',
			(i.Price * ii.Quantity) as 'Item Total',
			(select sum(it.Price * isu.Quantity) from ItemIssuance isu
			inner join Items it on isu.ItemID = it.ID
			where isu.ItemIssuanceMasterId = @IssuanceID
			group by isu.ItemIssuanceMasterId) as IssuanceTotal

		from ItemIssuance ii

			inner join Items i on ii.ItemID = i.ID
			left join Employee e on ii.IssuedTo = e.EmployeeId
			left join Users u on ii.IssueBy = u.UserID
			left join ItemIssuanceMaster im on ii.ItemIssuanceMasterId = im.ItemIssuanceMasterId
			left join Department d on im.DepartmentID = d.DepartmentId
			where ii.ItemIssuanceMasterId = @IssuanceID
			group by ii.ItemIssuanceMasterId,i.ItemName_en,i.ItemName_ur,i.Price,ii.Quantity,e.FirstName,e.LastName,u.FirstName,u.LastName,ii.IssueDate,im.RequestNumber,d.Title,ii.ItemIssuanceID

End
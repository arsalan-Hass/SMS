CREATE procedure [dbo].[GetAllIssuanceItem]
AS
BEGIN
select
II.ItemIssuanceID,
II.Quantity,
II.ItemID,
II.IssuedTo,
II.IssueDate,
II.IssueBy,
II.ItemIssuanceMasterId,
II.UnitMeasures,
u.UserLoginID,
i.ItemName_en +' '+ '(' + i.ItemName_ur + ')' +  ' '+ '-'+ i.ItemCode As 'ItemName',
it.Title as 'ItemType',
ist.Title as 'ItemSubType',
e.FirstName +' '+ e.LastName AS 'EmployeeName',
e.EmployeeId
from ItemIssuance II
left join Items I on II.ItemID = I.ID
left join Users U on II.IssueBy = u.UserID
left join Employee E on II.IssuedTo = E.EmployeeId
left join ItemType it on i.ItemTypeId = it.ItemTypeId
left join ItemSubType ist on i.ItemSubTypeId = ist.ItemSubTypeId 
END
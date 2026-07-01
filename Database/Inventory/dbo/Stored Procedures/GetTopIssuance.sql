CREATE Procedure [dbo].[GetTopIssuance] 
As
Begin
select * from (

select top 5 im.RequestNumber,ii.ItemIssuanceMasterId,ii.ItemIssuanceID, ii.IssueDate, i.ItemName_en, i.ItemName_ur,i.Price,ii.Quantity, (i.Price*ii.Quantity) As Amount,d.Title as Department from ItemIssuance ii
inner join ItemIssuanceMaster im on ii.ItemIssuanceMasterId = im.ItemIssuanceMasterId
inner join Items i on ii.ItemID = i.ID
left join Department d on im.DepartmentID = d.DepartmentId
where cast(ii.IssueDate as date) <> cast(GETDATE() as date)
order by ii.IssueDate desc 

) as Result
order by Result.Amount desc
End
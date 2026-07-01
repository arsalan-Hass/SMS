CREATE Procedure [dbo].[GetTotalItems]
As
Begin
select distinct ItemName_en , ItemName_ur, Price from Items
End
CREATE Procedure [dbo].[GetNoOfItems]
As
Begin
select ItemName_en +' '+ItemName_ur as 'ItemName', Price from Items
End
CREATE Procedure GetTotalAmountOfItems 
As
Begin
select sum(Price * ItemInStock) as TotalAmount from items where Status = 'Active'
End
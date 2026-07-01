CREATE procedure [dbo].[GetOrderDatailForPrint] --2043, 'ApprovePurchase'
@OrderID varchar(100),
@Type varchar(50)
AS
BEGIN
declare @ItemStatus as varchar(50)
declare @OrderStatus as varchar(50)


IF @Type= 'PendingOrders'
begin
	set @ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Pending ') 
	set @OrderStatus = (select [Values] from LookupType where [Type]  = 'PurchaseOrderStatus' and [Text] = 'Pending Order') 

	select 
        POM.PurchaseOrderMasterID,
        POD.Rate * case when POD.ApprovedQuantity is null then POD.RequestQuantity else POD.ApprovedQuantity end as 'TotalAmountItems',
        POM.RequestNumber,
        emp.FirstName +' '+ emp.LastName  as 'Requestby',
        cast (POM.CreatedDate as date) as 'OrderDate',
        u.FirstName +' '+u.LastName as 'OrderBy',
        POD.RequestQuantity,
        i.ItemName_en +' '+ '('+ i.ItemName_ur + ')' as 'Items',
        i.Price,
        POD.ApprovedQuantity,
        POD.Rate,
        POD.ItemRecievedBy,
        POD.ItemRecievedDate,
		ur.FirstName +' '+ur.LastName as 'Approvedby',
		us.FirstName +' '+us.LastName as 'ReceivedBy',
		ur.FirstName +' '+ ur.LastName as UserName,
		POD.RecievedQuantity,
		
        (select sum(pd.Rate * case when pd.ApprovedQuantity is null then pd.RequestQuantity else pd.ApprovedQuantity end) from PurchaseOrderMaster pm 
        inner join PurchaseOrderDetail pd on pd.PurchaseOrderMasterID = pm.PurchaseOrderMasterID
        where pm.PurchaseOrderMasterID = cast(@OrderID as int) and (pd.ItemStatus = @ItemStatus)
        group by pm.PurchaseOrderMasterID) as 'OrderTotal'
        
        from PurchaseOrderMaster POM
        inner join PurchaseOrderDetail POD on POM.PurchaseOrderMasterID = POD.PurchaseOrderMasterID
        inner join Users u  on u.UserID = POM.CreatedBy 
		left join Users ur  on ur.UserID = POM.ApprovedBy 
		left join Users us  on us.UserID = POM.ReceivedBy
        inner join Items i on i.ID = POD.ItemId
		inner join Employee emp on emp.EmployeeId = POM.RequestBy
        
        where POM.PurchaseOrderMasterID = cast(@OrderID as int) and (POD.ItemStatus = @ItemStatus or POD.ItemStatus = 2 or POD.ItemStatus = 4) and POM.[Status] = @OrderStatus


	END
ELSE IF @Type= 'PendingApproval'
begin
	set @ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Pending ') 
	set @OrderStatus = (select [Values] from LookupType where [Type]  = 'PurchaseOrderStatus' and [Text] = 'Approval Pending') 

		select 
        POM.PurchaseOrderMasterID,
        i.Price * case when POD.ApprovedQuantity is null then POD.RequestQuantity else POD.ApprovedQuantity end as 'TotalAmountItems',
        POM.RequestNumber,
        emp.FirstName +' '+ emp.LastName  as 'Requestby',
        cast (POM.CreatedDate as date) as 'OrderDate',
        u.FirstName +' '+ u.LastName as 'OrderBy',
        POD.RequestQuantity,
        i.ItemName_en +' '+ '('+ i.ItemName_ur + ')' as 'Items',
       
        POD.ApprovedQuantity,
        i.Price as 'Rate',
        POD.ItemRecievedBy,
        POD.ItemRecievedDate,
		ur.UserLoginID as 'Approvedby',
		us.UserLoginID as 'ReceivedBy',
		ur.FirstName +' '+ ur.LastName as UserName,
		case when POD.RecievedQuantity is null then POD.ApprovedQuantity else POD.RecievedQuantity end as 'RecievedQuantity',
		
        (select sum(pd.Rate * case when pd.ApprovedQuantity is null then pd.RequestQuantity else pd.ApprovedQuantity end) from PurchaseOrderMaster pm 
        inner join PurchaseOrderDetail pd on pd.PurchaseOrderMasterID = pm.PurchaseOrderMasterID
        where pm.PurchaseOrderMasterID = cast(@OrderID as int) and (pd.ItemStatus  = @ItemStatus or pd.ItemStatus  = 2)
        group by pm.PurchaseOrderMasterID) as 'OrderTotal'
        
        from PurchaseOrderMaster POM
        inner join PurchaseOrderDetail POD on POM.PurchaseOrderMasterID = POD.PurchaseOrderMasterID
        inner join Users u  on u.UserID = POM.CreatedBy 
		left join Users ur  on ur.UserID = POM.ApprovedBy 
		left join Users us  on us.UserID = POM.ReceivedBy
        inner join Items i on i.ID = POD.ItemId
		inner join Employee emp on emp.EmployeeId = POM.RequestBy
        
        where POM.PurchaseOrderMasterID = cast(@OrderID as int) and (POD.ItemStatus = @ItemStatus or POD.ItemStatus = 2 or POD.ItemStatus = 4) and POM.[Status] = @OrderStatus

	END
	ELSE IF @Type= 'Generate'
begin
set @ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Accepted') 
set @OrderStatus = (select [Values] from LookupType where [Type]  = 'PurchaseOrderStatus' and [Text] = 'Generate Order')

select
			POM.MergeOrderID as 'RequestNumber',
			cast(POM.ModifiedDate as date) as 'OrderDate',
			--e.FirstName +' '+ e.LastName as Name,
			POM.MergeOrderUser as 'RequestBy',
			u.FirstName +' '+ u.LastName as 'ApprovedBy',
			sum(POD.Rate *  (case when POD.ApprovedQuantity is null then POD.RequestQuantity else POD.ApprovedQuantity end)) as 'TotalAmountItems',
			sum((case when POD.ApprovedQuantity is null then POD.RequestQuantity else POD.ApprovedQuantity end)) as 'ApprovedQuantity',
			s.CompanyName as 'Supplier',
			i.ItemName_en +'('+ i.ItemName_ur +')' as 'Items',
			i.Price as 'Rate',
			i.ID as 'ItemId',
			u.FirstName +' '+ u.LastName as 'Approvedby',
			us.FirstName +' '+ us.LastName as 'ReceivedBy',
			(select sum(Quantity) from 
					(select sum(pd.Rate * case when pd.RecievedQuantity is null then pd.ApprovedQuantity else pd.RecievedQuantity end) as 'Quantity' from PurchaseOrderMaster pm 
					inner join PurchaseOrderDetail pd on pd.PurchaseOrderMasterID = pm.PurchaseOrderMasterID
					where pm.PurchaseOrderMasterID in (select PurchaseOrderMasterID from PurchaseOrderMaster where MergeOrderID = @OrderID) and (pd.ItemStatus  = @ItemStatus or pd.ItemStatus  = 1)
					group by pm.PurchaseOrderMasterID) as Result) as 'OrderTotal'
			from PurchaseOrderMaster POM 

			inner join PurchaseOrderDetail POD on POD.PurchaseOrderMasterID = POM.PurchaseOrderMasterID
			inner join Employee e on  POM.RequestBy = e.EmployeeId
			left join Supplier s on POM.SupplierId = s.ID
			left join Users u on POM.ApprovedBy = u.UserID
			left join Items i on POD.ItemId = i.ID
			left join Users us  on us.UserID = POM.ReceivedBy

			where POM.[Status] = @OrderStatus and POM.MergeOrderID = @OrderID
			group by POM.MergeOrderID, POM.ModifiedDate,s.CompanyName,POM.MergeOrderUser,u.FirstName,u.LastName,i.ItemName_en,i.ItemName_ur,us.FirstName,us.LastName,i.ID,i.Price


	END
ELSE IF @Type = 'ApprovePurchase'
begin
	set @ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Accepted  ') 
	set @OrderStatus = (select [Values] from LookupType where [Type]  = 'PurchaseOrderStatus' and [Text] = 'Approved for Purchase')

		select 
        POM.PurchaseOrderMasterID,
        POD.Rate * case when POD.RecievedQuantity is null then POD.ApprovedQuantity else POD.RecievedQuantity end as 'TotalAmountItems',
        POM.RequestNumber,
        emp.FirstName +' '+ emp.LastName  as 'Requestby',
        cast (POM.CreatedDate as date) as 'OrderDate',
        u.FirstName +' '+ u.LastName as 'OrderBy',
        POD.RequestQuantity,
        i.ItemName_en +' '+ '('+ i.ItemName_ur + ')' as 'Items',
      
        POD.ApprovedQuantity,
        POD.Rate,
        POD.ItemRecievedBy,
        POD.ItemRecievedDate,
		ur.UserLoginID as 'Approvedby',
		us.UserLoginID as 'ReceivedBy',
		ur.FirstName +' '+ ur.LastName as UserName,
		case when POD.RecievedQuantity is null then POD.ApprovedQuantity else POD.RecievedQuantity end as 'RecievedQuantity',
		
        (select sum(pd.Rate * case when pd.RecievedQuantity is null then pd.ApprovedQuantity else pd.RecievedQuantity end) from PurchaseOrderMaster pm 
        inner join PurchaseOrderDetail pd on pd.PurchaseOrderMasterID = pm.PurchaseOrderMasterID
        where pm.PurchaseOrderMasterID = cast(@OrderID as int) and (pd.ItemStatus  = @ItemStatus or pd.ItemStatus  = 4)
        group by pm.PurchaseOrderMasterID) as 'OrderTotal'
        
        from PurchaseOrderMaster POM
        inner join PurchaseOrderDetail POD on POM.PurchaseOrderMasterID = POD.PurchaseOrderMasterID
        inner join Users u  on u.UserID = POM.CreatedBy 
		left join Users ur  on ur.UserID = POM.ApprovedBy 
		left join Users us  on us.UserID = POM.ReceivedBy
        inner join Items i on i.ID = POD.ItemId
		inner join Employee emp on emp.EmployeeId = POM.RequestBy
        
        where POM.PurchaseOrderMasterID = cast(@OrderID as int) and (POD.ItemStatus = @ItemStatus or POD.ItemStatus = 2 or POD.ItemStatus = 4) and POM.[Status] = @OrderStatus


end
ELSE IF @Type = 'Payment'
begin
	set @ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Received  ') 
	set @OrderStatus = (select [Values] from LookupType where [Type]  = 'PurchaseOrderStatus' and [Text] = 'Approved for Payment')

	select 
        POM.PurchaseOrderMasterID,
        POD.Rate * case when POD.RecievedQuantity is null then POD.ApprovedQuantity else POD.RecievedQuantity end as 'TotalAmountItems',
        POM.RequestNumber,
        emp.FirstName +' '+ emp.LastName  as 'Requestby',
        cast (POM.CreatedDate as date) as 'OrderDate',
        u.FirstName +' '+ u.LastName as 'OrderBy',
        POD.RequestQuantity,
        i.ItemName_en +' '+ '('+ i.ItemName_ur + ')' as 'Items',
       
        POD.ApprovedQuantity,
        POD.Rate,
        POD.ItemRecievedBy,
        POD.ItemRecievedDate,
		ur.FirstName +' '+ ur.LastName as 'Approvedby',
		us.FirstName +' '+ us.LastName as 'ReceivedBy',
		ur.FirstName +' '+ ur.LastName as UserName,
		case when POD.RecievedQuantity is null then POD.ApprovedQuantity else POD.RecievedQuantity end as 'RecievedQuantity',
		
        (select sum(pd.Rate * case when pd.RecievedQuantity is null then pd.ApprovedQuantity else pd.RecievedQuantity end) from PurchaseOrderMaster pm 
        inner join PurchaseOrderDetail pd on pd.PurchaseOrderMasterID = pm.PurchaseOrderMasterID
        where pm.PurchaseOrderMasterID = cast(@OrderID as int) and pd.ItemStatus = @ItemStatus
        group by pm.PurchaseOrderMasterID) as 'OrderTotal'
        
        from PurchaseOrderMaster POM
        inner join PurchaseOrderDetail POD on POM.PurchaseOrderMasterID = POD.PurchaseOrderMasterID
        inner join Users u  on u.UserID = POM.CreatedBy 
		inner join Users ur  on ur.UserID = POM.ApprovedBy 
		inner join Users us  on us.UserID = POM.ReceivedBy
        inner join Items i on i.ID = POD.ItemId
		inner join Employee emp on emp.EmployeeId = POM.RequestBy
        
        where POM.PurchaseOrderMasterID = cast(@OrderID as int) and POD.ItemStatus = @ItemStatus and POM.[Status] = @OrderStatus
end
ELSE
begin
	set @ItemStatus = (select [Values] from LookupType where [Type]  = 'ItemStatus' and [Text] = 'Received ') 
	set @OrderStatus = (select [Values] from LookupType where [Type]  = 'PurchaseOrderStatus' and [Text] = 'Received Order') 

	select 
        POM.PurchaseOrderMasterID,
        POD.Rate * case when POD.RecievedQuantity is null then POD.ApprovedQuantity else POD.RecievedQuantity end as 'TotalAmountItems',
        POM.RequestNumber,
        emp.FirstName +' '+ emp.LastName  as 'Requestby',
        cast (POM.CreatedDate as date) as 'OrderDate',
        u.FirstName +' '+ u.LastName as 'OrderBy',
        POD.RequestQuantity,
        i.ItemName_en +' '+ '('+ i.ItemName_ur + ')' as 'Items',
      
        POD.ApprovedQuantity,
        POD.Rate,
        POD.ItemRecievedBy,
        POD.ItemRecievedDate,
		ur.FirstName +' '+ ur.LastName as 'Approvedby',
		us.FirstName +' '+ us.LastName as 'ReceivedBy',
		ur.FirstName +' '+ ur.LastName as UserName,
		case when POD.RecievedQuantity is null then POD.ApprovedQuantity else POD.RecievedQuantity end as 'RecievedQuantity',
		
        (select sum(pd.Rate * case when pd.RecievedQuantity is null then pd.ApprovedQuantity else pd.RecievedQuantity end) from PurchaseOrderMaster pm 
        inner join PurchaseOrderDetail pd on pd.PurchaseOrderMasterID = pm.PurchaseOrderMasterID
        where pm.PurchaseOrderMasterID = cast(@OrderID as int) and (pd.ItemStatus  = @ItemStatus)
        group by pm.PurchaseOrderMasterID) as 'OrderTotal'
        
        from PurchaseOrderMaster POM
        inner join PurchaseOrderDetail POD on POM.PurchaseOrderMasterID = POD.PurchaseOrderMasterID
        inner join Users u  on u.UserID = POM.CreatedBy 
		left join Users ur  on ur.UserID = POM.ApprovedBy 
		left join Users us  on us.UserID = POM.ReceivedBy
        inner join Items i on i.ID = POD.ItemId
		inner join Employee emp on emp.EmployeeId = POM.RequestBy
        
        where POM.PurchaseOrderMasterID = cast(@OrderID as int) and (POD.ItemStatus = @ItemStatus) and POM.[Status] = @OrderStatus

end
END
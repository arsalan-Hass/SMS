CREATE PROCEDURE [dbo].[GetAllItemSubType]

AS
BEGIN

	select ist.ItemSubTypeId
      ,ist.ItemSubTypeCode	
      ,ist.ItemTypeId
      ,ist.Title
      ,ist.Description
      ,ist.CreatedBy
      ,ist.CreatedDate
      ,ist.ModifiedBy
      ,ist.ModifiedDate
      ,ist.IsDeleted
	  ,it.Title As 'ItemTypeName'
	  ,u.UserLoginID
	  from ItemSubType ist 
	  inner join ItemType it on ist.ItemTypeId = it.ItemTypeId
	  inner join Users u on ist.CreatedBy = u.UserID
	  where ist.IsDeleted = 0
	
END
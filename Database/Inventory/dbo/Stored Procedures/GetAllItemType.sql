 CREATE PROCEDURE [dbo].[GetAllItemType]

AS
BEGIN

	SELECT 
		IT.ItemTypeId
      ,IT.ItemTypeCode
      ,IT.[Title]
      ,IT.[Description]
      ,IT.[CreatedBy]
      ,IT.[CreatedDate]
      ,IT.[ModifiedBy]
      ,IT.[ModifiedDate]
      ,IT.[IsDeleted]
	  ,U.UserLoginID

		FROM ItemType IT 
		inner join Users U on u.UserID = IT.CreatedBy 

		where IT.IsDeleted = 0
	
END
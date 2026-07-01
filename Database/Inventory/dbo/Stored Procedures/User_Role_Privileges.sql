




CREATE PROCEDURE [dbo].[User_Role_Privileges]
(
@Type			AS	VARCHAR(10),
@ReferenceID	AS INT,
@Event			AS VARCHAR(10)
)
AS
BEGIN

	IF (@Event = 'UPDATE')
		BEGIN
		SELECT 
		M.MenuTitle,
		MD.DetailID,
		MD.Title,
		MD.MenuRef,
		MD.MenuType	,
	    P.ViewPermission, 
		P.WritePermission, 
		P.DeletePermission,
		M.UMenuTitle,
		MD.UTitle

	from  MenuDetail MD
		
	INNER JOIN Menu M
    ON MD.MenuID = M.MenuID
	LEFT JOIN Privileges P ON MD.DETAILID = P.DetailID

	WHERE P.Type = @Type AND P.ReferenceID = @ReferenceID
	ORDER BY M.SortOrder, MD.SortOrder
		END
	ELSE
		BEGIN		
	   SELECT 
		M.MenuTitle,
		MD.DetailID,
		MD.Title,
		MD.MenuRef,
		MD.MenuType,
		M.UMenuTitle,
		MD.UTitle,
	    CAST(0 AS BIT) ViewPermission, 
		CAST(0 AS BIT) WritePermission, 
		CAST(0 AS BIT) DeletePermission

	from  MenuDetail MD
		
	INNER JOIN Menu M
    ON MD.MenuID = M.MenuID
	
	ORDER BY M.SortOrder, MD.SortOrder
		END

END
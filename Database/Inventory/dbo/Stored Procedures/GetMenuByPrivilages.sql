
--EXEC GetMenuByPrivilages 'User', 8
CREATE PROCEDURE [dbo].[GetMenuByPrivilages] 
(
@Type		AS VARCHAR(10),
@Reference	AS INT
)
AS
BEGIN

	SELECT 
		M.MenuTitle,
		MD.DetailID,
		MD.Title,
		F.TargetLink, 
		M.SortOrder MSort,
		MD.SortOrder MDSort,
		P.ViewPermission,
		P.WritePermission,
		P.DeletePermission,
		MD.MenuRef,
		MD.MenuType,
		MD.UTitle,
		M.UMenuTitle
			
	FROM Privileges P
	INNER JOIN MenuDetail MD
		ON P.DetailID = MD.DetailID
	INNER JOIN Menu M
		ON MD.MenuID = M.MenuID
	INNER JOIN Forms F
		ON MD.FormID = F.FormID and F.[Status] = 'Active'
	WHERE P.[Type] = @Type AND P.ReferenceID = @Reference 
		AND P.ViewPermission = 1
		ORDER BY MSort, MD.SortOrder

END
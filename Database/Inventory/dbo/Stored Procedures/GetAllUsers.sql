
--EXEC GetMenuByPrivilages 'User', 8
CREATE PROCEDURE [dbo].[GetAllUsers]

AS
BEGIN

	SELECT 
		U.FirstName +' ' + LastName As Fullname,
		U.Email,
		U.UserLoginID,
		U.IsLocked,
		U.Status,
		R.RoleName,
		U.UserID,
		U.lastLogin,
		'' as LastLoginString,
		Case when U.IsMaster is null OR U.IsMaster = '' then 0 else U.IsMaster End as IsMaster
			
	FROM Users U 
	INNER JOIN Roles R on U.RoleID = R.RoleID
	where U.isDeleted!='1'  order by FirstName

END
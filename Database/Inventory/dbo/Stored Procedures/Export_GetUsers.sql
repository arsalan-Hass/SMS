
--EXEC GetMenuByPrivilages 'User', 8
CREATE PROCEDURE [dbo].[Export_GetUsers] 
@Userslist XML null,
@Type_ varchar(50),
@Filter nvarchar(max)
AS
BEGIN
DECLARE @QUERY NVARCHAR(MAX)
IF(@Type_ ='ALL')
BEGIN
set @QUERY = 'SELECT 
		U.FirstName +'' '' + LastName As Fullname,
		U.Email,
		U.UserLoginID,
		CASE WHEN U.IsLocked = 1 THEN ''Yes'' WHEN U.IsLocked = 0 THEN ''No'' END as IsLocked,
		U.Status,
		R.RoleName,
		U.UserID,
		U.lastLogin
			
	FROM Users U 
	INNER JOIN Roles R on U.RoleID = R.RoleID
	@Filter'
	if CHARINDEX('@Filter',@QUERY) > 0
 BEGIN
 set @QUERY = (SELECT REPLACE(@QUERY,'@Filter',@Filter)); 
 END
 EXECUTE sp_executesql @QUERY
END
ELSE
BEGIN

SELECT 
		U.FirstName +' ' + LastName As Fullname,
		U.Email,
		U.UserLoginID,
		CASE WHEN U.IsLocked = 1 THEN 'Yes' WHEN U.IsLocked = 0 THEN 'No' END as IsLocked,
		U.Status,
		R.RoleName,
		U.UserID,
		U.lastLogin
			
	FROM Users U 
	INNER JOIN Roles R on U.RoleID = R.RoleID
	where U.isDeleted!='1' AND 
	U.UserID
	 IN
	 (	 SELECT 
		 xmlVals.rowvals.query('Id').value('.','INT') --USERID
		 FROM 
		 @Userslist.nodes('/NewDataSet/Table1') as xmlVals(rowvals)
	  
	  )

END



END

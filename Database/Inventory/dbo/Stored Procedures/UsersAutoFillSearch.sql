CREATE PROCEDURE [dbo].[UsersAutoFillSearch]
@Search NVARCHAR(max)
AS
BEGIN
DECLARE @QUERY NVARCHAR(MAX)
SET @QUERY = 'select [UserID]
      ,Concat([FirstName],'' '',[LastName]) as Name
      ,[Email]
	  ,UserLoginID
      ,U.Status
      
   
	  	FROM Users U 
	INNER JOIN Roles R on U.RoleID = R.RoleID
	@Search '
	if CHARINDEX('@Search',@QUERY) > 0
 BEGIN
 set @QUERY = (SELECT REPLACE(@QUERY,'@Search',@Search)); 
 END
 select [UserID]
      ,Concat([FirstName],' ',[LastName]) as Name
      ,[Email]
	  ,UserLoginID
      ,U.Status
      
   
	  	FROM Users U 
	INNER JOIN Roles R on U.RoleID = R.RoleID
	END

CREATE PROCEDURE [dbo].[GetActivities] 
@Filter NVARCHAR(MAX)
AS
DECLARE @QUERY NVARCHAR(MAX)
BEGIN
SET @QUERY = 'SELECT   AL.[ActivityId]
			,AL.[Description]
			,AL.[Section]
			,AL.[Page]
			,U.FirstName +'' ''+ U.LastName AS [User]
			,U.UserID
			,CAST(AL.[Timestamp] AS datetime) AS [Timestamp]
			FROM ActivityLog AL 
			INNER JOIN
			Users U
			ON 
			AL.[User] = U.UserID @Filter'

	 if CHARINDEX('@Filter',@QUERY) > 0
 BEGIN
 SET @QUERY = (SELECT REPLACE(@QUERY,'@Filter',@Filter)); 
 END
 EXECUTE sp_executesql @QUERY
END

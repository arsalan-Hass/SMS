
-- =============================================
CREATE PROCEDURE [dbo].[GetFilterDataActivity]
	-- Add the parameters for the stored procedure here
	
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT DISTINCT 
	 AL.[Description]
	,AL.[Section]
	,AL.[Page]
	,U.[FirstName] +' '+ U.[LastName] AS [User]
	,U.UserID
	
	 FROM [ActivityLog]  AL
	 INNER JOIN 
	 [Users] U
	 ON AL.[User] = U.UserID
	 
	 GROUP BY AL.[Description],AL.[Section],AL.[Page],U.[FirstName], U.[LastName] ,U.[UserID]
END

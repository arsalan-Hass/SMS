
--EXEC GetMenuByPrivilages 'User', 8
CREATE PROCEDURE [dbo].[ExportAlerts]
@AlertList XML null
AS
BEGIN

IF @AlertList IS NOT NULL  AND  @AlertList.exist('/Id') = 1
BEGIN
	SELECT 
			  N.[Message]
			, at.Text AS AlertType
			, N.CreatedTimeStamp
			, N.CreatedBy
			, N.ID AS AlertID
			, N.IsViewed
			, N.DeletedBy
			, st.Text AS AlertStatus

		FROM 
			[dbo].[Notification] AS N
			INNER JOIN dbo.LookupType AS at ON N.AlertTypeID = at.[Values]
				AND at.Type = 'AlertTypeID'
				AND at.IsActive = 1
			INNER JOIN dbo.LookupType AS st ON N.AlertStatusID = st.[Values]
				AND st.Type = 'AlertStatusID'
				AND st.IsActive = 1
	WHERE N.ID
	 IN
	 (	 SELECT 
		 xmlVals.rowvals.query('Id').value('.','INT') --Notification ID
		 FROM 
		 @AlertList.nodes('/NewDataSet/Table1') as xmlVals(rowvals)
	  
	  )
	  
END
ELSE
BEGIN


		SELECT 
			 N.[Message]
			, at.Text AS AlertType
			, N.CreatedTimeStamp
			, N.CreatedBy
			, N.ID AS AlertID
			, N.IsViewed
			, N.DeletedBy
			, st.Text AS AlertStatus

		FROM 
			[dbo].[Notification] AS N
			INNER JOIN dbo.LookupType AS at ON N.AlertTypeID = at.[Values]
				AND at.Type = 'AlertTypeID'
				AND at.IsActive = 1
			INNER JOIN dbo.LookupType AS st ON N.AlertStatusID = st.[Values]
				AND st.Type = 'AlertStatusID'
				AND st.IsActive = 1
		WHERE
			st.Text = 'New'

END



END

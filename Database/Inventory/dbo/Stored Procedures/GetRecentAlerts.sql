CREATE PROCEDURE [dbo].[GetRecentAlerts]
	
AS 
	BEGIN
		SELECT 
			  a.ID AS AlertID
			, a.[Message]
			, a.IsViewed
			, cb.FirstName + ' ' + cb.LastName as CreatedBy
			, a.CreatedTimeStamp
			, a.DeletedBy
			, a.DeletedTimeStamp
			, at.Text AS AlertType
			, st.Text AS AlertStatus

		FROM 
			[dbo].[Notification] AS a
			LEFT JOIN dbo.Users AS cb ON a.CreatedBy = cb.[UserID]

			INNER JOIN dbo.LookupType AS at ON a.AlertTypeID = at.[Values]
				AND at.Type = 'AlertTypeID'
				AND at.IsActive = 1
			INNER JOIN dbo.LookupType AS st ON a.AlertStatusID = st.[Values]
				AND st.Type = 'AlertStatusID'
				AND st.IsActive = 1
			
		WHERE
			st.Text = 'New'
			AND
			a.IsViewed = 0
			
	END
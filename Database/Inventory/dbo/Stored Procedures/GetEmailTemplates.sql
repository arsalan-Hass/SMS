CREATE PROCEDURE [dbo].[GetEmailTemplates]
		@EmailTemplateId int 
AS 

	BEGIN

	IF @EmailTemplateId IS NOT NULL AND LEN(@EmailTemplateId) > 0

		BEGIN
		SELECT 
			 ET.[EmailTemplateId]
			,ST.Text AS [Status]
			,TT.Text AS [TemplateType]
			,ET.[Title]
			,ET.[Subject]
			,ET.[MainImage]
			,ET.[BackgroudImage]
			,ET.[TemplatePath]
			,ET.[ModifiedBy]
			,ET.[ModifiedDate]
		FROM 
			[dbo].[EmailTemplate] AS ET
			INNER JOIN dbo.LookupType AS ST ON ET.StatusTypeId = ST.[Values]
				AND ST.Type = 'StatusTypeId'
				AND ST.IsActive = 1
			INNER JOIN dbo.LookupType AS TT ON ET.TemplateTypeId = TT.[Values]
				AND TT.Type = 'TemplateTypeId'
				AND TT.IsActive = 1
		WHERE
			ET.[EmailTemplateId] = @EmailTemplateId
			AND
			ST.Text <> 'Deleted' ORDER BY ET.TemplateTypeId
		END

	ELSE

		BEGIN
		SELECT 
			 ET.[EmailTemplateId]
			,ST.Text AS [Status]
			,TT.Text AS [TemplateType]
			,ET.[Title]
			,ET.[Subject]
			,ET.[MainImage]
			,ET.[BackgroudImage]
			,ET.[TemplatePath]
			,ET.[ModifiedBy]
			,ET.[ModifiedDate]
		FROM 
			[dbo].[EmailTemplate] AS ET
			INNER JOIN dbo.LookupType AS ST ON ET.StatusTypeId = ST.[Values]
				AND ST.Type = 'StatusTypeId'
				AND ST.IsActive = 1
			INNER JOIN dbo.LookupType AS TT ON ET.TemplateTypeId = TT.[Values]
				AND TT.Type = 'TemplateTypeId'
				AND TT.IsActive = 1
		WHERE
			ST.Text <> 'Deleted' ORDER BY ET.TemplateTypeId
		END
			
	END
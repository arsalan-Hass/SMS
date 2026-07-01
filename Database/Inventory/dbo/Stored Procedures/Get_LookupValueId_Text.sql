CREATE  PROCEDURE [dbo].[Get_LookupValueId_Text]
@Type varchar(50)
AS
SELECT [LookupValueId],[Text],[Values] FROM [LookupType] Where [Type] = @Type
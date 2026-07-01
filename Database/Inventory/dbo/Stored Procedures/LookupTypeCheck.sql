CREATE Procedure [dbo].[LookupTypeCheck]

AS
BEGIN
SELECT L.[LookupValueId],L.[Type],L.[Text] FROM LOOKUPTYPE L
END

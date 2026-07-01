
CREATE PROCEDURE [dbo].[Get_FilterData] 
	
	@query NVARCHAR(MAX) 
	
AS
BEGIN
	EXEC sp_executesql @query
END

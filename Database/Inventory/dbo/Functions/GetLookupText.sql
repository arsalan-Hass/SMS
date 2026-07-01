CREATE FUNCTION GetLookupText 
(@LookUpValue nvarchar(15))
RETURNS varchar(30)
AS
BEGIN
declare @Return varchar(30)
SET @return = (
SELECT TOP 1 [Text] 
FROM LookupType 
WHERE [Values] = @LookUpValue)
return @return
end
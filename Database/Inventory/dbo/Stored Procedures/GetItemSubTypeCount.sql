CREATE Procedure [dbo].[GetItemSubTypeCount]
As
Begin

SELECT
right('0000'+ltrim(str( count(*)+1  )),5 ) 
from ItemSubType

End
CREATE Procedure GetDepartmentCount
As
Begin

SELECT
right('0000'+ltrim(str( count(*)+1  )),5 ) 
from Department

End
CREATE PROC [dbo].[SearchErcotAddress]
@SearchQ nvarchar(max) ,
@SearchQ2 nvarchar(max) 
AS
BEGIN

Declare @QUERY nvarchar(max) 

  set  @QUERY = '
  
 ;WITH ERCOTAddresses_CTE
AS  
( 
  
  
   Select isnull(pc.ESIID,0 ) as MatchedEsiid,EC.* 
from [ERCOT].[dbo].ERCOTAddresses EC

left outer join
(
 select  ESIID from [ERCOT].[dbo].ERCOTAddresses es
 where '+ @SearchQ2 + ' 
)pc on pc.ESIID = EC.ESIID
where'+
@SearchQ+  ')
Select * into #T from ERCOTAddresses_CTE


if((select count(*) from #T where #T.MatchedEsiid != ''0'') > 0)
Begin
 select * from #T where #T.MatchedEsiid != ''0''
End
else
begin
 select * from #T
end


 '

exec(@QUERY)
END


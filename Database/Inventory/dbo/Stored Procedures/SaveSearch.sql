

CREATE PROCEDURE [dbo].[SaveSearch]


@Entity nvarchar(100),
@Keyword nvarchar(100),
@SearchedBy nvarchar(100)
AS
BEGIN
			
		 INSERT INTO [dbo].[PastSearch]
           ([Entity]
           ,[Keyword]
           ,[SearchedBy])
	 
		   VALUES (@Entity,@Keyword, @SearchedBy)
		
END 
	

 
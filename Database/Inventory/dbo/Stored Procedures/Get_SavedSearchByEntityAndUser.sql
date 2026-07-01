

CREATE PROCEDURE [dbo].[Get_SavedSearchByEntityAndUser]

@Entity nvarchar(100),
@UserID nvarchar(100)

AS
BEGIN
		SELECT TOP 5 * FROM [dbo].[PastSearch]
           
		   WHERE Entity = @Entity AND SearchedBy = @UserID
		   ORDER BY SearchedDate desc
		
END 
	

 

CREATE procedure [dbo].[SaveActivityLog]    
(  
	@Description nvarchar(MAX),
	@Section nvarchar(50),
    @Page nvarchar(500),
    @User int
)    
AS 
BEGIN    
      INSERT INTO 
		ActivityLog 
	VALUES
	(
		@Description,
		@Section,
		@Page,
		@User,
		GETDATE()
	)    

   
   

End   

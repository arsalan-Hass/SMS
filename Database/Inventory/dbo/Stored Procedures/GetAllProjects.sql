CREATE PROCEDURE [dbo].[GetAllProjects]

AS
BEGIN

	SELECT 
		p.ProjectId,
		p.ProjectCode,
		p.Title,
		p.Descriptions,
		p.StartDate,
		p.TentativeDate,
		p.CreatedDate,
		p.CreatedBy,
		p.ModifiedBy,
		p.ModifiedDate,
		u.UserLoginID
			
		FROM Project p 
		inner join Users U on u.UserID = p.CreatedBy 

		where p.IsDeleted = 0
	
END
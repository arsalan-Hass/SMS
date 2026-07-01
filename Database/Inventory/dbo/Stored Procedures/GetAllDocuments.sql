Create Procedure GetAllDocuments
AS 
 Begin
SELECT Doc.[DocumentId]
      ,Doc.[Entity]
      ,Doc.[EntityId]
      ,Doc.[Title]
      ,Doc.[Description]
      ,Doc.[Path]
      ,Doc.[CreatedBy]
      ,Doc.[CreatedDate]
      ,Doc.[IsDeleted]
	  ,u.UserLoginID
  FROM [Documents] Doc
  inner join Users u on Doc.CreatedBy = u.UserID

  where Doc.IsDeleted = 0 
  End
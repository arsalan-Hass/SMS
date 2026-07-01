
CREATE Procedure [dbo].[Save_UserPrivledges] 
	 
	@FirstName nvarchar(50), 
	@LastName nvarchar(50), 
	@Email nvarchar(50), 
	@Password nvarchar(50),
	@RoleId int,
	@Status nvarchar(20),
	@LoginID nvarchar(50), 
	@TypeQ varchar(50),
	@UserID int,
	@PhoneNO nvarchar(50),
	@Privledges XML,
	@OutputId INT OUTPUT
	
	
As

DECLARE @USERIDPRV int

Begin
	
	IF(@TypeQ='Create')
	BEGIN

			INSERT Into [dbo].[Users]
				(FirstName, LastName, Email, UserLoginID, Password, RoleID, Status, isLocked ,isDeleted,PhoneNo,LoginAttempts)
			Values
				(@FirstName, @LastName, @Email, @LoginId, @Password, @RoleId, @Status,'0','0',@PhoneNO,'0') 

			
				Declare @USERID_ INT
				SELECT @USERID_ = SCOPE_IDENTITY()
				SET @USERIDPRV = @USERID_


			---Add Privilages
			INSERT INTO Privileges
			SELECT 'User' [Type], @USERID_ AS ReferenceID, MD.DetailID, 0 AS [View], 0 AS Write, 0 AS [Delete],
			NULL AS [CreatedBy], GETDATE() [CreatedDate], NULL [ModifiedBy], NULL [ModifiedDate] FROM MenuDetail MD
			INNER JOIN Menu M ON MD.MenuID = M.MenuID 	
			---End Add Privilages

End
ELSE
BEGIN

		UPDATE  [dbo].[Users]
		SET     FirstName=@FirstName,
			    LastName=@LastName,
			    Email=@Email,
				UserLoginID= @LoginID,
		        PhoneNo=@PhoneNO,
			    Status=@Status,
			    RoleID=@RoleId
			    where UserID=@UserID
		 
		

	      SET @USERIDPRV = @UserID


END






  DECLARE @DetailID INT
           ,@Permission bit
           ,@PermissionType varchar(50)
 
      --DECLARE AND SET COUNTER.
      DECLARE @Counter INT
      SET @Counter = 1
 
      --DECLARE THE CURSOR FOR A QUERY.
      DECLARE pointer_ CURSOR READ_ONLY
      FOR
      SELECT 
	  xmlVals.rowvals.query('DetailID').value('.','INT'), --DetailsID
	  xmlVals.rowvals.query('Permission').value('.','bit'), --DetailsID
	  xmlVals.rowvals.query('PermissionType').value('.','VARCHAR(50)') --DetailsID
	  FROM 
      @Privledges.nodes('/NewDataSet/Table1') as xmlVals(rowvals)
 
      --OPEN CURSOR.
      OPEN pointer_

      --FETCH THE RECORD INTO THE VARIABLES.
      FETCH NEXT FROM pointer_ INTO
      @DetailID, @Permission, @PermissionType
 
      --LOOP UNTIL RECORDS ARE AVAILABLE.
      WHILE @@FETCH_STATUS = 0
      BEGIN
           
		   if(@PermissionType='V')
		   BEGIN
		   
 	      UPDATE Privileges
			SET ViewPermission = @Permission
			where ReferenceID= @USERIDPRV and DetailID=@DetailID
			
		   END
		   
		    if(@PermissionType='E')
		    BEGIN
		   
 	        UPDATE Privileges
			 SET WritePermission = @Permission

			where ReferenceID= @USERIDPRV and DetailID=@DetailID
			
    		   END

             --INCREMENT COUNTER.
             SET @Counter = @Counter + 1
 
             --FETCH THE NEXT RECORD INTO THE VARIABLES.
      FETCH NEXT FROM pointer_ INTO
     @DetailID, @Permission, @PermissionType
 
      END
 
      --CLOSE THE CURSOR.
      CLOSE pointer_
      DEALLOCATE pointer_









End

BEGIN
	IF(@TypeQ='Create')
		BEGIN
			Set @OutputId = IDENT_CURRENT('[Users]')
			RETURN  @OutputId
		END
	ELSE
		BEGIN
			Set @OutputId = @UserID
			RETURN  @OutputId
		END

END
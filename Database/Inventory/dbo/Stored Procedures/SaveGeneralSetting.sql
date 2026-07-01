
CREATE procedure [dbo].[SaveGeneralSetting]    
(  
	@GeneralSettingID int,
	@CalenderDaysOut int,
    @CalenderPriorityTime datetime,
    @MinAge int,
    @MaxAge int,
	@kWhTDSPModeId int,
	@kWhNonTDSPModeId int,
    @CreditDaysOutPassing int,
    @CreditDaysOutFailling int,
    @CreditResiThreshold int,
    @CreditCommThreshold int,
	@DepositAmount varchar(500),
    @CreatedBy varchar(500),
    @CreatedDate datetime,
    @ModifiedBy varchar(500),
	@CreditCheckAPI bit,
	@ApiSettings XML
)    
AS 
BEGIN    
IF  EXISTS (SELECT * FROM GeneralSetting WHERE GeneralSettingID = @GeneralSettingID)

    BEGIN
        UPDATE GeneralSetting SET 
		CalenderDaysOut = @CalenderDaysOut,
		CalenderPriorityTime = @CalenderPriorityTime,
		MinAge = @MinAge,
		MaxAge =  @MaxAge,
		kWhTDSPModeId = @kWhTDSPModeId,
		kWhNonTDSPModeId = @kWhNonTDSPModeId,
		CreditDaysOutPassing = @CreditDaysOutPassing,
		CreditDaysOutFailling = @CreditDaysOutFailling,
		CreditResiThreshold = @CreditResiThreshold,
		CreditCommThreshold = @CreditCommThreshold,
		DepositAmount  = @DepositAmount,
		ModifiedBy =  @ModifiedBy,
		CreditCheckAPI = @CreditCheckAPI,
		ModifiedDate = GETDATE()
        WHERE GeneralSettingID = @GeneralSettingID


	--DECLARE THE Params FOR A QUERY.				
	DECLARE @APIID int 
		   ,@Title VARCHAR(500)
           ,@LookupValueId int
           ,@APIUserName VARCHAR(200)
		   ,@APIPassword NVARCHAR(200)
		   ,@APIPasswordExpDate datetime


	

	  DECLARE @Counter INT
      SET @Counter = 1
	  DECLARE pointer_ CURSOR READ_ONLY
      FOR
      SELECT 

	  xmlVals.rowvals.query('Title').value('.','VARCHAR(500)'),
	  xmlVals.rowvals.query('LookupValueId').value('.','int'),
	  xmlVals.rowvals.query('APIUserName').value('.','VARCHAR(200)'),
	  xmlVals.rowvals.query('APIPassword').value('.','NVARCHAR(200)'),
	  xmlVals.rowvals.query('APIPasswordExpDate').value('.','datetime')
	  FROM 
      @ApiSettings.nodes('/apisettings/api') as xmlVals(rowvals)
 
      --OPEN CURSOR.
      OPEN pointer_
	  FETCH NEXT FROM pointer_ INTO
	  @Title,
	  @LookupValueId,
	  @APIUserName,
	  @APIPassword,
	  @APIPasswordExpDate
	  
	  WHILE @@FETCH_STATUS = 0
	  
	  
	  BEGIN
	 
	UPDATE APISetting SET 
	
	
	[APIUserName]= @APIUserName,
	[APIPassword]= @APIPassword,
	[APIPasswordExpDate]= @APIPasswordExpDate,
	[ModifiedBy] = @ModifiedBy,
	[ModifiedDate] = GetDate()

	where [Title] = @Title and  [LookupValueId] = @LookupValueId

	  
	  
		  
	  SET @Counter = @Counter + 1
 
           
	  FETCH NEXT FROM pointer_ INTO
      
	   @Title,
	   @LookupValueId,
	   @APIUserName,
	   @APIPassword,
	   @APIPasswordExpDate

	   END    

	   CLOSE pointer_
       DEALLOCATE pointer_

		
		--END For loop to get Api Settings Values 	










    END
ELSE
    BEGIN
      INSERT INTO 
		GeneralSetting 
	VALUES
	(
		@CalenderDaysOut,
		@CalenderPriorityTime,
		@MinAge,
		@MaxAge,
		@kWhTDSPModeId,
		@kWhNonTDSPModeId,
		@CreditDaysOutPassing,
		@CreditDaysOutFailling,
		@CreditResiThreshold,
		@CreditCommThreshold,
		@DepositAmount,
		@CreditCheckAPI,
		@CreatedBy,
		@CreatedDate,
		@ModifiedBy,NULL
	)    

	INSERT INTO APISetting
	      ( [Title]
           ,[LookupValueId]
           ,[APIUserName]
           ,[APIPassword]
           ,[APIPasswordExpDate]
           ,[CreatedBy]
           ,[CreatedDate]
           ,[ModifiedBy]
           ,[ModifiedDate]
           )
		SELECT 
            XML_Values.XML_Values_Rows.query('Title').value('.','VARCHAR(500)'),
            XML_Values.XML_Values_Rows.query('LookupValueId').value('.','int'),
			XML_Values.XML_Values_Rows.query('APIUserName').value('.','VARCHAR(200)'),
		    XML_Values.XML_Values_Rows.query('APIPassword').value('.','NVARCHAR(200)'),
			XML_Values.XML_Values_Rows.query('APIPasswordExpDate').value('.','datetime'),
			@CreatedBy,
			GETDATE(),
			@ModifiedBy,
			GETDATE()
			

        FROM 

            @ApiSettings.nodes('/apisettings/api') as XML_Values(XML_Values_Rows)    
    END

   

End   

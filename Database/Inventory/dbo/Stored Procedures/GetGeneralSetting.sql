
CREATE PROCEDURE [dbo].[GetGeneralSetting]    
   
AS    
BEGIN  
SELECT   
	   [GeneralSettingID]
	  ,[CalenderDaysOut]
      ,[CalenderPriorityTime]
      ,[MinAge]
      ,[MaxAge]
	  ,[kWhTDSPModeId]
      ,[kWhNonTDSPModeId]
      ,[CreditDaysOutPassing]
      ,[CreditDaysOutFailling]
      ,[CreditResiThreshold]
      ,[CreditCommThreshold]
	  ,[DepositAmount]
      ,[CreatedBy]
      ,[CreatedDate]
	  ,[ModifiedBy]
      ,[ModifiedDate]
	  ,[CreditCheckAPI]
	  FROM GeneralSetting
	 
	 SELECT 

	   [APIID]
      ,[Title]
      ,[LookupValueId]
      ,[APIUserName]
      ,[APIPassword]
      ,[APIPasswordExpDate]
      ,[CreatedBy]
      ,[CreatedDate] 
	  
	  FROM APISetting
End   

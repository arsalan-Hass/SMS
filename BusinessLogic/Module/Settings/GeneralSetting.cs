using System;
using System.Collections.Generic;
using System.Linq;
using Entity;
using System.Text;
using System.Threading.Tasks;
using BusinessObject.Module.Settings;


namespace BusinessLogic.Module.Settings
{
  public sealed class GeneralSetting : DataAccess.Module.Settings.GeneralSetting
    {

        public  int SaveGeneralSetting(BusinessObject.Module.Settings.GeneralSetting generalSetting, string apiXML,int generalSettingID)
        {
            try
            {
                return base.SaveGeneralSetting(generalSetting.CalenderDaysOut, generalSetting.CalenderPriorityTime, generalSetting.MinAge, generalSetting.MaxAge, generalSetting.kWhTDSPModeId, generalSetting.kWhNonTDSPModeId, generalSetting.CreditDaysOutPassing, generalSetting.CreditDaysOutFailling, generalSetting.CreditResiThreshold, generalSetting.CreditCommThreshold,generalSetting.DepositAmount, generalSetting.CreatedBy, generalSetting.CreatedDate, generalSetting.ModifiedBy, apiXML, generalSettingID, generalSetting.CreditCheckAPI);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<GetGeneralSetting_Result> GetGeneralSettings()
        {
            try
            {
                return base.GetGeneralSettings().ToList();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        //public new Entity.APISetting GetApiSettingCredentialsByTitle(string Title)
        //{
        //    try
        //    {
        //        return base.GetApiSettingCredentialsByTitle(Title);

        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        return null;
        //    }
        //}

        

        //public BusinessObject.Module.Settings.GeneralSetting CastResultsToObject(GetGeneralSetting_Result objGeneralSetting, List<GetApiSettings_Result> listApiSetting)
        //{

        //    BusinessObject.Module.Settings.GeneralSetting BoGeneralSetting = new BusinessObject.Module.Settings.GeneralSetting();
        //    BoGeneralSetting.GeneralSettingID = objGeneralSetting.GeneralSettingID;
        //    BoGeneralSetting.CalenderDaysOut = objGeneralSetting.CalenderDaysOut;
        //    BoGeneralSetting.CalenderPriorityTime = objGeneralSetting.CalenderPriorityTime;
        //    BoGeneralSetting.MinAge = objGeneralSetting.MinAge;
        //    BoGeneralSetting.MaxAge = objGeneralSetting.MaxAge;
        //    BoGeneralSetting.kWhTDSPModeId = objGeneralSetting.kWhTDSPModeId;
        //    BoGeneralSetting.kWhNonTDSPModeId = objGeneralSetting.kWhNonTDSPModeId;
        //    BoGeneralSetting.CreditDaysOutPassing = objGeneralSetting.CreditDaysOutPassing;
        //    BoGeneralSetting.CreditDaysOutFailling = objGeneralSetting.CreditDaysOutFailling;
        //    BoGeneralSetting.CreditResiThreshold = objGeneralSetting.CreditResiThreshold;
        //    BoGeneralSetting.CreditCommThreshold = objGeneralSetting.CreditCommThreshold;
        //    BoGeneralSetting.DepositAmount = objGeneralSetting.DepositAmount;
        //    BoGeneralSetting.CreditCheckAPI = (bool)objGeneralSetting.CreditCheckAPI;
        //    List<BusinessObject.Module.Settings.APISetting> ApList = new List<BusinessObject.Module.Settings.APISetting>();
        //    BusinessObject.Module.Settings.APISetting singleApiObj;

        //    foreach (var item in listApiSetting)
        //    {
        //        singleApiObj = new BusinessObject.Module.Settings.APISetting();
        //        singleApiObj.APIID = item.APIID;
        //        singleApiObj.APIName = item.Title;
        //        singleApiObj.APIUserName = item.APIUserName;
        //        singleApiObj.APIPassword = item.APIPassword;
        //        singleApiObj.APIPasswordExpDate = item.APIPasswordExpDate.Value.Year.ToString() == "1900" ? null : item.APIPasswordExpDate;
        //        ApList.Add(singleApiObj);
        //    }
        //    BoGeneralSetting.APISetting = ApList;
        //    return BoGeneralSetting;

   
        //}
    }
}

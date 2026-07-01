using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;

namespace DataAccess.Module.Settings
{
  public  class GeneralSetting : DataAccess.Base
    {
        protected int SaveGeneralSetting(int? calenderDaysOut, DateTime? calenderPriorityTime, int? minAge, int? maxAge,int? kWhTDSPModeId, int? kWhNonTDSPModeId, int? creditDaysOutPassing, int? creditDaysOutFailling, int? creditResiThreshold, int? creditCommThreshold,string DepositAmount, string createdBy, DateTime? createdDate, string modifiedBy, string xml, int generalSettingID, bool creditcheckAPI)
        {
            try
            {
                return base.SaveGeneralSetting(generalSettingID, calenderDaysOut, calenderPriorityTime, minAge, maxAge, kWhTDSPModeId, kWhNonTDSPModeId, creditDaysOutPassing, creditDaysOutFailling, creditResiThreshold, creditCommThreshold, DepositAmount, createdBy, createdDate, modifiedBy, creditcheckAPI, xml);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected List<Entity.GetGeneralSetting_Result> GetGeneralSettings()
        {
            return base.GetGeneralSetting().ToList();
        }
        //public void DisableCreditCheck()
        //{
        //    try
        //    {


        //        using (var db = new Entity.InventoryManagementEntities())
        //        {
        //            var generalsettings = db.GeneralSettings.FirstOrDefault();
        //            generalsettings.CreditCheckAPI = false;

        //            db.Entry(generalsettings).State = System.Data.Entity.EntityState.Modified;
        //            db.SaveChanges();

        //        }

        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}
        //protected Entity.APISetting GetApiSettingCredentialsByTitle(string Title)
        //{
        //    try
        //    {
            

        //        using (var db = new Entity.InventoryManagementEntities())
        //        {
        //            return db.APISettings.Where(x => x.Title == Title).FirstOrDefault();
                   
        //        }
               
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}
        //public string GetCountyByZipcode(string ZipCode)
        //{
        //    try
        //    {


        //        using (var db = new Entity.InventoryManagementEntities())
        //        {
        //            return db.ZipCodes.Where(x => x.ZipCode1 == ZipCode).Select(x=>x.County).FirstOrDefault();

        //        }

        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}
        //public string GetZoneByCounty(string StationCode)
        //{
        //    try
        //    {


        //        using (var db = new Entity.InventoryManagementEntities())
        //        {
        //            return db.Zones.Where(x => x.Code == StationCode).Select(x => x.Zone1).FirstOrDefault();

        //        }

        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}
    }
}

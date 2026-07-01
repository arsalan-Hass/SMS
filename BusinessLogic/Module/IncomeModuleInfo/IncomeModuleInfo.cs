using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.IncomeModuleInfo
{
    public sealed class IncomeModuleInfo : DataAccess.Module.IncomeModuleInfo.IncomeModuleInfo
    {
        #region Currency Rate Type
        public new int UpdateCurrencyRateTypeDetail(BusinessObject.Module.IncomeModuleInfo.CurrencyRateType Obj_, int UserId, out int id)
        {
            try
            {
                return base.UpdateCurrencyRateTypeDetail(Obj_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        
        public new string GetCurrencyRateTypeCount()
        {
            try
            {
                return base.GetCurrencyRateTypeCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllCurrencyRateTypeDetails_Result> GetAllCurrencyRateTypeDetails()
        {
            try
            {
                return base.GetAllCurrencyRateTypeDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.CurrencyRateTypeMaster GetCurrencyRateTypeDetailbyId(int? id)
        {
            try
            {
                return base.GetCurrencyRateTypeDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteCurrencyRateType(int Id)
        {
            try
            {
                return base.DeleteCurrencyRateType(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Loan Record Type
        public new int UpdateLoanRecordTypeDetail(BusinessObject.Module.IncomeModuleInfo.LoanRecordType Obj_, int UserId, out int id)
        {
            try
            {
                return base.UpdateLoanRecordTypeDetail(Obj_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetLoanRecordTypeCount()
        {
            try
            {
                return base.GetLoanRecordTypeCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllLoanRecordTypeDetails_Result> GetAllLoanRecordTypeDetails()
        {
            try
            {
                return base.GetAllLoanRecordTypeDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.LoanRecordTypeMaster GetLoanRecordTypeDetailbyId(int? id)
        {
            try
            {
                return base.GetLoanRecordTypeDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteLoanRecordType(int Id)
        {
            try
            {
                return base.DeleteLoanRecordType(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region About Info Detail

        public new int UpdateAboutInfoDetail(Entity.AboutInfoDetail ObjAboutInfoDetail_, int UserId, out int id)
        {
            try
            {
                return base.UpdateAboutInfoDetail(ObjAboutInfoDetail_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetAboutInfoDetailCount()
        {
            try
            {
                return base.GetAboutInfoDetailCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.AboutInfoDetail GetAboutInfoDetailbyId(int? id)
        {
            try
            {
                return base.GetAboutInfoDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllAboutInfoDetailDetails_Result> GetAllAboutInfoDetails()
        {
            try
            {
                return base.GetAllAboutInfoDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteAboutInfoRecord(int Id)
        {
            try
            {
                return base.DeleteAboutInfoRecord(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion Add/Update/Delete

        #region Title Info 

        public new int UpdateTitleInfoMaster(Entity.TitleInfoMaster ObjTitleInfoMaster_, int UserId, out int id)
        {
            try
            {
                return base.UpdateTitleInfoMaster(ObjTitleInfoMaster_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetTitleInfoMasterCount()
        {
            try
            {
                return base.GetTitleInfoMasterCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.TitleInfoMaster GetTitleInfoMasterbyId(int? id)
        {
            try
            {
                return base.GetTitleInfoMasterbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllTitleInfoMaster_Result> GetAllTitleInfoMasters()
        {
            try
            {
                return base.GetAllTitleInfoMasters();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteTitleInfoMasters(int Id)
        {
            try
            {
                return base.DeleteTitleInfoMasters(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion Add/Update/Delete

        #region Assets Info Master

        public new int UpdateAssetsInfoMaster(Entity.AssetsInfoMaster ObjAssetsInfoMaster_, int UserId, out int id)
        {
            try
            {
                return base.UpdateAssetsInfoMaster(ObjAssetsInfoMaster_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetAssetsInfoMasterCount()
        {
            try
            {
                return base.GetAssetsInfoMasterCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.AssetsInfoMaster GetAssetsInfoMasterbyId(int? id)
        {
            try
            {
                return base.GetAssetsInfoMasterbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllAssetsInfoMasterDetails_Result> GetAllAssetsInfoMasters()
        {
            try
            {
                return base.GetAllAssetsInfoMasters();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteAssetsInfoMasterRecord(int Id)
        {
            try
            {
                return base.DeleteAssetsInfoMasterRecord(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion Add/Update/Delete

        #region Sales Record Info 

        public new int UpdateSalesRecordInfo(Entity.SalesRecordInfo ObjSalesRecordInfo_, int UserId, out int id)
        {
            try
            {
                return base.UpdateSalesRecordInfo(ObjSalesRecordInfo_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetSalesRecordInfoCount()
        {
            try
            {
                return base.GetSalesRecordInfoCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.SalesRecordInfo GetSalesRecordInfobyId(int? id)
        {
            try
            {
                return base.GetSalesRecordInfobyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllSalesRecordInfoDetails_Result> GetAllSalesRecordInfoDetail()
        {
            try
            {
                return base.GetAllSalesRecordInfoDetail();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteSalesRecordInfos(int Id)
        {
            try
            {
                return base.DeleteSalesRecordInfos(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion Add/Update/Delete

        #region Property Type Master

        public new int UpdatePropertyTypeMaster(Entity.PropertyTypeMaster ObjPropertyTypeMaster_, int UserId, out int id)
        {
            try
            {
                return base.UpdatePropertyTypeMaster(ObjPropertyTypeMaster_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetPropertyTypeMasterCount()
        {
            try
            {
                return base.GetPropertyTypeMasterCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.PropertyTypeMaster GetPropertyTypeMasterbyId(int? id)
        {
            try
            {
                return base.GetPropertyTypeMasterbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllPropertyTypeMasterDetails_Result> GetAllPropertyTypeMasters()
        {
            try
            {
                return base.GetAllPropertyTypeMasters();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeletePropertyTypeMasterRecord(int Id)
        {
            try
            {
                return base.DeletePropertyTypeMasterRecord(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion Add/Update/Delete

        #region Commodity Type Master

        public new int UpdateCommodityTypeMaster(Entity.CommodityTypeMaster ObjCommodityTypeMaster_, int UserId, out int id)
        {
            try
            {
                return base.UpdateCommodityTypeMaster(ObjCommodityTypeMaster_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetCommodityTypeMasterCount()
        {
            try
            {
                return base.GetCommodityTypeMasterCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.CommodityTypeMaster GetCommodityTypeMasterbyId(int? id)
        {
            try
            {
                return base.GetCommodityTypeMasterbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllCommodityTypeMasterDetails_Result> GetAllCommodityTypeMasters()
        {
            try
            {
                return base.GetAllCommodityTypeMasters();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteCommodityTypeMasterRecord(int Id)
        {
            try
            {
                return base.DeleteCommodityTypeMasterRecord(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion Add/Update/Delete

        #region Services Type Master

        public new int UpdateServicesTypeMaster(Entity.ServicesTypeMaster ObjServicesTypeMaster_, int UserId, out int id)
        {
            try
            {
                return base.UpdateServicesTypeMaster(ObjServicesTypeMaster_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetServicesTypeMasterCount()
        {
            try
            {
                return base.GetServicesTypeMasterCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.ServicesTypeMaster GetServicesTypeMasterbyId(int? id)
        {
            try
            {
                return base.GetServicesTypeMasterbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllServicesTypeMasterDetails_Result> GetAllServicesTypeMasters()
        {
            try
            {
                return base.GetAllServicesTypeMasters();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteServicesTypeMasterRecord(int Id)
        {
            try
            {
                return base.DeleteServicesTypeMasterRecord(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion Add/Update/Delete

        #region Amount Record Info
        public new int UpdateAmountRecordDetail(BusinessObject.Module.IncomeModuleInfo.LoanRecordType Obj_, int UserId, out int id)
        {
            try
            {
                return base.UpdateAmountRecordDetail(Obj_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new string GetAmountRecordsInfoCount()
        {
            try
            {
                return base.GetAmountRecordsInfoCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.SMS_GetAllAmountRecordDetails_Result> GetAllAmountRecordDetails()
        {
            try
            {
                return base.GetAllAmountRecordDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new Entity.AmountRecordsInfo GetAmountRecordsDetailbyId(int? id)
        {
            try
            {
                return base.GetAmountRecordsDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new bool DeleteAmountRecord(int Id)
        {
            try
            {
                return base.DeleteAmountRecord(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Assets Info Record Info
        public new int UpdateAssetsInfoRecordDetail(Entity.AssetsRecordsInfo Obj_, int UserId, out int id)
        {
            try
            {
                return base.UpdateAssetsInfoRecordDetail(Obj_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new string GetAssetsInfoRecordsInfoCount()
        {
            try
            {
                return base.GetAssetsInfoRecordsInfoCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.SMS_GetAllAssetsRecordsInfoDetail_Result> GetAllAssetsInfoRecordDetails()
        {
            try
            {
                return base.GetAllAssetsInfoRecordDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new Entity.AssetsRecordsInfo GetAssetsInfoRecordsDetailbyId(int? id)
        {
            try
            {
                return base.GetAssetsInfoRecordsDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new bool DeleteAssetsInfoRecord(int Id)
        {
            try
            {
                return base.DeleteAssetsInfoRecord(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Commodity Info Record Info
        public new int UpdateCommodityInfoRecordDetail(Entity.CommodityRecordsInfo Obj_, int UserId, out int id)
        {
            try
            {
                return base.UpdateCommodityInfoRecordDetail(Obj_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new string GetCommodityInfoRecordsInfoCount()
        {
            try
            {
                return base.GetCommodityInfoRecordsInfoCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.SMS_GetAllCommodityRecordsInfoDetail_Result> GetAllCommodityInfoRecordDetails()
        {
            try
            {
                return base.GetAllCommodityInfoRecordDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new Entity.CommodityRecordsInfo GetCommodityInfoRecordsDetailbyId(int? id)
        {
            try
            {
                return base.GetCommodityInfoRecordsDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new bool DeleteCommodityInfoRecord(int Id)
        {
            try
            {
                return base.DeleteCommodityInfoRecord(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Services Info Record Info
        public new int UpdateServicesInfoRecordDetail(Entity.ServicesRecordsInfo Obj_, int UserId, out int id)
        {
            try
            {
                return base.UpdateServicesInfoRecordDetail(Obj_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new string GetServicesInfoRecordsInfoCount()
        {
            try
            {
                return base.GetServicesInfoRecordsInfoCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.SMS_GetAllServicesRecordsInfoDetail_Result> GetAllServicesInfoRecordDetails()
        {
            try
            {
                return base.GetAllServicesInfoRecordDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new Entity.ServicesRecordsInfo GetServicesInfoRecordsDetailbyId(int? id)
        {
            try
            {
                return base.GetServicesInfoRecordsDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new bool DeleteServicesInfoRecord(int Id)
        {
            try
            {
                return base.DeleteServicesInfoRecord(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Property Info Record Info
        public new int UpdatePropertyInfoRecordDetail(Entity.PropertyRecordsInfo Obj_, int UserId, out int id)
        {
            try
            {
                return base.UpdatePropertyInfoRecordDetail(Obj_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new string GetPropertyInfoRecordsInfoCount()
        {
            try
            {
                return base.GetPropertyInfoRecordsInfoCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.SMS_GetAllPropertyRecordsInfoDetail_Result> GetAllPropertyInfoRecordDetails()
        {
            try
            {
                return base.GetAllPropertyInfoRecordDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new Entity.PropertyRecordsInfo GetPropertyInfoRecordsDetailbyId(int? id)
        {
            try
            {
                return base.GetPropertyInfoRecordsDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new bool DeletePropertyInfoRecord(int Id)
        {
            try
            {
                return base.DeletePropertyInfoRecord(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.IncomeModuleInfo
{
    public class IncomeModuleInfo : DataAccess.Base
    {
        #region Currency Rate Type
        protected int UpdateCurrencyRateTypeDetail(BusinessObject.Module.IncomeModuleInfo.CurrencyRateType Obj_ , int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Obj_.CurrencyRateTypeMasters.CurrencyRateType_ID == 0)
                    {

                        Obj_.CurrencyRateTypeMasters.CreatedAt = DateTime.Now;
                        Obj_.CurrencyRateTypeMasters.CreatedBy = UserId;
                        Obj_.CurrencyRateTypeMasters.IsDeleted = false;
                        context.CurrencyRateTypeMasters.Add(Obj_.CurrencyRateTypeMasters);
                        context.SaveChanges();
                        id = Obj_.CurrencyRateTypeMasters.CurrencyRateType_ID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.CurrencyRateTypeMasters.Where(x => x.CurrencyRateType_ID == Obj_.CurrencyRateTypeMasters.CurrencyRateType_ID).FirstOrDefault();
                        obj.CurrencyID = Obj_.CurrencyRateTypeMasters.CurrencyID;
                        obj.RateChangeAmount = Obj_.CurrencyRateTypeMasters.RateChangeAmount;
                        obj.DateRate = Obj_.CurrencyRateTypeMasters.DateRate;

                        obj.ModifiedAt = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new  string GetCurrencyRateTypeCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetCurrencyRateTypeCount().FirstOrDefault();
                    var StuId = "CURR-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public new List<Entity.SMS_GetAllCurrencyRateTypeDetails_Result> GetAllCurrencyRateTypeDetails()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCurrencyRateTypeDetails_Result>();
                    List = context.SMS_GetAllCurrencyRateTypeDetails().ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.CurrencyRateTypeMaster GetCurrencyRateTypeDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.CurrencyRateTypeMasters.Where(x => x.CurrencyRateType_ID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteCurrencyRateType(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.CurrencyRateTypeMasters.Where(x => x.CurrencyRateType_ID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Loan Record Type
        protected int UpdateLoanRecordTypeDetail(BusinessObject.Module.IncomeModuleInfo.LoanRecordType Obj_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Obj_.LoanRecordTypeMasters.LoanRecordTypeID == 0)
                    {

                        Obj_.LoanRecordTypeMasters.CreatedAt = DateTime.Now;
                        Obj_.LoanRecordTypeMasters.CreatedBy = UserId;
                        Obj_.LoanRecordTypeMasters.IsDeleted = false;
                        context.LoanRecordTypeMasters.Add(Obj_.LoanRecordTypeMasters);
                        context.SaveChanges();
                        id = Obj_.LoanRecordTypeMasters.LoanRecordTypeID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.LoanRecordTypeMasters.Where(x => x.LoanRecordTypeID == Obj_.LoanRecordTypeMasters.LoanRecordTypeID).FirstOrDefault();
                        
                        obj.LoanRecordTypeLoanTerms = Obj_.LoanRecordTypeMasters.LoanRecordTypeLoanTerms;
                        obj.LoanRecordTypeAmount = Obj_.LoanRecordTypeMasters.LoanRecordTypeAmount;
                        obj.LoanRecordTypeNumberOfLoan = Obj_.LoanRecordTypeMasters.LoanRecordTypeNumberOfLoan;

                        obj.LoanRecordTypeOneInstallmentAmount = Obj_.LoanRecordTypeMasters.LoanRecordTypeOneInstallmentAmount;
                        obj.LoanRecordTypeTenureOfLoan = Obj_.LoanRecordTypeMasters.LoanRecordTypeTenureOfLoan;
                        obj.LoanRecordTypeTotalLoanAmount = Obj_.LoanRecordTypeMasters.LoanRecordTypeTotalLoanAmount;

                        obj.LoanRecordTypeTotalPayment = Obj_.LoanRecordTypeMasters.LoanRecordTypeTotalPayment;
                        obj.LoanRecordTypeRemainingAmount = Obj_.LoanRecordTypeMasters.LoanRecordTypeRemainingAmount;
                        obj.LoanRecordTypeCreditorsName = Obj_.LoanRecordTypeMasters.LoanRecordTypeCreditorsName;

                        obj.LoanRecordTypeCreditorsMobileNo = Obj_.LoanRecordTypeMasters.LoanRecordTypeCreditorsMobileNo;
                        obj.LoanRecordTypeCreditorsAddress = Obj_.LoanRecordTypeMasters.LoanRecordTypeCreditorsAddress;
                        obj.LoanRecordTypeGuarantorName = Obj_.LoanRecordTypeMasters.LoanRecordTypeGuarantorName;

                        obj.LoanRecordTypeGuarantorMobileNo = Obj_.LoanRecordTypeMasters.LoanRecordTypeGuarantorMobileNo;
                        obj.LoanRecordTypeGuarantorAddress = Obj_.LoanRecordTypeMasters.LoanRecordTypeGuarantorAddress;

                        obj.ModifiedAt = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetLoanRecordTypeCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetLoanRecordTypeCount().FirstOrDefault();
                    var StuId = "LRT-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public new List<Entity.SMS_GetAllLoanRecordTypeDetails_Result> GetAllLoanRecordTypeDetails()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllLoanRecordTypeDetails_Result>();
                    List = context.SMS_GetAllLoanRecordTypeDetails().ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.LoanRecordTypeMaster GetLoanRecordTypeDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.LoanRecordTypeMasters.Where(x => x.LoanRecordTypeID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteLoanRecordType(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.LoanRecordTypeMasters.Where(x => x.LoanRecordTypeID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region About Info Detail

        protected int UpdateAboutInfoDetail(Entity.AboutInfoDetail ObjAboutInfoDetail_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ObjAboutInfoDetail_.AboutInfoDetailID == 0)
                    {

                        ObjAboutInfoDetail_.CreatedDate = DateTime.Now;
                        ObjAboutInfoDetail_.CreatedBy = UserId;
                        ObjAboutInfoDetail_.IsDeleted = false;
                        context.AboutInfoDetails.Add(ObjAboutInfoDetail_);
                        context.SaveChanges();
                        id = ObjAboutInfoDetail_.AboutInfoDetailID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.AboutInfoDetails.Where(x => x.AboutInfoDetailID == ObjAboutInfoDetail_.AboutInfoDetailID).FirstOrDefault();
                        obj.AboutInfoDetailName = ObjAboutInfoDetail_.AboutInfoDetailName;               
                        obj.AboutInfoDetailDescriptions = ObjAboutInfoDetail_.AboutInfoDetailDescriptions;

                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetAboutInfoDetailCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetAboutInfoDetailCount().FirstOrDefault();
                    var StuId = "ABT-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public Entity.AboutInfoDetail GetAboutInfoDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.AboutInfoDetails.Where(x => x.AboutInfoDetailID == id).FirstOrDefault();
                    return List;
                }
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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllAboutInfoDetailDetails_Result>();
                    List = context.SMS_GetAllAboutInfoDetailDetails().ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteAboutInfoRecord(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.AboutInfoDetails.Where(x => x.AboutInfoDetailID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Title Info 

        protected int UpdateTitleInfoMaster(Entity.TitleInfoMaster ObjTitleInfoMaster_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ObjTitleInfoMaster_.TitleInfoMasterID == 0)
                    {

                        ObjTitleInfoMaster_.CreatedDate = DateTime.Now;
                        ObjTitleInfoMaster_.CreatedBy = UserId;
                        ObjTitleInfoMaster_.IsDeleted = false;
                        context.TitleInfoMasters.Add(ObjTitleInfoMaster_);
                        context.SaveChanges();
                        id = ObjTitleInfoMaster_.TitleInfoMasterID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.TitleInfoMasters.Where(x => x.TitleInfoMasterID == ObjTitleInfoMaster_.TitleInfoMasterID).FirstOrDefault();
                        obj.TitleInfoMasterName = ObjTitleInfoMaster_.TitleInfoMasterName;
                        obj.TitleInfoMasterDescriptions = ObjTitleInfoMaster_.TitleInfoMasterDescriptions;

                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetTitleInfoMasterCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetTitleInfoMasterCount().FirstOrDefault();
                    var StuId = "TITL-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public Entity.TitleInfoMaster GetTitleInfoMasterbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.TitleInfoMasters.Where(x => x.TitleInfoMasterID == id).FirstOrDefault();
                    return List;
                }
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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllTitleInfoMaster_Result>();
                    List = context.SMS_GetAllTitleInfoMaster().ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteTitleInfoMasters(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.TitleInfoMasters.Where(x => x.TitleInfoMasterID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Assets Info Master

        protected int UpdateAssetsInfoMaster(Entity.AssetsInfoMaster ObjAssetsInfoMaster_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ObjAssetsInfoMaster_.AssetsInfoMasterID == 0)
                    {

                        ObjAssetsInfoMaster_.CreatedDate = DateTime.Now;
                        ObjAssetsInfoMaster_.CreatedBy = UserId;
                        ObjAssetsInfoMaster_.IsDeleted = false;
                        context.AssetsInfoMasters.Add(ObjAssetsInfoMaster_);
                        context.SaveChanges();
                        id = ObjAssetsInfoMaster_.AssetsInfoMasterID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.AssetsInfoMasters.Where(x => x.AssetsInfoMasterID == ObjAssetsInfoMaster_.AssetsInfoMasterID).FirstOrDefault();
                        obj.AssetsName = ObjAssetsInfoMaster_.AssetsName;
                        obj.AssetsDescriptions = ObjAssetsInfoMaster_.AssetsDescriptions;

                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetAssetsInfoMasterCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetAssetsInfoMasterCount().FirstOrDefault();
                    var StuId = "AIM-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public Entity.AssetsInfoMaster GetAssetsInfoMasterbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.AssetsInfoMasters.Where(x => x.AssetsInfoMasterID == id).FirstOrDefault();
                    return List;
                }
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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllAssetsInfoMasterDetails_Result>();
                    List = context.SMS_GetAllAssetsInfoMasterDetails().ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteAssetsInfoMasterRecord(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.AssetsInfoMasters.Where(x => x.AssetsInfoMasterID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Sales Record Info 

        protected int UpdateSalesRecordInfo(Entity.SalesRecordInfo ObjSalesRecordInfo_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ObjSalesRecordInfo_.SalesRecordInfoID == 0)
                    {

                        ObjSalesRecordInfo_.CreatedAt = DateTime.Now;
                        ObjSalesRecordInfo_.CreatedBy = UserId;
                        ObjSalesRecordInfo_.IsDeleted = false;
                        context.SalesRecordInfoes.Add(ObjSalesRecordInfo_);
                        context.SaveChanges();
                        id = ObjSalesRecordInfo_.SalesRecordInfoID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.SalesRecordInfoes.Where(x => x.SalesRecordInfoID == ObjSalesRecordInfo_.SalesRecordInfoID).FirstOrDefault();
                        
                        obj.SalesRecordInfoItemSold = ObjSalesRecordInfo_.SalesRecordInfoItemSold;
                        obj.SalesRecordInfoQuantitySold = ObjSalesRecordInfo_.SalesRecordInfoQuantitySold;

                        obj.SalesRecordInfoSellingPrice = ObjSalesRecordInfo_.SalesRecordInfoSellingPrice;
                        obj.SalesRecordInfoSoldDate = ObjSalesRecordInfo_.SalesRecordInfoSoldDate;

                        obj.SalesRecordInfoSellerMen = ObjSalesRecordInfo_.SalesRecordInfoSellerMen;
                        obj.SalesRecordInfoApprovalSale = ObjSalesRecordInfo_.SalesRecordInfoApprovalSale;

                        obj.SalesRecordInfoBuyerName = ObjSalesRecordInfo_.SalesRecordInfoBuyerName;
                        obj.SalesRecordInfoBuyerAddress = ObjSalesRecordInfo_.SalesRecordInfoBuyerAddress;

                        obj.SalesRecordInfoMobileNumber = ObjSalesRecordInfo_.SalesRecordInfoMobileNumber;
                        obj.SalesRecordInfoWhatsAppNumber = ObjSalesRecordInfo_.SalesRecordInfoWhatsAppNumber;
                        obj.SalesRecordInfoReceiptNo = ObjSalesRecordInfo_.SalesRecordInfoReceiptNo;

                        obj.ModifiedAt = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetSalesRecordInfoCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetSalesRecordInfoCount().FirstOrDefault();
                    var StuId = "SRI-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public Entity.SalesRecordInfo GetSalesRecordInfobyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.SalesRecordInfoes.Where(x => x.SalesRecordInfoID == id).FirstOrDefault();
                    return List;
                }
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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllSalesRecordInfoDetails_Result>();
                    List = context.SMS_GetAllSalesRecordInfoDetails().ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteSalesRecordInfos(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.SalesRecordInfoes.Where(x => x.SalesRecordInfoID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Property Type Master

        protected int UpdatePropertyTypeMaster(Entity.PropertyTypeMaster ObjPropertyTypeMaster_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ObjPropertyTypeMaster_.PropertyTypeMasterID == 0)
                    {

                        ObjPropertyTypeMaster_.CreatedDate = DateTime.Now;
                        ObjPropertyTypeMaster_.CreatedBy = UserId;
                        ObjPropertyTypeMaster_.IsDeleted = false;
                        context.PropertyTypeMasters.Add(ObjPropertyTypeMaster_);
                        context.SaveChanges();
                        id = ObjPropertyTypeMaster_.PropertyTypeMasterID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.PropertyTypeMasters.Where(x => x.PropertyTypeMasterID == ObjPropertyTypeMaster_.PropertyTypeMasterID).FirstOrDefault();
                        obj.PropertyTypeName = ObjPropertyTypeMaster_.PropertyTypeName;
                        obj.PropertyTypeDescriptions = ObjPropertyTypeMaster_.PropertyTypeDescriptions;

                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetPropertyTypeMasterCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetPropertyTypeMasterCount().FirstOrDefault();
                    var StuId = "PTM-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public Entity.PropertyTypeMaster GetPropertyTypeMasterbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.PropertyTypeMasters.Where(x => x.PropertyTypeMasterID == id).FirstOrDefault();
                    return List;
                }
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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllPropertyTypeMasterDetails_Result>();
                    List = context.SMS_GetAllPropertyTypeMasterDetails().ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeletePropertyTypeMasterRecord(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.PropertyTypeMasters.Where(x => x.PropertyTypeMasterID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Commodity Type Master

        protected int UpdateCommodityTypeMaster(Entity.CommodityTypeMaster ObjCommodityTypeMaster_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ObjCommodityTypeMaster_.CommodityTypeMasterID == 0)
                    {

                        ObjCommodityTypeMaster_.CreatedDate = DateTime.Now;
                        ObjCommodityTypeMaster_.CreatedBy = UserId;
                        ObjCommodityTypeMaster_.IsDeleted = false;
                        context.CommodityTypeMasters.Add(ObjCommodityTypeMaster_);
                        context.SaveChanges();
                        id = ObjCommodityTypeMaster_.CommodityTypeMasterID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.CommodityTypeMasters.Where(x => x.CommodityTypeMasterID == ObjCommodityTypeMaster_.CommodityTypeMasterID).FirstOrDefault();
                        obj.CommodityTypeName = ObjCommodityTypeMaster_.CommodityTypeName;
                        obj.CommodityTypeDescriptions = ObjCommodityTypeMaster_.CommodityTypeDescriptions;

                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetCommodityTypeMasterCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetCommodityTypeMasterCount().FirstOrDefault();
                    var StuId = "CTM-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public Entity.CommodityTypeMaster GetCommodityTypeMasterbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.CommodityTypeMasters.Where(x => x.CommodityTypeMasterID == id).FirstOrDefault();
                    return List;
                }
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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCommodityTypeMasterDetails_Result>();
                    List = context.SMS_GetAllCommodityTypeMasterDetails().ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteCommodityTypeMasterRecord(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.CommodityTypeMasters.Where(x => x.CommodityTypeMasterID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Services Type Master

        protected int UpdateServicesTypeMaster(Entity.ServicesTypeMaster ObjServicesTypeMaster_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ObjServicesTypeMaster_.ServicesTypeMasterID == 0)
                    {

                        ObjServicesTypeMaster_.CreatedDate = DateTime.Now;
                        ObjServicesTypeMaster_.CreatedBy = UserId;
                        ObjServicesTypeMaster_.IsDeleted = false;
                        context.ServicesTypeMasters.Add(ObjServicesTypeMaster_);
                        context.SaveChanges();
                        id = ObjServicesTypeMaster_.ServicesTypeMasterID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.ServicesTypeMasters.Where(x => x.ServicesTypeMasterID == ObjServicesTypeMaster_.ServicesTypeMasterID).FirstOrDefault();
                        obj.ServicesTypeName = ObjServicesTypeMaster_.ServicesTypeName;
                        obj.ServicesTypeDescriptions = ObjServicesTypeMaster_.ServicesTypeDescriptions;

                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetServicesTypeMasterCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetServicesTypeMasterCount().FirstOrDefault();
                    var StuId = "STM-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public Entity.ServicesTypeMaster GetServicesTypeMasterbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.ServicesTypeMasters.Where(x => x.ServicesTypeMasterID == id).FirstOrDefault();
                    return List;
                }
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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllServicesTypeMasterDetails_Result>();
                    List = context.SMS_GetAllServicesTypeMasterDetails().ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteServicesTypeMasterRecord(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.ServicesTypeMasters.Where(x => x.ServicesTypeMasterID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Amount Record Info
        protected int UpdateAmountRecordDetail(BusinessObject.Module.IncomeModuleInfo.LoanRecordType Obj_, int UserId, out int id)
        {
            id = 0;
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                using (var transaction = context.Database.BeginTransaction())
                {
                    try
                    {
                        bool isNew = Obj_.AmountRecordsInfos.AmountRecordID == 0;

                        if (isNew)
                        {
                            // ==============================
                            // 1️⃣ Prepare New AmountRecord
                            // ==============================
                            Obj_.AmountRecordsInfos.CreatedAt = DateTime.Now;
                            Obj_.AmountRecordsInfos.CreatedBy = UserId;
                            Obj_.AmountRecordsInfos.IsDeleted = false;

                            context.AmountRecordsInfoes.Add(Obj_.AmountRecordsInfos);
                            context.SaveChanges(); // Save first to get ID
                            id = Obj_.AmountRecordsInfos.AmountRecordID;

                            // ==============================
                            // 2️⃣ Insert Ledger Entries
                            // ==============================
                            InsertGeneralLedgerTransaction(
                                context,
                                Obj_.AmountRecordsInfos.AmountRecordCode,
                                DateTime.Now,
                                Obj_.AmountRecordsInfos.AmountRecordAccountNoDebit,
                                Obj_.AmountRecordsInfos.AmountRecordAccountNoCredit,
                                Obj_.AmountRecordsInfos.AmountRecordAccountTransferAmountCredit ?? 0,
                                Obj_.AmountRecordsInfos.CurrencyID ?? 166, // fallback
                                UserId
                            );
                            if (Obj_.AmountRecordsInfos.AmountRecordID != 0)
                            {
                                decimal amount = Obj_.AmountRecordsInfos.AmountRecordAccountTransferAmountCredit ?? 0;

                                // 🔹 Debit Account
                                var GLAccounts = context.GeneralLedgerAccounts
                                    .FirstOrDefault(x => x.LedgerAccount == Obj_.AmountRecordsInfos.AmountRecordAccountNoDebit);

                                if (GLAccounts == null)
                                    throw new Exception("Debit Ledger Account not found");

                                decimal currentBalanceDebit = GLAccounts.Balance ?? 0;
                                GLAccounts.Balance = currentBalanceDebit + amount;
                                GLAccounts.ModifiedAt = DateTime.Now;
                                GLAccounts.ModifiedBy = UserId;

                                // 🔹 Credit Account
                                var GLAccountsTo = context.GeneralLedgerAccounts
                                    .FirstOrDefault(x => x.LedgerAccount == Obj_.AmountRecordsInfos.AmountRecordAccountNoCredit);

                                if (GLAccountsTo == null)
                                    throw new Exception("Credit Ledger Account not found");

                                decimal currentBalanceCredit = GLAccountsTo.Balance ?? 0;
                                GLAccountsTo.Balance = currentBalanceCredit - amount;
                                GLAccountsTo.ModifiedAt = DateTime.Now;
                                GLAccountsTo.ModifiedBy = UserId;

                                // ✅ Save once (better performance)
                                context.SaveChanges();
                            }

                            // Commit Transaction
                            transaction.Commit();
                            return 1;
                        }
                        else
                        {
                            // ==============================
                            // 3️⃣ Update Existing AmountRecord
                            // ==============================
                            var existingRecord = context.AmountRecordsInfoes
                                .FirstOrDefault(x => x.AmountRecordID == Obj_.AmountRecordsInfos.AmountRecordID);

                            if (existingRecord == null)
                                throw new Exception("AmountRecord not found for update");

                            // Update properties
                            existingRecord.CurrencyID = Obj_.AmountRecordsInfos.CurrencyID;
                            existingRecord.Amount = Obj_.AmountRecordsInfos.Amount;
                            existingRecord.TitleInfoID = Obj_.AmountRecordsInfos.TitleInfoID;
                            existingRecord.Duration = Obj_.AmountRecordsInfos.Duration;
                            existingRecord.KindOfKhums = Obj_.AmountRecordsInfos.KindOfKhums;
                            existingRecord.TotalInstallments = Obj_.AmountRecordsInfos.TotalInstallments;
                            existingRecord.AboutInfoID = Obj_.AmountRecordsInfos.AboutInfoID;
                            existingRecord.AboutDetails = Obj_.AmountRecordsInfos.AboutDetails;

                            existingRecord.PaymentMethodType = Obj_.AmountRecordsInfos.PaymentMethodType;
                            existingRecord.Detail = Obj_.AmountRecordsInfos.Detail;
                            existingRecord.BankName = Obj_.AmountRecordsInfos.BankName;
                            existingRecord.Branch = Obj_.AmountRecordsInfos.Branch;
                            existingRecord.BankAccountNumber = Obj_.AmountRecordsInfos.BankAccountNumber;
                            existingRecord.PaymentMethodTypeDate = Obj_.AmountRecordsInfos.PaymentMethodTypeDate;

                            existingRecord.PayerDetailType = Obj_.AmountRecordsInfos.PayerDetailType;
                            existingRecord.PayerNameOfPerson = Obj_.AmountRecordsInfos.PayerNameOfPerson;
                            existingRecord.Area = Obj_.AmountRecordsInfos.Area;
                            existingRecord.PayerMobileNumber = Obj_.AmountRecordsInfos.PayerMobileNumber;
                            existingRecord.PayerWhatsAppNumber = Obj_.AmountRecordsInfos.PayerWhatsAppNumber;

                            existingRecord.ReceiptNumber = Obj_.AmountRecordsInfos.ReceiptNumber;
                            existingRecord.ReceiptType = Obj_.AmountRecordsInfos.ReceiptType;
                            existingRecord.ReceiptNameOfPerson = Obj_.AmountRecordsInfos.ReceiptNameOfPerson;
                            existingRecord.ReceiptMobileNumber = Obj_.AmountRecordsInfos.ReceiptMobileNumber;
                            existingRecord.ReceiptWhatsAppNumber = Obj_.AmountRecordsInfos.ReceiptWhatsAppNumber;
                            existingRecord.FinanceDepartmentOffice = Obj_.AmountRecordsInfos.FinanceDepartmentOffice;
                            existingRecord.ReceiptReceiveDate = Obj_.AmountRecordsInfos.ReceiptReceiveDate;

                            existingRecord.ModifiedAt = DateTime.Now;
                            existingRecord.ModifiedBy = UserId;

                            context.SaveChanges(); // Save updates

                            transaction.Commit();
                            id = existingRecord.AmountRecordID;
                            return 2;
                        }
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        // ==============================
        // Ledger Insert Method
        // ==============================
        private void InsertGeneralLedgerTransaction(
            Entity.InventoryManagementEntities context,
            string transCode,
            DateTime transDate,
            string accountNoFrom,
            string accountNoTo,
            decimal amount,
            int currencyId,
            int userId)
        {
            if (string.IsNullOrWhiteSpace(accountNoFrom) || string.IsNullOrWhiteSpace(accountNoTo))
                throw new ArgumentException("Ledger accounts cannot be empty");

            // 🔹 Last Balances
            decimal lastBalanceFrom = context.GeneralLedgerTransations
                .Where(x => x.LedgerAccount == accountNoFrom)
                .OrderByDescending(x => x.Gen_Led_Trans_ID)
                .Select(x => (decimal?)x.Balance)
                .FirstOrDefault() ?? 0;

            decimal lastBalanceTo = context.GeneralLedgerTransations
                .Where(x => x.LedgerAccount == accountNoTo)
                .OrderByDescending(x => x.Gen_Led_Trans_ID)
                .Select(x => (decimal?)x.Balance)
                .FirstOrDefault() ?? 0;

            decimal newBalanceFrom = lastBalanceFrom + amount;   // Debit
            decimal newBalanceTo = lastBalanceTo - amount;       // Credit

            // 🔹 Credit Entry (Account To)
            var creditEntry = context.GeneralLedgerTransations.Create();
            creditEntry.Gen_Led_Trans_Code = transCode;
            creditEntry.Gen_Led_Trans_Type = "کیش اکاؤنٹ";
            creditEntry.Gen_Led_Trans_DateTime = DateTime.Now.ToString("MMM dd yyyy  h:mmtt", CultureInfo.InvariantCulture);  // keep DateTime type
            creditEntry.LedgerAccount = accountNoTo;
            creditEntry.CashType = "Credit";
            creditEntry.Amount = amount;
            creditEntry.Balance = newBalanceTo;
            creditEntry.CurrencyID = currencyId;
            creditEntry.IsDeleted = false;
            creditEntry.Description = "Add Amount Record";
            creditEntry.CreatedAt = DateTime.Now;
            creditEntry.CreatedBy = userId;

            // 🔹 Debit Entry (Account From)
            var debitEntry = context.GeneralLedgerTransations.Create();
            debitEntry.Gen_Led_Trans_Code = transCode;
            debitEntry.Gen_Led_Trans_Type = "ادائیگی";
            debitEntry.Gen_Led_Trans_DateTime = DateTime.Now.ToString("MMM dd yyyy  h:mmtt", CultureInfo.InvariantCulture);
            debitEntry.LedgerAccount = accountNoFrom;
            debitEntry.CashType = "Debit";
            debitEntry.Amount = amount;
            debitEntry.Balance = newBalanceFrom;
            debitEntry.CurrencyID = currencyId;
            debitEntry.IsDeleted = false;
            debitEntry.Description = "Add Amount Record";
            debitEntry.CreatedAt = DateTime.Now;
            debitEntry.CreatedBy = userId;

            // Add both entries in same context
            context.GeneralLedgerTransations.Add(creditEntry);
            context.GeneralLedgerTransations.Add(debitEntry);
            context.SaveChanges();
        }

        public new string GetAmountRecordsInfoCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetAmountRecordsInfoCount().FirstOrDefault();
                    var StuId = "AR-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }
        public new List<Entity.SMS_GetAllAmountRecordDetails_Result> GetAllAmountRecordDetails()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllAmountRecordDetails_Result>();
                    List = context.SMS_GetAllAmountRecordDetails().ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public Entity.AmountRecordsInfo GetAmountRecordsDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.AmountRecordsInfoes.Where(x => x.AmountRecordID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        protected bool DeleteAmountRecord(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.AmountRecordsInfoes.Where(x => x.AmountRecordID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Assets Info Record Info
        protected int UpdateAssetsInfoRecordDetail(Entity.AssetsRecordsInfo Obj_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Obj_.AssetsRecordID == 0)
                    {

                        Obj_.CreatedAt = DateTime.Now;
                        Obj_.CreatedBy = UserId;
                        Obj_.IsDeleted = false;
                        context.AssetsRecordsInfoes.Add(Obj_);
                        context.SaveChanges();
                        id = Obj_.AssetsRecordID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.AssetsRecordsInfoes.Where(x => x.AssetsRecordID == Obj_.AssetsRecordID).FirstOrDefault();
                        
                        obj.AssetsInfoMasterID = Obj_.AssetsInfoMasterID;
                        obj.Units = Obj_.Units;
                        obj.Quanity = Obj_.Quanity;
                        obj.PropertySale = Obj_.PropertySale;
                        obj.EstimatedPrice = Obj_.EstimatedPrice;
                        obj.PropertySold = Obj_.PropertySold;
                        obj.SellingPrice = Obj_.SellingPrice;
                        obj.Transferor = Obj_.Transferor;
                        obj.ReceivedNameOfPerson = Obj_.ReceivedNameOfPerson;
                        obj.ReceiveDate = Obj_.ReceiveDate;
                        obj.AssetLocation = Obj_.AssetLocation;
                        obj.TitleInfoID = Obj_.TitleInfoID;
                        obj.AboutInfoID = Obj_.AboutInfoID;
                        obj.ReceiptNumber = Obj_.ReceiptNumber;
                        obj.ReceiptNameOfPerson = Obj_.ReceiptNameOfPerson;                        
                        obj.ModifiedAt = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new string GetAssetsInfoRecordsInfoCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetAssetsRecordsInfoCount().FirstOrDefault();
                    var StuId = "AR-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }
        public new List<Entity.SMS_GetAllAssetsRecordsInfoDetail_Result> GetAllAssetsInfoRecordDetails()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllAssetsRecordsInfoDetail_Result>();
                    List = context.SMS_GetAllAssetsRecordsInfoDetail().ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public Entity.AssetsRecordsInfo GetAssetsInfoRecordsDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.AssetsRecordsInfoes.Where(x => x.AssetsRecordID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        protected bool DeleteAssetsInfoRecord(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.AssetsRecordsInfoes.Where(x => x.AssetsRecordID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Commodity Info Record Info
        protected int UpdateCommodityInfoRecordDetail(Entity.CommodityRecordsInfo Obj_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Obj_.CommodityRecordID == 0)
                    {

                        Obj_.CreatedAt = DateTime.Now;
                        Obj_.CreatedBy = UserId;
                        Obj_.IsDeleted = false;
                        context.CommodityRecordsInfoes.Add(Obj_);
                        context.SaveChanges();
                        id = Obj_.CommodityRecordID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.CommodityRecordsInfoes.Where(x => x.CommodityRecordID == Obj_.CommodityRecordID).FirstOrDefault();

                        obj.CommodityMasterID = Obj_.CommodityMasterID;
                        obj.Units = Obj_.Units;
                        obj.Quanity = Obj_.Quanity;                        
                        obj.Transferor = Obj_.Transferor;
                        obj.ReceivedNameOfPerson = Obj_.ReceivedNameOfPerson;
                        obj.ReceiveDate = Obj_.ReceiveDate;
                        obj.CommodityLocation = Obj_.CommodityLocation;
                        obj.TitleInfoID = Obj_.TitleInfoID;
                        obj.AboutInfoID = Obj_.AboutInfoID;
                        obj.ReceiptNumber = Obj_.ReceiptNumber;
                        obj.ReceiptNameOfPerson = Obj_.ReceiptNameOfPerson;
                        obj.ModifiedAt = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new string GetCommodityInfoRecordsInfoCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetCommodityRecordsInfoCount().FirstOrDefault();
                    var StuId = "AR-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }
        public new List<Entity.SMS_GetAllCommodityRecordsInfoDetail_Result> GetAllCommodityInfoRecordDetails()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCommodityRecordsInfoDetail_Result>();
                    List = context.SMS_GetAllCommodityRecordsInfoDetail().ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public Entity.CommodityRecordsInfo GetCommodityInfoRecordsDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.CommodityRecordsInfoes.Where(x => x.CommodityRecordID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        protected bool DeleteCommodityInfoRecord(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.CommodityRecordsInfoes.Where(x => x.CommodityRecordID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Services Info Record Info
        protected int UpdateServicesInfoRecordDetail(Entity.ServicesRecordsInfo Obj_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Obj_.ServicesRecordID == 0)
                    {

                        Obj_.CreatedAt = DateTime.Now;
                        Obj_.CreatedBy = UserId;
                        Obj_.IsDeleted = false;
                        context.ServicesRecordsInfoes.Add(Obj_);
                        context.SaveChanges();
                        id = Obj_.ServicesRecordID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.ServicesRecordsInfoes.Where(x => x.ServicesRecordID == Obj_.ServicesRecordID).FirstOrDefault();

                        obj.ServicesMasterID = Obj_.ServicesMasterID;
                        obj.VolunteerName = Obj_.VolunteerName;
                        obj.MobileNumber = Obj_.MobileNumber;
                        obj.PeriodOfService = Obj_.PeriodOfService;
                        obj.Compensation = Obj_.Compensation;
                        obj.StartDate = Obj_.StartDate;
                        obj.EndDate = Obj_.EndDate;                        
                        obj.ModifiedAt = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new string GetServicesInfoRecordsInfoCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetServicesRecordsInfoCount().FirstOrDefault();
                    var StuId = "SR-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }
        public new List<Entity.SMS_GetAllServicesRecordsInfoDetail_Result> GetAllServicesInfoRecordDetails()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllServicesRecordsInfoDetail_Result>();
                    List = context.SMS_GetAllServicesRecordsInfoDetail().ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public Entity.ServicesRecordsInfo GetServicesInfoRecordsDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.ServicesRecordsInfoes.Where(x => x.ServicesRecordID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        protected bool DeleteServicesInfoRecord(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.ServicesRecordsInfoes.Where(x => x.ServicesRecordID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Property Info Record Info
        protected int UpdatePropertyInfoRecordDetail(Entity.PropertyRecordsInfo Obj_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Obj_.PropertyRecordID == 0)
                    {

                        Obj_.CreatedAt = DateTime.Now;
                        Obj_.CreatedBy = UserId;
                        Obj_.IsDeleted = false;
                        context.PropertyRecordsInfoes.Add(Obj_);
                        context.SaveChanges();
                        id = Obj_.PropertyRecordID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.PropertyRecordsInfoes.Where(x => x.PropertyRecordID == Obj_.PropertyRecordID).FirstOrDefault();

                        obj.PropertyTypeMasterID = Obj_.PropertyTypeMasterID;
                        obj.Units = Obj_.Units;
                        obj.NumberOfQuanity = Obj_.NumberOfQuanity;
                        obj.CurrentConditionOfProperty = Obj_.CurrentConditionOfProperty;
                        obj.EstimatedPrice = Obj_.EstimatedPrice;
                        obj.NumberOfChildren = Obj_.NumberOfChildren;
                        obj.Address = Obj_.Address;
                        obj.CityID = Obj_.CityID;
                        obj.OwnershipRights = Obj_.OwnershipRights;
                        obj.OwnershipRightsDetail = Obj_.OwnershipRightsDetail;
                        obj.PermanentAddress = Obj_.PermanentAddress;
                        obj.TemporaryAddress = Obj_.TemporaryAddress;
                        obj.MobileNumber = Obj_.MobileNumber;
                        obj.WhatsAppNumber = Obj_.WhatsAppNumber;
                        obj.Transferor = Obj_.Transferor;
                        obj.ReceiptNameOfPerson = Obj_.ReceiptNameOfPerson;
                        obj.ReceiptDate = Obj_.ReceiptDate;
                        obj.OriginalDocumentsReceipt = Obj_.OriginalDocumentsReceipt;
                        obj.OriginalDocumentsLocation = Obj_.OriginalDocumentsLocation;
                        obj.Registry = Obj_.Registry;
                        obj.StatementOwnershipRights = Obj_.StatementOwnershipRights;
                        obj.ModifiedAt = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new string GetPropertyInfoRecordsInfoCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetPropertyRecordsInfoCount().FirstOrDefault();
                    var StuId = "PRI-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }
        public new List<Entity.SMS_GetAllPropertyRecordsInfoDetail_Result> GetAllPropertyInfoRecordDetails()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllPropertyRecordsInfoDetail_Result>();
                    List = context.SMS_GetAllPropertyRecordsInfoDetail().ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public Entity.PropertyRecordsInfo GetPropertyInfoRecordsDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.PropertyRecordsInfoes.Where(x => x.PropertyRecordID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        protected bool DeletePropertyInfoRecord(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.PropertyRecordsInfoes.Where(x => x.PropertyRecordID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

    }
}

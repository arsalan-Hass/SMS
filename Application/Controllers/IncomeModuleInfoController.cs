using REPPortal.Content.Texts;
using REPPortal.Helpers;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class IncomeModuleInfoController : BaseController

    {      
        #region Currency Rate Type

        public ActionResult CurrencyRateTypeList()
        {
            return View();
        }

        public ActionResult CurrencyRateTypeAddEdit(int? id)
        {
            BusinessObject.Module.IncomeModuleInfo.CurrencyRateType Model = new BusinessObject.Module.IncomeModuleInfo.CurrencyRateType();
            BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            if (id == null)
            {                
                ViewBag.Heading = RHome.AddCurrencyRateTypeTittle;                
                Model.Currency = Obj_bl.GetCurrency();
                return View(Model);
            }
            else
            {
                ViewBag.Heading = RHome.UpdateCurrencyRates;
                // var Item = blProject.GetProjectbyId(id);
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Model.CurrencyRateTypeMasters = blDocument.GetCurrencyRateTypeDetailbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Model.CurrencyRateTypeMasters.CurrencyRateType_ID;
                Model.Currency = Obj_bl.GetCurrency();
                return View(Model);
            }

        }

        [HttpPost]
        public JsonResult CurrencyRateTypeSaveAddEdit(BusinessObject.Module.IncomeModuleInfo.CurrencyRateType Obj_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var result = blIncomeModuleInfo.UpdateCurrencyRateTypeDetail(Obj_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AddCurrencyRateTypeMsg;
            }
            else
            {
                Msg = RHome.UpdateCurrencyRateTypeMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetCurrencyRateTypeCounts()
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var Count = blDocument.GetCurrencyRateTypeCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllCurrencyRateTypeDetail()
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();

            var check = blIncomeModuleInfo.GetAllCurrencyRateTypeDetails();
            foreach (var item in check)
            {
                item.CreatedAt = item.CreatedAt.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CurrencyRateTypeRecordDeletes(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var result = blDocument.DeleteCurrencyRateType(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion

        #region Loan Record Type

        public ActionResult LoanRecordTypeList()
        {
            return View();
        }

        public ActionResult LoanRecordTypeAddEdit(int? id)
        {
            BusinessObject.Module.IncomeModuleInfo.LoanRecordType Model = new BusinessObject.Module.IncomeModuleInfo.LoanRecordType();
            BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            if (id == null)
            {
                ViewBag.Heading = RHome.AddLoanRecordTypeTittle;               
                return View(Model);
            }
            else
            {
                ViewBag.Heading = RHome.UpdateLoanRecords;
                // var Item = blProject.GetProjectbyId(id);
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Model.LoanRecordTypeMasters = blDocument.GetLoanRecordTypeDetailbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Model.LoanRecordTypeMasters.LoanRecordTypeID;               
                return View(Model);
            }

        }

        [HttpPost]
        public JsonResult LoanRecordTypeSaveAddEdit(BusinessObject.Module.IncomeModuleInfo.LoanRecordType Obj_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var result = blIncomeModuleInfo.UpdateLoanRecordTypeDetail(Obj_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AddLoanRecordTypeMsg;
            }
            else
            {
                Msg = RHome.UpdateLoanRecordTypeMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetLoanRecordTypeCounts()
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var Count = blDocument.GetLoanRecordTypeCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllLoanRecordTypeDetail()
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();

            var check = blIncomeModuleInfo.GetAllLoanRecordTypeDetails();
            foreach (var item in check)
            {
                if (item.LoanRecordTypeLoanTerms == "HandsDown")
                {
                    item.LoanRecordTypeLoanTerms = RHome.HandsDown;
                }
                else if (item.LoanRecordTypeLoanTerms == "Khums")
                {
                    item.LoanRecordTypeLoanTerms = RHome.Khums;
                }
                else if (item.LoanRecordTypeLoanTerms == "Cooperation")
                {
                    item.LoanRecordTypeLoanTerms = RHome.Cooperation;
                }
                else
                {
                    item.LoanRecordTypeLoanTerms = RHome.Debt;
                }
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult LoanRecordTypeRecordDeletes(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var result = blDocument.DeleteLoanRecordType(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion

        #region About Info Detail
        public ActionResult AboutInfoRecordList()
        {
            return View();
        }

        public ActionResult AboutInfoRecordAddEdit(int? id)
        {
            if (id == null)
            {
                ViewBag.Heading = RHome.AddAboutInfoDetailTittle;
                Entity.AboutInfoDetail obj = new Entity.AboutInfoDetail();
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                ViewBag.Heading = RHome.UpdateAboutInfoDetailTittle;
                // var Item = blProject.GetProjectbyId(id);
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.AboutInfoDetail obj = blIncomeModuleInfo.GetAboutInfoDetailbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.AboutInfoDetailID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult AboutInfoDetailSaveAddEdit(Entity.AboutInfoDetail ObjAboutInfoRecord_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var result = blIncomeModuleInfo.UpdateAboutInfoDetail(ObjAboutInfoRecord_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.FormAddMsg;
            }
            else
            {
                Msg = RHome.FormUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAboutInfoDetailCounts()
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var Count = blIncomeModuleInfo.GetAboutInfoDetailCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllAboutInfoRecordDetail()
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();

            var check = blIncomeModuleInfo.GetAllAboutInfoDetails();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult AboutInfoRecordDeletes(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var result = blDocument.DeleteAboutInfoRecord(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }
        #endregion

        #region Title Info 
        public ActionResult TitleInfoMasterList()
        {
            return View();
        }

        public ActionResult TitleInfoMasterAddEdit(int? id)
        {
            if (id == null)
            {
                ViewBag.Heading = RHome.AddTitleInfo;
                Entity.TitleInfoMaster obj = new Entity.TitleInfoMaster();
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                ViewBag.Heading = RHome.UpdateTitleInfo;
                // var Item = blProject.GetProjectbyId(id);
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.TitleInfoMaster obj = blIncomeModuleInfo.GetTitleInfoMasterbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.TitleInfoMasterID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult TitleInfoMasterSaveAddEdit(Entity.TitleInfoMaster ObjTitleInfoMaster_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var result = blIncomeModuleInfo.UpdateTitleInfoMaster(ObjTitleInfoMaster_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.FormAddMsg;
            }
            else
            {
                Msg = RHome.FormUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetTitleInfoMasterCounts()
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var Count = blIncomeModuleInfo.GetTitleInfoMasterCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllTitleInfoMasterDetail()
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();

            var check = blIncomeModuleInfo.GetAllTitleInfoMasters();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult TitleInfoMasterDeletes(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var result = blDocument.DeleteTitleInfoMasters(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }
        #endregion

        #region Sales Record Info
        public ActionResult SalesRecordInfoList()
        {
            return View();
        }

        public ActionResult SalesRecordInfoAddEdit(int? id)
        {
            if (id == null)
            {
                ViewBag.Heading = RHome.AddSalesRecordsTitle;
                Entity.SalesRecordInfo obj = new Entity.SalesRecordInfo();
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                ViewBag.Heading = RHome.UpdateSalesRecordsTitle;
                // var Item = blProject.GetProjectbyId(id);
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.SalesRecordInfo obj = blIncomeModuleInfo.GetSalesRecordInfobyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.SalesRecordInfoID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult SalesRecordInfoSaveAddEdit(Entity.SalesRecordInfo ObjSalesRecordInfo_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var result = blIncomeModuleInfo.UpdateSalesRecordInfo(ObjSalesRecordInfo_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.FormAddMsg;
            }
            else
            {
                Msg = RHome.FormUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetSalesRecordInfoCounts()
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var Count = blIncomeModuleInfo.GetSalesRecordInfoCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllSalesRecordInfoDetails()
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();

            var check = blIncomeModuleInfo.GetAllSalesRecordInfoDetail();
            foreach (var item in check)
            {
                item.CreatedAt = item.CreatedAt.Value.Date;
                if (item.SalesRecordInfoItemSold == "Gender")
                {
                    item.SalesRecordInfoItemSold = RHome.Gender;
                }
                else if (item.SalesRecordInfoItemSold == "Asset")
                {
                    item.SalesRecordInfoItemSold = RHome.Asset;
                }
                else if (item.SalesRecordInfoItemSold == "Property")
                {
                    item.SalesRecordInfoItemSold = RHome.Property;
                }
                else
                {
                    item.SalesRecordInfoItemSold = RHome.Junk;
                }
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SalesRecordInfoDeletes(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var result = blDocument.DeleteSalesRecordInfos(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion Cheque Book Issue

        #region Assets Info Master
        public ActionResult AssetsInfoMasterList()
        {
            return View();
        }

        public ActionResult AssetsInfoMasterAddEdit(int? id)
        {
            if (id == null)
            {
                ViewBag.Heading = RHome.AddAsset;
                Entity.AssetsInfoMaster obj = new Entity.AssetsInfoMaster();
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                ViewBag.Heading = RHome.UpdateAsset;
                // var Item = blProject.GetProjectbyId(id);
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.AssetsInfoMaster obj = blIncomeModuleInfo.GetAssetsInfoMasterbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.AssetsInfoMasterID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult AssetsInfoDetailSaveAddEdit(Entity.AssetsInfoMaster ObjAssetsInfoMaster_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var result = blIncomeModuleInfo.UpdateAssetsInfoMaster(ObjAssetsInfoMaster_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.FormAddMsg;
            }
            else
            {
                Msg = RHome.FormUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAssetsInfoMasterCounts()
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var Count = blIncomeModuleInfo.GetAssetsInfoMasterCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllAssetsInfoMasterDetail()
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();

            var check = blIncomeModuleInfo.GetAllAssetsInfoMasters();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult AssetsInfoMasterDeletes(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var result = blDocument.DeleteAssetsInfoMasterRecord(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }
        #endregion

        #region Property Type Master
        public ActionResult PropertyTypeMasterList()
        {
            return View();
        }

        public ActionResult PropertyTypeMasterAddEdit(int? id)
        {
            if (id == null)
            {
                ViewBag.Heading = RHome.AddPropertyType;
                Entity.PropertyTypeMaster obj = new Entity.PropertyTypeMaster();
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                ViewBag.Heading = RHome.UpdatePropertyType;
                // var Item = blProject.GetProjectbyId(id);
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.PropertyTypeMaster obj = blIncomeModuleInfo.GetPropertyTypeMasterbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.PropertyTypeMasterID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult PropertyTypeDetailSaveAddEdit(Entity.PropertyTypeMaster ObjPropertyTypeMaster_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var result = blIncomeModuleInfo.UpdatePropertyTypeMaster(ObjPropertyTypeMaster_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.PropertyTypeAddMsg;
            }
            else
            {
                Msg = RHome.PropertyTypeUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetPropertyTypeMasterCounts()
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var Count = blIncomeModuleInfo.GetPropertyTypeMasterCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllPropertyTypeMasterDetail()
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();

            var check = blIncomeModuleInfo.GetAllPropertyTypeMasters();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult PropertyTypeMasterDeletes(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var result = blDocument.DeletePropertyTypeMasterRecord(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }
        #endregion

        #region Commodity Type Master
        public ActionResult CommodityTypeMasterList()
        {
            return View();
        }

        public ActionResult CommodityTypeMasterAddEdit(int? id)
        {
            if (id == null)
            {
                ViewBag.Heading = RHome.AddCommodityType;
                Entity.CommodityTypeMaster obj = new Entity.CommodityTypeMaster();
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                ViewBag.Heading = RHome.UpdateCommodityType;
                // var Item = blProject.GetProjectbyId(id);
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.CommodityTypeMaster obj = blIncomeModuleInfo.GetCommodityTypeMasterbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.CommodityTypeMasterID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult CommodityTypeDetailSaveAddEdit(Entity.CommodityTypeMaster ObjCommodityTypeMaster_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var result = blIncomeModuleInfo.UpdateCommodityTypeMaster(ObjCommodityTypeMaster_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.CommodityTypeAddMsg;
            }
            else
            {
                Msg = RHome.CommodityTypeUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetCommodityTypeMasterCounts()
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var Count = blIncomeModuleInfo.GetCommodityTypeMasterCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllCommodityTypeMasterDetail()
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();

            var check = blIncomeModuleInfo.GetAllCommodityTypeMasters();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CommodityTypeMasterDeletes(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var result = blDocument.DeleteCommodityTypeMasterRecord(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }
        #endregion

        #region Services Type Master
        public ActionResult ServicesTypeMasterList()
        {
            return View();
        }

        public ActionResult ServicesTypeMasterAddEdit(int? id)
        {
            if (id == null)
            {
                ViewBag.Heading = RHome.AddServiceType;
                Entity.ServicesTypeMaster obj = new Entity.ServicesTypeMaster();
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                ViewBag.Heading = RHome.UpdateServiceType;
                // var Item = blProject.GetProjectbyId(id);
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.ServicesTypeMaster obj = blIncomeModuleInfo.GetServicesTypeMasterbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.ServicesTypeMasterID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult ServicesTypeDetailSaveAddEdit(Entity.ServicesTypeMaster ObjServicesTypeMaster_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var result = blIncomeModuleInfo.UpdateServicesTypeMaster(ObjServicesTypeMaster_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.ServicesTypeAddMsg;
            }
            else
            {
                Msg = RHome.ServicesTypeUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetServicesTypeMasterCounts()
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var Count = blIncomeModuleInfo.GetServicesTypeMasterCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllServicesTypeMasterDetail()
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();

            var check = blIncomeModuleInfo.GetAllServicesTypeMasters();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ServicesTypeMasterDeletes(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var result = blDocument.DeleteServicesTypeMasterRecord(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }
        #endregion

        #region Add Amount Record

        public ActionResult AddAmountRecordList()
        {
            return View();
        }

        public ActionResult AddAmountRecordAddEdit(int? id)
        {
            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();           
            BusinessObject.Module.IncomeModuleInfo.LoanRecordType Model = new BusinessObject.Module.IncomeModuleInfo.LoanRecordType();
            BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            if (id == null)
            {
                Model.Currency = Obj_bl.GetCurrency();
                ViewBag.ListChartOfAccount = blChartOfAccount.GetAllAccountType().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountTypeCode, Text = a.AccountTypeCode + " " + a.AccountTypeDescription }).ToList();
                ViewBag.ListAccountGroup = blChartOfAccount.GetAllAccountGroup().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountGroupCode, Text = a.AccountGroupCode + " " + a.AccountGroupDescription }).ToList();
                ViewBag.ListAccountSubGroup = blChartOfAccount.GetAllAccountSubGroup().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountSubGroupCode, Text = a.AccountSubGroupCode + " " + a.AccountSubGroupDescription }).ToList();
                ViewBag.ListIndividualAccount = blChartOfAccount.GetAllIndividualAccount().Where(x => x.IsDeleted == false).Select(a => new { Value = a.IndividualAccountCode, Text = a.IndividualAccountCode + " " + a.IndividualAccountDescription }).ToList();

                ViewBag.ListTitleInfo = blIncomeModuleInfo.GetAllTitleInfoMasters().Where(x => x.IsDeleted == false).Select(a => new { Value = a.TitleInfoMasterID, Text = a.TitleInfoMasterName }).ToList();
                ViewBag.ListAboutInfo = blIncomeModuleInfo.GetAllAboutInfoDetails().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AboutInfoDetailID, Text = a.AboutInfoDetailName }).ToList();
                ViewBag.Heading = RHome.AddAmountTitle;
                return View(Model);
            }
            else
            {
                ViewBag.Heading = RHome.UpdateAmountTitle;
                // var Item = blProject.GetProjectbyId(id);
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Model.AmountRecordsInfos = blDocument.GetAmountRecordsDetailbyId(id);
                ViewBag.ListChartOfAccount = blChartOfAccount.GetAllAccountType().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountTypeCode, Text = a.AccountTypeCode + " " + a.AccountTypeDescription }).ToList();
                ViewBag.ListAccountGroup = blChartOfAccount.GetAllAccountGroup().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountGroupCode, Text = a.AccountGroupCode + " " + a.AccountGroupDescription }).ToList();
                ViewBag.ListAccountSubGroup = blChartOfAccount.GetAllAccountSubGroup().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountSubGroupCode, Text = a.AccountSubGroupCode + " " + a.AccountSubGroupDescription }).ToList();
                ViewBag.ListIndividualAccount = blChartOfAccount.GetAllIndividualAccount().Where(x => x.IsDeleted == false).Select(a => new { Value = a.IndividualAccountCode, Text = a.IndividualAccountCode + " " + a.IndividualAccountDescription }).ToList();

                ViewBag.ListTitleInfo = blIncomeModuleInfo.GetAllTitleInfoMasters().Where(x => x.IsDeleted == false).Select(a => new { Value = a.TitleInfoMasterID, Text = a.TitleInfoMasterName }).ToList();
                ViewBag.ListAboutInfo = blIncomeModuleInfo.GetAllAboutInfoDetails().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AboutInfoDetailID, Text = a.AboutInfoDetailName }).ToList();
                Model.Currency = Obj_bl.GetCurrency();
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Model.AmountRecordsInfos.AmountRecordID;
                return View(Model);
            }

        }

        [HttpPost]
        public JsonResult AddAmountRecordSaveAddEdit(BusinessObject.Module.IncomeModuleInfo.LoanRecordType Obj_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var result = blIncomeModuleInfo.UpdateAmountRecordDetail(Obj_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AddAmountRecordMsg;
            }
            else
            {
                Msg = RHome.UpdateAmountRecordMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAmountRecordCounts()
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var Count = blDocument.GetAmountRecordsInfoCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllAmountRecordDetail()
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var check = blIncomeModuleInfo.GetAllAmountRecordDetails();            
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult AmountRecordDeletes(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var result = blDocument.DeleteAmountRecord(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetFetchByAccountByJV(string AccountNumber, int CurrencyID, string CashDepositType)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.GetFetchByAccountByJVs(AccountNumber, CurrencyID, CashDepositType);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        public JsonResult GetAccountGroupCodes(string Accountgroupcode)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
                var List = blChartOfAccount.GetAllAccountGroup().Where(x => x.IsDeleted == false && x.AccountTypeCode == Accountgroupcode).Select(a => new { Value = a.AccountGroupCode, Text = a.AccountGroupCode + " " + a.AccountGroupDescription }).ToList();

                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetAccountSubGroupCodes(string AccountSubgroupcode)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
                var List = blChartOfAccount.GetAllAccountSubGroup().Where(x => x.IsDeleted == false && x.AccountGroupCode == AccountSubgroupcode).Select(a => new { Value = a.AccountSubGroupCode, Text = a.AccountSubGroupCode + " " + a.AccountSubGroupDescription }).ToList();

                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetIndividualAccountCodes(string AccountSubgroupcode)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
                var List = blChartOfAccount.SMS_GetAllIndividualAccount().Where(x => x.IsDeleted == false && x.AccountSubGroupCode == AccountSubgroupcode).Select(a => new { Value = a.IndividualAccountCode, Text = a.IndividualAccountCode + " " + a.IndividualAccountDescription }).ToList();

                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region Add Assets Info Record

        public ActionResult AddAssetsInfoRecordList()
        {
            return View();
        }

        public ActionResult AddAssetsInfoRecordAddEdit(int? id)
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            BusinessObject.Module.IncomeModuleInfo.LoanRecordType Model = new BusinessObject.Module.IncomeModuleInfo.LoanRecordType();
            BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            if (Session["Lang"].ToString() == "ur-PK")
            {
                List<SelectListItem> ObjItem = new List<SelectListItem>()
                { 
                    new SelectListItem {Text="عدد",Value="عدد" },
                    new SelectListItem {Text="فٹ",Value="فٹ" },
                    new SelectListItem {Text="مربع فٹ",Value="مربع فٹ" },
                    new SelectListItem {Text="میٹر",Value="میٹر"},
                    new SelectListItem {Text="مربع میٹر",Value="مربع میٹر" },
                };
                ViewBag.ListItem = ObjItem;
            }
            else
            {
                List<SelectListItem> ObjItem = new List<SelectListItem>()
            {
                    new SelectListItem {Text="Number ",Value="Number "},
                    new SelectListItem {Text="Foot",Value="Foot"},
                    new SelectListItem {Text="Square Foot",Value="Square Foot"},
                    new SelectListItem {Text="Meter",Value="Meter"},
                     new SelectListItem {Text="Square Meter",Value="Square Meter"}

          };
                ViewBag.ListItem = ObjItem;
            }
            if (id == null)
            {
                ViewBag.ListTitleInfo = blIncomeModuleInfo.GetAllTitleInfoMasters().Where(x => x.IsDeleted == false).Select(a => new { Value = a.TitleInfoMasterID, Text = a.TitleInfoMasterName }).ToList();
                ViewBag.ListAssetsInfo = blIncomeModuleInfo.SMS_GetAllAssetsInfoMasterDetails().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AssetsInfoMasterID, Text = a.AssetsName }).ToList();
                ViewBag.ListAboutInfo = blIncomeModuleInfo.GetAllAboutInfoDetails().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AboutInfoDetailID, Text = a.AboutInfoDetailName }).ToList();
                ViewBag.Heading = RHome.AddAssets;
                Entity.AssetsRecordsInfo Model1 = new Entity.AssetsRecordsInfo();
                return View(Model1);
            }
            else
            {
                ViewBag.Heading = RHome.UpdateAssets;
                // var Item = blProject.GetProjectbyId(id);
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.AssetsRecordsInfo Obj = blDocument.GetAssetsInfoRecordsDetailbyId(id);
                ViewBag.ListTitleInfo = blIncomeModuleInfo.GetAllTitleInfoMasters().Where(x => x.IsDeleted == false).Select(a => new { Value = a.TitleInfoMasterID, Text = a.TitleInfoMasterName }).ToList();
                ViewBag.ListAssetsInfo = blIncomeModuleInfo.SMS_GetAllAssetsInfoMasterDetails().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AssetsInfoMasterID, Text = a.AssetsName }).ToList();
                ViewBag.ListAboutInfo = blIncomeModuleInfo.GetAllAboutInfoDetails().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AboutInfoDetailID, Text = a.AboutInfoDetailName }).ToList();
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Obj.AssetsRecordID;
                return View(Obj);
            }

        }

        [HttpPost]
        public JsonResult AddAssetsInfoRecordSaveAddEdit(Entity.AssetsRecordsInfo Obj_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var result = blIncomeModuleInfo.UpdateAssetsInfoRecordDetail(Obj_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AssetAddMsg;
            }
            else
            {
                Msg = RHome.AssetUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAssetsInfoRecordCounts()
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var Count = blDocument.GetAssetsInfoRecordsInfoCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllAssetsInfoRecordDetails()
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var check = blIncomeModuleInfo.GetAllAssetsInfoRecordDetails();
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult AssetsInfoRecordDeletes(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var result = blDocument.DeleteAssetsInfoRecord(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllAssetsByName(int AssetsMasterID)
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var List = blIncomeModuleInfo.GetAllAssetsInfoMasters().Where(x => x.AssetsInfoMasterID == AssetsMasterID);
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllAboutByName(int AboutMasterID)
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var List = blIncomeModuleInfo.GetAllAboutInfoDetails().Where(x => x.AboutInfoDetailID == AboutMasterID);
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion

        #region Add Commodity Info Record

        public ActionResult AddCommodityInfoRecordList()
        {
            return View();
        }

        public ActionResult AddCommodityInfoRecordAddEdit(int? id)
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            BusinessObject.Module.IncomeModuleInfo.LoanRecordType Model = new BusinessObject.Module.IncomeModuleInfo.LoanRecordType();
            BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            if (Session["Lang"].ToString() == "ur-PK")
            {
                List<SelectListItem> ObjItem = new List<SelectListItem>()
                {
                    new SelectListItem {Text="من",Value="من" },
                    new SelectListItem {Text="کلوگرام",Value="کلوگرام"},
                    new SelectListItem {Text="تھیلے",Value="تھیلے" },
                    new SelectListItem {Text="دیگر",Value="دیگر"},                    
                };
                ViewBag.ListItem = ObjItem;
            }
            else
            {
                List<SelectListItem> ObjItem = new List<SelectListItem>()
            {
                    new SelectListItem {Text="Number ",Value="Number "},
                    new SelectListItem {Text="Foot",Value="Foot"},
                    new SelectListItem {Text="Square Foot",Value="Square Foot"},
                    new SelectListItem {Text="Meter",Value="Meter"},
                     new SelectListItem {Text="Square Meter",Value="Square Meter"}

          };
                ViewBag.ListItem = ObjItem;
            }
            if (id == null)
            {
                ViewBag.ListTitleInfo = blIncomeModuleInfo.GetAllTitleInfoMasters().Where(x => x.IsDeleted == false).Select(a => new { Value = a.TitleInfoMasterID, Text = a.TitleInfoMasterName }).ToList();
                ViewBag.ListCommodityInfo = blIncomeModuleInfo.SMS_GetAllCommodityTypeMasterDetails().Where(x => x.IsDeleted == false).Select(a => new { Value = a.CommodityTypeMasterID, Text = a.CommodityTypeName }).ToList();
                ViewBag.ListAboutInfo = blIncomeModuleInfo.GetAllAboutInfoDetails().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AboutInfoDetailID, Text = a.AboutInfoDetailName }).ToList();
                ViewBag.Heading = RHome.AddCommodity;
                Entity.CommodityRecordsInfo Model1 = new Entity.CommodityRecordsInfo();
                return View(Model1);
            }
            else
            {
                ViewBag.Heading = RHome.UpdateCommodity;
                // var Item = blProject.GetProjectbyId(id);
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.CommodityRecordsInfo Obj = blDocument.GetCommodityInfoRecordsDetailbyId(id);
                ViewBag.ListTitleInfo = blIncomeModuleInfo.GetAllTitleInfoMasters().Where(x => x.IsDeleted == false).Select(a => new { Value = a.TitleInfoMasterID, Text = a.TitleInfoMasterName }).ToList();
                ViewBag.ListCommodityInfo = blIncomeModuleInfo.SMS_GetAllCommodityTypeMasterDetails().Where(x => x.IsDeleted == false).Select(a => new { Value = a.CommodityTypeMasterID, Text = a.CommodityTypeName }).ToList();
                ViewBag.ListAboutInfo = blIncomeModuleInfo.GetAllAboutInfoDetails().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AboutInfoDetailID, Text = a.AboutInfoDetailName }).ToList();
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Obj.CommodityRecordID;
                return View(Obj);
            }

        }

        [HttpPost]
        public JsonResult AddCommodityInfoRecordSaveAddEdit(Entity.CommodityRecordsInfo Obj_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var result = blIncomeModuleInfo.UpdateCommodityInfoRecordDetail(Obj_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AssetAddMsg;
            }
            else
            {
                Msg = RHome.AssetUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetCommodityInfoRecordCounts()
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var Count = blDocument.GetCommodityInfoRecordsInfoCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllCommodityInfoRecordDetails()
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var check = blIncomeModuleInfo.GetAllCommodityInfoRecordDetails();
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CommodityInfoRecordDeletes(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var result = blDocument.DeleteCommodityInfoRecord(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllCommodityByName(int CommodityMasterID)
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var List = blIncomeModuleInfo.GetAllCommodityTypeMasters().Where(x => x.CommodityTypeMasterID == CommodityMasterID);
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }


        #endregion

        #region Add Services Info Record

        public ActionResult AddServicesInfoRecordList()
        {
            return View();
        }

        public ActionResult AddServicesInfoRecordAddEdit(int? id)
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            BusinessObject.Module.IncomeModuleInfo.LoanRecordType Model = new BusinessObject.Module.IncomeModuleInfo.LoanRecordType();
            BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            
            if (id == null)
            {
                ViewBag.ListTitleInfo = blIncomeModuleInfo.GetAllTitleInfoMasters().Where(x => x.IsDeleted == false).Select(a => new { Value = a.TitleInfoMasterID, Text = a.TitleInfoMasterName }).ToList();
                ViewBag.ListServicesInfo = blIncomeModuleInfo.SMS_GetAllServicesTypeMasterDetails().Where(x => x.IsDeleted == false).Select(a => new { Value = a.ServicesTypeMasterID, Text = a.ServicesTypeName }).ToList();
                ViewBag.ListAboutInfo = blIncomeModuleInfo.GetAllAboutInfoDetails().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AboutInfoDetailID, Text = a.AboutInfoDetailName }).ToList();
                ViewBag.Heading = RHome.AddServices;
                Entity.ServicesRecordsInfo Model1 = new Entity.ServicesRecordsInfo();
                return View(Model1);
            }
            else
            {
                ViewBag.Heading = RHome.UpdateServices;
                // var Item = blProject.GetProjectbyId(id);
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.ServicesRecordsInfo Obj = blDocument.GetServicesInfoRecordsDetailbyId(id);
                ViewBag.ListTitleInfo = blIncomeModuleInfo.GetAllTitleInfoMasters().Where(x => x.IsDeleted == false).Select(a => new { Value = a.TitleInfoMasterID, Text = a.TitleInfoMasterName }).ToList();
                ViewBag.ListServicesInfo = blIncomeModuleInfo.SMS_GetAllServicesTypeMasterDetails().Where(x => x.IsDeleted == false).Select(a => new { Value = a.ServicesTypeMasterID, Text = a.ServicesTypeName }).ToList();
                ViewBag.ListAboutInfo = blIncomeModuleInfo.GetAllAboutInfoDetails().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AboutInfoDetailID, Text = a.AboutInfoDetailName }).ToList();
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Obj.ServicesRecordID;
                return View(Obj);
            }

        }

        [HttpPost]
        public JsonResult AddServicesInfoRecordSaveAddEdit(Entity.ServicesRecordsInfo Obj_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var result = blIncomeModuleInfo.UpdateServicesInfoRecordDetail(Obj_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AddServicesMsg;
            }
            else
            {
                Msg = RHome.UpdateServicesMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetServicesInfoRecordCounts()
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var Count = blDocument.GetServicesInfoRecordsInfoCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllServicesInfoRecordDetails()
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var check = blIncomeModuleInfo.GetAllServicesInfoRecordDetails();
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ServicesInfoRecordDeletes(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var result = blDocument.DeleteServicesInfoRecord(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllServicesByName(int ServicesMasterID)
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var List = blIncomeModuleInfo.GetAllServicesTypeMasters().Where(x => x.ServicesTypeMasterID == ServicesMasterID);
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }


        #endregion

        #region Add Property Info Record

        public ActionResult AddPropertyInfoRecordList()
        {
            return View();
        }

        public ActionResult AddPropertyInfoRecordAddEdit(int? id)
        {
            BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            BusinessObject.Module.IncomeModuleInfo.LoanRecordType Model = new BusinessObject.Module.IncomeModuleInfo.LoanRecordType();
            BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            if (Session["Lang"].ToString() == "ur-PK")
            {
                List<SelectListItem> ObjItem = new List<SelectListItem>()
                {
                    new SelectListItem {Text="مرلہ",Value="مرلہ" },
                    new SelectListItem {Text="کنال",Value="کنال" },
                    new SelectListItem {Text="ایکڑ",Value="ایکڑ" },
                    new SelectListItem {Text="مربع فٹ",Value="مربع فٹ" },
                    
                };
                ViewBag.ListPropertyItem = ObjItem;
            }
            else
            {
                List<SelectListItem> ObjItem = new List<SelectListItem>()
            {
                    new SelectListItem {Text="Marla ",Value="Marla "},
                    new SelectListItem {Text="Kanal",Value="Kanal"},
                    new SelectListItem {Text="Acre",Value="Acre"},
                    new SelectListItem {Text="Square Foot",Value="Square Foot"},
                   
                    

          };
                ViewBag.ListPropertyItem = ObjItem;
            }
            if (id == null)
            {
                ViewBag.ListCity = blStudentInfo.GetAllCities().Select(a => new { Value = a.CityID, Text = a.CityName_Ur }).ToList();
                ViewBag.ListPropertyInfo = blIncomeModuleInfo.SMS_GetAllPropertyTypeMasterDetails().Where(x => x.IsDeleted == false).Select(a => new { Value = a.PropertyTypeMasterID, Text = a.PropertyTypeName }).ToList();
                ViewBag.Heading = RHome.AddProperty;
                Entity.PropertyRecordsInfo Model1 = new Entity.PropertyRecordsInfo();
                return View(Model1);
            }
            else
            {
                ViewBag.Heading = RHome.UpdateProperty;
                // var Item = blProject.GetProjectbyId(id);
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.PropertyRecordsInfo Obj = blDocument.GetPropertyInfoRecordsDetailbyId(id);
                ViewBag.ListCity = blStudentInfo.GetAllCities().Select(a => new { Value = a.CityID, Text = a.CityName_Ur }).ToList();
                ViewBag.ListPropertyInfo = blIncomeModuleInfo.SMS_GetAllPropertyTypeMasterDetails().Where(x => x.IsDeleted == false).Select(a => new { Value = a.PropertyTypeMasterID, Text = a.PropertyTypeName }).ToList();
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Obj.PropertyRecordID;
                return View(Obj);
            }

        }

        [HttpPost]
        public JsonResult AddPropertyInfoRecordSaveAddEdit(Entity.PropertyRecordsInfo Obj_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var result = blIncomeModuleInfo.UpdatePropertyInfoRecordDetail(Obj_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.PropertyAddMsg;
            }
            else
            {
                Msg = RHome.PropertyUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetPropertyInfoRecordCounts()
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var Count = blDocument.GetPropertyInfoRecordsInfoCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllPropertyInfoRecordDetails()
        {
            BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
            var check = blIncomeModuleInfo.GetAllPropertyInfoRecordDetails();
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult PropertyInfoRecordDeletes(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blDocument = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var result = blDocument.DeletePropertyInfoRecord(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllPropertyByName(int PropertyMasterID)
        {
            try
            {
                BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo blIncomeModuleInfo = new BusinessLogic.Module.IncomeModuleInfo.IncomeModuleInfo();
                var List = blIncomeModuleInfo.GetAllPropertyTypeMasters().Where(x => x.PropertyTypeMasterID == PropertyMasterID);
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion

    }
}
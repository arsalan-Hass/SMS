using REPPortal.Content.Texts;
using REPPortal.Helpers;
using REPPortal.Properties;
using System;
using System.Globalization;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class CashController : BaseController
    {
        #region CashManagement

        #region CashCurrentVault

        [AjaxAuthorize]
        public ActionResult CashCurrentVault(int? id)
        {
            try
            {
                BusinessObject.Module.Cash.CashCurrentVault Model = new BusinessObject.Module.Cash.CashCurrentVault();
                BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
                Model.Currency = Obj_bl.GetCurrency();
                if (id == null)
                {
                    ViewBag.Heading = RHome.CurrentVault;
                    return View(Model);
                }
                else
                {
                    ViewBag.Heading = RHome.CurrentVault;
                    //  Model.CashCurrentVaults = Obj_bl.GetCashInVaultbyID(id);
                    return View(Model);
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }

        #endregion CashCurrentVault

        #region CurrentVaultAdd

        [AjaxAuthorize]
        public ActionResult CashCurrentVaultAddEdit(int? id, string type)
        {
            try
            {
                Entity.CashCurrentVault Model = new Entity.CashCurrentVault();
                BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
                if (id == null && type == null)
                {
                    ViewBag.Heading = RHome.AddCashCurrentVault;
                }
                ViewData["CurrencyID"] = Obj_bl.GetCurrency();
                //Model.CurrencyID = Obj_bl.GetCurrency();
                return View(Model);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }

        [HttpPost]
        public JsonResult SaveCurrentVaultAddEdit(Entity.CashCurrentVault CashCurrentVault_)
        {
            try
            {
                // int Id;
                int Id = 0;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                BusinessLogic.Module.Cash.Cash blObj = new BusinessLogic.Module.Cash.Cash();
                var result = blObj.CurrentVaultAddEdit(CashCurrentVault_, CurrentUser.UserID, out Id);
                if (result == 1)
                {
                    Msg = RHome.FormAddMsg;                   
                }                
                return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion CurrentVaultAdd

        #region CashTotalVault

        [AjaxAuthorize]
        public ActionResult CashTotalVault(int? id)
        {
            try
            {
                BusinessObject.Module.Cash.CashCurrentVault Model = new BusinessObject.Module.Cash.CashCurrentVault();
                BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
                Model.Currency = Obj_bl.GetCurrency();
                if (id == null)
                {
                    ViewBag.Heading = RHome.TotalVault;
                    return View(Model);
                }
                else
                {
                    ViewBag.Heading = RHome.TotalVault;
                    return View(Model);
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }

        #endregion CashTotalVault

        #region CashInVault

        [AjaxAuthorize]
        public ActionResult CashInVaultAddEdit(int? id, string type)
        {
            try
            {
                BusinessObject.Module.Cash.CashInVault Model = new BusinessObject.Module.Cash.CashInVault();
                BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
                if (id == null && type == null)
                {
                    ViewBag.Heading = RHome.AddCashInVault;
                }
                else if (type == "edit")
                {
                    ViewBag.Page = "edit";
                    ViewBag.Heading = RHome.AddCashInVault;
                    Model = Obj_bl.GetCashInVaultbyID(id);
                }
                else if (type == "view")
                {
                    ViewBag.Page = "view";
                    ViewBag.Heading = RHome.AddCashInVault;
                    Model = Obj_bl.GetCashInVaultbyID(id);
                }
                Model.Currency = Obj_bl.GetCurrency();
                return View(Model);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }

        [HttpPost]
        public JsonResult CashInVaultAddEdit(BusinessObject.Module.Cash.CashInVault obj)
        {
            try
            {
                // int Id;
                int Id = 0;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                BusinessLogic.Module.Cash.Cash blObj = new BusinessLogic.Module.Cash.Cash();
                var result = blObj.CashInVaultAddEdit(obj, CurrentUser.UserID, out Id);
                if (result == 1)
                {
                    Msg = RHome.FormAddMsg;
                    return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
                }
                else if (result == -5)
                {
                    Msg = RHome.MsgBalance;
                }
                else if (result == -15)
                {
                    Msg = RHome.MsgBalanceCash;
                }
                else if (result == -16)
                {
                    Msg = RHome.MsgVaultBalanceComplete;
                }
                else if (result == -17)
                {
                    Msg = RHome.MsgVaultBalanceEqual;
                }
                else if (result == -18)
                {
                    Msg = RHome.MsgCurrencyUserAuthorized;
                }
                else if (result == -7)
                {
                    Msg = RHome.MsgAccountExitsNot;
                }
                else if (result == -22)
                {
                    Msg = RHome.MsgEndDayAlreadyEnd;
                }
                else
                {
                    Msg = RHome.TryAgainMsg;
                }

                return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [AjaxAuthorize]
        public ActionResult CashInVaultList()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "CashInVaultList")]
        public JsonResult GetAllCashInVault()
        {
            try
            {
                BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
                var check = Obj_bl.GetAllCashInVault();
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetCashInVaultCount()
        {
            try
            {
                BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
                var Count = Obj_bl.GetCashCashInVaultCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteCashInVault(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
                var result = Obj_bl.DeleteCashInVault(Id, CurrentUser.UserID);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion CashInVault

        #region CashInTill

        public ActionResult CashInTillAddEdit(int? id, string type)
        {
            try
            {
                BusinessObject.Module.Cash.CashInTill Model = new BusinessObject.Module.Cash.CashInTill();
                BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
                Model.Currency = Obj_bl.GetCurrency();
                if (id == null && type == null)
                {
                    ViewBag.Heading = RHome.AddCashInTill;
                    return View(Model);
                }
                else if (type == "edit")
                {
                    ViewBag.Page = "edit";
                    ViewBag.Heading = RHome.AddCashInTill;
                    Model = Obj_bl.GetCashInTillbyID(id);
                }
                else if (type == "view")
                {
                    ViewBag.Page = "view";
                    ViewBag.Heading = RHome.AddCashInTill;
                    Model = Obj_bl.GetCashInTillbyID(id);
                }
                Model.Currency = Obj_bl.GetCurrency();
                return View(Model);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }

        [HttpPost]
        public JsonResult CashInTillAddEdit(BusinessObject.Module.Cash.CashInTill obj)
        {
            try
            {
                // int Id;
                int Id = 0;

                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                BusinessLogic.Module.Cash.Cash blObj = new BusinessLogic.Module.Cash.Cash();
                var result = blObj.CashInTillAddEdit(obj, CurrentUser.UserID, out Id);
                if (result == 1)
                {
                    Msg = RHome.CashInTillAddMsg;
                    return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
                }
                else if (result == -2)
                {
                    Msg = RHome.MsgAccountExitsNot;
                }
                else if (result == -3)
                {
                    Msg = RHome.MsgCheckVault;
                }
                else if (result == -16)
                {
                    Msg = RHome.MsgVaultBalanceComplete;
                }
                else if (result == -17)
                {
                    Msg = RHome.MsgVaultBalanceEqual;
                }
                else if (result == -18)
                {
                    Msg = RHome.MsgCurrencyUserAuthorized;
                }
                else if (result == -22)
                {
                    Msg = RHome.MsgEndDayAlreadyEnd;
                }
                else
                {
                    Msg = RHome.TryAgainMsg;
                }

                return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [AjaxAuthorize]
        public ActionResult CashInTillList()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "CashInVaultList")]
        public JsonResult GetAllCashInTill()
        {
            try
            {
                BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
                var check = Obj_bl.GetAllCashInTill();
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetCashInTillCount()
        {
            try
            {
                BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
                var Count = Obj_bl.GetCashInTillCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteCashInTill(int Id)
        {
            try
            {
                var getCurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                int CurrentUser = Convert.ToInt32(getCurrentUser.UserID);
                BusinessLogic.Module.Cash.Cash blObj = new BusinessLogic.Module.Cash.Cash();
                var result = blObj.DeleteCashInTill(Id, CurrentUser);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion CashInTill

        #region Common

        public JsonResult GetDatabyCurrency(int Id)
        {
            try
            {
                BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
                var List = Obj_bl.GetDatabyCurrency(Id);
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetDatabyCurrencyDate(int Search_Currency, string Search_Date)
        {
            try
            {
                DateTime today = DateTime.Today;
                Search_Date = today.ToShortDateString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
                var List = Obj_bl.GetDatabyCurrencyDate(Search_Currency, Search_Date, CurrentUser.UserID);
                if (List == null)
                {
                    return Json("false", JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(List, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetCashTillbyUser()
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Cash.Cash Obj_bl = new BusinessLogic.Module.Cash.Cash();
                var List = Obj_bl.GetCashTillbyUser(CurrentUser.UserID);
                if (List == null)
                {
                    return Json("false", JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(List, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion Common

        #region End of day

        [AjaxAuthorize]
        public ActionResult EndofDay()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "EndofDay")]
        [HttpGet]
        public JsonResult GetAllCashINLog()
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Cash.Cash blObj = new BusinessLogic.Module.Cash.Cash();
                var check = blObj.GetAllCashINLog(CurrentUser.UserID);
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult EndOfDay(BusinessObject.Module.Cash.CashInTill obj)
        {
            try
            {
                // int Id;
                int Id = 0;

                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                BusinessLogic.Module.Cash.Cash blObj = new BusinessLogic.Module.Cash.Cash();
                var result = blObj.EndOfDay(CurrentUser.UserID, out Id);

                if (result == -2)
                {
                    Msg = RHome.MsgAccountExitsNot;
                }
                else if (result == -21)
                {
                    Msg = RHome.MsgEndDayAlready;
                }
                else if (result == -20)
                {
                    Msg = RHome.MsgEndDayLessthenZero;
                }
                else if (result == -19)
                {
                    Msg = RHome.MsgEndDayZero;
                }
                else if (result == -18)
                {
                    Msg = RHome.MsgCurrencyUserAuthorized;
                }
                else if (result == 1)
                {
                    Msg = RHome.FormAddMsg;
                }
                else
                {
                    Msg = RHome.TryAgainMsg;
                }

                return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion End of day

        #endregion CashManagement
    }
}
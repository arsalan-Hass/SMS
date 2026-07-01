using REPPortal.Content.Texts;
using REPPortal.Helpers;
using REPPortal.Properties;
using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class LedgerAccountController : BaseController
    {
        #region BankManagement

        #region Account Ledger Opening

        [AjaxAuthorize]
        public ActionResult AccountLedgerOpeningAddEdit(int? id, string type)
        {
            try
            {
                if (type == null)
                {
                    BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
                    ViewBag.ListChartOfAccount = blChartOfAccount.GetAllAccountType().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountTypeCode, Text = a.AccountTypeCode + " " + a.AccountTypeDescription }).ToList();
                    ViewBag.ListAccountGroup = blChartOfAccount.GetAllAccountGroup().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountGroupCode, Text = a.AccountGroupCode + " " + a.AccountGroupDescription }).ToList();
                    ViewBag.ListAccountSubGroup = blChartOfAccount.GetAllAccountSubGroup().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountSubGroupCode, Text = a.AccountSubGroupCode + " " + a.AccountSubGroupDescription }).ToList();
                    ViewBag.ListIndividualAccount = blChartOfAccount.GetAllIndividualAccount().Where(x => x.IsDeleted == false).Select(a => new { Value = a.IndividualAccountCode, Text = a.IndividualAccountCode + " " + a.IndividualAccountDescription }).ToList();

                    if (id == null)
                    {
                        ViewBag.Heading = RHome.OpenNewAccLedger;
                        BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
                        BusinessLogic.Module.LedgerAccount.LedgerAccount blAccount = new BusinessLogic.Module.LedgerAccount.LedgerAccount();
                        BusinessObject.Module.LedgerAccount.AccountLedgerOpening Item = new BusinessObject.Module.LedgerAccount.AccountLedgerOpening();
                        Item.Currency = blAccount.GetCurrency();
                        ViewBag.Supplier = blSupplier.GetAllSupplier().Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();
                        Item.GeneralLedgerAccounts = new Entity.GeneralLedgerAccount();
                        return View(Item);
                    }
                    else
                    {
                        ViewBag.Heading = RHome.OpenNewAccLedger;
                        BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
                        BusinessLogic.Module.LedgerAccount.LedgerAccount blAccount = new BusinessLogic.Module.LedgerAccount.LedgerAccount();
                        BusinessObject.Module.LedgerAccount.AccountLedgerOpening Item = new BusinessObject.Module.LedgerAccount.AccountLedgerOpening();
                        Item = blAccount.GETAccountLedgerOpeningbyID(id);
                        Item.Currency = blAccount.GetCurrency();
                        ViewBag.Supplier = blSupplier.GetAllSupplier().Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();
                        return View(Item);
                    }
                }
                else
                {
                    ViewBag.Heading = RHome.CashDepositEdit;
                    BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
                    BusinessLogic.Module.LedgerAccount.LedgerAccount blAccount = new BusinessLogic.Module.LedgerAccount.LedgerAccount();
                    BusinessObject.Module.LedgerAccount.AccountLedgerOpening Item = new BusinessObject.Module.LedgerAccount.AccountLedgerOpening();
                    Item = blAccount.GETAccountLedgerOpeningbyID(id);
                    Item.Currency = blAccount.GetCurrency();
                    ViewBag.Supplier = blSupplier.GetAllSupplier().Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();
                    Item.type = "edit";
                    return View(Item);
                }
            }
            catch (Exception ex) { return View("Error"); }
        }

        [HttpPost]
        public JsonResult AccountLedgerOpeningAddEdit(BusinessObject.Module.LedgerAccount.AccountLedgerOpening obj)
        {
            try
            {
                int Id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.LedgerAccount.LedgerAccount blAccount = new BusinessLogic.Module.LedgerAccount.LedgerAccount();
                var Culture = CultureInfo.CurrentCulture.ToString();
                var result = blAccount.AddEditAccountLedgerOpening(obj, CurrentUser.UserID, out Id);
                if (result == 1)
                {
                    Msg = RHome.FormAddMsg;
                }
                else if (result == -7)
                {
                    Msg = RHome.MsgAccountExits;
                }
                else
                {
                    Msg = RHome.FormUpdateMsg;
                }
                return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAccountLedgerCount()
        {
            try
            {
                BusinessLogic.Module.LedgerAccount.LedgerAccount blAccount = new BusinessLogic.Module.LedgerAccount.LedgerAccount();
                var Count = blAccount.GetAccountLedgerCounts();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetGLAccountLedgerCounts()
        {
            try
            {
                BusinessLogic.Module.LedgerAccount.LedgerAccount blAccount = new BusinessLogic.Module.LedgerAccount.LedgerAccount();
                var Count = blAccount.GetGLAccountNumberCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [AjaxAuthorize]
        public ActionResult AccountLedgerOpeningList()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "AccountLedgerOpeningList")]
        public JsonResult GetAllAccountLedgerOpeningList()
        {
            try
            {
                BusinessLogic.Module.LedgerAccount.LedgerAccount blAccount = new BusinessLogic.Module.LedgerAccount.LedgerAccount();
                var check = blAccount.GetAllGeneralLedgerAccount();
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteAccountLedgerOpening(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.LedgerAccount.LedgerAccount blAccount = new BusinessLogic.Module.LedgerAccount.LedgerAccount();
                var result = blAccount.DeleteAccLedgerOpening(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion Account Ledger Opening

        #region Account Ledger Transfer

        [AjaxAuthorize]
        public ActionResult LedgerAccountTransferAddEdit(int? id, string type)
        {
            try
            {
                if (type == null)
                {
                    if (id == null)
                    {
                        ViewBag.Heading = RHome.LedgerAccTransfer;
                        BusinessLogic.Module.LedgerAccount.LedgerAccount blAccount = new BusinessLogic.Module.LedgerAccount.LedgerAccount();
                        BusinessObject.Module.LedgerAccount.AccountLedgerTransfer Item = new BusinessObject.Module.LedgerAccount.AccountLedgerTransfer();
                        Item.Currency = blAccount.GetCurrency();
                        return View(Item);
                    }
                    else
                    {
                        ViewBag.Heading = RHome.LedgerAccTransfer;
                        BusinessLogic.Module.LedgerAccount.LedgerAccount blAccount = new BusinessLogic.Module.LedgerAccount.LedgerAccount();
                        BusinessObject.Module.LedgerAccount.AccountLedgerTransfer Item = new BusinessObject.Module.LedgerAccount.AccountLedgerTransfer();
                        Item = blAccount.GETAccountLedgerTransferbyID(id);
                        Item.Currency = blAccount.GetCurrency();
                        return View(Item);
                    }
                }
                else
                {
                    ViewBag.Heading = RHome.LedgerAccTransfer;
                    BusinessLogic.Module.LedgerAccount.LedgerAccount blAccount = new BusinessLogic.Module.LedgerAccount.LedgerAccount();
                    BusinessObject.Module.LedgerAccount.AccountLedgerTransfer Item = new BusinessObject.Module.LedgerAccount.AccountLedgerTransfer();
                    Item = blAccount.GETAccountLedgerTransferbyID(id);
                    Item.Currency = blAccount.GetCurrency();
                    Item.type = "edit";
                    return View(Item);
                }
            }
            catch (Exception ex) { return View("Error"); }
        }

        [HttpPost]
        public JsonResult GLAccTransferAddEdit(BusinessObject.Module.LedgerAccount.AccountLedgerTransfer obj)
        {
            try
            {
                int Id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.LedgerAccount.LedgerAccount blAccount = new BusinessLogic.Module.LedgerAccount.LedgerAccount();
                var result = blAccount.GLAccTransferAddEdit(obj, CurrentUser.UserID, out Id);
                if (result == 1)
                {
                    Msg = RHome.FormAddMsg;
                }
                else if (result == 5)
                {
                    Msg = RHome.MsgBalance;
                }
                else if (result == 6)
                {
                    Msg = RHome.MsgAccountDifferent;
                }
                else
                {
                    Msg = RHome.TryAgainMsg;
                }
                return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetGLAccTransferCount()
        {
            try
            {
                BusinessLogic.Module.LedgerAccount.LedgerAccount blAccount = new BusinessLogic.Module.LedgerAccount.LedgerAccount();
                var Count = blAccount.GetGLAccTransferCounts();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [AjaxAuthorize]
        public ActionResult LedgerAccountTransferList()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "LedgerAccountTransferList")]
        public JsonResult GetAllAccountLedgerTransfer()
        {
            try
            {
                BusinessLogic.Module.LedgerAccount.LedgerAccount blAccount = new BusinessLogic.Module.LedgerAccount.LedgerAccount();
                var check = blAccount.GetAllGeneralLedgerAccountTransfer();
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteGLAccTransfer(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.LedgerAccount.LedgerAccount blAccount = new BusinessLogic.Module.LedgerAccount.LedgerAccount();
                var result = blAccount.DeleteGLAccTransferList(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion Account Ledger Transfer

        #region Search

        public JsonResult GetFetchByAccount(string AccountNumber, int CurrencyID, string CashDepositType)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.GetFetchByAccount(AccountNumber, CurrencyID, CashDepositType);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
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

        #endregion Search

        #endregion BankManagement
    }
}
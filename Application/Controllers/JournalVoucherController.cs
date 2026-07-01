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
    public class JournalVoucherController : BaseController
    {
        #region JournalVoucher
     

        #region MonthlySalaryTransfer

        [AjaxAuthorize]
        public ActionResult MonthlySalaryTransferAddEdit(int? id, string type)
        {
            try
            {
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
                BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
                if (id == null)
                {
                    ViewBag.Heading = RHome.AddMonthlyTransfer;
                    ViewBag.ListEmployee = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                    ViewBag.ListChartOfAccount = blChartOfAccount.GetAllAccountType().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountTypeCode, Text = a.AccountTypeCode+" "+a.AccountTypeDescription }).ToList();
                    ViewBag.ListAccountGroup = blChartOfAccount.GetAllAccountGroup().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountGroupCode, Text = a.AccountGroupCode + " " + a.AccountGroupDescription }).ToList();
                    ViewBag.ListAccountSubGroup = blChartOfAccount.GetAllAccountSubGroup().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountSubGroupCode, Text = a.AccountSubGroupCode + " " + a.AccountSubGroupDescription }).ToList();
                    ViewBag.ListIndividualAccount = blChartOfAccount.GetAllIndividualAccount().Where(x => x.IsDeleted == false).Select(a => new { Value = a.IndividualAccountCode, Text = a.IndividualAccountCode + " " + a.IndividualAccountDescription }).ToList();
                    BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                    BusinessObject.Module.JournalVoucher.MonthlySalaryTransfer CashDeposit = new BusinessObject.Module.JournalVoucher.MonthlySalaryTransfer();
                    //CashDeposit.Currency = blAccount.GetCurrency();
                    ViewBag.PageType = "Add";
                    return View(CashDeposit);
                }
                else
                {
                    ViewBag.Heading = RHome.EditMonthlyTransfer;
                    BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer blMonthlySalaryTrans = new BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer();
                    BusinessObject.Module.JournalVoucher.MonthlySalaryTransfer Item = new BusinessObject.Module.JournalVoucher.MonthlySalaryTransfer();
                    Item = blMonthlySalaryTrans.GetMonthlySalaryTransbyID(id);
                    ViewBag.MonthlySalaryTransferID = Item.MonthlySalaryTransferMaster.MonthlySalaryTransferID;
                    ViewBag.PageType = "Edit";
                    Session["MonthlySalaryTransferID"] = Item.MonthlySalaryTransferMaster.MonthlySalaryTransferID; ;
                    return View(Item);
                }
               
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }

        [HttpGet]
        public JsonResult GetMonthlySalaryTransferCount()
        {
            try
            {
                BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer blMonthlySalaryTrans = new BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer();
                var Count = blMonthlySalaryTrans.GetMonthlySalaryTransCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetAllMonthlySalaryTransferDetailList(int Id)
        {
            BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer blMonthlySalaryTrans = new BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer();
            var List = blMonthlySalaryTrans.GetAllMonthlyTransferDetailList(Id);
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveMonthlySalryTransferAddEdit(BusinessObject.Module.JournalVoucher.MonthlySalaryTransfer ObjMST_)
        {
            try
            {
                int Id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
                BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer blMonthlySalaryTrans = new BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer();
                var Culture = CultureInfo.CurrentCulture.ToString();
                //ObjMST_.MonthlySalaryTransferDetail.MonthlySalaryEmployeeName = blEmployee.GetAllEmployees().Where(x => x.EmployeeId == ObjMST_.MonthlySalaryTransferDetail.MonthlySalaryEmployeeID).Select(a => a.Name).FirstOrDefault();
                var result = blMonthlySalaryTrans.AddEditMonthlySalaryTrans(ObjMST_, CurrentUser.UserID, out Id);
                Session["MonthlySalaryTransferID"] = result;
                ViewBag.MonthlySalaryTransferID = result;
                return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult DeleteMonthlySalaryTransfers(int Id ,string Accountnum)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer blMonthlySalaryTrans = new BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer();
                var result = blMonthlySalaryTrans.DeleteMonthlySalarayTrans(Id , Accountnum, CurrentUser.UserID);
                var ID = Session["MonthlySalaryTransferID"];
                return Json(new { result,ID = ID }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [AjaxAuthorize]
        public ActionResult JournalVoucherList()
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            ViewBag.UserID = CurrentUser.UserID;
            return View();
        }

        [AjaxAuthorize(actionName: "JournalVoucherList")]
        public JsonResult GetAllJournalVoucherList()
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer blMonthlySalaryTrans = new BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer();
                var check = blMonthlySalaryTrans.GetAllMonthlySalaryTransferMaster();
                return Json(check, JsonRequestBehavior.AllowGet);
                

            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllJournalVoucherByMasterId(int Id)
        {
            //Get List All Departments

            if (Session["IssuanceMaster"] != null)
                Id = int.Parse(Session["IssuanceMaster"].ToString());

            BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer blMonthlySalaryTrans = new BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer();
            var List = blMonthlySalaryTrans.GetAllMonthlyTransferDetailList(Id);
            Session["IssuanceMaster"] = null;
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        public JsonResult JournalVoucherPrint(int SpecimenSignatureID)
        {
            try
            {
                string Type = "Search";
                int UserDepartmentId = 0;
                BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer blMonthlySalaryTrans = new BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                obj = blMonthlySalaryTrans.JournalVoucherPrint(SpecimenSignatureID, Culture);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion MonthlySalaryTransfer

        #region CashInterAccountTransfer

        [AjaxAuthorize]
        public ActionResult CashInterAccountTransferAddEdit(int? id, string type)
        {
            try
            {
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
                BusinessLogic.Module.Settings.Project blProject = new BusinessLogic.Module.Settings.Project();
                if (id == null)
                {
                    ViewBag.Heading = RHome.AddCashInterAccTrans;
                    ViewBag.ListEmployee = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                    ViewBag.ListProject = blProject.GetAllProjects().Select(a => new { Value = a.ProjectCode, Text = a.Title }).ToList();
                    BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                    BusinessObject.Module.JournalVoucher.CashInterAccountTransfer CashInterAccTrans = new BusinessObject.Module.JournalVoucher.CashInterAccountTransfer();
                    //CashDeposit.Currency = blAccount.GetCurrency();
                    ViewBag.PageType = "Add";
                    return View(CashInterAccTrans);
                }
                else
                {
                    ViewBag.Heading = RHome.AddCashInterAccTrans;
                    BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer blMonthlySalaryTrans = new BusinessLogic.Module.JournalVoucher.MonthlySalaryTransfer();
                    BusinessObject.Module.JournalVoucher.MonthlySalaryTransfer Item = new BusinessObject.Module.JournalVoucher.MonthlySalaryTransfer();
                    Item = blMonthlySalaryTrans.GetMonthlySalaryTransbyID(id);
                    ViewBag.MonthlySalaryTransferID = Item.MonthlySalaryTransferMaster.MonthlySalaryTransferID;
                    ViewBag.PageType = "Edit";
                    Session["MonthlySalaryTransferID"] = Item.MonthlySalaryTransferMaster.MonthlySalaryTransferID; ;
                    return View(Item);
                }

            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }

        [HttpPost]
        public JsonResult SaveCashInterAccountTransferAddEdit(BusinessObject.Module.JournalVoucher.CashInterAccountTransfer ObjCIAT_)
        {
            try
            {
                int Id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
                BusinessLogic.Module.JournalVoucher.CashInterAccountTransfer blCashInterAccTrans = new BusinessLogic.Module.JournalVoucher.CashInterAccountTransfer();
                var Culture = CultureInfo.CurrentCulture.ToString();
                //ObjMST_.MonthlySalaryTransferDetail.MonthlySalaryEmployeeName = blEmployee.GetAllEmployees().Where(x => x.EmployeeId == ObjMST_.MonthlySalaryTransferDetail.MonthlySalaryEmployeeID).Select(a => a.Name).FirstOrDefault();
                var result = blCashInterAccTrans.AddEditCashInterAccTrans(ObjCIAT_, CurrentUser.UserID, out Id);
                Session["MonthlySalaryTransferID"] = result;
                ViewBag.MonthlySalaryTransferID = result;
                return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public JsonResult GetCashInterAccountTransferCounts()
        {
            try
            {
                BusinessLogic.Module.JournalVoucher.CashInterAccountTransfer blCashInterAccTrans = new BusinessLogic.Module.JournalVoucher.CashInterAccountTransfer();
                var Count = blCashInterAccTrans.GetCashInterAccountTransCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetAllCashInterAccountTransferDetailList(int Id)
        {
            BusinessLogic.Module.JournalVoucher.CashInterAccountTransfer blCashInterAccTrans = new BusinessLogic.Module.JournalVoucher.CashInterAccountTransfer();
            var List = blCashInterAccTrans.GetAllCashInterAccountTransferDetail(Id);
            return Json(List, JsonRequestBehavior.AllowGet);
        }


        #endregion CashInterAccountTransfer

        #region CashPaymentAccount

        [AjaxAuthorize]
        public ActionResult CashPaymentAccountAddEdit(int? id, string type)
        {
            try
            {

                if (id == null)
                {
                    ViewBag.Heading = RHome.JournalVoucher + "-" + RHome.CashPayment;
                    BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                    BusinessLogic.Module.Settings.Project blProject = new BusinessLogic.Module.Settings.Project();
                    BusinessObject.Module.JournalVoucher.CashPaymentAccount CashPaymentAccount = new BusinessObject.Module.JournalVoucher.CashPaymentAccount();
                    ViewBag.ListProject = blProject.GetAllProjects().Select(a => new { Value = a.ProjectCode, Text = a.Title }).ToList();
                    CashPaymentAccount.Currency = blAccount.GetCurrency();
                    return View(CashPaymentAccount);
                }

                else
                {
                    ViewBag.Heading = RHome.CashDepositEdit;
                    BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                    BusinessObject.Module.Account.CashDeposit Item = new BusinessObject.Module.Account.CashDeposit();
                    Item = blAccount.GetCashDepositbyID(id);
                    Item.type = "edit";
                    Item.Currency = blAccount.GetCurrency();
                    return View(Item);
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }


        [HttpGet]
        public JsonResult GetAllCashPaymentAccountDetailList(int Id)
        {
            BusinessLogic.Module.JournalVoucher.CashPaymentAccount blCashPaymentAccount = new BusinessLogic.Module.JournalVoucher.CashPaymentAccount();
            var List = blCashPaymentAccount.GetAllCashPaymentAccountDetail(Id);
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveCashPaymentAccountAddEdit(BusinessObject.Module.JournalVoucher.CashPaymentAccount OBJCPA_)
        {
            try
            {
                int Id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
                BusinessLogic.Module.JournalVoucher.CashPaymentAccount blCashPaymentAccount = new BusinessLogic.Module.JournalVoucher.CashPaymentAccount();
                var Culture = CultureInfo.CurrentCulture.ToString();
                //ObjMST_.MonthlySalaryTransferDetail.MonthlySalaryEmployeeName = blEmployee.GetAllEmployees().Where(x => x.EmployeeId == ObjMST_.MonthlySalaryTransferDetail.MonthlySalaryEmployeeID).Select(a => a.Name).FirstOrDefault();
                var result = blCashPaymentAccount.AddEditCashPaymentAmount(OBJCPA_, CurrentUser.UserID, out Id);
                Session["CashPaymentAccountID"] = result;
                ViewBag.MonthlySalaryTransferID = result;
                return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetCashPaymentAccountCounts()
        {
            try
            {
                BusinessLogic.Module.JournalVoucher.CashPaymentAccount blCashPaymentAccount = new BusinessLogic.Module.JournalVoucher.CashPaymentAccount();
                var Count = blCashPaymentAccount.GetCashPaymentAccountCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult DeleteCashPaymentAmounts(int Id, string Accountnum)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.JournalVoucher.CashPaymentAccount blCashPaymentAccount = new BusinessLogic.Module.JournalVoucher.CashPaymentAccount();
                var result = blCashPaymentAccount.DeleteCashPaymentAmount(Id, Accountnum, CurrentUser.UserID);
                var ID = Session["CashPaymentAccountID"];
                return Json(new { result, ID = ID }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetAllCashDepostDetailList(int Id)
        {
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            var List = blAccount.GetAllCashDepostDetailList(Id);
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult PrintCashDepositDetail(string CashDepositCode)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            BusinessObject.OrderReceipt obj2 = new BusinessObject.OrderReceipt();
            Int32 result = Convert.ToInt32(blAccount.GetAllCashDeposit().Where(a => a.CashDepositCode == CashDepositCode).Select(a => a.CashDepositID).FirstOrDefault());
            obj2 = blAccount.PrintCashDeposit(result, Culture);
            return Json(new { result = obj2.OrderNo }, JsonRequestBehavior.AllowGet);
        }

        #endregion CashPaymentAccount

        #region CashDepositAccount

        [AjaxAuthorize]
        public ActionResult CashDepositAccountAddEdit(int? id, string type)
        {
            try
            {

                if (id == null)
                {
                    ViewBag.Heading = RHome.JournalVoucher + "-" + RHome.CashDeposit;
                    BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                    BusinessLogic.Module.Settings.Project blProject = new BusinessLogic.Module.Settings.Project();
                    BusinessObject.Module.JournalVoucher.CashDepositAccount CashDepositAccount = new BusinessObject.Module.JournalVoucher.CashDepositAccount();
                    ViewBag.ListProject = blProject.GetAllProjects().Select(a => new { Value = a.ProjectCode, Text = a.Title }).ToList();
                    CashDepositAccount.Currency = blAccount.GetCurrency();
                    return View(CashDepositAccount);
                }

                else
                {
                    ViewBag.Heading = RHome.CashDepositEdit;
                    BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                    BusinessObject.Module.Account.CashDeposit Item = new BusinessObject.Module.Account.CashDeposit();
                    Item = blAccount.GetCashDepositbyID(id);
                    Item.type = "edit";
                    Item.Currency = blAccount.GetCurrency();
                    return View(Item);
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }

        [HttpPost]
        public JsonResult SaveCashDepositAccountAddEdit(BusinessObject.Module.JournalVoucher.CashDepositAccount ObjCDA_)
        {
            try
            {
                int Id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
                BusinessLogic.Module.JournalVoucher.CashDepositAccount blCashDepositAccount = new BusinessLogic.Module.JournalVoucher.CashDepositAccount();
                var Culture = CultureInfo.CurrentCulture.ToString();
                //ObjMST_.MonthlySalaryTransferDetail.MonthlySalaryEmployeeName = blEmployee.GetAllEmployees().Where(x => x.EmployeeId == ObjMST_.MonthlySalaryTransferDetail.MonthlySalaryEmployeeID).Select(a => a.Name).FirstOrDefault();
                var result = blCashDepositAccount.AddEditCashDepositAccount(ObjCDA_, CurrentUser.UserID, out Id);
                Session["CashDepositAccountID"] = result;
                ViewBag.MonthlySalaryTransferID = result;
                return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetAllCashDepositAccountDetailList(int Id)
        {
            BusinessLogic.Module.JournalVoucher.CashDepositAccount blCashDepositAccount = new BusinessLogic.Module.JournalVoucher.CashDepositAccount();
            var List = blCashDepositAccount.GetAllCashDepositAccountDetail(Id);
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetCashDepositAccountCounts()
        {
            try
            {
                BusinessLogic.Module.JournalVoucher.CashDepositAccount blCashDepositAccount = new BusinessLogic.Module.JournalVoucher.CashDepositAccount();
                var Count = blCashDepositAccount.GetCashDepositAccountCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult DeleteCashDepositAmounts(int Id, string Accountnum)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.JournalVoucher.CashDepositAccount blCashDepositAccount = new BusinessLogic.Module.JournalVoucher.CashDepositAccount();
                var result = blCashDepositAccount.DeleteCashDepositAmount(Id, Accountnum, CurrentUser.UserID);
                var ID = Session["CashDepositAccountID"];
                return Json(new { result, ID = ID }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion CashDepositAccount

        #region Search

        public JsonResult GetFetchByAccount(string AccountNumber, int CurrencyID, string CashDepositType)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.GetFetchByAccount(AccountNumber, CurrencyID, CashDepositType);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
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

        public JsonResult GetFetchByAccountInterTransfer(string AccountNumber, int CurrencyID)
        {
            try
            {
                BusinessLogic.Module.JournalVoucher.CashInterAccountTransfer blAccount = new BusinessLogic.Module.JournalVoucher.CashInterAccountTransfer();
                var result = blAccount.GetFetchByAccount(AccountNumber, CurrencyID);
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
                var List = blChartOfAccount.GetAllAccountGroup().Where(x => x.IsDeleted == false && x.AccountTypeCode == Accountgroupcode).Select(a => new { Value = a.AccountGroupCode, Text = a.AccountGroupCode +" "+a.AccountGroupDescription }).ToList();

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
                var List = blChartOfAccount.GetAllAccountSubGroup().Where(x => x.IsDeleted == false && x.AccountGroupCode == AccountSubgroupcode).Select(a => new { Value = a.AccountSubGroupCode, Text = a.AccountSubGroupCode +" "+a.AccountSubGroupDescription}).ToList();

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
                var List = blChartOfAccount.SMS_GetAllIndividualAccount().Where(x => x.IsDeleted == false && x.AccountSubGroupCode == AccountSubgroupcode).Select(a => new { Value = a.IndividualAccountCode, Text = a.IndividualAccountCode +" "+ a.IndividualAccountDescription }).ToList();

                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }


        #endregion Search


        #endregion JournalVoucher
    }
}
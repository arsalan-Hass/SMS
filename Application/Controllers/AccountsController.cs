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
    public class AccountsController : BaseController
    {
        #region BankManagement

        #region Accounts

        [AjaxAuthorize]
        public ActionResult AccountAddEdit(int? id)
        {
            try
            {
                Session["ControllerName"] = "Accounts";
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var Culture = CultureInfo.CurrentCulture.ToString();
                if (Culture == "en-US")
                {
                    ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_en }).ToList();
                }
                else
                {
                    ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_ur }).ToList();
                }
                if (id == null)
                {
                    ViewBag.Heading = RHome.AcctAdd;
                    BusinessObject.Module.Account.Account Item = new BusinessObject.Module.Account.Account();
                    // Item.AccountType = blAccount.GetAccountType();
                    Item.Currency = blAccount.GetCurrency();
                    Item.Department = blAccount.GetDepartment();
                    Item.Accounts = new Entity.Account();
                    Item.AccountHeirsInfos = new Entity.AccountHeirsInfo();
                    Item.AccountVerifiers = new Entity.AccountVerifier();
                    //Item.BankSpecimenSignature = new List<Entity.BankSpecimenSignature>().ToList();
                    ViewBag.DocumentModel = new Entity.SMSDocument();

                    Session["DocumentUploadID"] = 0;
                    ViewBag.signData = "";
                    ViewBag.signData2 = "";
                    Item.PageTypes = "Add";
                    return View(Item);
                }
                else
                {
                    ViewBag.Heading = RHome.AcctAdd;
                    // BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                    BusinessObject.Module.Account.Account Item = new BusinessObject.Module.Account.Account();
                    Item = blAccount.GetAccountbyID(id);
                    // Item.AccountType = blAccount.GetAccountType();
                    Item.Currency = blAccount.GetCurrency();
                    Item.Department = blAccount.GetDepartment();
                    //Item.BankSpecimenSignature = new List<Entity.BankSpecimenSignature>().ToList();
                    if (!string.IsNullOrEmpty(Item.Accounts.ProfilePictureURL))
                    {
                        string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + Item.Accounts.ProfilePictureURL.Replace("/Files/", "");
                        if (System.IO.File.Exists(path))
                        {
                            byte[] imageByteData = System.IO.File.ReadAllBytes(path);
                            string imageBase64Data = Convert.ToBase64String(imageByteData);
                            string imageDataURL = string.Format("data:image/png;base64,{0}", imageBase64Data);
                            ViewBag.ImageData = imageDataURL;
                        }
                        else
                        {
                            ViewBag.ImageData = "";
                        }
                        Item.Accounts.ProfilePictureURL = "";
                        //Item.PictureSrc = "";
                    }
                    if (!string.IsNullOrEmpty(Item.Accounts.AccSampleSignature))
                    {
                        string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] +"SignatureImages\\"+Item.Accounts.AccSampleSignature.Replace("/Files/", " ");
                        if (System.IO.File.Exists(path))
                        {
                            //byte[] signByteData = System.IO.File.ReadAllBytes(path);
                            //string signBase64Data = Convert.ToBase64String(signByteData);
                            //string signDataURL = string.Format("data:image_png;base64,{0}", signBase64Data);
                            string FullPath = "..\\..\\Files\\SignatureImages\\"+ Item.Accounts.AccSampleSignature;
                            ViewBag.signData = FullPath;
                        }
                        else
                        {
                            ViewBag.signData = "";
                        }
                        //Item.Accounts.AccSampleSignature = Item.Accounts.AccSampleSignature;

                        byte[] imageArray = System.IO.File.ReadAllBytes(@path);
                        ViewBag.signData64  = Convert.ToBase64String(imageArray);
                    }
                    ViewBag.Page = "Edit";
                    Item.PageTypes = "Edit";
                    Session["DocumentUploadID"] = id;
                    Session["AccSampleSignature"] = Item.Accounts.AccSampleSignature;
                    ViewBag.DocumentModel = new Entity.SMSDocument();
                    return View(Item);
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }

        [AjaxAuthorize]
        public ActionResult AccountList()
        {
            List<SelectListItem> ObjList = new List<SelectListItem>()
                {
                new SelectListItem {Text=RHome.Active,Value="Active" },
                new SelectListItem {Text=RHome.InActive,Value="InActive"},
                };
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            ViewBag.RoleID = CurrentUser.RoleID;
            ViewBag.ListActivation = ObjList;
            return View();
        }

        [AjaxAuthorize(actionName: "AccountList")]
        public JsonResult GetAllAccounts()
        {
            try
            {
               
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                if(CurrentUser.UserLoginID == "ummulkitab" || CurrentUser.UserLoginID == "FAdmUser1")
                {
                     var check = blAccount.GetAllAccounts().Where(x=> x.AccountTypID == 2).ToList();
                    foreach (var item in check)
                    {
                        if (item.AccountStatus == "Closed")
                        {
                            item.AccountStatus = RHome.Closed;
                        }
                        else if (item.AccountStatus == "Active")
                        {
                            item.AccountStatus = RHome.Active;
                        }
                        else if (item.AccountStatus == "InActive")
                        {
                            item.AccountStatus = RHome.InActive;
                        }
                    }
                    return Json(check, JsonRequestBehavior.AllowGet);
                }
                else if (CurrentUser.UserLoginID == "BankUser2" || CurrentUser.UserLoginID == "yasir")
                {
                    var check = blAccount.GetAllAccounts().Where(x => x.AccountTypID == 1).ToList();
                    foreach (var item in check)
                    {
                        if (item.AccountStatus == "Closed")
                        {
                            item.AccountStatus = RHome.Closed;
                        }
                        else if (item.AccountStatus == "Active")
                        {
                            item.AccountStatus = RHome.Active;
                        }
                        else if (item.AccountStatus == "InActive")
                        {
                            item.AccountStatus = RHome.InActive;
                        }
                    }
                    return Json(check, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var check = blAccount.GetAllAccounts();
                    foreach (var item in check)
                    {
                        if (item.AccountStatus == "Closed")
                        {
                            item.AccountStatus = RHome.Closed;
                        }
                        else if (item.AccountStatus == "Active")
                        {
                            item.AccountStatus = RHome.Active;
                        }
                        else if (item.AccountStatus == "InActive")
                        {
                            item.AccountStatus = RHome.InActive;
                        }
                    }
                    return Json(check, JsonRequestBehavior.AllowGet);
                }                
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult AccountAddEdit(BusinessObject.Module.Account.Account obj)
        {
            try
            {
                int Id;
                string type = "Acc";
                var Msg = string.Empty;
                var MsgFinance = string.Empty;
                string DomainName = "";
                if(obj.Accounts.AccSampleSignature == null && Session["AccSampleSignature"] != null)
                {
                    obj.Accounts.AccSampleSignature = Session["AccSampleSignature"].ToString();
                }
                if (ViewBag.ImageData != null) { }
                var Culture = CultureInfo.CurrentCulture.ToString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];

                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();

                //UPLOADING DOCUMENTS:
                var documentIds = UploadDocuments(obj.UploadedFiles);

                //SAVING TO DB:
                var result = blAccount.AddUpdateAccount(obj, CurrentUser.UserID, out Id);


                if (result != 0 && result != -2 && result != -3 && result != -4)
                {
                    BusinessObject.OrderReceipt objR = new BusinessObject.OrderReceipt();

                    objR = blAccount.SpecimenSignaturePrintbyAccount(Id, Culture, DomainName);

                    Msg = RHome.FormAddMsg;

                    return Json(new { Msg = Msg, MsgFinance = Url.Action("FinancialAddEdit", new { id = Id, type = "Redirect" }) });
                }
                else if (result == -2)
                {
                    Msg = RHome.EmpNICMsg;
                }
                else if (result == -3)
                {
                    Msg = RHome.MsgNTNExits;
                }
                else if (result == -4)
                {
                    Msg = RHome.MsgAccountExits;
                }
                else
                {
                    Msg = RHome.TryAgainMsg;
                }

                return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult UploadDocuments(List<HttpPostedFileBase> files)
        {
            List<string> paths = new List<string>();
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Document.DocumentUpload blDocument = new BusinessLogic.Module.Document.DocumentUpload();

                if (files != null && files.Count > 0)
                {
                    foreach (var file in files)
                    {
                        if (file.ContentLength > 0)
                        {
                            var dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                            string extension = System.IO.Path.GetExtension(file.FileName);
                            string filename = DateTime.Now.ToString("ddMMyyyHmmss") + file.FileName;
                            var filePath = dir + filename;
                            file.SaveAs(filePath);
                            paths.Add("/Files/UploadDocument/" + filename);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }

            return Json(new { paths = paths });
        }

        [HttpGet]
        public JsonResult GetAccountCount()
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var Count = blAccount.GetAccountCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetAccountNumberCounts()
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var Count = blAccount.GetAccountNumberCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult DeleteAccount(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.DeleteAccount(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult AccountClosed()
        {
            BusinessObject.Module.Account.Account Model = new BusinessObject.Module.Account.Account();

            return View(Model);
        }

        public JsonResult AccountClosing(string AccountNumber, string Reason)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.AccountClosing(AccountNumber, Reason);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult AccountActivation(string AccountNumber, string Reason, string AccountStatus)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.AccountActivation(AccountNumber, Reason, AccountStatus);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult AccountActivation()
        {
            return View();
        }

        #endregion Accounts

        #region CashDeposit

        [AjaxAuthorize]
        public ActionResult CashDepositAddEdit(int? id, string type)
        {
            try
            {
                if (type == null)
                {
                    if (id == null)
                    {
                        ViewBag.Heading = RHome.CashDepositAdd;
                        BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                        BusinessObject.Module.Account.CashDeposit CashDeposit = new BusinessObject.Module.Account.CashDeposit();
                        CashDeposit.Currency = blAccount.GetCurrency();
                        return View(CashDeposit);
                    }
                    else
                    {
                        ViewBag.Heading = RHome.CashDepositEdit;
                        BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                        BusinessObject.Module.Account.CashDeposit Item = new BusinessObject.Module.Account.CashDeposit();
                        Item = blAccount.GetCashDepositbyID(id);
                        Item.Currency = blAccount.GetCurrency();

                        return View(Item);
                    }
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

        [AjaxAuthorize]
        public ActionResult CashDepositAddEditForeign(int? id, string type)
        {
            try
            {
                if (type == null)
                {
                    if (id == null)
                    {
                        ViewBag.Heading = RHome.CashDepositAdd2;
                        BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                        BusinessObject.Module.Account.CashDeposit CashDeposit = new BusinessObject.Module.Account.CashDeposit();
                        CashDeposit.Currency = blAccount.GetCurrency();
                        return View(CashDeposit);
                    }
                    else
                    {
                        ViewBag.Heading = RHome.CashDepositEdit;
                        BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                        BusinessObject.Module.Account.CashDeposit Item = new BusinessObject.Module.Account.CashDeposit();
                        Item = blAccount.GetCashDepositbyID(id);
                        Item.Currency = blAccount.GetCurrency();

                        return View(Item);
                    }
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

        [AjaxAuthorize]
        public ActionResult CashDepositList()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "CashDepositList")]
        public JsonResult GetAllCashDeposit()
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var check = blAccount.GetAllCashDeposit();
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult CashDepositAddEdit(BusinessObject.Module.Account.CashDeposit obj)
        {
            try
            {
                int Id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var Culture = CultureInfo.CurrentCulture.ToString();

                var result = blAccount.AddEditCashDeposit(obj, CurrentUser.UserID, out Id);
                if (result != 0 && result != -7 && result != -16 && result != -22)
                {
                    BusinessObject.OrderReceipt obj2 = new BusinessObject.OrderReceipt();
                    //obj2 = blAccount.PrintCashDeposit(result, Culture);
                    Msg = RHome.FormAddMsg;
                    return Json(new { result = obj2.OrderNo, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
                }
                else if (result == -7)
                {
                    Msg = RHome.MsgAccountExitsNot;
                }
                else if (result == -16)
                {
                    Msg = RHome.MsgVaultBalanceComplete;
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
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetCashDepositCount()
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var Count = blAccount.GetCashDepositCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult DeleteCashDeposit(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.DeleteCashDeposit(Id, CurrentUser.UserID);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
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
            return Json(new { result = obj2.OrderNo}, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateAmountCashdeposit(int CDDetailID , int CDMasterID, string CashDepositAccount,string CashDepositCode, string CashDepositType, string CDAmount)
        {
            var Msg = "";
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Item = blAccount.UpdateCashDepositAmount(CDDetailID , CDMasterID , CashDepositAccount, CashDepositCode , CashDepositType, CDAmount , CurrentUser.UserID);
            if (Item == true)
                Msg = RHome.UpdateAmountMsg;
            else
                Msg = RHome.TryAgainMsg;
            return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }

        #endregion CashDeposit

        #region CashWithdrawal

        [AjaxAuthorize]
        public ActionResult CashWithdrawalAddEdit(int? id, string type)
        {
            try
            {
                BusinessLogic.Module.Account.Account ObjBL = new BusinessLogic.Module.Account.Account();
                BusinessObject.Module.Account.CashWithdrawal model = new BusinessObject.Module.Account.CashWithdrawal();
                if (id == null)
                {
                    ViewBag.Heading = RHome.AddCashWithdrawal;
                }
                else
                {
                    if (type == "edit")
                    {
                        ViewBag.Page = "edit";
                    }
                    ViewBag.Heading = RHome.AddCashWithdrawal;
                    model = ObjBL.GetCashWithdrawalbyID(id);
                }
                model.Currency = ObjBL.GetCurrency();
                return View(model);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }

        public ActionResult CashWithdrawalAddEditForeign(int? id, string type)
        {
            try
            {
                BusinessLogic.Module.Account.Account ObjBL = new BusinessLogic.Module.Account.Account();
                BusinessObject.Module.Account.CashWithdrawal model = new BusinessObject.Module.Account.CashWithdrawal();
                if (id == null)
                {
                    ViewBag.Heading = RHome.AddCashWithdrawal2;
                    model.Currency = ObjBL.GetCurrency();
                }
                else
                {
                    if (type == "edit")
                    {
                        ViewBag.Page = "edit";
                    }
                    ViewBag.Heading = RHome.AddCashWithdrawal2;
                    model.Currency = ObjBL.GetCurrency();
                    model = ObjBL.GetCashWithdrawalbyID(id);
                }
                return View(model);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }

        [AjaxAuthorize]
        public ActionResult CashWithdrawalList()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "CashWithdrawalList")]
        public JsonResult GetAllCashWithdrawal()
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var check = blAccount.GetAllCashWithdrawal();
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult CashWithdrawalAddEdit(BusinessObject.Module.Account.CashWithdrawal obj)
        {
            try
            {
                int Id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.CashWithdrawalAddEdit(obj, CurrentUser.UserID, out Id);
                if (result != 0 && result != -5 && result != -7 && result != -15 && result != -16 && result != -22 && result != -23)
                {
                    BusinessObject.OrderReceipt obj2 = new BusinessObject.OrderReceipt();
                    //obj2 = blAccount.PrintCashWithdrawal(result, Culture);
                    Msg = RHome.FormAddMsg;
                    return Json(new { result = obj2.OrderNo, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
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
                else if (result == -7)
                {
                    Msg = RHome.MsgAccountExitsNot;
                }
                else if (result == -22)
                {
                    Msg = RHome.MsgEndDayAlreadyEnd;
                }
                else if (result == -23)
                {
                    Msg = RHome.MsgAddCashInTillEX;
                }
                else
                {
                    Msg = RHome.TryAgainMsg;
                }

                return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetCashWithdrawalCount()
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var Count = blAccount.GetCashWithdrawalCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult DeleteCashWithdrawal(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.DeleteCashWithdrawal(Id, CurrentUser.UserID);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetAllCashWithDrawalDetailList(int Id)
        {
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            var List = blAccount.GetAllCashWithDrawalDetailList(Id);
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult PrintCashWithDrawalDetail(string CashWithdrawalCode)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            BusinessObject.OrderReceipt obj2 = new BusinessObject.OrderReceipt();
            Int32 result = Convert.ToInt32(blAccount.GetAllCashWithdrawal().Where(a => a.CashWithDrawalCode == CashWithdrawalCode).Select(a => a.CashWithDrawalID).FirstOrDefault());
            obj2 = blAccount.PrintCashWithdrawal(result, Culture);
            return Json(new { result = obj2.OrderNo }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateAmountCashWithDrawal(int CWDDetailID, int CWDMasterID, string CashWithDrawlAccount, string CashWithDrawlCode, string CashWithDrawlType, string CWDAmount)
        {
            var Msg = "";
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Item = blAccount.UpdateCashWithdrawalAmount(CWDDetailID, CWDMasterID, CashWithDrawlAccount, CashWithDrawlCode, CashWithDrawlType, CWDAmount, CurrentUser.UserID);
            if (Item == true)
                Msg = RHome.UpdateAmountMsg;
            else
                Msg = RHome.TryAgainMsg;
            return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }

        #endregion CashWithdrawal

        #region CashTransfer

        [AjaxAuthorize]
        public ActionResult CashTransferAddEdit(int? id, string type)
        {
            try
            {
                BusinessLogic.Module.Account.Account ObjBL = new BusinessLogic.Module.Account.Account();
                BusinessObject.Module.Account.CashTransfer model = new BusinessObject.Module.Account.CashTransfer();
                if (id == null)
                {
                    ViewBag.Heading = RHome.AddTransfer;
                    model.Currency = ObjBL.GetCurrency();
                }
                else
                {
                    if (type == "edit")
                    {
                        ViewBag.Page = "edit";
                    }
                    ViewBag.Heading = RHome.AddTransfer;
                    model = ObjBL.GetCashTransferbyID(id);
                    model.Currency = ObjBL.GetCurrency();
                }
                return View(model);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }

        [AjaxAuthorize]
        public ActionResult CashTransferList()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "CashTransferList")]
        public JsonResult GetAllCashTransfer()
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var check = blAccount.GetAllCashTransfer();
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult CashTransferAddEdit(BusinessObject.Module.Account.CashTransfer obj)
        {
            try
            {
                int Id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.CashTransferAddEdit(obj, CurrentUser.UserID, out Id);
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
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetCashTransferCount()
        {
            try { } catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            var Count = blAccount.GetCashTransferCount();
            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeleteCashTransfer(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.DeleteCashTransfer(Id, CurrentUser.UserID);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion CashTransfer

        #region FeeCollection

        #region FeeCollectionInfo

        [AjaxAuthorize]
        public ActionResult FeeCollectionAddEdit(int? id, string type)
        {
            try
            {
                BusinessLogic.Module.Account.Account ObjBL = new BusinessLogic.Module.Account.Account();
                BusinessObject.Module.Account.FeeCollection model = new BusinessObject.Module.Account.FeeCollection();
                if (id == null)
                {
                    ViewBag.Heading = RHome.AddFeeCollection;
                }
                else
                {
                    if (type == "edit")
                    {
                        ViewBag.Page = "edit";
                    }
                    ViewBag.Heading = RHome.AddFeeCollection;
                    model = ObjBL.GetFeeCollectionbyID(id);
                }
                model.Currency = ObjBL.GetCurrency();
                return View(model);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }

        [AjaxAuthorize]
        public ActionResult FeeCollectionList()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "FeeCollectionList")]

        [HttpPost]
        public JsonResult FeeCollectionAddEdit(BusinessObject.Module.Account.FeeCollection obj)
        {
            try
            {
                int Id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                if (obj.FeeCollections.CollectType == "کیش" || obj.FeeCollections.CollectType == "Cash") { obj.Type = "Cash"; }
                else if (obj.FeeCollections.CollectType == "چیک" || obj.FeeCollections.CollectType == "Cheque") { obj.Type = "Cheque"; }
                else if (obj.FeeCollections.CollectType == "پی او ایس" || obj.FeeCollections.CollectType == "POS") { obj.Type = "POS"; }
                string FeeCollectCode = "";
                var result = blAccount.FeeCollectionAddEdit(obj, CurrentUser.UserID, FeeCollectCode, out Id);
                if (result > 1 && (obj.FeeCollections.CollectType == "کیش" || obj.FeeCollections.CollectType == "Cash"))
                {
                    BusinessObject.OrderReceipt obj2 = new BusinessObject.OrderReceipt();
                    obj2 = blAccount.PrintFeesSlip(obj.FeeCollections.FeeCollect_Code, Culture);
                    //obj2.OrderNo = "RPTFEE01";
                    Msg = RHome.FormAddMsg;
                    return Json(new { result = obj2.OrderNo, Msg = Msg, Id , FeeCollectCode }, JsonRequestBehavior.AllowGet);                   
                }
                else if (result > 1)
                {
                    Msg = RHome.FormAddMsg;                  
                }
                else if (result == -5)
                {
                    Msg = RHome.MsgBalance;
                }
                else if (result == -16)
                {
                    Msg = RHome.MsgVaultBalanceComplete;
                }
                else if (result == -9)
                {
                    Msg = RHome.MsgChequeAlreadyUsed;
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
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetAllFeeCollection()
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                if (CurrentUser.UserLoginID == "ashraf" || CurrentUser.UserLoginID == "ummulkitab" || CurrentUser.UserLoginID == "FAdmUser1")
                {
                    var check = blAccount.GetAllFeeCollection().Where(x => x.CreatedBy == 14282 || x.CreatedBy == 14287 || x.CreatedBy == 14293).ToList();
                    return new JsonResult()
                    {
                        Data = check,
                        MaxJsonLength = Int32.MaxValue,
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet
                    };
                    //return Json(check, JsonRequestBehavior.AllowGet);
                }
                else
                { 
                    var check = blAccount.GetAllFeeCollection().Where(x => x.CreatedBy != 14282 && x.CreatedBy != 14287 && x.CreatedBy != 14293).ToList();
                    return new JsonResult()
                    {
                        Data = check,
                        MaxJsonLength = Int32.MaxValue,
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet
                    };
                    //return Json(check, JsonRequestBehavior.AllowGet);
                }
               
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetFeeCollectionCount()
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var Count = blAccount.GetFeeCollectionCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult DeleteFeeCollection(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.DeleteFeeCollection(Id, CurrentUser.UserID);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult FeeSlipPrint(string FeeCode)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                obj = blAccount.PrintFeesSlip(FeeCode, Culture);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region Fee Master Info

        public ActionResult FeeMasterList()
        {
            return View();
        }

        public ActionResult FeeMasterAddEdit(int? id)
        {
            string GenderType = "1";
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            ViewBag.ListStudentClass = blStdInfo.GetAllStudent(GenderType).Where(x => x.Class != null && x.Class != "").Select(a => new { Value = a.Class, Text = a.Class }).Distinct().ToList();
            if (id == null)
            {
                ViewBag.Heading = RHome.AddFeeMaster;
                Entity.FeeMasterCollection obj = new Entity.FeeMasterCollection();
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.Account.Account ObjBL = new BusinessLogic.Module.Account.Account();
                ViewBag.Heading = RHome.UpdateFeeMaster;

                // var Item = blProject.GetProjectbyId(id);

                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.FeeMasterCollection obj = ObjBL.GetFeeMasterCollectionDetailbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.FeeMasterID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult FeeMasterSaveAddEdit(Entity.FeeMasterCollection objFeeMasterCollection)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();

            var result = blAccount.FeeMasterCollectionUpdateDetail(objFeeMasterCollection, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.FeeMasterAddMsg;
            }
            else
            {
                Msg = RHome.FeeMasterUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllFeeMasterCollectionDetails()
        {
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            var check = blAccount.GetAllFeeMasterCollectionDetail();
            foreach (var item in check)
            {
                item.FeesApplicableFromDate = item.FeesApplicableFromDate.Value.Date;
                item.FeesApplicableToDate = item.FeesApplicableToDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetFeeMasterCollectionCount()
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var Count = blAccount.GetFeeMasterCollectionCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult DeleteFeeMasterCollectionDetail(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.DeleteFeeMasterCollection(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region Fee Discount Info

        public ActionResult FeeDiscountMasterList()
        {
            return View();
        }

        public ActionResult FeeDiscountMasterAddEdit(int? id)
        {
            string GenderType = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            if (CurrentUser.UserLoginID == "ashraf" || CurrentUser.UserLoginID == "ummulkitab" || CurrentUser.UserLoginID == "FAdmUser1")
            {
                GenderType = "2";
            }
            else
            {
                GenderType = "1";
            }
                if (id == null)
            {               
                ViewBag.Heading = RHome.AddFeeDiscountMaster;
                ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                Entity.FeeDiscountMaster obj = new Entity.FeeDiscountMaster();
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.Account.Account ObjBL = new BusinessLogic.Module.Account.Account();
                ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                ViewBag.Heading = RHome.UpdateFeeMaster;

                // var Item = blProject.GetProjectbyId(id);

                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.FeeDiscountMaster obj = ObjBL.GetFeeDiscountMastersDetailbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.FeeDiscountMasterID;
                return View(obj);
            }

        }
          
        [HttpGet]
        public JsonResult GetAllFeeDiscountMasterDetails()
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            if (CurrentUser.UserLoginID == "ashraf" || CurrentUser.UserLoginID == "ummulkitab" || CurrentUser.UserLoginID == "FAdmUser1")
            {
                var check = blAccount.GetAllFeeDiscountMasterDetail().Where(x => x.CreatedBy == 14282 || x.CreatedBy == 14287 || x.CreatedBy == 14293).ToList(); ;
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var check = blAccount.GetAllFeeDiscountMasterDetail().Where(x => x.CreatedBy != 14282 && x.CreatedBy != 14287 && x.CreatedBy != 14293).ToList();
                return Json(check, JsonRequestBehavior.AllowGet);
            }
        }
         
        [HttpPost]
        public JsonResult FeeDiscountMasterSaveAddEdit(Entity.FeeDiscountMaster objFeeDiscountMaster)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();

            var result = blAccount.FeeDiscountMasterUpdateDetail(objFeeDiscountMaster, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.FeeDiscountMasterAddMsg;
            }
            else
            {
                Msg = RHome.FeeDiscountMasterUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }
           
        [HttpGet]
        public JsonResult GetFeeDiscountCount()
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var Count = blAccount.GetFeeDiscountCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult DeleteFeeDiscountDetail(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.DeleteFeeDiscountMasters(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #endregion FeeCollection

        #region Cheque Book Issue
        [AjaxAuthorize]
        public ActionResult ChequeBookIssueAddEdit(int? id, string type)
        {
            try
            {
                BusinessLogic.Module.Account.Account ObjBL = new BusinessLogic.Module.Account.Account();
                BusinessObject.Module.Account.ChequeBook model = new BusinessObject.Module.Account.ChequeBook();
                if (id == null)
                {
                    ViewBag.Heading = RHome.ChequeBookIssue;
                }
                else
                {
                    if (type == "edit")
                    {
                        ViewBag.Page = "edit";
                    }
                    ViewBag.Heading = RHome.ChequeBookIssue;
                    model = ObjBL.GetChequeBookIssuebyID(id);
                }
                return View(model);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }

        [HttpGet]
        public JsonResult GetChequeBookIssueCount()
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var Count = blAccount.GetChequeBookIssueCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult ChequeBookIssueAddEdit(BusinessObject.Module.Account.ChequeBook obj)
        {
            try
            {
                int id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();

                var result = blAccount.ChequeBookIssueAddEdit(obj, CurrentUser.UserID, out id);
                if (result == 1) // 1 for Add Item; 2 for update item
                {
                    Msg = RHome.AddChequeBookIssue;
                }
                else if (result == 2)
                {
                    Msg = RHome.UpdateChequeBookIssue;
                }
                else if (result == -5)
                {
                    Msg = RHome.MsgBalance;
                }
                else
                {
                    Msg = RHome.TryAgainMsg;
                }
                return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [AjaxAuthorize]
        public ActionResult ChequeBookIssueList()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "ChequeBookIssueList")]
        public JsonResult GetAllChequeBookIssue()
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var check = blAccount.GetALLChequeBookIssue();
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult DeleteChequeBookIssue(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.DeleteChequeBookIssue(Id, CurrentUser.UserID);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion Cheque Book Issue

        #region AccountLog

        [AjaxAuthorize]
        public ActionResult AccountLogList()
        {
            return View();
        }

        #endregion AccountLog

        #region SpecimenSignature

        public ActionResult SpecimenSignature(int? id)
        {
            try
            {
                if (id == null)
                {
                    ViewBag.Heading = RHome.SpecimenSignature;
                    BusinessObject.Module.Account.SpecimenSignature ModelObject = new BusinessObject.Module.Account.SpecimenSignature();
                    return View(ModelObject);
                }
                else
                {
                    ViewBag.Heading = RHome.SpecimenSignature;
                    BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                    BusinessObject.Module.Account.SpecimenSignature Item = new BusinessObject.Module.Account.SpecimenSignature();
                    //Item.CashDeposits = blAccount.GetCashDepositbyID(id);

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
        public JsonResult SpecimenSignature(BusinessObject.Module.Account.SpecimenSignature obj)
        {
            try
            {
                int Id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();

                var result = blAccount.SpecimenSignature(obj, CurrentUser.UserID, out Id);
                if (result == 1)
                {
                    Msg = RHome.FormAddMsg;
                }
                else if (result == 7)
                {
                    Msg = RHome.MsgAccountExitsNot;
                }
                else if (result == 8)
                {
                    Msg = RHome.MsgAlreadyDeletePreviours;
                }
                else
                {
                    Msg = RHome.TryAgainMsg;
                }
                return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [AjaxAuthorize]
        public ActionResult SpecimenSignatureList()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "SpecimenSignatureList")]
        public JsonResult GetSpecimenSignatureList()
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var check = blAccount.GetALLSpecimenSignatureList();
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult PrintSpecimenSignature(int SpecimenSignatureID)
        {
            try
            {
                // string DomainName = Request.Url.Scheme + @"://" + Request.Url.Host + ":" + Request.Url.Port.ToString();
                string DomainName = "data:image/png;base64,";

                string Type = "Search";
                int UserDepartmentId = 0;
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                obj = blAccount.ReportAccountSpecimenSignaturePrint(SpecimenSignatureID, Culture, DomainName);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult DeleteSpecimenSignature(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.DeleteSpecimenSignature(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion SpecimenSignature

        #region Financial

        [AjaxAuthorize]
        public ActionResult FinancialAddEdit(int? id, string type)
        {
            try
            {
                if (type == null)
                {
                    if (id == null)
                    {
                        ViewBag.Heading = RHome.FinancialAdd;
                        BusinessObject.Module.Account.Financial Financial = new BusinessObject.Module.Account.Financial();
                        return View(Financial);
                    }
                    else
                    {
                        ViewBag.Heading = RHome.FinancialEdit;
                        BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                        BusinessObject.Module.Account.Financial Item = new BusinessObject.Module.Account.Financial();
                        Item.Financials = blAccount.GetFinancialbyID(id);
                        Item.Financials.FinancialID = Item.Financials.FinancialID;
                        if (!string.IsNullOrEmpty(Item.Financials.ProfilePictureURL))
                        {
                            string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + Item.Financials.ProfilePictureURL.Replace("/Files/", "");
                            if (System.IO.File.Exists(path))
                            {
                                byte[] imageByteData = System.IO.File.ReadAllBytes(path);
                                string imageBase64Data = Convert.ToBase64String(imageByteData);
                                string imageDataURL = string.Format("data:image/jpeg;base64,{0}", imageBase64Data);
                                ViewBag.ImageData = imageDataURL;
                            }
                            else
                            {
                                ViewBag.ImageData = "";
                            }

                            Item.PictureSrc = "";
                        }
                        ViewBag.Page = "Edit";
                        Session["DocumentUploadID"] = id;
                        ViewBag.DocumentModel = new Entity.SMSDocument();

                        return View(Item);
                    }
                }
                else
                {
                    ViewBag.Heading = RHome.FinancialEdit;
                    BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                    BusinessObject.Module.Account.Financial Item = new BusinessObject.Module.Account.Financial();
                    Item = blAccount.GetFinancialbyAccountID(id);
                    // Item.Financials.FinancialID = Item.Financials.FinancialID;
                    if (!string.IsNullOrEmpty(Item.Financials.ProfilePictureURL))
                    {
                        string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + Item.Financials.ProfilePictureURL.Replace("/Files/", "");
                        if (System.IO.File.Exists(path))
                        {
                            byte[] imageByteData = System.IO.File.ReadAllBytes(path);
                            string imageBase64Data = Convert.ToBase64String(imageByteData);
                            string imageDataURL = string.Format("data:image/jpeg;base64,{0}", imageBase64Data);
                            ViewBag.ImageData = imageDataURL;
                        }
                        else
                        {
                            ViewBag.ImageData = "";
                        }

                        Item.PictureSrc = "";
                    }

                    return View(Item);
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }

        [AjaxAuthorize]
        public ActionResult FinancialList()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "FinancialList")]
        public JsonResult GetAllFinancial()
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var check = blAccount.GetAllFinancial();
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult FinancialAddEdit(BusinessObject.Module.Account.Financial obj)
        {
            try
            {
                int Id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();

                var result = blAccount.FinancialAddEdit(obj, CurrentUser.UserID, out Id);
                if (result == 1)
                {
                    Msg = RHome.FormAddMsg;
                }
                else if (result == 7)
                {
                    Msg = RHome.MsgAccountExitsNot;
                }
                else
                {
                    Msg = RHome.TryAgainMsg;
                }
                return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetFinancialCount()
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var Count = blAccount.GetFinancialCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult DeleteFinancial(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.DeleteFinancial(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion Financial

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

        public JsonResult FetchChequeNumber(string ChequeNumber, string type)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.FetchChequeNumber(ChequeNumber, type);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult FetchByCHEQUE(string AccountNumber, string Number)
        {
            try
            {
                var Msg = string.Empty;
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.FetchByCHEQUE(AccountNumber, Number);
                if (result == 1)
                {
                    Msg = RHome.MsgChequeVerified;
                }
                else if (result == 0)
                {
                    Msg = RHome.MsgChequeVerifiedNot;
                }
                else if (result == 2)
                {
                    Msg = RHome.MsgChequeAlreadyUsed;
                }
                return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);

                //return Json(result, Msg, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult FetchByPOS(string Number)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.FetchByPOS(Number);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetFetchByStudentCode(string Number)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.GetFetchByStudentCode(Number);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetFetchData(string Number, string Type)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.GetFetchData(Number, Type);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetFetchData2(string Number, string Type)
        {
            try
            {
                BusinessLogic.Module.Account.Account bl = new BusinessLogic.Module.Account.Account();
                var result = bl.GetFetchData2(Number, Type);
                if (!string.IsNullOrEmpty(result.PictureSrc))
                {
                    string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + result.PictureSrc.Replace("/Files/", "");
                    if (System.IO.File.Exists(path))
                    {
                        byte[] imageByteData = System.IO.File.ReadAllBytes(path);
                        string imageBase64Data = Convert.ToBase64String(imageByteData);
                        string imageDataURL = string.Format("data:image/jpeg;base64,{0}", imageBase64Data);
                        ViewBag.ImageData = imageDataURL;
                        result.PictureSrc = ViewBag.ImageData;
                    }
                    else
                    {
                        ViewBag.ImageData = "";
                        result.PictureSrc = ViewBag.ImageData;
                    }

                    //  result.PictureSrc = "";
                }
               

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [AjaxAuthorize(actionName: "AccountLogList")]
        public JsonResult GetAllAccountLog()
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var check = blAccount.GetAllAccountLog().Where(x => x.UserID == CurrentUser.UserID);
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetFetchByPhone(string Phone, string AcctType)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.GetFetchByPhone(Phone, AcctType);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetFetchByNic(string Nic, string AcctType)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.GetFetchByNic(Nic, AcctType);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetFetchByCodeNo(string FormType, string CodeNo)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.GetFetchByCodeNo(FormType, CodeNo);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetJamiaListbyDepart(int Id)
        {
            try
            {
                BusinessLogic.Module.Account.Account blEmployee = new BusinessLogic.Module.Account.Account();

                //var List = blEmployee.GetEmployeeListbyDepart(Id).Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName }).ToList();
                var List = blEmployee.GetJamiaListbyDepart(Id).Select(a => new { Value = a.DropVal, Text = a.DropVal }).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetSignaturesByAccount(string Number)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.GetSignaturesByAccount(Number);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion Search

        #region Documents
        public JsonResult SaveAccountImportDocument(HttpPostedFileBase PathAccountInfo)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccountInfo = new BusinessLogic.Module.Account.Account();
                Entity.InventoryManagementEntities context = new Entity.InventoryManagementEntities();
                var Culture = CultureInfo.CurrentCulture.ToString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Msg = "";
                var Msg2 = "";
                DataSet ds = new DataSet();
                if (PathAccountInfo.ContentLength > 0)
                {
                    var Dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                    string fileExtension = System.IO.Path.GetExtension(PathAccountInfo.FileName);
                    if (fileExtension == ".xls" || fileExtension == ".xlsx")
                    {
                        string filename = DateTime.Now.ToString("ddMMyyyHmmss") + PathAccountInfo.FileName;
                        string fileLocation = Dir + filename;
                        if (System.IO.File.Exists(fileLocation))
                        {
                            System.IO.File.Delete(fileLocation);
                        }
                        PathAccountInfo.SaveAs(fileLocation);
                        string excelConnectionString = string.Empty;
                        excelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
                        fileLocation + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                        //connection String for xls file format.
                        if (fileExtension == ".xls")
                        {
                            excelConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" +
                            fileLocation + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                        }
                        //connection String for xlsx file format.
                        else if (fileExtension == ".xlsx")
                        {
                            excelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
                            fileLocation + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                        }
                        OleDbConnection excelConnection = new OleDbConnection(excelConnectionString);
                        excelConnection.Open();
                        DataTable dt = new DataTable();
                        dt = excelConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                        if (dt == null)
                        {
                            return null;
                        }
                        String[] excelSheets = new String[dt.Rows.Count];
                        int t = 0;
                        //excel data saves in temp file here.
                        foreach (DataRow row in dt.Rows)
                        {
                            excelSheets[t] = row["TABLE_NAME"].ToString();
                            t++;
                        }
                        OleDbConnection excelConnection1 = new OleDbConnection(excelConnectionString);

                        string query = string.Format("Select * from [{0}]", excelSheets[0]);

                        using (OleDbDataAdapter dataAdapter = new OleDbDataAdapter(query, excelConnection1))
                        {
                            dataAdapter.Fill(ds);
                        }
                        var result = blAccountInfo.InportDataSetAccount(ds, CurrentUser.UserID, Culture);
                        Msg2 = result.ToString() + " Records Import Successfully";
                    }
                }

                return Json(new { resultID = 1, Msg = Msg2 }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult ImportTemplate()
        {
            try { } catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
            try
            {
                BusinessLogic.Module.Account.Account Blobject = new BusinessLogic.Module.Account.Account();
                var Culture = CultureInfo.CurrentCulture.ToString();
                string filepath = "";
                string contentType = "";
                byte[] filedata = null;
                if (Culture == "en-US")
                {
                    filedata = Blobject.AccountImportTemplateDownload(Culture);
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/AccountImportTemplate_Eng.xls";
                    contentType = MimeMapping.GetMimeMapping(filepath);
                }
                else
                {
                    filedata = Blobject.AccountImportTemplateDownload(Culture);
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/AccountImportTemplate_Urdu.xls";
                    contentType = MimeMapping.GetMimeMapping(filepath);
                }

                return File(filedata, contentType);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }
        [HttpPost]
        public JsonResult SaveSMSDocument(Entity.SMSDocument obj, HttpPostedFileBase Path, string controller)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Document.DocumentUpload blDocument = new BusinessLogic.Module.Document.DocumentUpload();
                if (Path.ContentLength > 0)
                {
                    // Random objRand = new Random(DateTime.Now.Millisecond);
                    var Dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                    string extension = System.IO.Path.GetExtension(Path.FileName);
                    string filename = DateTime.Now.ToString("ddMMyyyHmmss") + Path.FileName;
                    var filePath = Dir + filename;
                    Path.SaveAs(filePath);
                    obj.Path = "/Files/UploadDocument/" + filename;
                    obj.EntityName = controller;
                    //obj.EntityId = obj.IDKey;
                    obj.EntityId = int.Parse(Session["DocumentUploadID"].ToString());
                }
                blDocument.AddDocumentSMS(obj, CurrentUser.UserID);
                Session["ControllerName"] = controller;
                return Json(new { resultID = 1 }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetAllDocumentAcc()
        {
            try
            {
                string ControllerName = Session["ControllerName"].ToString();
                int id = int.Parse(Session["DocumentUploadID"].ToString());
                BusinessLogic.Module.Document.DocumentUpload blDocument = new BusinessLogic.Module.Document.DocumentUpload();
                var check = blDocument.GetAllDocumentSMS().Where(x => x.EntityId == id && x.EntityName == ControllerName).ToList();

                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult DeleteDocumentSMS(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Document.DocumentUpload blDocument = new BusinessLogic.Module.Document.DocumentUpload();
                var item = blDocument.GetDocumentSMSById(Id);
                var FileName = item.Path;
                var FilePath = FileName.Split('/');
                var filePath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/" + FilePath[3];
                System.IO.File.Delete(filePath);
                var result = blDocument.DeleteDocumentSMS(Id, int.Parse(CurrentUser.UserID.ToString()));
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult PrintCashDeposit(int ReportID_)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                obj = blAccount.PrintCashDeposit(ReportID_, Culture);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult PrintCashWithDrawal(int ReportID_)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                obj = blAccount.PrintCashWithdrawal(ReportID_, Culture);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion Documents

        #endregion BankManagement
    }
}
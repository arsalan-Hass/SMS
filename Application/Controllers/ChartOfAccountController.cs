using REPPortal.Content.Texts;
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
    public class ChartOfAccountController : BaseController
    {
        
        #region Chart Of Account
        public ActionResult ChartOfAccountList()
        {
            return View();
        }
        public ActionResult AddEdit(int? id)
        {
           
            Session["ControllerName"] = "ChartOfAccount";
            if (id == null)
            {
                ViewBag.Heading = RHome.AccountChartTitle;
                ViewData["EmpId"] = 0;
                //ViewBag.DocumentModel = new Entity.Document();
                Entity.ChartOfAccountMaster obj = new Entity.ChartOfAccountMaster();               
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
                ViewBag.Heading = RHome.AccountChartUpdate;                           
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.ChartOfAccountMaster obj = blChartOfAccount.GetChartOfAccountId(id);                
                return View(obj);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEditChartOfAccount(Entity.ChartOfAccountMaster ChartOfAccountMaster_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();

            var result = blChartOfAccount.UpdateChartOfAccount(ChartOfAccountMaster_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.ChartOfAccountAddMsg;
            }
            else
            {
                Msg = RHome.ChartOfAccountUpdateMsg;
            }
            return Json(new { result, Msg = Msg , id}, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteChartOfAccount(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();

            var result = blChartOfAccount.DeleteChartOfAccount(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllChartOFAccounts()
        {
            BusinessLogic.Module.Settings.ChartOfAccount blMilkChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();

            var check = blMilkChartOfAccount.GetAllChartOFAccount();           
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetChartOfAccountCounts()
        {
            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
            var Count = blChartOfAccount.GetChartOfAccountCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveChartOfAccImportDocument(HttpPostedFileBase PathChartOfAccount)
        {
            try
            {
                Entity.InventoryManagementEntities context = new Entity.InventoryManagementEntities();
                var Culture = CultureInfo.CurrentCulture.ToString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Msg = "";
                DataSet ds = new DataSet();
                if (PathChartOfAccount.ContentLength > 0)
                {
                    var Dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                    string fileExtension = System.IO.Path.GetExtension(PathChartOfAccount.FileName);
                    if (fileExtension == ".xls" || fileExtension == ".xlsx")
                    {
                        string filename = DateTime.Now.ToString("ddMMyyyHmmss") + PathChartOfAccount.FileName;
                        string fileLocation = Dir + filename;
                        if (System.IO.File.Exists(fileLocation))
                        {
                            System.IO.File.Delete(fileLocation);
                        }
                        PathChartOfAccount.SaveAs(fileLocation);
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
                        
                        if (Culture == "en-US")
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                var ChartOfAccountCode = ds.Tables[0].Rows[i][0].ToString();                               
                                var ChartOfAccountList = context.ChartOfAccountMasters.Where(x => x.ChartOfAccSystemCode == ChartOfAccountCode && x.IsDeleted == false).FirstOrDefault();
                                if (ChartOfAccountList == null)
                                {
                                    Entity.ChartOfAccountMaster ChartOfAccount = new Entity.ChartOfAccountMaster();
                                    ChartOfAccount.ChartOfAccSystemCode = ds.Tables[0].Rows[i][0].ToString();
                                    ChartOfAccount.ChartOfAccountCode = ds.Tables[0].Rows[i][1].ToString();
                                    ChartOfAccount.ChartOfAccountName = ds.Tables[0].Rows[i][2].ToString();
                                    ChartOfAccount.ChartOfAccountGroup = ds.Tables[0].Rows[i][3].ToString();
                                    ChartOfAccount.ChartOfAccountLevel = ds.Tables[0].Rows[i][4].ToString();                                   
                                    ChartOfAccount.CreatedDate = DateTime.Now;
                                    ChartOfAccount.CreatedBy = CurrentUser.UserID;
                                    ChartOfAccount.IsDeleted = false;
                                    context.ChartOfAccountMasters.Add(ChartOfAccount);
                                    context.SaveChanges();
                                }
                                else
                                {
                                    ChartOfAccountList.ChartOfAccSystemCode = ds.Tables[0].Rows[i][0].ToString();
                                    ChartOfAccountList.ChartOfAccountCode = ds.Tables[0].Rows[i][1].ToString();
                                    ChartOfAccountList.ChartOfAccountName = ds.Tables[0].Rows[i][2].ToString();
                                    ChartOfAccountList.ChartOfAccountGroup = ds.Tables[0].Rows[i][3].ToString();
                                    ChartOfAccountList.ChartOfAccountLevel = ds.Tables[0].Rows[i][4].ToString();                                    
                                    ChartOfAccountList.ModifiedDate = DateTime.Now;
                                    ChartOfAccountList.ModifiedBy = CurrentUser.UserID;
                                    context.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                var ChartOfAccountCode = ds.Tables[0].Rows[i][0].ToString();
                                var ChartOfAccountList = context.ChartOfAccountMasters.Where(x => x.ChartOfAccSystemCode == ChartOfAccountCode && x.IsDeleted == false).FirstOrDefault();
                                if (ChartOfAccountList == null)
                                {
                                    Entity.ChartOfAccountMaster ChartOfAccount = new Entity.ChartOfAccountMaster();
                                    ChartOfAccount.ChartOfAccSystemCode = ds.Tables[0].Rows[i][0].ToString();
                                    ChartOfAccount.ChartOfAccountCode = ds.Tables[0].Rows[i][1].ToString();
                                    ChartOfAccount.ChartOfAccountName = ds.Tables[0].Rows[i][2].ToString();
                                    ChartOfAccount.ChartOfAccountGroup = ds.Tables[0].Rows[i][3].ToString();
                                    ChartOfAccount.ChartOfAccountLevel = ds.Tables[0].Rows[i][4].ToString();
                                    ChartOfAccount.CreatedDate = DateTime.Now;
                                    ChartOfAccount.CreatedBy = CurrentUser.UserID;
                                    ChartOfAccount.IsDeleted = false;
                                    context.ChartOfAccountMasters.Add(ChartOfAccount);
                                    context.SaveChanges();
                                }
                                else
                                {
                                    ChartOfAccountList.ChartOfAccSystemCode = ds.Tables[0].Rows[i][0].ToString();
                                    ChartOfAccountList.ChartOfAccountCode = ds.Tables[0].Rows[i][1].ToString();
                                    ChartOfAccountList.ChartOfAccountName = ds.Tables[0].Rows[i][2].ToString();
                                    ChartOfAccountList.ChartOfAccountGroup = ds.Tables[0].Rows[i][3].ToString();
                                    ChartOfAccountList.ChartOfAccountLevel = ds.Tables[0].Rows[i][4].ToString();
                                    ChartOfAccountList.ModifiedDate = DateTime.Now;
                                    ChartOfAccountList.ModifiedBy = CurrentUser.UserID;
                                    context.SaveChanges();
                                }
                            }

                        }
                    }
                }

                return Json(new { resultID = 1, Msg = "Chart Of Account Import Successfully" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {              
                return Json(new { Msg = "Chart Of Account Import Import UnSuccessfully" }, JsonRequestBehavior.AllowGet);
            }
        } 

        public ActionResult ImportTemplate()
        {
            BusinessLogic.Module.Settings.ChartOfAccount Blobject = new BusinessLogic.Module.Settings.ChartOfAccount();

            var Culture = CultureInfo.CurrentCulture.ToString();
            string filepath = "";
            string contentType = "";
            byte[] filedata = null;
            if (Culture == "en-US")
            {
                filedata = Blobject.ChartAccImportTemplateDownload(Culture);
                filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/SampleChartOfAccountTemplate.xlsx";
                contentType = MimeMapping.GetMimeMapping(filepath);
            }
            else
            {
                filedata = Blobject.ChartAccImportTemplateDownload(Culture);
                filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/SampleChartOfAccountTemplate.xlsx";
                contentType = MimeMapping.GetMimeMapping(filepath);
            }

            return File(filedata, contentType);
        }
        #endregion

        #region Account Type
        public ActionResult AccountTypeList()
        {
            return View();
        }

        public ActionResult AccountTypeAddEdit(int? id)
        {

            Session["ControllerName"] = "ChartOfAccount";
            if (id == null)
            {
                ViewBag.Heading = RHome.AddAccountType;
                ViewData["EmpId"] = 0;
                //ViewBag.DocumentModel = new Entity.Document();
                Entity.AccountTypeMaster obj = new Entity.AccountTypeMaster();
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
                ViewBag.Heading = RHome.UpdateAccountType;
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.AccountTypeMaster obj = blChartOfAccount.GetAccountTypeId(id);
                return View(obj);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEditAccountType(Entity.AccountTypeMaster AccountTypeMaster_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();

            var result = blChartOfAccount.UpdateAccountType(AccountTypeMaster_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AccountTypeAddMsg;
            }
            else
            {
                Msg = RHome.AccountTypeUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteAccountType(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();

            var result = blChartOfAccount.DeleteAccountType(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllAccountType()
        {
            BusinessLogic.Module.Settings.ChartOfAccount blMilkChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();

            var check = blMilkChartOfAccount.GetAllAccountType();
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAccountTypeCounts()
        {
            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
            var Count = blChartOfAccount.GetAccountTypeCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }


        #endregion

        #region Account Group
        public ActionResult AccountGroupList()
        {
            return View();
        }

        public ActionResult AccountGroupAddEdit(int? id)
        {

            Session["ControllerName"] = "ChartOfAccount";

            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
            ViewBag.ListAccountTypeCode = blChartOfAccount.GetAllAccountType().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountTypeCode, Text = a.AccountTypeCode +" "+ a.AccountTypeDescription }).ToList();
            if (id == null)
            {
                ViewBag.Heading = RHome.AddAccountGroup;
                ViewData["EmpId"] = 0;
                //ViewBag.DocumentModel = new Entity.Document();
                Entity.AccountGroupMaster  obj = new Entity.AccountGroupMaster();
                return View(obj);
            }
            else
            {               
                ViewBag.Heading = RHome.UpdateAccountGroup;
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.AccountGroupMaster obj = blChartOfAccount.GetAccountGroupId(id);
                return View(obj);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEditAccountGroup(Entity.AccountGroupMaster AccountGroupMaster_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();

            var result = blChartOfAccount.UpdateAccountGroup(AccountGroupMaster_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AccountGroupAddMsg;
            }
            else
            {
                Msg = RHome.AccountGroupUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteAccountGroup(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();

            var result = blChartOfAccount.DeleteAccountGroup(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllAccountGroup()
        {
            BusinessLogic.Module.Settings.ChartOfAccount blMilkChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();

            var check = blMilkChartOfAccount.GetAllAccountGroup();
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAccountGroupCounts()
        {
            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
            var Count = blChartOfAccount.GetAccountGroupCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }


        #endregion

        #region Account Sub-Group
        public ActionResult AccountSubGroupList()
        {
            return View();
        }

        public ActionResult AccountSubGroupAddEdit(int? id)
        {

            Session["ControllerName"] = "ChartOfAccount";

            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
            ViewBag.ListAccountTypeCode = blChartOfAccount.GetAllAccountType().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountTypeCode, Text = a.AccountTypeCode +" "+a.AccountTypeDescription }).ToList();
            ViewBag.ListAccountGroupCode = blChartOfAccount.GetAllAccountGroup().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountGroupCode, Text = a.AccountGroupCode +" "+a.AccountGroupDescription}).ToList();
            if (id == null)
            {
                ViewBag.Heading = RHome.AddAccountSubGroup;
                ViewData["EmpId"] = 0;
                //ViewBag.DocumentModel = new Entity.Document();
                Entity.AccountSubGroupMaster obj = new Entity.AccountSubGroupMaster();
                return View(obj);
            }
            else
            {
                ViewBag.Heading = RHome.UpdateAccountSubGroup;
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.AccountSubGroupMaster obj = blChartOfAccount.GetAccountSubGroupId(id);
                return View(obj);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEditAccountSubGroup(Entity.AccountSubGroupMaster AccountSubGroupMaster_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();

            var result = blChartOfAccount.UpdateAccountSubGroup(AccountSubGroupMaster_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AccountSubGroupAddMsg;
            }
            else
            {
                Msg = RHome.AccountSubGroupUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteAccountSubGroup(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();

            var result = blChartOfAccount.DeleteAccountSubGroup(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllAccountSubGroup()
        {
            BusinessLogic.Module.Settings.ChartOfAccount blMilkChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();

            var check = blMilkChartOfAccount.GetAllAccountSubGroup();
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAccountSubGroupCounts()
        {
            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
            var Count = blChartOfAccount.GetAccountSubGroupCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

       
        #endregion

        #region Individual Account
        public ActionResult IndividualAccountList()
        {
            return View();
        }

        public ActionResult IndividualAccountAddEdit(int? id)
        {

            Session["ControllerName"] = "ChartOfAccount";

            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
            BusinessLogic.Module.LedgerAccount.LedgerAccount blLedgerAccount = new BusinessLogic.Module.LedgerAccount.LedgerAccount();
            ViewBag.ListAccountTypeCode = blChartOfAccount.GetAllAccountType().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountTypeCode, Text = a.AccountTypeCode +" "+ a.AccountTypeDescription }).ToList();
            ViewBag.ListAccountGroupCode = blChartOfAccount.GetAllAccountGroup().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountGroupCode, Text = a.AccountGroupCode +" "+ a.AccountGroupDescription}).ToList();
            ViewBag.ListAccountSubGroupCode = blChartOfAccount.GetAllAccountSubGroup().Where(x => x.IsDeleted == false).Select(a => new { Value = a.AccountSubGroupCode, Text = a.AccountSubGroupCode +" "+a.AccountSubGroupDescription}).ToList();
            ViewBag.ListIndividualAccountCode = blLedgerAccount.GetAllGeneralLedgerAccount().Where(x => x.IsDeleted == false).Select(a => new { Value = a.LedgerAccount + " " + a.Gen_Led_Tiltle, Text = a.LedgerAccount + " " + a.Gen_Led_Tiltle }).ToList();

            if (id == null)
            {
                ViewBag.Heading = RHome.AddIndividualAccount;
                ViewData["EmpId"] = 0;
                //ViewBag.DocumentModel = new Entity.Document();
                Entity.IndividualAccountMaster obj = new Entity.IndividualAccountMaster();
                return View(obj);
            }
            else
            {
                ViewBag.Heading = RHome.UpdateIndividualAccounts;
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.IndividualAccountMaster obj = blChartOfAccount.GetIndividualAccountId(id);
                return View(obj);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEditIndividualAccount(Entity.IndividualAccountMaster IndividualAccountMaster_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();

            var result = blChartOfAccount.UpdateIndividualAccount(IndividualAccountMaster_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.IndividualAccountAddMsg;
            }
            else
            {
                Msg = RHome.IndividualAccountUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteIndividualAccount(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();

            var result = blChartOfAccount.DeleteIndividualAccount(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllIndividualAccount()
        {
            BusinessLogic.Module.Settings.ChartOfAccount blMilkChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();

            var check = blMilkChartOfAccount.GetAllIndividualAccount();
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetIndividualAccountCounts()
        {
            BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
            var Count = blChartOfAccount.GetIndividualAccountCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }


        #endregion

        #region Search Value
        [HttpGet]
        public JsonResult GetAccountGroupCodes(string Accountgroupcode)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Settings.ChartOfAccount blChartOfAccount = new BusinessLogic.Module.Settings.ChartOfAccount();
                var List = blChartOfAccount.GetAllAccountGroup().Where(x => x.IsDeleted == false && x.AccountTypeCode == Accountgroupcode).Select(a => new { Value = a.AccountGroupCode, Text = a.AccountGroupCode +" "+ a.AccountGroupDescription }).ToList();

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
                var List = blChartOfAccount.GetAllAccountSubGroup().Where(x => x.IsDeleted == false && x.AccountGroupCode == AccountSubgroupcode).Select(a => new { Value = a.AccountSubGroupCode, Text = a.AccountSubGroupCode +" "+a.AccountSubGroupDescription }).ToList();

                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

    }
}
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
    public class AdmissionFormInfoController : BaseController

    {
        #region AddEditListSearch
  
        public ActionResult AdmissionAddEdit(int? id)
        {
            try
            {
                Session["ControllerName"] = "StudentInfo";
                if (id == null)
                {
                    string GenderType = "1";
                   // ViewBag.Heading = RHome.EmpAdd;
                    BusinessObject.Module.AdmissionInfo.AdmissionInfo Item = new BusinessObject.Module.AdmissionInfo.AdmissionInfo();
                    BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                    BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
                    BusinessLogic.Module.RegistrationInfo.RegistrationInfo blRegistrationInfo = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                    //ViewData["ddlProvince"] = blStudentInfo.GetAllProvinces();
                    ViewBag.ListStudentCode = blStudentInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                    ViewBag.ListInstitutionName = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null).Select(a => new { Value = a.InstitutionId, Text = a.InstitutionName });
                    ViewBag.ListRegistrationCode = blRegistrationInfo.GetAllRegistrationInfo().Where(x => x.RegistrationCode != null).Select(a => new { Value = a.RegistrationCode, Text = a.RegistrationCode });
                    //ViewBag.DocumentModel = new Entity.SMSDocument();
                    Session["DocumentUploadID"] = 0;
                    TempData["StuID"] = 0;
                    return View(Item);
                }
                else
                {
                    string GenderType = "1";
                    //ViewBag.Heading = RHome.Empupdate;              
                    BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                    BusinessLogic.Module.RegistrationInfo.RegistrationInfo blRegistrationInfo = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                    BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
                    BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
                    BusinessObject.Module.AdmissionInfo.AdmissionInfo Item = new BusinessObject.Module.AdmissionInfo.AdmissionInfo();
                    
                    ViewBag.ListStudentCode = blStudentInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                    ViewBag.ListInstitutionName = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null).Select(a => new { Value = a.InstitutionId, Text = a.InstitutionName });
                    ViewBag.ListRegistrationCode = blRegistrationInfo.GetAllRegistrationInfo().Where(x => x.RegistrationCode != null).Select(a => new { Value = a.RegistrationCode, Text = a.RegistrationCode });

                    Item = blAdmissionInfo.GetAdmissionInfobyId(id);
                    Item.AdmissionInfoID = Item.AdmissionInfos.AdmissionID;
                    var abc = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null && x.InstitutionAffiliateNumber == Item.AdmissionInfos.InstitutionAffiliateNumber).FirstOrDefault();
                    if(abc != null) 
                    { 
                        Item.InstitutionName = abc.InstitutionName;
                        Item.InstitutionAddress = abc.InstitutionAddress;
                        Item.InstitutionSuperintendentName = abc.InstitutionSuperintendentName;
                        Item.InstitutionSuperintendentMobileNo = abc.InstitutionSuperintendentMobileNo;
                    }
                  
                    Item.AdmissionInfos.ExamStatus = Item.AdmissionInfos.ExamStatus;
                    if (!string.IsNullOrEmpty(Item.AdmissionInfos.StdProfilePictureURL))
                    {
                        string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + Item.AdmissionInfos.StdProfilePictureURL.Replace("/Files/", "");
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
                    //Session["DocumentUploadID"] = id;
                    //ViewBag.DocumentModel = new Entity.SMSDocument();
                    return View(Item);
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(BusinessObject.Module.AdmissionInfo.AdmissionInfo AdmissionInfo_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
            if (AdmissionInfo_.isStudentStatus)
            {
                AdmissionInfo_.AdmissionInfos.StudentStatus = RHome.Regular;
            }
            else
            {
                AdmissionInfo_.AdmissionInfos.StudentStatus = RHome.Free;
            }
            if (AdmissionInfo_.isNatureOfExam)
            {
                AdmissionInfo_.AdmissionInfos.NatureOfExam = RHome.Annually;
            }
            else
            {
                AdmissionInfo_.AdmissionInfos.NatureOfExam = RHome.Renewal;
            }
            var result = blAdmissionInfo.UpdateAdmissionInfoDetail(AdmissionInfo_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AddAdmissionFormsMsg;
            }
            else
            {
                Msg = RHome.UpdateAdmissionFormsMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAdmissionInfoCounts()
        {
            try
            {
                BusinessLogic.Module.AdmissionInfo.AdmissionInfo blDocument = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
                var Count = blDocument.GetAdmissionInfoCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }
     
        public ActionResult AdmissionList()
        {
            try
            {
                BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
                ViewBag.ListInstitutionName = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null).Select(a => new { Value = a.InstitutionAffiliateNumber, Text = a.InstitutionName });
                return View();
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllAdmissionInfos()
        {
            try
            {
                var List = new List<Entity.SMS_GetAllAdmissionInfo_Result>();
                BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
                List = blAdmissionInfo.GetAllAdmissionInfo().ToList();
                return new JsonResult()
                {
                    Data = List,
                    MaxJsonLength = Int32.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
                //return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteAdmissionInfos(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
                var result = blAdmissionInfo.DeleteAdmissionInfo(Id); 
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllRegistrationByCode(string RegistrationCode)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllRegistrationInfo_Result>();
                BusinessLogic.Module.RegistrationInfo.RegistrationInfo blStudent = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                List = blStudent.GetAllRegistrationInfo().Where(x=> x.RegistrationCode == RegistrationCode).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllInstitutionByName(string InstitutionName)
        {
            try
            {
                Int32 InstitutionID = Convert.ToInt32(InstitutionName);
                var List = new List<Entity.SMS_GetAllInstitutionDetails_Result>();
                BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
                List = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionId == InstitutionID).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllSubjectwiseExamStatus(string ExamLevelSubjects)
        {
            try
            {
                BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
                var List = blInstitutionName.GetAllInstitutionExamLevelSubject().Where(x => x.ExamLevelSubjectsLevel == ExamLevelSubjects).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult CheckDuplicateRollNumbers( string RollNumber)
        {
            try
            {
                var Msg = "";
                var List = new List<Entity.SMS_GetAllAdmissionInfo_Result>();
                BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
                List = blAdmissionInfo.GetAllAdmissionInfo().Where(x=>x.RollNumber == RollNumber).ToList();
                if(List.Count > 0)
                {                
                   Msg = RHome.ISExistRollNumber;
                }
                return Json(new { List, Msg }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion AddEditListSearch

        #region Percentage Type
        public ActionResult PercentageTypeList()
        {
            return View();
        }
        public ActionResult PercentageTypeAddEdit(int? id)
        {
            if (id == null)
            {
                ViewBag.Heading = RHome.AddPercentageTypeTittle;
                Entity.PercentageType obj = new Entity.PercentageType();
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
                ViewBag.Heading = RHome.UpdatePercentageType;
                // var Item = blProject.GetProjectbyId(id);
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.PercentageType obj = blAdmissionInfo.GetPercentageTypeDetailbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.PercentageTypeID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult PercentageTypeSaveAddEdit(Entity.PercentageType ObjPercentageType_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
            var result = blAdmissionInfo.UpdatePercentageTypeDetail(ObjPercentageType_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AddPercentageTypeMsg;
            }
            else
            {
                Msg = RHome.UpdatePercentageTypeMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetPercentageTypeCounts()
        {
            try
            {
                BusinessLogic.Module.AdmissionInfo.AdmissionInfo blDocument = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
                var Count = blDocument.GetPercentageTypeCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllPercentageTypeDetail()
        {
            BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();

            var check = blAdmissionInfo.GetAllPercentageTypeDetails();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Document

        public JsonResult SaveRegistrationInfoImportDocument(HttpPostedFileBase PathRegistrationInfo)
        {
            try
            {
                BusinessLogic.Module.RegistrationInfo.RegistrationInfo blStudentInfo = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                Entity.InventoryManagementEntities context = new Entity.InventoryManagementEntities();
                var Culture = CultureInfo.CurrentCulture.ToString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Msg = "";
                var Msg2 = "";
                DataSet ds = new DataSet();
                if (PathRegistrationInfo.ContentLength > 0)
                {
                    var Dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                    string fileExtension = System.IO.Path.GetExtension(PathRegistrationInfo.FileName);
                    if (fileExtension == ".xls" || fileExtension == ".xlsx")
                    {
                        string filename = DateTime.Now.ToString("ddMMyyyHmmss") + PathRegistrationInfo.FileName;
                        string fileLocation = Dir + filename;
                        if (System.IO.File.Exists(fileLocation))
                        {
                            System.IO.File.Delete(fileLocation);
                        }
                        PathRegistrationInfo.SaveAs(fileLocation);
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
                        var result = blStudentInfo.ImportDataSet(ds, CurrentUser.UserID, Culture);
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
                BusinessLogic.Module.RegistrationInfo.RegistrationInfo Blobject = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                var Culture = CultureInfo.CurrentCulture.ToString();
                string filepath = "";
                string contentType = "";
                byte[] filedata = null;
                if (Culture == "en-US")
                {
                    filedata = Blobject.RegistrationInfoImportTemplateDownload(Culture);
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "Templates\\RegistrationInfoTemplate_Urdu.xls";
                    contentType = MimeMapping.GetMimeMapping(filepath);
                }
                else
                {
                    filedata = Blobject.RegistrationInfoImportTemplateDownload(Culture);
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "Templates\\RegistrationInfoTemplate_Urdu.xls";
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

        public ActionResult AdmissionInfoDocExport(string InstitutionNameCode)
        {
            try
            {
                var Culture = CultureInfo.CurrentCulture.ToString();
                BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
                string filepath = "";
                string contentType = "";
                byte[] filedata = null;
                
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "Templates\\AdmissionInfoExportTemplate.xls";
                    filedata = blAdmissionInfo.Export("Templates\\AdmissionInfoExportTemplate.xls", Culture , InstitutionNameCode);
                    contentType = MimeMapping.GetMimeMapping(filepath);
               

                var cd = new System.Net.Mime.ContentDisposition
                {
                    FileName = "Export.xls",
                    Inline = true,
                };

                return File(filedata, contentType);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        public JsonResult SaveStdDocument(Entity.SMSDocument obj, HttpPostedFileBase Path, string controller)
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
        public JsonResult GetAllDocumentStd()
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
        public JsonResult DeleteDocumentStd(int Id)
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

        #endregion Document

        #region Reports
        public ActionResult ReportRollNoSlip()
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
            BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
            ViewBag.ListRollNumber = blAdmissionInfo.GetAllAdmissionInfo().Where(x => x.RollNumber != null).Select(a => new { Value = a.RollNumber, Text = a.RollNumber });
            ViewBag.ListInstitutionName = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null).Select(a => new { Value = a.InstitutionId, Text = a.InstitutionName });
            return View();
        }

        public JsonResult ExportReportRollNoSlipPrint(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                
                string Type = "Search";
                int UserDepartmentId = 0;
                BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                if (objSearch.isCheckedNatureOfExam == true)
                {
                    objSearch.NatureOfExam = RHome.Annually;
                }
                else
                {
                    objSearch.NatureOfExam = RHome.Renewal;
                }
                string SearchClause = blAdmissionInfo.ReportAdmissionInfoFilterClause(objSearch, UserDepartmentId);
                obj = blAdmissionInfo.ReportRollNoSlipPrint(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReportStudentPerformanceResult()
        {

            BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
            BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
            ViewBag.ListInstitutionName = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null).Select(a => new { Value = a.InstitutionAffiliateNumber, Text = a.InstitutionName });
            ViewBag.ListRollNumber = blAdmissionInfo.GetAllAdmissionInfo().Where(x => x.RollNumber != null).Select(a => new { Value = a.RollNumber, Text = a.RollNumber });
            ViewBag.ListExamLevelSubjectsLevel = blInstitutionNameInfo.GetAllInstitutionExamLevelSubject().Where(x => x.ExamLevelSubjectsLevel != null).Select(a => new { Value = a.ExamLevelSubjectsLevel, Text = a.ExamLevelSubjectsLevel });
            return View();
        }

        public JsonResult ExportReportStudentPerformanceResult(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {

                string Type = "Search";
                int UserDepartmentId = 0;
                BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                string SearchClause = blAdmissionInfo.ReportStudentPerformanceFilterClause(objSearch, UserDepartmentId);
                obj = blAdmissionInfo.ReportStudentPerformanceResult(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReportAttendanceSheet()
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
            BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
            ViewBag.ListRollNumber = blAdmissionInfo.GetAllAdmissionInfo().Where(x => x.RollNumber != null).Select(a => new { Value = a.RollNumber, Text = a.RollNumber }).OrderByDescending(y => y.Value);
            ViewBag.ListInstitutionName = blAdmissionInfo.GetAllAdmissionInfo().Where(x => x.OfficeUseExaminationCenter != null).Select(a => new { Value = a.OfficeUseExaminationCenter, Text = a.OfficeUseExaminationCenter }).Distinct();
            ViewBag.ListExamLevelSubjectsLevel = blInstitutionName.GetAllInstitutionExamLevelSubject().Where(x => x.ExamLevelSubjectsLevel != null).Select(a => new { Value = a.ExamLevelSubjectsLevel, Text = a.ExamLevelSubjectsLevel }); ;
            return View();
        }

        public JsonResult ExportReportAttendanceSheetPrint(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {

                string Type = "Search";
                string ExamLevelSubject = objSearch.Subject;
                int UserDepartmentId = 0;
                BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                if (objSearch.isCheckedNatureOfExam == true)
                {
                    objSearch.NatureOfExam = RHome.Annually;
                }
                else
                {
                    objSearch.NatureOfExam = RHome.Renewal;
                }
                string SearchClause = blAdmissionInfo.ReportAttendanceSheetFilterClause(objSearch, UserDepartmentId);
                obj = blAdmissionInfo.ReportAttendanceSheetPrint(Type, SearchClause, ExamLevelSubject, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReportObtainedNumberSheet()
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
            BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
            ViewBag.ListRollNumber = blAdmissionInfo.GetAllAdmissionInfo().Where(x => x.RollNumber != null).Select(a => new { Value = a.RollNumber, Text = a.RollNumber }).OrderByDescending(y => y.Value);
            ViewBag.ListInstitutionName = blAdmissionInfo.GetAllAdmissionInfo().Where(x => x.OfficeUseExaminationCenter != null).Select(a => new { Value = a.OfficeUseExaminationCenter, Text = a.OfficeUseExaminationCenter }).Distinct();
            ViewBag.ListExamLevelSubjectsLevel = blInstitutionName.GetAllInstitutionExamLevelSubject().Where(x => x.ExamLevelSubjectsLevel != null).Select(a => new { Value = a.ExamLevelSubjectsLevel, Text = a.ExamLevelSubjectsLevel }); ;
            return View();
        }

        public JsonResult ExportReportObtainedNumberSheetPrint(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {

                string Type = "Search";
                string ExamLevelSubject = objSearch.Subject;
                int UserDepartmentId = 0;
                BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                if (objSearch.isCheckedNatureOfExam == true)
                {
                    objSearch.NatureOfExam = RHome.Annually;
                }
                else
                {
                    objSearch.NatureOfExam = RHome.Renewal;
                }
                string SearchClause = blAdmissionInfo.ReportAttendanceSheetFilterClause(objSearch, UserDepartmentId);
                obj = blAdmissionInfo.ReportObtainedNumberSheetPrint_New(Type, SearchClause, ExamLevelSubject, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion
    }
}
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
    public class RegistrationFormInfoController : BaseController
    {
        #region RegistrationAddEditListSearch

        public ActionResult RegistrationAddEdit(int? id)
        {
            try
            {
                Session["ControllerName"] = "StudentInfo";
                if (id == null)
                {
                    string GenderType = "1";
                    ViewBag.Heading = RHome.EmpAdd;
                    BusinessObject.Module.RegistrationInfo.RegistrationInfo Item = new BusinessObject.Module.RegistrationInfo.RegistrationInfo();
                    BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                    BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
                    //ViewData["ddlProvince"] = blStudentInfo.GetAllProvinces();
                    ViewBag.ListStudentCode = blStudentInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                    ViewBag.ListInstitutionName = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null).Select(a => new { Value = a.InstitutionId, Text = a.InstitutionName });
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
                    BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
                    BusinessObject.Module.RegistrationInfo.RegistrationInfo Item = new BusinessObject.Module.RegistrationInfo.RegistrationInfo();
                    ViewBag.ListStudentCode = blStudentInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                    ViewBag.ListInstitutionName = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null).Select(a => new { Value = a.InstitutionId, Text = a.InstitutionName });

                    Item = blRegistrationInfo.GetRegistrationbyId(id);
                    Item.RegistrationInfoID = Item.RegistrationInfos.RegistrationID;
                    var abc = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null && x.InstitutionAffiliateNumber == Item.RegistrationInfos.InstitutionAffiliateNumber).FirstOrDefault();
                    if(abc != null) 
                    { 
                        Item.InstitutionName = abc.InstitutionName;
                        Item.InstitutionAddress = abc.InstitutionAddress;
                        Item.InstitutionSuperintendentName = abc.InstitutionSuperintendentName;
                        Item.InstitutionSuperintendentMobileNo = abc.InstitutionSuperintendentMobileNo;
                    }
                  
                    Item.RegistrationInfos.ExamStatus = Item.RegistrationInfos.ExamStatus;
                    if (!string.IsNullOrEmpty(Item.RegistrationInfos.StdProfilePictureURL))
                    {
                        string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + Item.RegistrationInfos.StdProfilePictureURL.Replace("/Files/", "");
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
        public JsonResult SaveAddEdit(BusinessObject.Module.RegistrationInfo.RegistrationInfo RegistrationInfo_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.RegistrationInfo.RegistrationInfo blRegistrationInfo = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
            if (RegistrationInfo_.isStudentStatus)
            {
                RegistrationInfo_.RegistrationInfos.StudentStatus = RHome.Regular;
            }
            else
            {
                RegistrationInfo_.RegistrationInfos.StudentStatus = RHome.Free;
            }
            if (RegistrationInfo_.isGender)
            {
                RegistrationInfo_.RegistrationInfos.Gender = RHome.Male;
            }
            else
            {
                RegistrationInfo_.RegistrationInfos.Gender = RHome.Female;
            }
            var result = blRegistrationInfo.UpdateRegistrationInfoDetail(RegistrationInfo_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.RegistrationAddMsg;
            }
            else
            {
                Msg = RHome.RegistrationUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetRegistrationInfoCounts()
        {
            try
            {
                BusinessLogic.Module.RegistrationInfo.RegistrationInfo blDocument = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                var Count = blDocument.GetRegistrationInfoCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetRegistrationNumberCounts()
        {
            try
            {
                BusinessLogic.Module.RegistrationInfo.RegistrationInfo blDocument = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                var Count = blDocument.GetRegistrationNumberCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public ActionResult RegistrationList()
        {
            try
            {
                BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
                ViewBag.ListInstitutionName = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null).Select(a => new { Value = a.InstitutionAffiliateNumber, Text = a.InstitutionName });
                return View();
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllRegistrationInfos(string GenderType)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllRegistrationInfo_Result>();
                BusinessLogic.Module.RegistrationInfo.RegistrationInfo blRegistrationInfo = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                List = blRegistrationInfo.GetAllRegistrationInfo().ToList();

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

        public JsonResult DeleteRegistrationInfos(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.RegistrationInfo.RegistrationInfo blRegistrationInfo = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                var result = blRegistrationInfo.DeleteRegistrationInfo(Id); 
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }


        public JsonResult GetAllStudentsByCode(string StudentCode, string GenderType)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllStudent_Result>();
                BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
                List = blStudent.GetAllStudent(GenderType).Where(x => x.StdCode == StudentCode).ToList();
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

        #endregion AddEditListSearch

        #region TrusteeshipAddEditListSearch

        public ActionResult TrusteeshipInfoList()
        {
            try
            {
                BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
                ViewBag.ListInstitutionName = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null).Select(a => new { Value = a.InstitutionAffiliateNumber, Text = a.InstitutionName });
                return View();
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public ActionResult TrusteeshipInfoAddEdit(int? id)
        {
            try
            {
                Session["ControllerName"] = "StudentInfo";
                if (id == null)
                {
                    string GenderType = "1";
                    ViewBag.Heading = RHome.AddDescriptionTrusteeShip;
                    BusinessObject.Module.RegistrationInfo.TrusteeShipInfo Item = new BusinessObject.Module.RegistrationInfo.TrusteeShipInfo();
                    BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                   ViewBag.ListStudentCode = blStudentInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });                 
                    Session["DocumentUploadID"] = 0;
                    TempData["StuID"] = 0;
                    return View(Item);
                }
                else
                {
                    string GenderType = "1";
                    ViewBag.Heading = RHome.UpdateDescriptionTrusteeShip;              
                    BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                    BusinessLogic.Module.RegistrationInfo.RegistrationInfo blRegistrationInfo = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();                
                    BusinessObject.Module.RegistrationInfo.TrusteeShipInfo Item = new BusinessObject.Module.RegistrationInfo.TrusteeShipInfo();
                    ViewBag.ListStudentCode = blStudentInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                   
                    Item = blRegistrationInfo.GetTrusteeShipbyId(id);
                    //Item.TrusteeShipInfos.TrusteeShipInfoID = Item.TrusteeShipInfos.TrusteeShipInfoID;
                    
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
        public JsonResult TrusteeshipInfoSaveAddEdit(BusinessObject.Module.RegistrationInfo.TrusteeShipInfo TrusteeShipInfo_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.RegistrationInfo.RegistrationInfo blRegistrationInfo = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();

            var result = blRegistrationInfo.UpdateTrusteeshipInfoDetail(TrusteeShipInfo_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.SavetrusteeShipInfoMsg;
            }
            else
            {
                Msg = RHome.UpdatetrusteeShipInfoMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetTrusteeshipInfoCounts()
        {
            try
            {
                BusinessLogic.Module.RegistrationInfo.RegistrationInfo blDocument = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                var Count = blDocument.GetTrusteeshipInfoCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllTrusteeshipInfos(string GenderType)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllTrusteeShipInfo_Result>();
                BusinessLogic.Module.RegistrationInfo.RegistrationInfo blRegistrationInfo = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                List = blRegistrationInfo.GetAllTrusteeShipInfo().ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteTrusteeshipInfos(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.RegistrationInfo.RegistrationInfo blRegistrationInfo = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                var result = blRegistrationInfo.DeleteTrusteeShipInfo(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetFetchByCardNumbers(string CardNumber)
        {
            try
            {
                BusinessLogic.Module.POS.POS blObj = new BusinessLogic.Module.POS.POS();
                var result = blObj.GetFetchByCardNumber(CardNumber);               
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion AddEditListSearch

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

        public ActionResult RegistrationInfoDocExport(string InstitutionNameCode)
        {
            try
            {
                var Culture = CultureInfo.CurrentCulture.ToString();
                BusinessLogic.Module.RegistrationInfo.RegistrationInfo Blobject = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                string filepath = "";
                string contentType = "";
                byte[] filedata = null;
                
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "Templates\\RegistrationInfoExportTemplate.xls";
                    filedata = Blobject.Export("Templates\\RegistrationInfoExportTemplate.xls", Culture , InstitutionNameCode);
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

        public JsonResult GetFetchByRegInfoNicExist(string Nic)
        {
            try
            {
                //BusinessLogic.Module.RegistrationInfo.RegistrationInfo blDocument = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                //var List = blDocument.GetFetchByRegInfoNic(Nic);
                BusinessLogic.Module.RegistrationInfo.RegistrationInfo blRegistrationInfo = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                var  List = blRegistrationInfo.GetAllRegistrationInfo().Where(x => x.NIC == Nic).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion Document
    }
}
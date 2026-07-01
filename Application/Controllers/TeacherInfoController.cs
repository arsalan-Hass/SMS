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
    public class TeacherInfoController : Controller
    {
        public ActionResult AddEdit(int? id)
        {
            try
            {
                Session["ControllerName"] = "TeacherInfo";
                if (id == null)
                {
                    ViewBag.Heading = RHome.EmpAdd;
                    BusinessObject.Module.TeacherInfo.TeacherInfo Item = new BusinessObject.Module.TeacherInfo.TeacherInfo();
                    TempData["StafInfoID"] = 0;
                    return View(Item);
                }
                else
                {
                    ViewBag.Heading = RHome.Empupdate;
                    BusinessLogic.Module.TeacherInfo.TeacherInfo blTeacherInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                    BusinessObject.Module.TeacherInfo.TeacherInfo Item = new BusinessObject.Module.TeacherInfo.TeacherInfo();
                    Item = blTeacherInfo.GetStaffbyId(id);
                    Item.StafInfoID = Item.Staff.StaffID;
                    if (!string.IsNullOrEmpty(Item.Staff.StaffProfilePictureURL))
                    {
                        string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + Item.Staff.StaffProfilePictureURL.Replace("/Files/", "");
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

                        Item.Staff.StaffProfilePictureURL = "";
                    }
                    ViewBag.Page = "Edit";
                    return View(Item);
                }
            }
            catch (Exception ex) { return View("Error"); }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(BusinessObject.Module.TeacherInfo.TeacherInfo obj)
        {
            try
            {
                int Id = 0;
                var Msg = string.Empty;
                var TabType = obj.TabType.ToString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                // for Dynamic user saving error log
                // System.Configuration.ConfigurationManager.AppSettings["User_ID"] = CurrentUser.UserID.ToString();
                BusinessLogic.Module.TeacherInfo.TeacherInfo blTeacherInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                if (TabType == "1" || TabType == "2" || TabType == "3" || TabType == "4")
                {
                    if (obj.StafInfoID != 0) { TempData["StafInfoID"] = obj.StafInfoID; }
                    if (TempData["StafInfoID"] != null && Convert.ToUInt32(TempData["StafInfoID"]) != 0) { obj.StafInfoID = Convert.ToInt32(TempData["StafInfoID"].ToString()); }
                    var result = blTeacherInfo.UpdateTeacherInfo(obj, CurrentUser.UserID, out Id);
                    if (TabType == "1") { TempData["StafInfoID"] = Id; }
                    if (result == 1)
                    {
                        Msg = RHome.FormAddMsg;
                    }
                    else if (result == 2)
                    {
                        Msg = RHome.FormUpdateMsg;
                    }
                    if (Msg == string.Empty) { Msg = RHome.FormAddMsg; }
                    TempData.Keep("StafInfoID");
                    return Json(new { result, Msg = Msg, Id, TabType }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var result = string.Empty; return Json(new { result, Msg = Msg, Id, TabType }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public ActionResult TeacherList()
        {
            try
            {
                return View();
            }
            catch (Exception ex) { return View("Error"); }
        }

        public JsonResult GetStaffCount()
        {
            try
            {
                BusinessLogic.Module.TeacherInfo.TeacherInfo blCount = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                var Count = blCount.GetStaffCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllTeachers()
        {
            try
            {
                BusinessLogic.Module.TeacherInfo.TeacherInfo blTeacher = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                var check = new List<Entity.SMS_GetAllStaff_Result>();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                if (CurrentUser.UserID == 3109 || CurrentUser.UserID == 14295 || CurrentUser.UserID == 14296)
                {
                     check = blTeacher.GetAllStaff();
                }
                else
                {
                     check = blTeacher.GetAllStaff().Where(x => x.CreatedBy == CurrentUser.UserID).ToList();
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteTeacherInfo(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.TeacherInfo.TeacherInfo blStudentInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                var result = blStudentInfo.DeleteTeacherInfo(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteStafEducationalDetail(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.TeacherInfo.TeacherInfo blStudentInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                var result = blStudentInfo.StafEducationalDetail(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteStafReligionInstDetail(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.TeacherInfo.TeacherInfo blStudentInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                var result = blStudentInfo.StafReligionInstDetail(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteStafCourseExpertiseDetail(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.TeacherInfo.TeacherInfo blStudentInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                var result = blStudentInfo.StafCourseExpertiseDetail(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteStafLanguageExpertDetail(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.TeacherInfo.TeacherInfo blStudentInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                var result = blStudentInfo.StafLanguageExpertDetail(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteStafBookReadDetail(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.TeacherInfo.TeacherInfo blStudentInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                var result = blStudentInfo.StafBookReadDetail(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteStafTeachingExpertiseDetail(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.TeacherInfo.TeacherInfo blStudentInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                var result = blStudentInfo.StafTeachingExpertiseDetail(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetFetchByNic(string Nic)
        {
            try
            {
                BusinessLogic.Module.TeacherInfo.TeacherInfo blTeacherInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                var result = blTeacherInfo.GetFetchByNic(Nic);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public void Userid()
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            System.Configuration.ConfigurationManager.AppSettings.Add("User_ID", CurrentUser.UserID.ToString());
        }

        #region Import

        public JsonResult SaveTeacherInfoImportDocument(HttpPostedFileBase PathTeacherInfo)
        {
            try
            {
                BusinessLogic.Module.TeacherInfo.TeacherInfo blObject = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                Entity.InventoryManagementEntities context = new Entity.InventoryManagementEntities();
                var Culture = CultureInfo.CurrentCulture.ToString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Msg = "";
                var Msg2 = "";

                DataSet ds = new DataSet();
                if (PathTeacherInfo.ContentLength > 0)
                {
                    var Dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                    string fileExtension = System.IO.Path.GetExtension(PathTeacherInfo.FileName);
                    if (fileExtension == ".xls" || fileExtension == ".xlsx")
                    {
                        string filename = DateTime.Now.ToString("ddMMyyyHmmss") + PathTeacherInfo.FileName;
                        string fileLocation = Dir + filename;
                        if (System.IO.File.Exists(fileLocation))
                        {
                            System.IO.File.Delete(fileLocation);
                        }
                        PathTeacherInfo.SaveAs(fileLocation);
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
                        string result = blObject.InporTeacherInfotDataSet(ds, CurrentUser.UserID, Culture);
                        Msg2 = result.ToString() + " Records Import Successfully";
                    }
                }

                return Json(new { resultID = 1, Msg = Msg2 }, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ImportTemplate()
        {
            try
            {
                BusinessLogic.Module.TeacherInfo.TeacherInfo Blobject = new BusinessLogic.Module.TeacherInfo.TeacherInfo();

                var Culture = CultureInfo.CurrentCulture.ToString();
                string filepath = "";
                string contentType = "";
                byte[] filedata = null;
                if (Culture == "en-US")
                {
                    filedata = Blobject.ImportTemplateDownload(Culture);
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/TeacherInfoImportTemplate_En.xls";
                    contentType = MimeMapping.GetMimeMapping(filepath);
                }
                else
                {
                    filedata = Blobject.ImportTemplateDownload(Culture);
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/TeacherInfoImportTemplate_Ur.xls";
                    contentType = MimeMapping.GetMimeMapping(filepath);
                }

                return File(filedata, contentType);
            }
            catch (Exception) { return View("Error"); }
        }

        #endregion Import
    }
}
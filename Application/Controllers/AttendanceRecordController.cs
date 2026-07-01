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
    public class AttendanceRecordController : BaseController
    {

        #region Salary Record Details

        public ActionResult AttendanceRecordList()
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
            ViewBag.ListInstitutionName = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null).Select(a => new { Value = a.InstitutionAffiliateNumber, Text = a.InstitutionName });
            return View();
        }

        public ActionResult AttendanceRecordAddEdit(int? id)
        {
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            BusinessObject.Module.AttendanceRecord.AttendanceRecord Item = new BusinessObject.Module.AttendanceRecord.AttendanceRecord();
            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
            Item.AttendanceMasterRecords = new Entity.AttendanceMasterRecord();
            var Culture = CultureInfo.CurrentCulture.ToString();
            if (id == null)
            {
                ViewBag.Heading = RHome.AddAttendanceRecords;
                Item.AttendanceMasterRecords = new Entity.AttendanceMasterRecord();
                return View(Item);
            }
            else
            {

                BusinessLogic.Module.AttendanceRecord.AttendanceRecord blAttendanceRecord = new BusinessLogic.Module.AttendanceRecord.AttendanceRecord();
                //BusinessObject.Module.SalaryCreate.EmployeeRecord Item = new BusinessObject.Module.SalaryCreate.EmployeeRecord();
                ViewBag.Heading = RHome.UpdateAttendanceRecords;
                if (Culture == "en-US")
                {
                    ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true && x.IsEmployeeRecord == true).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_en }).ToList();
                }
                else
                {
                    ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true && x.IsEmployeeRecord == true).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_ur }).ToList();
                }
                ViewBag.ListDepartment = blSupplier.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Item = blAttendanceRecord.GetAttendanceRecordDetailbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["AttendanceID"] = Item.AttendanceMasterRecords.AttendanceID;
                return View(Item);
            }

        }

        [HttpPost]
        public JsonResult AttendanceRecordSaveAddEdit(BusinessObject.Module.AttendanceRecord.AttendanceRecord AttendanceRecord_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.AttendanceRecord.AttendanceRecord blAttendanceRecordInfo = new BusinessLogic.Module.AttendanceRecord.AttendanceRecord();

            var result = blAttendanceRecordInfo.UpdateAttendanceRecordInfoDetail(AttendanceRecord_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AttendanceRecordAddMsg;
            }
            else
            {
                Msg = RHome.AttendanceRecordUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllAttendanceMasterRecordInfo()
        {
            try
            {
                var List = new List<Entity.SMS_GetAllAttendanceMasterRecordInfo_Result>();
                BusinessLogic.Module.AttendanceRecord.AttendanceRecord blAttendanceInfo = new BusinessLogic.Module.AttendanceRecord.AttendanceRecord();
                List = blAttendanceInfo.GetAllAttendanceMasterRecordInfo().ToList();

                var FinalList = List.Select(x => new Entity.SMS_GetAllAttendanceMasterRecordInfo_Result
                {
                    Status = x.Status == "C/In" ? RHome.CheckIn : RHome.CheckOut,
                    AttendanceDate = x.AttendanceDate,
                    AttendanceID = x.AttendanceID,
                    CardNo = x.CardNo,
                    AttendanceDateTime = x.AttendanceDateTime,
                    DepartmentName = x.DepartmentName,
                    IDNumber = x.IDNumber,
                    JamiaCode = x.JamiaCode,
                    LocationID = x.LocationID,
                    Name = x.Name,
                    VerifyCode = x.VerifyCode,
                    WorkCode = x.WorkCode,

                }).ToList();
                return new JsonResult()
                {
                    Data = FinalList,
                    MaxJsonLength = Int32.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
               // return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion

        #region Attendance And Absent

        public ActionResult AttendanceRecordPreAbsList()
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
            ViewBag.ListInstitutionName = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null).Select(a => new { Value = a.InstitutionAffiliateNumber, Text = a.InstitutionName });
            return View();
        }

        public JsonResult GetAllAttendanceRecordPreAbsInfo(int StartMonth)
        {
            try
            {
                int StartDateMonth ;               
                if (StartMonth == 0)
                {
                    StartDateMonth = DateTime.Now.Month -1;
                                     
                }
                else
                {
                    StartDateMonth = StartMonth;

                }
                var List = new List<Entity.SMS_GetAllCheckInAttendanceRecordInfo_Result>();
                BusinessLogic.Module.AttendanceRecord.AttendanceRecord blAttendanceInfo = new BusinessLogic.Module.AttendanceRecord.AttendanceRecord();
                List = blAttendanceInfo.GetAllCheckInAttendanceRecordInfo(StartDateMonth).ToList();
                foreach (var User in List)
                {
                    
                    if (User.AttendanceStatus.ToLower().ToString() == "present")
                    {
                        User.AttendanceStatus = RHome.Present;
                    }
                    else if(User.AttendanceStatus.ToLower().ToString() == "absent")
                    {
                        User.AttendanceStatus = RHome.Absence;
                    }
                    else
                    {
                        User.AttendanceStatus = RHome.Friday;
                    }
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public ActionResult AttendanceRecordPresAbsAddEdit(string id)
        {
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            BusinessObject.Module.AttendanceRecord.AttendanceRecord Item = new BusinessObject.Module.AttendanceRecord.AttendanceRecord();
            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
            Item.AttendanceMasterRecords = new Entity.AttendanceMasterRecord();
            var Culture = CultureInfo.CurrentCulture.ToString();

            List<SelectListItem> ObjAttendanceStatus = new List<SelectListItem>()
            {
              new SelectListItem {Text="Present",Value="Present"},
              new SelectListItem {Text="Absent",Value="Absent"},
              new SelectListItem {Text="Sick Leave",Value="Sick Leave"},
              new SelectListItem {Text="Casual Leave",Value="Casual Leave"},
              new SelectListItem {Text="Annual Leave",Value="Annual Leave"},
              new SelectListItem {Text="Leave Without Pay",Value="Leave Without Pay"},
              new SelectListItem {Text="Hospitalization Leave",Value="Hospitalization Leave"},
            };
            ViewBag.ListAttendanceStatus = ObjAttendanceStatus;
            if (id == null)
            {
                ViewBag.Heading = RHome.AddAttendanceRecordsPresAbs;
                Item.AttendanceMasterRecords = new Entity.AttendanceMasterRecord();
                return View(Item);
            }
            else
            {

                BusinessLogic.Module.AttendanceRecord.AttendanceRecord blAttendanceRecord = new BusinessLogic.Module.AttendanceRecord.AttendanceRecord();
                //BusinessObject.Module.SalaryCreate.EmployeeRecord Item = new BusinessObject.Module.SalaryCreate.EmployeeRecord();
                ViewBag.Heading = RHome.UpdateAttendanceRecordsPresAbs;
                if (Culture == "en-US")
                {
                    ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true && x.IsEmployeeRecord == true).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_en }).ToList();
                }
                else
                {
                    ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true && x.IsEmployeeRecord == true).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_ur }).ToList();
                }
                ViewBag.ListDepartment = blSupplier.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Item = blAttendanceRecord.GetAttendanceRecordPreAbsDetailbyId(id);
                //obj.DocumentModel = new Entity.Document();
                //ViewData["EmpId"] = Item.EmployeeMasterRecords.EmployeeSalRecId;
                return View(Item);
            }

        }

        [HttpPost]
        public JsonResult AttendanceRecordPresAbsSaveAddEdit(BusinessObject.Module.AttendanceRecord.AttendanceRecord AttendanceRecord_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.AttendanceRecord.AttendanceRecord blAttendanceRecordInfo = new BusinessLogic.Module.AttendanceRecord.AttendanceRecord();

            var result = blAttendanceRecordInfo.UpdateAttendanceRecordPresAbsDetail(AttendanceRecord_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AttendanceRecordAddMsg;
            }
            else
            {
                Msg = RHome.AttendanceRecordUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Leave Record Details

        public ActionResult LeaveRecordList()
        {
            return View();
        }

        public ActionResult LeaveRecordAddEdit(int? id)
        {


            BusinessObject.Module.AttendanceRecord.AttendanceRecord Item = new BusinessObject.Module.AttendanceRecord.AttendanceRecord();
            BusinessLogic.Module.AttendanceRecord.AttendanceRecord blAttendanceInfo = new BusinessLogic.Module.AttendanceRecord.AttendanceRecord();
            if (id == null)
            {
                ViewBag.Heading = RHome.AddLeaveRecord;
                Item.StaffLeaveRecordDetails = new Entity.StaffLeaveRecordDetail();
                ViewBag.ListLeaveRecordJamiaCode = blAttendanceInfo.GetAllAttendanceMasterRecordInfo().Select(a => new { Value = a.JamiaCode, Text = a.JamiaCode }).Distinct().OrderBy(x => x.Value).ToList();
                return View(Item);
            }
            else
            {
                BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
                ViewBag.Heading = RHome.UpdateLeaveRecord;
                ViewBag.ListLeaveRecordJamiaCode = blAttendanceInfo.GetAllAttendanceMasterRecordInfo().Select(a => new { Value = a.JamiaCode, Text = a.JamiaCode }).Distinct().OrderBy(x => x.Value).ToList();
                // var Item = blProject.GetProjectbyId(id);

                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Item = blAttendanceInfo.GetLeaveRecordDetailbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Item.StaffLeaveRecordDetails.LeaveRecordID;
                return View(Item);
            }

        }

        [HttpPost]
        public JsonResult StaffLeaveRecordDetailSaveAddEdit(BusinessObject.Module.AttendanceRecord.AttendanceRecord StaffLeaveRecordDetail_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.AttendanceRecord.AttendanceRecord blAttendanceRecordInfo = new BusinessLogic.Module.AttendanceRecord.AttendanceRecord();

            var result = blAttendanceRecordInfo.UpdateStaffLeaveRecordDetail(StaffLeaveRecordDetail_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.LeaveRecordAddMsg;
            }
            else
            {
                Msg = RHome.LeaveRecordUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllStaffLeaveRecordDetails()
        {
            BusinessLogic.Module.AttendanceRecord.AttendanceRecord blAttendanceRecordInfo = new BusinessLogic.Module.AttendanceRecord.AttendanceRecord();
            var check = blAttendanceRecordInfo.GetAllStaffLeaveRecordDetail();           
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetStaffLeaveRecordDetailCount()
        {
            BusinessLogic.Module.AttendanceRecord.AttendanceRecord blAttendanceInfo = new BusinessLogic.Module.AttendanceRecord.AttendanceRecord();
            var Count = blAttendanceInfo.GetStaffLeaveRecordDetailCounts();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteLeaveRecordDetails(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.AttendanceRecord.AttendanceRecord blAttendanceInfo = new BusinessLogic.Module.AttendanceRecord.AttendanceRecord();
            var result = blAttendanceInfo.DeleteLeaveRecordDetail(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFetchDatabyJamiaCode(string JamiaCode)
        {
            try
            {                
                BusinessLogic.Module.AttendanceRecord.AttendanceRecord blAttendanceInfo = new BusinessLogic.Module.AttendanceRecord.AttendanceRecord();
                var List = blAttendanceInfo.GetAllAttendanceMasterRecordInfo().Where(x =>x.JamiaCode == JamiaCode).FirstOrDefault();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }


        #endregion

        #region Import

        public JsonResult SaveAttendanceInfoImportDocument(HttpPostedFileBase PathAttendanceInfo)
        {
            var Msg2 = "";
            try
            {
                BusinessLogic.Module.AttendanceRecord.AttendanceRecord blObject = new BusinessLogic.Module.AttendanceRecord.AttendanceRecord();
                Entity.InventoryManagementEntities context = new Entity.InventoryManagementEntities();
                var Culture = CultureInfo.CurrentCulture.ToString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Msg = "";
               

                DataSet ds = new DataSet();
                if (PathAttendanceInfo.ContentLength > 0)
                {
                    var Dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                    string fileExtension = System.IO.Path.GetExtension(PathAttendanceInfo.FileName);
                    if (fileExtension == ".xls" || fileExtension == ".xlsx")
                    {
                        string filename = DateTime.Now.ToString("ddMMyyyHmmss") + PathAttendanceInfo.FileName;
                        string fileLocation = Dir + filename;
                        if (System.IO.File.Exists(fileLocation))
                        {
                            System.IO.File.Delete(fileLocation);
                        }
                        PathAttendanceInfo.SaveAs(fileLocation);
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
                        string result = blObject.ImportAttendanceInfoDataSet(ds, CurrentUser.UserID, Culture);
                        Msg2 = result.ToString() + " Records Import Successfully";
                    }
                }

                return Json(new { resultID = 1, Msg = Msg2 }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Msg2 = "Date Must be Check In Current Documents";
                //Msg2 = ex.Message.ToString();
                return Json(new { resultID = 2, Msg = Msg2 }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion Import

      

    }
}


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
    public class EmployeeController : BaseController
    {
        // GET: Employee
        public ActionResult EmployeeList()
        {
            return View();
        }

        [HttpGet]
        public ActionResult AddEdit(int? id)
        {
            BusinessLogic.Module.Settings.Unit blUnit = new BusinessLogic.Module.Settings.Unit();
            ViewData["ddlUnit"] = blUnit.GetUnit();
            BusinessLogic.Module.Settings.Division blDivision = new BusinessLogic.Module.Settings.Division();
            ViewBag.ListDivision = blDivision.GetAllDivision();
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            Session["ControllerName"] = "Employee";
            if (id == null)
            {
                ViewBag.Heading = RHome.EmpAdd;
                ViewBag.ListDivision = new List<SelectListItem>();
                ViewBag.ListDept = new List<SelectListItem>();
                ViewBag.ListJobTitle = new List<SelectListItem>();
                ViewData["EmpId"] = 0;
                BusinessObject.Module.Settings.Employee Item = new BusinessObject.Module.Settings.Employee();
                ViewBag.DocumentModel = new Entity.Document();
                //Item.DocumentModel = new Entity.Document();
                Session["DocumentUploadID"] = 0;
                return View(Item);
            }
            else
            {
                ViewBag.Heading = RHome.Empupdate;
                BusinessLogic.Module.Document.DocumentUpload blDocumentUpload = new BusinessLogic.Module.Document.DocumentUpload();
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
                BusinessLogic.Module.Settings.JobTitle blJobTitle = new BusinessLogic.Module.Settings.JobTitle();

                Entity.Employee Item = blEmployee.GetEmployeebyId(id);
                BusinessObject.Module.Settings.Employee result = new BusinessObject.Module.Settings.Employee
                {
                    EmployeeId = Item.EmployeeId,
                    FirstName = Item.FirstName,
                    LastName = Item.LastName,
                    Email = Item.Email,
                    NIC = Item.NIC,
                    CreatedBy = Item.CreatedBy,
                    CreatedDate = Item.CreatedDate,
                    DepartmentId = Item.DepartmentId,
                    DivisionId = Item.DivisionId,
                    EmployeeCode = Item.EmployeeCode,
                    UnitId = Item.UnitId,
                    Mobile = Item.Mobile,
                    Phone = Item.Phone,
                    ModifiedBy = Item.ModifiedBy,
                    ModifiedDate = Item.ModifiedDate,
                    IsDeleted = Item.IsDeleted,
                    JobTitles = Item.EmployeeJobs.Select(c => c.JobTitleId).ToList(),
                    Address = Item.Address,



                };
                ViewBag.DocumentModel = new Entity.Document();
                //Item.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Item.EmployeeId;
                ViewBag.ListDivision = blDivision.GetAllDivisionsbyUnit(Item.UnitId).Select(a => new { Value = a.DivisionId, Text = a.Title }).ToList();
                if (Session["GetDepartmentID"] != null)
                {
                    ViewBag.ListDept = blDepartment.GetDepartmentbyDivision(Item.DivisionId).Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                }
                else
                {
                    ViewBag.ListDept = blDepartment.GetDepartmentbyDivision(Item.DivisionId).Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                }
                ViewBag.ListJobTitle = blJobTitle.GetAllJobTitlebyDepart(Item.DepartmentId, Item.DivisionId).Select(a => new { Value = a.JobTitleId, Text = a.Title }).ToList();
                ViewBag.Page = "Edit";
                Session["DocumentUploadID"] = id;
                return View(result);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(BusinessObject.Module.Settings.Employee obj)
        {
            int Id;
            int _UserID = 0;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            _UserID = obj.EmployeeId;
            var result = blEmployee.UpdateEmployee(obj, CurrentUser.UserID, out Id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.EmpAddMsg;
            }
            else if (result == 2)
            {
                Msg = RHome.EmpUpdateMsg;
            }
            else if (result == 3)
            {
                Msg = RHome.EmpNICMsg;
            }
            //else if (result == 4)
            //{
            //    Msg = RHome.EmailDulplicate;
            //}
            return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteEmployee(int Id)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

            var result = blEmployee.DeleteEmployee(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllEmployees()
        {
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            if (Session["GetDepartmentID"] != null)
            {
                var check = blEmployee.GetAllEmployees().Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"]).ToList();
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var check = blEmployee.GetAllEmployees();
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult EmployeeAction(string lst, string type)
        {
            List<BusinessObject.CommonID> myDeserializedObjList = (List<BusinessObject.CommonID>)Newtonsoft.Json.JsonConvert.DeserializeObject(lst, typeof(List<BusinessObject.CommonID>));

            try
            {
                #region User Status Records
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

                var response = blEmployee.EmployeeStatusChange(myDeserializedObjList, type, CurrentUser.UserID);

                #endregion

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetDivision(int Id)
        {
            try
            {

                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

                var List = blEmployee.GetDivision(Id).Select(a => new { Value = a.DivisionId, Text = a.Title });
                //List<SelectListItem> DivisionList = new List<SelectListItem>();
                //for (int i = 0; i < List.Count; i++) {
                //    DivisionList.Add(new SelectListItem
                //    {
                //        Value = List[i].DivisionId.ToString(),
                //        Text= List[i].Title.ToString()
                //    });
                //}


                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        public JsonResult GetDept(int Id)
        {
            try
            {

                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
                if (Session["GetDepartmentID"] != null)
                {
                    var List = blEmployee.GetDept(Id).Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]);
                    return Json(List, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var List = blEmployee.GetDept(Id).Select(a => new { Value = a.DepartmentId, Text = a.Title });
                    return Json(List, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetEmployeeCount()
        {
            BusinessLogic.Module.Document.DocumentUpload blDocument = new BusinessLogic.Module.Document.DocumentUpload();
            var Count = blDocument.GetEmployeeCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllJobTitlebyDepart(int id, Int32 DivisionId)
        {
            BusinessLogic.Module.Settings.JobTitle blJobTitle = new BusinessLogic.Module.Settings.JobTitle();
            var List = blJobTitle.GetAllJobTitlebyDepart(id, DivisionId).Select(a => new { Value = a.JobTitleId, Text = a.Title });
            //List<SelectListItem> JobTitleList = new List<SelectListItem>();
            //for (int i = 0; i < List.Count; i++)
            //{
            //    JobTitleList.Add(new SelectListItem
            //    {
            //        Value = List[i].JobTitleId.ToString(),
            //        Text = List[i].Title.ToString()
            //    });
            //}
            return Json(List, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult CheckDuplicate(string Name, int ID, string Type)

        {
            var check = new List<Entity.GetAllEmployees_Result>();
            BusinessLogic.Module.Employee.Employee blEmploye = new BusinessLogic.Module.Employee.Employee();
            if (Type == "Email")
                check = blEmploye.GetAllEmployees().Where(x => x.Email.ToLower() == Name.ToLower() && x.EmployeeId != ID).ToList();
            else
                check = blEmploye.GetAllEmployees().Where(x => x.NIC == Name && x.EmployeeId != ID).ToList();
            if (check.Count() > 0)
            {
                return Json(new { result = true, Msg = RHome.AlreadyMsg }, JsonRequestBehavior.AllowGet);
            }
            return Json(false, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveEmployeeImportDocument(HttpPostedFileBase PathEmployee)
        {
            try
            {
                Entity.InventoryManagementEntities context = new Entity.InventoryManagementEntities();
                var Culture = CultureInfo.CurrentCulture.ToString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                DataSet ds = new DataSet();
                if (PathEmployee.ContentLength > 0)
                {
                    var Dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                    string fileExtension = System.IO.Path.GetExtension(PathEmployee.FileName);
                    if (fileExtension == ".xls" || fileExtension == ".xlsx")
                    {
                        string filename = DateTime.Now.ToString("ddMMyyyHmmss") + PathEmployee.FileName;
                        string fileLocation = Dir + filename;
                        if (System.IO.File.Exists(fileLocation))
                        {
                            System.IO.File.Delete(fileLocation);
                        }
                        PathEmployee.SaveAs(fileLocation);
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
                        int UnitID = 0;
                        int DivisionID = 0;
                        int JobTittleID = 0;
                        int DepartmentID = 0;
                        if (Culture == "en-US")
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                var EmployeemCode = ds.Tables[0].Rows[i][0].ToString();
                                var NICExist = ds.Tables[0].Rows[i][4].ToString();
                                var UnitName = ds.Tables[0].Rows[i][8].ToString();
                                var DivisionName = ds.Tables[0].Rows[i][9].ToString();
                                var DepartmentName = ds.Tables[0].Rows[i][10].ToString();
                                var JobTittleName = ds.Tables[0].Rows[i][11].ToString();

                                var EmployeeList = context.Employees.Where(x => x.EmployeeCode == EmployeemCode && x.IsDeleted == false).FirstOrDefault();
                                var UnitList = context.Units.Where(x => x.Title == UnitName).FirstOrDefault();
                                if (UnitList != null)
                                {
                                    UnitID = UnitList.UnitId;
                                }
                                else
                                {
                                    return Json(new { resultID = 2, Msg = "Unit Name Does Not Exist" }, JsonRequestBehavior.AllowGet);
                                }

                                var DivisionList = context.Divisions.Where(x => x.Title == DivisionName).FirstOrDefault();
                                if (DivisionList != null)
                                {
                                    DivisionID = DivisionList.DivisionId;
                                }
                                else
                                {
                                    return Json(new { resultID = 2, Msg = "Division Name Does Not Exist" }, JsonRequestBehavior.AllowGet);
                                }
                                var DepartmentList = context.Departments.Where(x => x.Title == DepartmentName).FirstOrDefault();
                                if (DepartmentList != null)
                                {
                                    DepartmentID = DepartmentList.DepartmentId;
                                }
                                else
                                {
                                    return Json(new { resultID = 2, Msg = "Department Name Does Not Exist" }, JsonRequestBehavior.AllowGet);
                                }

                                var JobTittleList = context.JobTitles.Where(x => x.Title == JobTittleName).FirstOrDefault();
                                if (JobTittleList != null)
                                {
                                    JobTittleID = JobTittleList.JobTitleId;
                                }
                                else
                                {
                                    return Json(new { resultID = 2, Msg = "Job Tittle Name Does Not Exist" }, JsonRequestBehavior.AllowGet);
                                }
                                if (EmployeeList == null)
                                {
                                    Entity.Employee employee = new Entity.Employee();
                                    employee.EmployeeCode = ds.Tables[0].Rows[i][0].ToString();
                                    employee.FirstName = ds.Tables[0].Rows[i][1].ToString();
                                    employee.LastName = ds.Tables[0].Rows[i][2].ToString();
                                    employee.Email = ds.Tables[0].Rows[i][3].ToString();
                                    employee.NIC = ds.Tables[0].Rows[i][4].ToString();
                                    employee.Phone = ds.Tables[0].Rows[i][5].ToString();
                                    employee.Mobile = ds.Tables[0].Rows[i][6].ToString();
                                    employee.Address = ds.Tables[0].Rows[i][7].ToString();
                                    employee.UnitId = UnitID;
                                    employee.DivisionId = DivisionID;
                                    employee.DepartmentId = DepartmentID;
                                    //employee.JobTitleId = JobTittleID;
                                    employee.CreatedDate = DateTime.Now;
                                    employee.CreatedBy = CurrentUser.UserID;
                                    employee.IsDeleted = false;
                                    context.Employees.Add(employee);
                                    context.SaveChanges();

                                    context.EmployeeJobs.Add(new Entity.EmployeeJob { EmployeeID = employee.EmployeeId, JobTitleId = JobTittleID });
                                    context.SaveChanges();
                                }
                                else
                                {
                                    EmployeeList.EmployeeCode = ds.Tables[0].Rows[i][0].ToString();
                                    EmployeeList.FirstName = ds.Tables[0].Rows[i][1].ToString();
                                    EmployeeList.LastName = ds.Tables[0].Rows[i][2].ToString();
                                    EmployeeList.Email = ds.Tables[0].Rows[i][3].ToString();
                                    EmployeeList.NIC = ds.Tables[0].Rows[i][4].ToString();
                                    EmployeeList.Phone = ds.Tables[0].Rows[i][5].ToString();
                                    EmployeeList.Mobile = ds.Tables[0].Rows[i][6].ToString();
                                    EmployeeList.Address = ds.Tables[0].Rows[i][7].ToString();
                                    EmployeeList.UnitId = UnitID;
                                    EmployeeList.DivisionId = DivisionID;
                                    EmployeeList.DepartmentId = DepartmentID;
                                    // EmployeeList.JobTitleId = JobTittleID;
                                    EmployeeList.ModifiedDate = DateTime.Now;
                                    EmployeeList.ModifiedBy = CurrentUser.UserID;
                                    context.SaveChanges();

                                    context.EmployeeJobs.Add(new Entity.EmployeeJob { EmployeeID = EmployeeList.EmployeeId, JobTitleId = JobTittleID });
                                    context.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                var EmployeemCode = ds.Tables[0].Rows[i][11].ToString();
                                var NICExist = ds.Tables[0].Rows[i][7].ToString();
                                var UnitName = ds.Tables[0].Rows[i][3].ToString();
                                var DivisionName = ds.Tables[0].Rows[i][2].ToString();
                                var DepartmentName = ds.Tables[0].Rows[i][1].ToString();
                                var JobTittleName = ds.Tables[0].Rows[i][0].ToString();

                                var EmployeeList = context.Employees.Where(x => x.EmployeeCode == EmployeemCode).FirstOrDefault();
                                var UnitList = context.Units.Where(x => x.Title == UnitName).FirstOrDefault();
                                if (UnitList != null)
                                {
                                    UnitID = UnitList.UnitId;
                                }
                                else
                                {
                                    return Json(new { resultID = 2, Msg = "Unit Name Does Not Exist" }, JsonRequestBehavior.AllowGet);
                                }

                                var DivisionList = context.Divisions.Where(x => x.Title == DivisionName).FirstOrDefault();
                                if (DivisionList != null)
                                {
                                    DivisionID = DivisionList.DivisionId;
                                }
                                else
                                {
                                    return Json(new { resultID = 2, Msg = "Division Name Does Not Exist" }, JsonRequestBehavior.AllowGet);
                                }
                                var DepartmentList = context.Departments.Where(x => x.Title == DepartmentName).FirstOrDefault();
                                if (DepartmentList != null)
                                {
                                    DepartmentID = DepartmentList.DepartmentId;
                                }
                                else
                                {
                                    return Json(new { resultID = 2, Msg = "Department Name Does Not Exist" }, JsonRequestBehavior.AllowGet);
                                }

                                var JobTittleList = context.JobTitles.Where(x => x.Title == JobTittleName).FirstOrDefault();
                                if (JobTittleList != null)
                                {
                                    JobTittleID = JobTittleList.JobTitleId;
                                }
                                else
                                {
                                    return Json(new { resultID = 2, Msg = "Job Tittle Name Does Not Exist" }, JsonRequestBehavior.AllowGet);
                                }
                                if (EmployeeList == null)
                                {
                                    Entity.Employee employee = new Entity.Employee();
                                    employee.EmployeeCode = ds.Tables[0].Rows[i][11].ToString();
                                    employee.FirstName = ds.Tables[0].Rows[i][10].ToString();
                                    employee.LastName = ds.Tables[0].Rows[i][9].ToString();
                                    employee.Email = ds.Tables[0].Rows[i][8].ToString();
                                    employee.NIC = ds.Tables[0].Rows[i][7].ToString();
                                    employee.Phone = ds.Tables[0].Rows[i][6].ToString();
                                    employee.Mobile = ds.Tables[0].Rows[i][5].ToString();
                                    employee.Address = ds.Tables[0].Rows[i][4].ToString();
                                    employee.UnitId = UnitID;
                                    employee.DivisionId = DivisionID;
                                    employee.DepartmentId = DepartmentID;
                                    // employee.JobTitleId = JobTittleID;
                                    employee.CreatedDate = DateTime.Now;
                                    employee.CreatedBy = CurrentUser.UserID;
                                    employee.IsDeleted = false;
                                    context.Employees.Add(employee);
                                    context.SaveChanges();
                                    context.EmployeeJobs.Add(new Entity.EmployeeJob { EmployeeID = employee.EmployeeId, JobTitleId = JobTittleID });
                                    context.SaveChanges();
                                }
                                else
                                {
                                    EmployeeList.EmployeeCode = ds.Tables[0].Rows[i][11].ToString();
                                    EmployeeList.FirstName = ds.Tables[0].Rows[i][10].ToString();
                                    EmployeeList.LastName = ds.Tables[0].Rows[i][9].ToString();
                                    EmployeeList.Email = ds.Tables[0].Rows[i][8].ToString();
                                    EmployeeList.NIC = ds.Tables[0].Rows[i][7].ToString();
                                    EmployeeList.Phone = ds.Tables[0].Rows[i][6].ToString();
                                    EmployeeList.Mobile = ds.Tables[0].Rows[i][5].ToString();
                                    EmployeeList.Address = ds.Tables[0].Rows[i][4].ToString();
                                    EmployeeList.UnitId = UnitID;
                                    EmployeeList.DivisionId = DivisionID;
                                    EmployeeList.DepartmentId = DepartmentID;
                                    // EmployeeList.JobTitleId = JobTittleID;
                                    EmployeeList.ModifiedDate = DateTime.Now;
                                    EmployeeList.ModifiedBy = CurrentUser.UserID;
                                    context.SaveChanges();
                                    context.EmployeeJobs.Add(new Entity.EmployeeJob { EmployeeID = EmployeeList.EmployeeId, JobTitleId = JobTittleID });
                                    context.SaveChanges();
                                }
                            }
                        }
                    }
                }

                return Json(new { resultID = 1, Msg = "Successfully Employee Data Import" }, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ImportTemplate()
        {
            BusinessLogic.Module.Employee.Employee Blobject = new BusinessLogic.Module.Employee.Employee();
            var Culture = CultureInfo.CurrentCulture.ToString();
            string filepath = "";
            string contentType = "";
            byte[] filedata = null;
            if (Culture == "en-US")
            {
                filedata = Blobject.EmployeeImportTemplateDownload(Culture);
                filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/EmployeeImportTemplate.xls";
                contentType = MimeMapping.GetMimeMapping(filepath);
            }
            else
            {
                filedata = Blobject.EmployeeImportTemplateDownload(Culture);
                filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/EmployeeImportTemplateUrdu.xls";
                contentType = MimeMapping.GetMimeMapping(filepath);
            }

            return File(filedata, contentType);
        }

        public ActionResult EmployeeDocExport()
        {
            try
            {
                BusinessLogic.Module.Employee.Employee Blobject = new BusinessLogic.Module.Employee.Employee();
                var Culture = CultureInfo.CurrentCulture.ToString();
                string filepath = "";
                string contentType = "";
                byte[] filedata = null;
                if (Culture == "en-US")
                {
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/EmployeeImportTemplate.xls";
                    filedata = Blobject.Export("Templates\\EmployeeImportTemplate.xls", Culture);
                    contentType = MimeMapping.GetMimeMapping(filepath);
                }
                else
                {
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/EmployeeImportTemplateUrdu.xls";
                    filedata = Blobject.Export("Templates\\EmployeeImportTemplateUrdu.xls", Culture);
                    contentType = MimeMapping.GetMimeMapping(filepath);
                }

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
        public JsonResult GetEmployeeInfo(string EmpId)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            BusinessLogic.Module.User.Users blUser = new BusinessLogic.Module.User.Users();
            var List = blEmployee.GetEmployeebyId(Convert.ToInt32(EmpId));
            Entity.User user = new Entity.User();
            user.FirstName = List.FirstName;
            user.LastName = List.LastName;
            user.PhoneNo = List.Phone;
            user.Email = List.Email;
            user.UserLoginID = List.FirstName;
            user.RoleID = 1008;
            user.isDeleted = true;
            user.IsLocked = true;
            user.DepartmentId = List.DepartmentId;
            user.EmployeeId = Convert.ToInt32(EmpId);

            string DomainName = Request.Url.Scheme + @"://" + Request.Url.Host + ":" + Request.Url.Port.ToString();
            var result_ = blUser.Save_EmployeeUserPrivledges(user);

            return Json(new { result_ }, JsonRequestBehavior.AllowGet);
        }

    }
}
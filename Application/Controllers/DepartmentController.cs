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
    public class DepartmentController : BaseController
    {
        // GET: Department
        public ActionResult DepartmentList()
        {
            return View();
        }

        public ActionResult AddEdit(int? id)
        {
            BusinessLogic.Module.Settings.Division blDivision = new BusinessLogic.Module.Settings.Division();
            BusinessLogic.Module.Settings.Unit blUnit = new BusinessLogic.Module.Settings.Unit();
            ViewData["ddlUnit"] = blUnit.GetUnit();
            ViewData["EmpId"] = 0;
            Entity.Department Item = new Entity.Department();
            ViewBag.DocumentModel = new Entity.Document();
            //Item.DocumentModel = new Entity.Document();
            Session["DocumentUploadID"] = 0;
            Session["ControllerName"] = "Department";
            if (id == null)
            {
                ViewBag.ListDivision = new List<SelectListItem>();
                ViewBag.Heading = RHome.AddDept;
                return View(Item);
            }
            else
            {
                BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
                //Get Items by ID
                Item = blDepartment.GetDepartmentbyId(id);
                ViewBag.DocumentModel = new Entity.Document();
                //Item.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Item.DepartmentId;
                ViewBag.Heading = RHome.UpdateDept;
                // Get List for Division
                ViewBag.ListDivision = blDivision.GetAllDivision().Where(x => x.UnitId == Item.UnitId).Select(a => new { Value = a.DivisionId, Text = a.Title }).ToList();
                ViewBag.Page = "Edit";
                Session["DocumentUploadID"] = id;
                return View(Item);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(Entity.Department objItem)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();

            //Add/Update Department data
            var result = blDepartment.UpdateDepartments(objItem, CurrentUser.UserID, out id);

            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.DeptAddMsg;
            }
            else
            {
                Msg = RHome.DeptUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteDepartment(int Id)
        {
            //Delete Department Data
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();

            var result = blDepartment.DeleteDepartment(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllDepartments()
        {
            //Get List All Departments
            BusinessLogic.Module.Settings.Department blDepartmentnit = new BusinessLogic.Module.Settings.Department();
            var check = blDepartmentnit.GetAllDepartments();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult DepartmentAction(string lst, string type)
        {
            List<BusinessObject.CommonID> myDeserializedObjList = (List<BusinessObject.CommonID>)Newtonsoft.Json.JsonConvert.DeserializeObject(lst, typeof(List<BusinessObject.CommonID>));

            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();

                //Change Status of Department
                var response = blDepartment.DepartmentStatusChange(myDeserializedObjList, type, CurrentUser.UserID);

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetDepartmentCount()
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();

            //Get Department counter
            var Count = blDepartment.GetDepartmentCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetDivision(int Id)
        {
            try
            {
                //Get DivisionList bind Division dropdown values
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

                var List = blEmployee.GetDivision(Id).Select(a => new { Value = a.DivisionId, Text = a.Title });
                //List<SelectListItem> DivisionList = new List<SelectListItem>();
                //for (int i = 0; i < List.Count; i++)
                //{
                //    DivisionList.Add(new SelectListItem
                //    {
                //        Value = List[i].DivisionId.ToString(),
                //        Text = List[i].Title.ToString()
                //    });
                //}
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult SaveDepartmentImportDocument(HttpPostedFileBase PathDepartment)
        {
            try
            {
                Entity.InventoryManagementEntities context = new Entity.InventoryManagementEntities();
                var Culture = CultureInfo.CurrentCulture.ToString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Msg = "";
                DataSet ds = new DataSet();
                if (PathDepartment.ContentLength > 0)
                {
                    var Dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                    string fileExtension = System.IO.Path.GetExtension(PathDepartment.FileName);
                    if (fileExtension == ".xls" || fileExtension == ".xlsx")
                    {
                        string filename = DateTime.Now.ToString("ddMMyyyHmmss") + PathDepartment.FileName;
                        string fileLocation = Dir + filename;
                        if (System.IO.File.Exists(fileLocation))
                        {
                            System.IO.File.Delete(fileLocation);
                        }
                        PathDepartment.SaveAs(fileLocation);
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
                        if (Culture == "en-US")
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                var DepartmentCode = ds.Tables[0].Rows[i][0].ToString();
                                var UnitName = ds.Tables[0].Rows[i][3].ToString();
                                var DivisionName = ds.Tables[0].Rows[i][4].ToString();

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
                                var DepartmentList = context.Departments.Where(x => x.DepartmentCode == DepartmentCode && x.IsDeleted == false).FirstOrDefault();
                                if (DepartmentList == null)
                                {
                                    Entity.Department Department = new Entity.Department();
                                    Department.DepartmentCode = ds.Tables[0].Rows[i][0].ToString();
                                    Department.Title = ds.Tables[0].Rows[i][1].ToString();
                                    Department.Description = ds.Tables[0].Rows[i][2].ToString();
                                    Department.UnitId = UnitID;
                                    Department.DivisionId = DivisionID;
                                    Department.ResponseName = ds.Tables[0].Rows[i][5].ToString();
                                    Department.CreatedDate = DateTime.Now;
                                    Department.CreatedBy = CurrentUser.UserID;
                                    Department.IsDeleted = false;
                                    context.Departments.Add(Department);
                                    context.SaveChanges();
                                }
                                else
                                {
                                    DepartmentList.DepartmentCode = ds.Tables[0].Rows[i][0].ToString();
                                    DepartmentList.Title = ds.Tables[0].Rows[i][1].ToString();
                                    DepartmentList.Description = ds.Tables[0].Rows[i][2].ToString();
                                    DepartmentList.UnitId = UnitID;
                                    DepartmentList.DivisionId = DivisionID;
                                    DepartmentList.ResponseName = ds.Tables[0].Rows[i][5].ToString();
                                    DepartmentList.ModifiedDate = DateTime.Now;
                                    DepartmentList.ModifiedBy = CurrentUser.UserID;
                                    context.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                var DepartmentCode = ds.Tables[0].Rows[i][5].ToString();
                                var UnitName = ds.Tables[0].Rows[i][2].ToString();
                                var DivisionName = ds.Tables[0].Rows[i][1].ToString();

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
                                var DepartmentList = context.Departments.Where(x => x.DepartmentCode == DepartmentCode).FirstOrDefault();
                                if (DepartmentList == null)
                                {
                                    Entity.Department Department = new Entity.Department();
                                    Department.DepartmentCode = ds.Tables[0].Rows[i][5].ToString();
                                    Department.Title = ds.Tables[0].Rows[i][4].ToString();
                                    Department.Description = ds.Tables[0].Rows[i][3].ToString();
                                    Department.UnitId = UnitID;
                                    Department.DivisionId = DivisionID;
                                    Department.ResponseName = ds.Tables[0].Rows[i][0].ToString();
                                    Department.CreatedDate = DateTime.Now;
                                    Department.CreatedBy = CurrentUser.UserID;
                                    Department.IsDeleted = false;
                                    context.Departments.Add(Department);
                                    context.SaveChanges();
                                }
                                else
                                {
                                    DepartmentList.DepartmentCode = ds.Tables[0].Rows[i][5].ToString();
                                    DepartmentList.Title = ds.Tables[0].Rows[i][4].ToString();
                                    DepartmentList.Description = ds.Tables[0].Rows[i][3].ToString();
                                    DepartmentList.UnitId = UnitID;
                                    DepartmentList.DivisionId = DivisionID;
                                    DepartmentList.ResponseName = ds.Tables[0].Rows[i][0].ToString();
                                    DepartmentList.ModifiedDate = DateTime.Now;
                                    DepartmentList.ModifiedBy = CurrentUser.UserID;
                                    context.SaveChanges();
                                }
                            }
                        }
                    }
                }

                return Json(new { resultID = 1, Msg = " Department Import Successfully" }, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ImportTemplate()
        {
            BusinessLogic.Module.Settings.Department Blobject = new BusinessLogic.Module.Settings.Department();

            var Culture = CultureInfo.CurrentCulture.ToString();
            string filepath = "";
            string contentType = "";
            byte[] filedata = null;
            if (Culture == "en-US")
            {
                filedata = Blobject.DepartmentImportTemplateDownload(Culture);
                filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/DepartmentImportTemplate.xls";
                contentType = MimeMapping.GetMimeMapping(filepath);
            }
            else
            {
                filedata = Blobject.DepartmentImportTemplateDownload(Culture);
                filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/DepartmentImportTemplateUrdu.xls";
                contentType = MimeMapping.GetMimeMapping(filepath);
            }

            return File(filedata, contentType);
        }

        [HttpGet]
        public JsonResult GetDepartmentNameExist(string DepartmentName)
        {
            try
            {
                BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
                var List = blDepartment.GetDepartmentNameExistDb(DepartmentName);
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult DepartmentDocExport()
        {
            try
            {
                BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
                var Culture = CultureInfo.CurrentCulture.ToString();
                string filepath = "";
                string contentType = "";
                byte[] filedata = null;
                if (Culture == "en-US")
                {
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/DepartmentImportTemplate.xls";
                    filedata = blDepartment.Export("Templates\\DepartmentImportTemplate.xls", Culture);
                    contentType = MimeMapping.GetMimeMapping(filepath);
                }
                else
                {
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/DepartmentImportTemplateUrdu.xls";
                    filedata = blDepartment.Export("Templates\\DepartmentImportTemplateUrdu.xls", Culture);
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
    }
}
using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class SalaryCreateController : BaseController
    {
        #region Employee Record Details
        public ActionResult EmployeeRecordList()
        {
            return View();
        }

        public ActionResult EmployeeRecordAddEdit(int? id)
        {
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            BusinessObject.Module.SalaryCreate.EmployeeRecord Item = new BusinessObject.Module.SalaryCreate.EmployeeRecord();
            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
            var Culture = CultureInfo.CurrentCulture.ToString();
            if (id == null)
            {
              
               
                ViewBag.Heading = RHome.AddEmployeeRecord;
                Item.EmployeeMasterRecords = new Entity.EmployeeMasterRecord();
                if (Culture == "en-US")
                {
                    ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true && x.IsEmployeeRecord == true).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_en }).ToList();
                }
                else
                {
                    ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true && x.IsEmployeeRecord == true).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_ur }).ToList();
                }
                ViewBag.ListDepartment = blSupplier.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                return View(Item);
            }
            else
            {

                BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
                //BusinessObject.Module.SalaryCreate.EmployeeRecord Item = new BusinessObject.Module.SalaryCreate.EmployeeRecord();
                ViewBag.Heading = RHome.UpdateEmployeeRecord;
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
                Item = blSalaryCreate.GetEmployeeMasterRecordDetailbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Item.EmployeeMasterRecords.EmployeeSalRecId;
                return View(Item);
            }

        }

        [HttpPost]
        public JsonResult SaveAddEdit(BusinessObject.Module.SalaryCreate.EmployeeRecord ObjEmployeeRecord)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();

            var result = blSalaryCreate.UpdateEmployeeRecordDetail(ObjEmployeeRecord, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.EmployeerecordAddMsg;
            }
            else
            {
                Msg = RHome.EmployeerecordupdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetEmployeeMasterRecordCount()
        {
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var Count = blSalaryCreate.GetEmployeeMasterRecordCounts();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllEmployeeMasterRecordDetail()
        {
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();

            var check = blSalaryCreate.GetAllEmployeeMasterRecordDetails();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult EmployeeRecordDeletes(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();

            var result = blSalaryCreate.DeleteEmployeeRecordDetail(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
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

        #endregion

        #region Salary Record Details

        public ActionResult SalaryRecordList()
        {
            return View();
        }

        public ActionResult SalaryRecordAddEdit(int? id)
        {
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            BusinessObject.Module.SalaryCreate.EmployeeRecord Item = new BusinessObject.Module.SalaryCreate.EmployeeRecord();
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var Culture = CultureInfo.CurrentCulture.ToString();
            if (id == null)
            {
                ViewBag.Heading = RHome.AddSalaryRecord;
                Item.SalaryMasterRecords = new Entity.SalaryMasterRecord();
                ViewBag.ListJamiaCode = blSalaryCreate.GetAllEmployeeMasterRecordDetails().Select(a => new { Value = a.EmployeeJamiaCode, Text = a.EmployeeJamiaCode }).ToList();
                return View(Item);
            }
            else
            {

                //BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
                //BusinessObject.Module.SalaryCreate.EmployeeRecord Item = new BusinessObject.Module.SalaryCreate.EmployeeRecord();
                ViewBag.Heading = RHome.UpdateSalaryRecord;
                 ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Item = blSalaryCreate.GetSalaryMasterRecordDetailbyId(id);
                ViewBag.ListJamiaCode = blSalaryCreate.GetAllEmployeeMasterRecordDetails().Select(a => new { Value = a.EmployeeJamiaCode, Text = a.EmployeeJamiaCode }).ToList();
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Item.SalaryMasterRecords.SalaryRecordID;
                return View(Item);
            }

        }

        [HttpPost]
        public JsonResult SalarySaveAddEdit(BusinessObject.Module.SalaryCreate.EmployeeRecord ObjEmployeeRecord)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();

            var result = blSalaryCreate.UpdateSalaryRecordDetail(ObjEmployeeRecord, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.SalaryRecordAddMsg;
            }
            else
            {
                Msg = RHome.SalaryRecordUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetSalaryMasterRecordCount()
        {
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var Count = blSalaryCreate.GetSalaryMasterRecordCounts();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllSalaryMasterRecordDetail()
        {
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();

            var check = blSalaryCreate.GetAllSalaryMasterRecordDetails();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SalaryRecordDeletes(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();

            var result = blSalaryCreate.DeleteEmployeeRecordDetail(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Allowance And Deduction Type
        public ActionResult AllowanceTypeList()
        {
            return View();
        }

        public ActionResult AllowanceTypeAddEdit(int? id)
        {
            if (id == null)
            {
                ViewBag.Heading = RHome.AddAllowanceTypeTittle;
                Entity.AllowanceType obj = new Entity.AllowanceType();
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
                ViewBag.Heading = RHome.UpdateAllowanceType;

                // var Item = blProject.GetProjectbyId(id);

                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.AllowanceType obj = blSalaryCreate.GetAllowanceTypeDetailbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.AllowanceTypeID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult AllowanceTypeSaveAddEdit(Entity.AllowanceType ObjAllowanceType_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();

            var result = blSalaryCreate.UpdateAllowanceTypeDetail(ObjAllowanceType_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AddAllowanceTypeMsg;
            }
            else
            {
                Msg = RHome.UpdateAllowanceTypeMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllowanceTypeCount()
        {
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var Count = blSalaryCreate.GetAllowanceTypeCounts();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllAllowanceTypeDetail()
        {
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();

            var check = blSalaryCreate.GetAllAllowanceTypeDetails();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DeductionTypeList()
        {
            return View();
        }

        public ActionResult DeductionTypeAddEdit(int? id)
        {
            if (id == null)
            {
                ViewBag.Heading = RHome.AddDeductionTypeTittle;
                Entity.DeductionType obj = new Entity.DeductionType();
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
                ViewBag.Heading = RHome.UpdateDeductionType;

                // var Item = blProject.GetProjectbyId(id);

                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.DeductionType obj = blSalaryCreate.GetDeductionTypeDetailbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.DeductionTypeID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult DeductionTypeSaveAddEdit(Entity.DeductionType ObjDeductionType_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();

            var result = blSalaryCreate.UpdateDeductionTypeDetail(ObjDeductionType_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AddDeductionTypeMsg;
            }
            else
            {
                Msg = RHome.UpdateDeductionTypeMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetDeductionTypeCount()
        {
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var Count = blSalaryCreate.GetDeductionTypeCounts();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetDeductionTypeDetail()
        {
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();

            var check = blSalaryCreate.GetDeductionTypeDetails();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult AllowanceTypeRecordDeletes(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var result = blSalaryCreate.DeleteAllowanceTypeRecordDetail(Id);
            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeductionTypeRecordDeletes(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var result = blSalaryCreate.DeleteDeductionTypeRecordDetail(Id);
            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }


        #endregion

        #region Allowance Record Info

        public ActionResult AllowanceRecordList()
        {
            return View();
        }

        public ActionResult AllowanceRecordAddEdit(int? id)
        {
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            BusinessObject.Module.SalaryCreate.EmployeeRecord Item = new BusinessObject.Module.SalaryCreate.EmployeeRecord();
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var Culture = CultureInfo.CurrentCulture.ToString();
            if (id == null)
            {
                ViewBag.Heading = RHome.AddAllowanceRecord;
                Item.AllowanceRecordInfos = new Entity.AllowanceRecordInfo();
                ViewBag.ListJamiaCode = blSalaryCreate.GetAllEmployeeMasterRecordDetails().Select(a => new { Value = a.EmployeeJamiaCode, Text = a.EmployeeJamiaCode }).ToList();
                ViewBag.ListAllowanceType = blSalaryCreate.GetAllAllowanceTypeDetails().Select(a => new { Value = a.AllowanceTypeID, Text = a.AllowanceTypeTitle }).ToList();
                return View(Item);
            }
            else
            {
                ViewBag.Heading = RHome.UpdateAllowanceRecord;
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Item = blSalaryCreate.GetAllowanceRecordDetailbyId(id);
                ViewBag.ListJamiaCode = blSalaryCreate.GetAllEmployeeMasterRecordDetails().Select(a => new { Value = a.EmployeeJamiaCode, Text = a.EmployeeJamiaCode }).ToList();
                ViewBag.ListAllowanceType = blSalaryCreate.GetAllAllowanceTypeDetails().Select(a => new { Value = a.AllowanceTypeID, Text = a.AllowanceTypeTitle }).ToList();
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Item.AllowanceRecordInfos.AllowanceRecordID;
                return View(Item);
            }
        }

        [HttpPost]
        public JsonResult AllowanceRecordSaveAddEdit(BusinessObject.Module.SalaryCreate.EmployeeRecord ObjEmployeeRecord)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var result = blSalaryCreate.UpdateAllowanceRecordDetail(ObjEmployeeRecord, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AllowanceRecordAddMsg;
            }
            else
            {
                Msg = RHome.AllowanceRecordUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllowanceRecordCount()
        {
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var Count = blSalaryCreate.GetAllowanceRecordCounts();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllAllowanceRecordDetail()
        {
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var check = blSalaryCreate.GetAllAllowanceRecordDetails();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFetchDatabyJamiaCode(string JamiaCode)
        {
            try
            {
                BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
                var List = blSalaryCreate.GetAllEmployeeMasterRecordDetails().Where(x => x.EmployeeJamiaCode == JamiaCode).FirstOrDefault();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult AllowanceRecordDeletes(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var result = blSalaryCreate.DeleteAllowanceRecordDetail(Id);
            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Deduction Record Info

        public ActionResult DeductionRecordList()
        {
            return View();
        }

        public ActionResult DeductionRecordAddEdit(int? id)
        {
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            BusinessObject.Module.SalaryCreate.EmployeeRecord Item = new BusinessObject.Module.SalaryCreate.EmployeeRecord();
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var Culture = CultureInfo.CurrentCulture.ToString();
            if (id == null)
            {
                ViewBag.Heading = RHome.AddDeductionRecord;
                Item.DeductionRecordInfos = new Entity.DeductionRecordInfo();
                ViewBag.ListJamiaCode = blSalaryCreate.GetAllEmployeeMasterRecordDetails().Select(a => new { Value = a.EmployeeJamiaCode, Text = a.EmployeeJamiaCode }).ToList();
                ViewBag.ListDeductionType = blSalaryCreate.GetDeductionTypeDetails().Select(a => new { Value = a.DeductionTypeID, Text = a.DeductionTypeTitle }).ToList();
                return View(Item);
            }
            else
            {
                ViewBag.Heading = RHome.UpdateDeductionRecord;
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Item = blSalaryCreate.GetDeductionRecordDetailbyId(id);
                ViewBag.ListJamiaCode = blSalaryCreate.GetAllEmployeeMasterRecordDetails().Select(a => new { Value = a.EmployeeJamiaCode, Text = a.EmployeeJamiaCode }).ToList();
                ViewBag.ListDeductionType = blSalaryCreate.GetDeductionTypeDetails().Select(a => new { Value = a.DeductionTypeID, Text = a.DeductionTypeTitle }).ToList();
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Item.DeductionRecordInfos.DeductionRecordID;
                return View(Item);
            }
        }

        [HttpPost]
        public JsonResult DeductionRecordSaveAddEdit(BusinessObject.Module.SalaryCreate.EmployeeRecord ObjEmployeeRecord)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var result = blSalaryCreate.UpdateDeductionRecordDetail(ObjEmployeeRecord, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.DeductionRecordAddMsg;
            }
            else
            {
                Msg = RHome.DeductionRecordUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetDeductionRecordCount()
        {
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var Count = blSalaryCreate.GetDeductionRecordCounts();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllDeductionRecordDetail()
        {
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var check = blSalaryCreate.GetAllDeductionRecordDetails();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeductionRecordDeletes(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.SalaryCreate.SalaryCreate blSalaryCreate = new BusinessLogic.Module.SalaryCreate.SalaryCreate();
            var result = blSalaryCreate.DeleteDeductionRecordDetail(Id);
            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        #endregion

    }
}


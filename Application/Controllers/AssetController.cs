using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class AssetController : BaseController
    {
        // GET: Asset      

        public ActionResult AssetList()
        {
            return View();
        }

        [HttpGet]
        public ActionResult AddEdit(int? id)
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            List<SelectListItem> ObjCurrentStatus = new List<SelectListItem>()
            {
                new SelectListItem { Text = RHome.BadCondition, Value = RHome.BadCondition },
               new SelectListItem { Text = RHome.WorkingCondition, Value =  RHome.WorkingCondition },
         
            };
            ViewBag.ListObjCurrentStatus = ObjCurrentStatus;
            if (Session["Lang"].ToString() == "ur-PK")
            {
                List<SelectListItem> ObjMachineType = new List<SelectListItem>()
            {

          new SelectListItem {Text="پی سی",Value="پی سی" },
          new SelectListItem {Text="لیپ ٹاپ",Value="لیپ ٹاپ"},
          new SelectListItem {Text="پرنٹر",Value="پرنٹر"},
          new SelectListItem {Text="ملٹی میڈیا ",Value="ملٹی میڈیا " },
          new SelectListItem {Text="ملٹی میڈیا سکرین",Value="ملٹی میڈیا سکرین" },
          new SelectListItem {Text="یو پی ایس",Value="یو پی ایس" },
          new SelectListItem {Text="سکینر",Value="سکینر" },              
          };
                ViewBag.ListMachineType = ObjMachineType;
            }
            else
            {
                List<SelectListItem> ObjMachineType = new List<SelectListItem>()
            {
                    new SelectListItem {Text="PC ",Value="PC "},
                    new SelectListItem {Text="Laptop",Value="Laptop"},
                    new SelectListItem {Text="Printer",Value="Printer"},
                    new SelectListItem {Text="Multimedia",Value="Multimedia"},
                    new SelectListItem {Text="Multimedia screen",Value="Multimedia screen" },
                    new SelectListItem {Text="UPS",Value="UPS" },
                    new SelectListItem {Text="Scanner",Value="Scanner" },                   
          };
                ViewBag.ListMachineType = ObjMachineType;
            }
            if (id == null)
            {
                if (Session["GetDepartmentID"] != null)
                {
                    ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                    ViewBag.ListEmployee = blEmployee.GetAllEmployees().Where(a => a.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                }
                else
                {
                    ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                    ViewBag.ListEmployee = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                }
                                  
                ViewBag.Heading = RHome.AddAsset;
                return View();
            }
            else
            {
                if (Session["GetDepartmentID"] != null)
                {
                    ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                    ViewBag.ListEmployee = blEmployee.GetAllEmployees().Where(a => a.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                }
                else
                {
                    ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                    ViewBag.ListEmployee = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                }
                ViewBag.Heading = RHome.UpdateAsset;
                BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
                var Services = blAsset.GetAssetbyId(id);
                ViewBag.Page = "Edit";
                return View(Services);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(Entity.Asset objServices)
        {
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();

            var result = blAsset.UpdateAsset(objServices, CurrentUser.UserID);
            if (result == 1) // 1 for Add Services; 2 for update Services
            {
                Msg = RHome.AssetAddMsg;
            }
            else
            {
                Msg = RHome.AssetUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteAsset(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();

            var result = blAsset.DeleteAsset(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllAssets()
        {
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            var check = blAsset.GetAllAsset().OrderByDescending(x=> x.AssetID);
            foreach (var Services in check)
            {
                Services.CreatedDate = Services.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetEmployeeByDepart(int Id)
        {
            try
            {
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

                //var List = blEmployee.GetEmployeeListbyDepart(Id).Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName }).ToList();
                var List = blEmployee.GetEmployeeListbyDepart(Id).Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName }).ToList();

                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetAssetCount()
        {
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            var Count = blAsset.GetAssetCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }
    }
}
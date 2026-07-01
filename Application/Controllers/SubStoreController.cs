using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class SubStoreController : BaseController
    {
        // GET: Asset      

        public ActionResult SubStoreList()
        {
            return View();
        }

        [HttpGet]
        public ActionResult SubStoreAddEdit(int? id)
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            if (id == null)
            {

                ViewBag.Heading = RHome.AddSubStore;
                Entity.SubStore obj = new Entity.SubStore();
                return View(obj);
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
                ViewBag.Heading = RHome.UpdateSubStore;
                BusinessLogic.Module.Settings.SubStore blSubStore = new BusinessLogic.Module.Settings.SubStore();
                var SubStores = blSubStore.GetSubStorebyId(id);
                ViewBag.Page = "Edit";
                return View(SubStores);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(Entity.SubStore objSubStore)
        {
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.SubStore blSubStore = new BusinessLogic.Module.Settings.SubStore();

            var result = blSubStore.UpdateSubStore(objSubStore, CurrentUser.UserID);
            if (result == 1) // 1 for Add Services; 2 for update Services
            {
                Msg = RHome.SubStoreAddMsg;
            }
            else
            {
                Msg = RHome.SubStoreUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteSubStore(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.SubStore blSubStore = new BusinessLogic.Module.Settings.SubStore();

            var result = blSubStore.DeleteSubStore(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllSubStoreDetail()
        {
            BusinessLogic.Module.Settings.SubStore blSubStore = new BusinessLogic.Module.Settings.SubStore();
            var check = blSubStore.GetAllSubStoreDetails();
            foreach (var Services in check)
            {
                Services.CreatedDate = Services.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetSubStoreCount()
        {
            BusinessLogic.Module.Settings.SubStore blSubStore = new BusinessLogic.Module.Settings.SubStore();
            var Count = blSubStore.GetSubStoreCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }
    }
}
using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class ProjectController : BaseController
    {
        // GET: Project
        public ActionResult ProjectList()
        {
            return View();
        }
        public ActionResult AddEdit(int? id)
        {
            Session["ControllerName"] = "Project";
            if (id == null)
            {
                ViewBag.Heading = RHome.ProAdd;
                ViewData["EmpId"] = 0;
                ViewBag.DocumentModel = new Entity.Document();
                Entity.Project obj = new Entity.Project();
                //obj.DocumentModel = new Entity.Document();
                Session["DocumentUploadID"] = 0;
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.Settings.Project blProject = new BusinessLogic.Module.Settings.Project();
                ViewBag.Heading = RHome.Proupdate;
               
               // var Item = blProject.GetProjectbyId(id);
               
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.Project obj = blProject.GetProjectbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.ProjectId;
                obj.StartDate = obj.StartDate.Date;
                Session["DocumentUploadID"] = id;
                return View(obj);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(Entity.Project objProject)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Project blProject = new BusinessLogic.Module.Settings.Project();

            var result = blProject.UpdateProject(objProject, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.ProAddMsg;
            }
            else
            {
                Msg = RHome.ProUpdateMsg;
            }
            return Json(new { result, Msg = Msg , id}, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteProject(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Project blProject = new BusinessLogic.Module.Settings.Project();

            var result = blProject.DeleteProject(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllProjects()
        {
            BusinessLogic.Module.Settings.Project blProject = new BusinessLogic.Module.Settings.Project();

            var check = blProject.GetAllProjects();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetProjectCount()
        {
            BusinessLogic.Module.Settings.Project blProject = new BusinessLogic.Module.Settings.Project();
            var Count = blProject.GetProjectCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectNameExist(string ProjectName)
        {
            try
            {
                BusinessLogic.Module.Settings.Project blProject = new BusinessLogic.Module.Settings.Project();
                var List = blProject.GetProjectNameExistDb(ProjectName);
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }
    }
}
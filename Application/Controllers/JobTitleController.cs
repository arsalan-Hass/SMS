using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class JobTitleController : BaseController
    {
        // GET: JobTitle
        public ActionResult JobTitleList()
        {
            return View();
        }
        [HttpGet]
        public ActionResult AddEdit(int? id)
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            Session["ControllerName"] = "JobTitle";
            if (id == null)
            {
                ViewBag.Heading = RHome.JobAdd;
                if (Session["GetDepartmentID"] != null)
                {
                    ViewData["ddlDepartment"] = blDepartment.GetDepartment().Where(x => x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionId == (int)Session["GetDivisionID"]).ToList();
                }
                else
                {
                    ViewData["ddlDepartment"] = blDepartment.GetDepartment();
                }
                ViewData["EmpId"] = 0;
                ViewBag.DocumentModel = new Entity.Document();
                Entity.JobTitle Item = new Entity.JobTitle();
                //Item.DocumentModel = 
                Session["DocumentUploadID"] = 0;
                return View(Item);
            }
            else
            {
                ViewBag.Heading = RHome.Jobupdate;
                BusinessLogic.Module.Document.DocumentUpload blDocumentUpload = new BusinessLogic.Module.Document.DocumentUpload();
                BusinessLogic.Module.Settings.JobTitle blJobTitle = new BusinessLogic.Module.Settings.JobTitle();

                Entity.JobTitle Item = blJobTitle.GetJobTitlebyId(id);
                ViewBag.DocumentModel = new Entity.Document();
                //Item.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Item.JobTitleId;
                if (Session["GetDepartmentID"] != null)
                {
                    ViewData["ddlDepartment"] = blDepartment.GetDepartment().Where(x => x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionId == (int)Session["GetDivisionID"]).ToList();
                }
                else
                {
                    ViewData["ddlDepartment"] = blDepartment.GetDepartment();
                }
                ViewBag.Page = "Edit";
                Session["DocumentUploadID"] = id;
                return View(Item);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(BusinessObject.Module.Settings.JobTitle obj)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.JobTitle blJobTitle = new BusinessLogic.Module.Settings.JobTitle();
            if (Session["GetDivisionID"] != null)
            {
                obj.DivisionID = (int)Session["GetDivisionID"];
            }
            var result = blJobTitle.UpdateJobTitle(obj, CurrentUser.UserID ,out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.JobAddMsg;
            }
            else if (result == 2)
            {
                Msg = RHome.JobUpdateMsg;
            }
            else if (result == 3)
            {
                Msg = RHome.JobTitleLExistMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteJobTitle(int Id)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.JobTitle blJobTitle = new BusinessLogic.Module.Settings.JobTitle();

            var result = blJobTitle.DeleteJobTitle(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllJobTitle()
        {
            BusinessLogic.Module.Settings.JobTitle blJobTitle = new BusinessLogic.Module.Settings.JobTitle();
            if (Session["GetDepartmentID"] != null)
            {
                var check = blJobTitle.GetAllJobTitle().Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"]);
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var check = blJobTitle.GetAllJobTitle();
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetJobTitleCount()
        {
            BusinessLogic.Module.Settings.JobTitle blJobTitle = new BusinessLogic.Module.Settings.JobTitle();
            var Count = blJobTitle.GetJobTitleCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

       
    }
}
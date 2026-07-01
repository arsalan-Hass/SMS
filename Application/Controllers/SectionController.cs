using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class SectionController : Controller
    {
        // GET: Section
        public ActionResult SectionList()
        {
            return View();
        }
        public ActionResult AddEdit(int? id)
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            if (Session["GetDepartmentID"] != null)
            {
                ViewData["ddlDepartment"] = blDepartment.GetDepartment().Where(x => x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionId == (int)Session["GetDivisionID"]).ToList(); ;
            }
            else
            {
                ViewData["ddlDepartment"] = blDepartment.GetDepartment();
            }
            if (id == null)
            {
                ViewBag.Heading = RHome.SecAdd;
                return View();
            }
            else
            {
                ViewBag.Heading = RHome.Secupdate;
                BusinessLogic.Module.Settings.Section blSection = new BusinessLogic.Module.Settings.Section();
                var Item = blSection.GetSectionbyId(id);
                ViewBag.Page = "Edit";
                return View(Item);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(Entity.Section objItem)
        {
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Section blSection = new BusinessLogic.Module.Settings.Section();
            if (Session["GetDivisionID"] != null)
            {
                //objItem.DivisionID = (int)Session["GetDivisionID"];
            }
            var result = blSection.UpdateSection(objItem, CurrentUser.UserID);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.SecAddMsg;
            }
            else
            {
                Msg = RHome.SecUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteSection(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Section blSection = new BusinessLogic.Module.Settings.Section();

            var result = blSection.DeleteSection(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllSections()
        {
            BusinessLogic.Module.Settings.Section blSection = new BusinessLogic.Module.Settings.Section();
            if (Session["GetDepartmentID"] != null)
            {
                var check = blSection.GetAllSections().Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"]);
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Value.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var check = blSection.GetAllSections();
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Value.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult SectionAction(string lst, string type)
            
        {
            List<BusinessObject.CommonID> myDeserializedObjList = (List<BusinessObject.CommonID>)Newtonsoft.Json.JsonConvert.DeserializeObject(lst, typeof(List<BusinessObject.CommonID>));

            try
            {
                #region User Status Records
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Settings.Section blSection = new BusinessLogic.Module.Settings.Section();

                var response = blSection.SectionStatusChange(myDeserializedObjList, type, CurrentUser.UserID);

                #endregion

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]

        public JsonResult GetSectionCount()
        {
            BusinessLogic.Module.Settings.Section blSection = new BusinessLogic.Module.Settings.Section();
            var Count = blSection.GetSectionCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }


    }
}
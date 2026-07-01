using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class DivisionController : Controller
    {
        // GET: Branch
        public ActionResult DivisionList()
        {
            return View();
        }

        public ActionResult AddEdit(int? id)
        {
            BusinessLogic.Module.Settings.Unit blUnit = new BusinessLogic.Module.Settings.Unit();
            ViewData["ddlUnit"] = blUnit.GetUnit();
            if (id == null)
            {
                ViewBag.Heading = RHome.BrAdd;
                return View();
            }
            else
            {
                ViewBag.Heading = RHome.Brupdate;
                BusinessLogic.Module.Settings.Division blDivision = new BusinessLogic.Module.Settings.Division();
                var Item = blDivision.GetDivisionbyId(id);
                ViewBag.Page = "Edit";
                return View(Item);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(Entity.Division objItem)
        {
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Division blDivision = new BusinessLogic.Module.Settings.Division();

            var result = blDivision.UpdateDivision(objItem, CurrentUser.UserID);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.BrAddMsg;
            }
            else
            {
                Msg = RHome.BrUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteDivision(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Division blDivision = new BusinessLogic.Module.Settings.Division();

            var result = blDivision.DeleteDivision(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllDivisions()
        {
            BusinessLogic.Module.Settings.Division blDivision = new BusinessLogic.Module.Settings.Division();
            var check = blDivision.GetAllDivisions();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult DivisionAction(string lst, string type)
        {
            List<BusinessObject.CommonID> myDeserializedObjList = (List<BusinessObject.CommonID>)Newtonsoft.Json.JsonConvert.DeserializeObject(lst, typeof(List<BusinessObject.CommonID>));

            try
            {
                #region User Status Records
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Settings.Division blDivision = new BusinessLogic.Module.Settings.Division();

                var response = blDivision.DivisionStatusChange(myDeserializedObjList, type, CurrentUser.UserID);

                #endregion

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetDivisionCount()
        {
            BusinessLogic.Module.Settings.Division blDivision = new BusinessLogic.Module.Settings.Division();
            var Count = blDivision.GetDivisionCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }
    }
}
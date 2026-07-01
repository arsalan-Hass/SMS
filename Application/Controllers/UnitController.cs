using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class UnitController : BaseController
    {
        // GET: Unit
        public ActionResult UnitList()
        {
            return View();
        }

        public ActionResult AddEdit(int? id)
        {
            if (id == null)
            {
                ViewBag.Heading = RHome.AddUnit;
                return View();
            }
            else
            {
                ViewBag.Heading = RHome.UpdateUnit;
                BusinessLogic.Module.Settings.Unit blUnit = new BusinessLogic.Module.Settings.Unit();
                var Item = blUnit.GetUnitbyId(id);
                ViewBag.Page = "Edit";
                return View(Item);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(Entity.Unit objItem)
        {
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Unit blunit = new BusinessLogic.Module.Settings.Unit();

            var result = blunit.UpdateUnits(objItem, CurrentUser.UserID);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.UnitAddMsg;
            }
            else
            {
                Msg = RHome.UnitUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteUnit(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Unit blUnit = new BusinessLogic.Module.Settings.Unit();

            var result = blUnit.DeleteUnit(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllUnits()
        {
            BusinessLogic.Module.Settings.Unit blUnit = new BusinessLogic.Module.Settings.Unit();
            var check = blUnit.GetAllUnits();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult UnitAction(string lst, string type)
        {
            List<BusinessObject.CommonID> myDeserializedObjList = (List<BusinessObject.CommonID>)Newtonsoft.Json.JsonConvert.DeserializeObject(lst, typeof(List<BusinessObject.CommonID>));

            try
            {
                #region User Status Records
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Settings.Unit blUnit = new BusinessLogic.Module.Settings.Unit();

                var response = blUnit.UnitStatusChange(myDeserializedObjList, type, CurrentUser.UserID);

                #endregion

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetUnitCount()
        {
            BusinessLogic.Module.Settings.Unit blUnit = new BusinessLogic.Module.Settings.Unit();
            var Count = blUnit.GetUnitCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

    }
}
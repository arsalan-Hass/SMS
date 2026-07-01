using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class ServicesTypeController : BaseController
    {
        // GET: ServicesType      
        public ActionResult ServicesTypeList()
        {
            return View();
        }

        public ActionResult AddEdit(int? id)
        {
            if (id == null)
            {
                ViewBag.Heading = RHome.AddServicesType;
                return View();
            }
            else
            {
                ViewBag.Heading = RHome.UpdateServicesType;
                BusinessLogic.Module.Settings.ServicesType blServicesType = new BusinessLogic.Module.Settings.ServicesType();
                var Services = blServicesType.GetServicesTypebyId(id);
                ViewBag.Page = "Edit";
                return View(Services);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(Entity.ServicesType objServices)
        {
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ServicesType blServicesType = new BusinessLogic.Module.Settings.ServicesType();

            var result = blServicesType.UpdateServicesType(objServices, CurrentUser.UserID);
            if (result == 1) // 1 for Add Services; 2 for update Services
            {
                Msg = RHome.ServicesTypeAddMsg;
            }
            else
            {
                Msg = RHome.ServicesTypeUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteServicesType(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ServicesType blServicesType = new BusinessLogic.Module.Settings.ServicesType();

            var result = blServicesType.DeleteServicesType(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllServicesTypes()
        {
            BusinessLogic.Module.Settings.ServicesType blServicesType = new BusinessLogic.Module.Settings.ServicesType();
            var check = blServicesType.GetAllServicesType();
            foreach (var Services in check)
            {
                Services.CreatedDate = Services.CreatedDate.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        //[HttpGet]
        //public JsonResult UnitAction(string lst, string type)
        //{
        //    List<BusinessObject.CommonID> myDeserializedObjList = (List<BusinessObject.CommonID>)Newtonsoft.Json.JsonConvert.DeserializeObject(lst, typeof(List<BusinessObject.CommonID>));

        //    try
        //    {
        //        #region User Status Records
        //        var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
        //        BusinessLogic.Module.Settings.ServicesType blServicesType = new BusinessLogic.Module.Settings.ServicesType();

        //        var response = blServicesType.UnitStatusChange(myDeserializedObjList, type, CurrentUser.UserID);

        //        #endregion

        //        return Json(response, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("false", JsonRequestBehavior.AllowGet);
        //    }
        //}

        [HttpGet]
        public JsonResult GetServicesTypeCount()
        {
            BusinessLogic.Module.Settings.ServicesType blServicesType = new BusinessLogic.Module.Settings.ServicesType();
            var Count = blServicesType.GetServicesTypeCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }
    }
}
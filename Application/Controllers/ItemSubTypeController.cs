using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class ItemSubTypeController : Controller
    {
        // GET: ItemType
        public ActionResult ItemSubTypeList()
        {
            return View();
        }

        public ActionResult AddEdit(int? id)
        {
            BusinessLogic.Module.Settings.ItemType blItemType = new BusinessLogic.Module.Settings.ItemType();
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            if (id == null)
            {
                ViewBag.Heading = RHome.AddItemSubTypes;
                ViewBag.ListItemType = blItemType.GetAllItemTypes().Select(a => new { Value = a.ItemTypeId, Text = a.Title }).ToList();
                if (Session["GetDepartmentID"] != null)
                {
                    ViewData["ddlDepartment"] = blDepartment.GetDepartment().Where(x => x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionId == (int)Session["GetDivisionID"]).ToList();
                }
                else
                {
                    ViewData["ddlDepartment"] = blDepartment.GetDepartment();
                }
                return View();
            }
            else
            {
                ViewBag.Heading = RHome.UpdateItemSubType;
                ViewBag.ListItemType = blItemType.GetAllItemTypes().Select(a => new { Value = a.ItemTypeId, Text = a.Title }).ToList();
                BusinessLogic.Module.Settings.ItemSubType blItemSubType = new BusinessLogic.Module.Settings.ItemSubType();
                if (Session["GetDepartmentID"] != null)
                {
                    ViewData["ddlDepartment"] = blDepartment.GetDepartment().Where(x => x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionId == (int)Session["GetDivisionID"]).ToList();
                }
                else
                {
                    ViewData["ddlDepartment"] = blDepartment.GetDepartment();
                }
                var Item = blItemSubType.GetItemSubTypebyId(id);
                ViewBag.Page = "Edit";
                return View(Item);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(Entity.ItemSubType objItem)
        {
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ItemSubType blItemSubType = new BusinessLogic.Module.Settings.ItemSubType();
            if (Session["GetDivisionID"] != null)
            {
                //objItem.DivisionID = (int)Session["GetDivisionID"];
            }
            var result = blItemSubType.UpdateItemSubType(objItem, CurrentUser.UserID);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.ItemSubTypeAddMsg;
            }
            else
            {
                Msg = RHome.ItemSubTypeUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteItemSubType(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ItemSubType blItemSubType = new BusinessLogic.Module.Settings.ItemSubType();
            var result = blItemSubType.DeleteItemSubType(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllItemSubTypes()
        {
            BusinessLogic.Module.Settings.ItemSubType blItemSubType = new BusinessLogic.Module.Settings.ItemSubType();
            if (Session["GetDepartmentID"] != null)
            {
                var check = blItemSubType.GetAllItemSubTypes().Where(x => x.DepartmentID == (int)Session["GetDepartmentID"]);
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Value.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            else
            { 
            var check = blItemSubType.GetAllItemSubTypes();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
            }
        }

        //[HttpGet]
        //public JsonResult UnitAction(string lst, string type)
        //{
        //    List<BusinessObject.CommonID> myDeserializedObjList = (List<BusinessObject.CommonID>)Newtonsoft.Json.JsonConvert.DeserializeObject(lst, typeof(List<BusinessObject.CommonID>));

        //    try
        //    {
        //        #region User Status Records
        //        var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
        //        BusinessLogic.Module.Settings.ItemType blItemType = new BusinessLogic.Module.Settings.ItemType();

        //        var response = blItemType.UnitStatusChange(myDeserializedObjList, type, CurrentUser.UserID);

        //        #endregion

        //        return Json(response, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("false", JsonRequestBehavior.AllowGet);
        //    }
        //}

        [HttpGet]
        public JsonResult GetItemSubTypeCount()
        {
            BusinessLogic.Module.Settings.ItemSubType blItemSubType = new BusinessLogic.Module.Settings.ItemSubType();
            var Count = blItemSubType.GetItemSubTypeCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetItemTypeByDept(int Id)
        {
            try
            {
                BusinessLogic.Module.Settings.ItemSubType blItemSubType = new BusinessLogic.Module.Settings.ItemSubType();
                var ListItemType = blItemSubType.GetItemTypebyId(Id).Select(a => new { Value = a.ItemTypeId, Text = a.Title });

                return Json(ListItemType, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }
    }
}
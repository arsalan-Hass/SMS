using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class ItemTypeController : BaseController
    {
        // GET: ItemType
        public ActionResult ItemTypeList()
        {
            return View();
        }

        public ActionResult AddEdit(int? id)
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            if (id == null)
            {
                if (Session["GetDepartmentID"] != null)
                {
                    ViewData["ddlDepartment"] = blDepartment.GetDepartment().Where(x => x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionId == (int)Session["GetDivisionID"]).ToList();
                }
                else
                {
                    ViewData["ddlDepartment"] = blDepartment.GetDepartment();
                }
                ViewBag.Heading = RHome.AddItemType;
                return View();
            }
            else
            {
                ViewBag.Heading = RHome.UpdateItemType;
                BusinessLogic.Module.Settings.ItemType blItemType = new BusinessLogic.Module.Settings.ItemType();
                if (Session["GetDepartmentID"] != null)
                {
                    ViewData["ddlDepartment"] = blDepartment.GetDepartment().Where(x => x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionId == (int)Session["GetDivisionID"]).ToList();
                }
                else
                {
                    ViewData["ddlDepartment"] = blDepartment.GetDepartment();
                }
                var Item = blItemType.GetItemTypebyId(id);
                ViewBag.Page = "Edit";
                return View(Item);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(Entity.ItemType objItem)
        {
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ItemType blItemType = new BusinessLogic.Module.Settings.ItemType();
            if (Session["GetDivisionID"] != null)
            {
                //objItem.DivisionID = (int)Session["GetDivisionID"];
            }
            var result = blItemType.UpdateItemType(objItem, CurrentUser.UserID);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.ItemTypeAddMsg;
            }
            else
            {
                Msg = RHome.ItemTypeUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteItemType(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ItemType blItemType = new BusinessLogic.Module.Settings.ItemType();

            var result = blItemType.DeleteItemType(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllItemTypes()
        {
            BusinessLogic.Module.Settings.ItemType blItemType = new BusinessLogic.Module.Settings.ItemType();
            if (Session["GetDepartmentID"] != null)
            {
                var check = blItemType.GetAllItemType().Where(x => x.DepartmentId == (int)Session["GetDepartmentID"]);
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Value.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            else
            { 
            var check = blItemType.GetAllItemType();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
            }
        }     
        [HttpGet]
        public JsonResult GetItemTypeCount()
        {
            BusinessLogic.Module.Settings.ItemType blItemType = new BusinessLogic.Module.Settings.ItemType();
            var Count = blItemType.GetItemTypeCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }
    }
}
using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class MilkSaleConsumptionController : BaseController
    {
        // GET: Project
        public ActionResult MilkSaleConsumptionList()
        {
            return View();
        }
        public ActionResult AddEdit(int? id)
        {
            List<SelectListItem> ObjMilkSaleConsumptionTime = new List<SelectListItem>()
                {
                    new SelectListItem {Text=RHome.Morning,Value="Morning" },
                    new SelectListItem {Text=RHome.Evening,Value="Evening"},

                };
            ViewBag.ListMilkSaleConsumptionTime = ObjMilkSaleConsumptionTime;

            List<SelectListItem> ObjMilkSaleConsumptionUser = new List<SelectListItem>()
                {
                    new SelectListItem {Text=RHome.Admin,Value="Admin" },
                    new SelectListItem {Text=RHome.Book,Value="Book"},
                    new SelectListItem {Text=RHome.Staff,Value="Staff"},
                    new SelectListItem {Text=RHome.TeaYogurt,Value="TeaYogurt"},
                    new SelectListItem {Text=RHome.Other,Value="Other"},

                };
            ViewBag.ListMilkSaleConsumptionUser = ObjMilkSaleConsumptionUser;
            Session["ControllerName"] = "MilkSaleConsumption";
            if (id == null)
            {
                ViewBag.Heading = RHome.MilksaleConsumptionTitle;
                ViewData["EmpId"] = 0;
                //ViewBag.DocumentModel = new Entity.Document();
                Entity.MilkSaleConsumption obj = new Entity.MilkSaleConsumption();               
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.Settings.MilkSaleConsumption blMilkSaleConsumption = new BusinessLogic.Module.Settings.MilkSaleConsumption();
                ViewBag.Heading = RHome.MilkSaleupdate;                           
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.MilkSaleConsumption obj = blMilkSaleConsumption.GetMilkSaleConsumptionbyId(id);               
                return View(obj);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEditMilkSaleConsumption(Entity.MilkSaleConsumption MilkSaleConsumption_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.MilkSaleConsumption blMilkSaleConsumption = new BusinessLogic.Module.Settings.MilkSaleConsumption();

            var result = blMilkSaleConsumption.UpdateMilkSaleConsumption(MilkSaleConsumption_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.MilkSaleAddMsg;
            }
            else
            {
                Msg = RHome.MilkSaleUpdateMsg;
            }
            return Json(new { result, Msg = Msg , id}, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteMilkSaleConsumption(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.MilkSaleConsumption blMilkSaleConsumption = new BusinessLogic.Module.Settings.MilkSaleConsumption();

            var result = blMilkSaleConsumption.DeleteMilkSaleConsumption(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllMilkSaleConsumption()
        {
            BusinessLogic.Module.Settings.MilkSaleConsumption blMilkSaleConsumption = new BusinessLogic.Module.Settings.MilkSaleConsumption();

            var check = blMilkSaleConsumption.GetAllMilkSaleConsumption();
            foreach (var item in check)
            {
                item.MilkSaleConsumptionDateTime = item.MilkSaleConsumptionDateTime.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetMilkSaleConsumptionCounts()
        {
            BusinessLogic.Module.Settings.MilkSaleConsumption blMilkSaleConsumption = new BusinessLogic.Module.Settings.MilkSaleConsumption();
            var Count = blMilkSaleConsumption.GetMilkSaleConsumptionCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }    
    }
}
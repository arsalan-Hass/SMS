using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class ExpenseHeadsController : BaseController
    {    
        public ActionResult ExpenseHeadsTypeList()
        {
            return View();
        }

        public ActionResult AddEdit(int? id)
        {
            if (id == null)
            {
                ViewBag.Heading = RHome.AddExpenseHeadsType;
                return View();
            }
            else
            {
                ViewBag.Heading = RHome.UpdateExpenseHeadsType;
                BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
                var Services = blExpenseHeadTypes.GetExpenseHeadsTypebyId(id);
                ViewBag.Page = "Edit";
                return View(Services);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(Entity.ExpenseHeadsType objExpense)
        {
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
            var result = blExpenseHeadTypes.UpdateExpenseHeadType(objExpense, CurrentUser.UserID);
            if (result == 1) // 1 for Add Services; 2 for update Services
            {
                Msg = RHome.ExpenseHeadTypeAddMsg;
            }
            else
            {
                Msg = RHome.ExpenseHeadTypeUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteExpenseHeadsType(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
            var result = blExpenseHeadTypes.DeleteExpenseHeadsType(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllExpenseHeadTypes()
        {
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
            var check = blExpenseHeadTypes.GetAllExpenseHeadType();
            //foreach (var Services in check)
            //{
            //    Services.CreatedDate = Services.CreatedDate.Date;
            //}
            return Json(check, JsonRequestBehavior.AllowGet);
        }
      
        [HttpGet]
        public JsonResult GetExpenseHeadTypeCounts()
        {
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
            var Count = blExpenseHeadTypes.GetExpenseHeadTypeCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }
    }
}
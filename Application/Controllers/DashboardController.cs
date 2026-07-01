using Entity;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class DashboardController : BaseController
    {
        // GET: Dashboard
        public ActionResult Index()
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            int UserDepartmentId = 0;
            BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();         
            if (Session["GetDepartmentID"] != null)
            {
                UserDepartmentId = (int)Session["GetDepartmentID"];
            }
            using (var context = new Entity.InventoryManagementEntities())
            {
                if (CurrentUser.UserID == 3109)
                {
                    var objStud = context.Students.Where(x => x.IsActive == true && x.IsDeleted == false).Count();
                    ViewBag.TotalStudent = objStud.ToString();

                    var objTeach = context.Staffs.Where(x => x.IsActive == true && x.IsDeleted == false).Count();
                    ViewBag.TotalTeacher = objTeach.ToString();

                    var objWorker = context.WorkersInfoes.Where(x => x.IsActive == true && x.IsDeleted == false).Count();
                    ViewBag.TotalWorker = objWorker.ToString();

                }
                else if (CurrentUser.UserLoginID == "yasir" || CurrentUser.UserLoginID == "arif" || CurrentUser.UserLoginID == "mukhtar" || CurrentUser.UserLoginID == "shobetaleem")
                {
                    //var objStud = context.Students.Where(x => x.IsActive == true && x.IsDeleted == false && x.CreatedBy == 14281).Count();
                    //ViewBag.TotalStudent = objStud.ToString();

                    var objStud = context.EducationStuentInfoes.Where(x => x.IsDeleted == false && x.StdCurrentStatus == "StudyingUniversity").Count();
                    ViewBag.TotalStudent = objStud.ToString();
                }
                else
                { 
                var objStud = context.Students.Where(x => x.IsActive == true && x.IsDeleted == false && x.CreatedBy == CurrentUser.UserID).Count();
                ViewBag.TotalStudent = objStud.ToString();

                var objTeach = context.Staffs.Where(x => x.IsActive == true && x.IsDeleted == false && x.CreatedBy == CurrentUser.UserID).Count();
                ViewBag.TotalTeacher = objTeach.ToString();

                var objWorker = context.WorkersInfoes.Where(x => x.IsActive == true && x.IsDeleted == false && x.CreatedBy == CurrentUser.UserID).Count();
                ViewBag.TotalWorker = objWorker.ToString();
                }
            }
                

            //  if (Culture == "en-US")
            //  {
           
            //ViewBag.TotalAmount = obj.ToString();
            ViewBag.TotalNoOfItems =blItems.GetTotolCountOfItems(UserDepartmentId);
                
         //   }
           // else
           // {
                //ViewBag.TotalAmount = ConvertToEasternArabicNumerals(obj.ToString());
               // ViewBag.TotalNoOfItems = ConvertToEasternArabicNumerals(blItems.GetTotolCountOfItems(UserDepartmentId).ToString());
            //}               
            return View();
        }
        [HttpGet]
        public JsonResult GetNoOfItems()
        {
            BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();
            var obj = blItems.GetNoOfItems();
            return Json(obj, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetTopPendingOrderList()
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            if (Session["GetDepartmentID"] != null)
            {
                var List = blPurchaseOrder.GetTop5PendingOrderList().Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"]);
                foreach (var item in List)
                {
                    item.ModifiedDate = item.ModifiedDate.Value.Date;
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var List = blPurchaseOrder.GetTop5PendingOrderList();
                foreach (var item in List)
                {
                    item.ModifiedDate = item.ModifiedDate.Value.Date;
                    if (item.IsAnonymous == true)
                    {
                        item.OrderStatus = "Payment Approved";
                    }
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        public JsonResult GetTopIssuanceList()
        {
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            var Culture = CultureInfo.CurrentCulture.ToString();
            if (Session["GetDepartmentID"] != null)
            {
                var List = blIssuanceItem.GetTopIssuance().Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"]);
                foreach (var item in List)
                {
                    item.IssueDate = item.IssueDate.Date;
                    if (Culture == "ur-PK")
                    {
                        item.ItemName_en = item.ItemName_ur;
                    }
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var List = blIssuanceItem.GetTopIssuance();
                foreach (var item in List)
                {
                    item.IssueDate = item.IssueDate.Date;
                    if (Culture == "ur-PK")
                    {
                        item.ItemName_en = item.ItemName_ur;
                    }
                }
                return Json(List, JsonRequestBehavior.AllowGet);

            }
        }
        [HttpGet]
        public JsonResult GetTopReceiptList()
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            if (Session["GetDepartmentID"] != null)
            {
                var List = blPurchaseOrder.GetToReceiptList().Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"]);
                foreach (var item in List)
                {
                    item.ModifiedDate = item.ModifiedDate.Value.Date;
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var List = blPurchaseOrder.GetToReceiptList();
                foreach (var item in List)
                {
                    item.ModifiedDate = item.ModifiedDate.Value.Date;
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
        }
        
        public ActionResult ExportNoOfItems()
        {
            BusinessLogic.Module.Dashboard.Dashboardcs blDashboard = new BusinessLogic.Module.Dashboard.Dashboardcs();
            string Filexls = "";
            string contentType = "";
            var cultur = CultureInfo.CurrentCulture.Name;
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();
            var List = blItems.GetNoOfItems();

            if (cultur == "ur-PK")
                Filexls = "NoOfItems_Urdu.xls";
            else
                Filexls = "NoOfItems.xls";

            string filepath = AppDomain.CurrentDomain.BaseDirectory + "/Files/DashboradExport/" + Filexls;
            byte[] filedata = blDashboard.ExportItem(List, CurrentUser, "Files\\DashboradExport\\" + Filexls);
            contentType = MimeMapping.GetMimeMapping(filepath);

            return File(filedata, contentType, "NoOfItems.xls");

        }
        //[HttpGet]
        //public JsonResult GetTotolCountOfItems()
        //{
        //    BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();
        //    var obj = blItems.GetTotolCountOfItems();
        //    return Json(obj, JsonRequestBehavior.AllowGet);
        //}
        //[HttpGet]
        //public JsonResult GetTotolCostItems()
        //{
        //    BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();
        //    var obj = blItems.GetTotolCostofItems();
        //    return Json(obj, JsonRequestBehavior.AllowGet);
        //}

    }
}
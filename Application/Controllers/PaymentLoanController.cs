using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class PaymentLoanController : BaseController
    {
       
        [HttpGet]
        public ActionResult AddEdit(int? id)
        {
            BusinessLogic.Module.Settings.PaymentLoan blPaymentLoan = new BusinessLogic.Module.Settings.PaymentLoan();
            List<SelectListItem> ObjCurrency = new List<SelectListItem>()
            {
          new SelectListItem {Text=RHome.Currency,Value=RHome.Currency },
          new SelectListItem {Text=RHome.Approval,Value=RHome.Approval},
          new SelectListItem {Text=RHome.Borrowed,Value=RHome.Borrowed},
            };
            ViewBag.ListCurrency = ObjCurrency;
            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListIssuanceReturn = blPaymentLoan.GetAllIssuancePayment().Where(x => x.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.RequestNumber, Text = a.RequestNumber }).ToList();
            }
            else
            {
                ViewBag.ListIssuanceReturn = blPaymentLoan.GetAllIssuancePayment().Select(a => new { Value = a.RequestNumber, Text = a.RequestNumber }).ToList();
            }
                

            return View();
        }

        [HttpPost]
        public JsonResult SaveAddEdit(Entity.PaymentLoan objItem)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.PaymentLoan blPaymentLoan = new BusinessLogic.Module.Settings.PaymentLoan();

            //Add/Update Department data
            var result = blPaymentLoan.UpdatePaymentLoans(objItem, CurrentUser.UserID, (string)Session["GetIssuanceNumber"]);

            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.PaymentAddMsg;
            }
            else
            {
                Msg = RHome.PaymentUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetPaymentLoanCount()
        {
            BusinessLogic.Module.Settings.PaymentLoan blPaymentLoan = new BusinessLogic.Module.Settings.PaymentLoan();
            var Count = blPaymentLoan.GetPaymentLoanCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetIssuanceDetailAmount(string IssuanceNumber)
        {
            try
            {
                var Msg = "";
                BusinessLogic.Module.Settings.PaymentLoan blPaymentLoan = new BusinessLogic.Module.Settings.PaymentLoan();
                BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();
                var List = blPaymentLoan.GetIssuanceProcessDetailAmount(IssuanceNumber);
                Session["GetIssuanceNumber"] = IssuanceNumber;
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetIssuanceItemByMasterId(string IssuanceNumber)
        {           
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            var check = blIssuanceItem.GetIssuancePaymentByRequestNO(IssuanceNumber);
            Session["IssuanceMaster"] = null;
            return Json(check, JsonRequestBehavior.AllowGet);
        }

    }
}
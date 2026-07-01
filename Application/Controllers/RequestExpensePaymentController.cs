using NReco.PdfGenerator;
using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class RequestExpensePaymentController : BaseController
    {
        [HttpGet]
        public ActionResult AddEdit(int? Id)
        {
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Settings.Section blSection = new BusinessLogic.Module.Settings.Section();

            BusinessObject.Module.ExpensePaymentType.ExpensePaymentType objExpense = new BusinessObject.Module.ExpensePaymentType.ExpensePaymentType();
            objExpense.ExpensePaymentMaster = new Entity.RequestExpensePaymentMaster();
            objExpense.ExpensePaymentDetail = new Entity.RequestExpensePaymentDetail();


            if (Id == null)
            {
                ViewBag.ListEmployee = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                ViewBag.Supplier = blSupplier.GetAllSupplier().Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();
                ViewBag.ListItems = blExpenseHeadTypes.GetAllExpenseHeadType().Select(a => new { Value = a.ExpenseHeadID, Text = a.ExpenseHeadTitle }).ToList();
                ViewBag.DepartmentList = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                ViewBag.ListItemUtility = blExpenseHeadTypes.GetAllExpenseHeadType().Select(a => new { Value = a.ExpenseHeadUtilityNo, Text = a.ExpenseHeadUtilityNo }).ToList();
                ViewBag.ListExpenseReqNo = blExpenseHeadTypes.GetExpensePaymentMasterList().Select(a => new { Value = a.EPRequestNumber, Text = a.EPRequestNumber }).OrderByDescending(a => a.Value).ToList();
                if (Session["GetDepartmentID"] != null)
                {
                    ViewBag.ListSection = blSection.GetAllSections().Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.SectionId, Text = a.Title }).ToList();
                }
                else
                {
                    ViewBag.ListSection = blSection.GetAllSections().Select(a => new { Value = a.SectionId, Text = a.Title }).ToList();
                }

                objExpense.ExpensePaymentMaster.EPRequestBy = 0;
                ViewBag.PageType = "Add";
                return View(objExpense);
            }

            else
            {               

                Entity.RequestExpensePaymentMaster Order = blExpenseHeadTypes.GetExpensePaymentMaster(Id);
                //Getting Employee List for Dropdown
                ViewBag.ListEmployee = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                //Getting Items List for Dropdown
                ViewBag.ListItems = blExpenseHeadTypes.GetAllExpenseHeadType().Select(a => new { Value = a.ExpenseHeadID, Text = a.ExpenseHeadTitle }).ToList();
                ViewBag.Supplier = blSupplier.GetAllSupplier().Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();
                ViewBag.Department = blSupplier.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                objExpense.ExpensePaymentMaster.ExpensePaymentMasterID = Order.ExpensePaymentMasterID;
                objExpense.ExpensePaymentMaster.EPRequestNumber = Order.EPRequestNumber;
                objExpense.ExpensePaymentMaster.EPSectionId = Order.EPSectionId;
                objExpense.ExpensePaymentMaster.EPRequestBy = Order.EPRequestBy;
                objExpense.ExpensePaymentMaster.EPCreatedDate = Order.EPCreatedDate.Value.Date;
                objExpense.ExpensePaymentMaster.EPDepartmentId = Order.EPDepartmentId;
                objExpense.ExpensePaymentMaster.EPProviderBy = Order.EPProviderBy;
                //objPurchase.PurchaseOrderMaster.RequestBy = Order.
                ViewBag.OrderDate = objExpense.ExpensePaymentMaster.EPCreatedDate;
                ViewBag.MasterId = Order.ExpensePaymentMasterID;
                ViewBag.PageType = "Edit";
                Session["OrderId"] = Order.ExpensePaymentMasterID;
                return View(objExpense);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(BusinessObject.Module.ExpensePaymentType.ExpensePaymentType objOrder)
        {

            var Msg = "";
            objOrder.ExpensePaymentMaster.EPCreatedDate = objOrder.ExpensePaymentMaster.EPCreatedDate.Value.Date + DateTime.Now.TimeOfDay;
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();

            var result = blExpenseHeadTypes.UpdateRequestExpensePayment(objOrder, CurrentUser.UserID);
            Session["PurchaseMasterId"] = result;
            Session["OrderId"] = result;          
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllRequestExpensePaymentDetailList(int Id)
        {
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
            var List = blExpenseHeadTypes.GetAllRequestExpensePaymentDetailList(Id);           
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetReqExpensePaymentCount()
        {
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
            var Count = blExpenseHeadTypes.GetExpensePaymentCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetUtilityList(int? Id)
        {
            var Msg = "";
            decimal? Rate = 0;
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
            var Count = blExpenseHeadTypes.GetExpenseHeadsTypebyId(Id);         
            var ExpenseHeadUtilityNo = Count.ExpenseHeadTypes;           
            //return Json(Rate, JsonRequestBehavior.AllowGet);
            return Json(new { Rate, Msg = Msg, ExpenseHeadUtilityNo }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteExpensePaymentTitle(int Id)
        {

            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
            var Item = blExpenseHeadTypes.DeleteExpensePayment(Id);


            return Json(Item, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLastPaymentExpenseNum(int? Id)
        {
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
            var List = blExpenseHeadTypes.GetLastPymentExpense(Id);

            return Json(List, JsonRequestBehavior.AllowGet);
        }

        #region Merging of Payments List
        public ActionResult PaymentMergingList()
        {                     
            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
            ViewBag.Supplier = blSupplier.GetAllSupplier().Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();
            List<SelectListItem> OrderTypesList = new List<SelectListItem>()
            {
          new SelectListItem {Text= RHome.ItemTitle,Value="1"},
          new SelectListItem {Text= RHome.Repair,Value="2" },
          new SelectListItem {Text= RHome.SupplierServices,Value="3"},
          new SelectListItem {Text= RHome.ExpensesTitle,Value="4"},
            };
            ViewBag.OrderTypes = OrderTypesList;

            return View();
        }

        //List for Orders
        [HttpGet]
        public JsonResult GetAllPaymentAndReceivedMergeOrder()
        {
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();          
            var OrderId = TempData["OrderID"];
            if (Session["GetDepartmentID"] != null)
            {
                var List = blExpenseHeadTypes.GetAllMergeReceivedAndPaymentOrder().Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"]).ToList();
                foreach (var item in List)
                {
                    item.ModifiedDate = item.ModifiedDate.Value;
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var List = blExpenseHeadTypes.GetAllMergeReceivedAndPaymentOrder().ToList();
                foreach (var item in List)
                {
                    item.ModifiedDate = item.ModifiedDate.Value.Date;
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
        }
       
        [HttpGet]
        public JsonResult GetAllPaymentAndReceivedDetailList(string Id , string OrderTypes)
        {
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
            var List = blExpenseHeadTypes.GetAllReceivedAndPaymentDetailList(Id , OrderTypes).ToList();
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllOrdersDetailsByPaymentTypesList(string ID ,string SupplierID)
        {
            if(SupplierID == "")
            {
                SupplierID = null;
            }
            Int32 SupplierID_ = Convert.ToInt32(SupplierID);
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
            if (Session["GetDepartmentID"] != null)
            {
                var List = blExpenseHeadTypes.GetAllOrdersDetailsByPaymentTypes(ID, SupplierID_).Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"]).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var List = blExpenseHeadTypes.GetAllOrdersDetailsByPaymentTypes(ID, SupplierID_).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }                          
        }

        public JsonResult InvoiceMergeOrder(string lst, string OrderType)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                StringBuilder builder = new StringBuilder();
                List<BusinessObject.CommonMergeID> myDeserializedObjList = (List<BusinessObject.CommonMergeID>)Newtonsoft.Json.JsonConvert.DeserializeObject(lst, typeof(List<BusinessObject.CommonMergeID>));
                foreach (var item in myDeserializedObjList)
                {
                    builder.Append(item.Id).Append(",");
                    
                }
                string str = builder.ToString();
                str = str.TrimEnd(',');
                //string OrderId = str.Substring(0, 2);
                BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
                BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
                var result = blExpenseHeadTypes.MergeInvoiceOrder(str , OrderType, CurrentUser.UserID);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult OrderStatusPaymentUpdate(string Status, string Id)
        {
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var Item = blPurchaseOrder.OrderStatusUpdate(Status, Id, CurrentUser.UserID);
            if (Item == "Approve")
                Msg = RHome.POApproveMsg;
            else if (Item == "Reject")
                Msg = RHome.PORejectMsg;
            else if (Item == "Received")
                Msg = RHome.POPaymentReceivedMsg;
            else if (Item == "Payment" || Item == "MergedPayments")
                Msg = RHome.POPaymentMsg;
            else if (Item == "PendingOrder")
                Msg = RHome.PendingOrderApproveListPurchaseMsg;
            else if (Item == "Generate")
                Msg = RHome.POGenerateOrder;
            else if (Item == "Delete")
                Msg = RHome.PODeleteOrderMsg;
           
            return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        [HttpGet]
        public JsonResult PrintOrder(string OrderId, string OrderType, string Type)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            obj = blExpenseHeadTypes.PaymentMergingListPrint(OrderId, OrderType ,Type, CurrentUser, Culture);
            
            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ExpenseOrderPrint(string ExpenseReqNo)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                obj = blExpenseHeadTypes.ExpenseOrderPrint(ExpenseReqNo, CurrentUser, Culture);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception Err)
            {
                return Json(Err.Message.ToString(), JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult DeleteRequestExpensePayments(string OrderIds, string _OrderTypes)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
            var obj = blExpenseHeadTypes.DeleteRequestExpensePaymentOrder(OrderIds, _OrderTypes);

            return Json(obj, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateExpenseChargesAmount(string OrderNum, string ExpensePayType, string FarePrice, string LaborPrice, string CommissionPrice, string MiscellaneousPrice,string DiscountPrice)
        {
            var Msg = "";
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var Item = blPurchaseOrder.UpdateAmoutCharges(OrderNum, ExpensePayType, FarePrice, LaborPrice, CommissionPrice, MiscellaneousPrice, DiscountPrice);
            Msg = RHome.POItemUpdateMsg;
            return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }

    }
}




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
    public class PurchaseOrderController : BaseController
    {
        #region Order Add/Edit/Delete

        [HttpGet]
        public ActionResult AddEdit(int? Id)
        {
            BusinessLogic.Module.Item.Items blItem = new BusinessLogic.Module.Item.Items();
            BusinessLogic.Module.Settings.Section blSection = new BusinessLogic.Module.Settings.Section();
            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Settings.ServicesType blServiceType = new BusinessLogic.Module.Settings.ServicesType();
            BusinessLogic.Module.Settings.Asset blAssetType = new BusinessLogic.Module.Settings.Asset();
            BusinessObject.Module.PurchaseOrder.PurchaseOrder objPurchase = new BusinessObject.Module.PurchaseOrder.PurchaseOrder();
            objPurchase.PurchaseOrderMaster = new Entity.PurchaseOrderMaster();
            objPurchase.PurchaseOrderDetail = new Entity.PurchaseOrderDetail();

            if (Session["Lang"].ToString() == "ur-PK")
            {
                List<SelectListItem> ObjItem = new List<SelectListItem>()
            {

          new SelectListItem {Text="بالٹی",Value="بالٹی" },
          new SelectListItem {Text="بوتل",Value="بوتل"},
          new SelectListItem {Text="بوری",Value="بوری"},
          new SelectListItem {Text="بیگ",Value="بیگ" },
          new SelectListItem {Text="پیٹی",Value="پیٹی" },
          new SelectListItem {Text="پیکٹ",Value="پیکٹ" },
          new SelectListItem {Text="جار",Value="جار" },
          new SelectListItem {Text="جوڑی",Value="جوڑی"},
          new SelectListItem {Text="درجن",Value="درجن"},
          new SelectListItem {Text="ڈبہ",Value="ڈبہ" },
          new SelectListItem {Text="ڈبے",Value="ڈبے" },
          new SelectListItem {Text="ڈبی",Value="ڈبی" },
          new SelectListItem {Text="رم",Value="رم" },
          new SelectListItem {Text="رول",Value="رول"},
          new SelectListItem {Text="سوٹ",Value="سوٹ"},
          new SelectListItem {Text="سیٹ",Value="سیٹ" },
          new SelectListItem {Text="عدد",Value="عدد" },
          new SelectListItem {Text="فٹ",Value="فٹ" },
          new SelectListItem {Text="کارٹن",Value="کارٹن" },
          new SelectListItem {Text="کلوگرام",Value="کلوگرام"},
          new SelectListItem {Text="کین",Value="کین"},
          new SelectListItem {Text="گرام",Value="گرام" },
          new SelectListItem {Text="گز",Value="گز" },
          new SelectListItem {Text="لنگر",Value="لنگر" },
          new SelectListItem {Text="لیٹر",Value="لیٹر" },
          new SelectListItem {Text="میٹر",Value="میٹر"},
          new SelectListItem {Text="نلکی",Value="نلکی"},
          new SelectListItem {Text="پلی",Value="پلی"},
          new SelectListItem {Text="بلاک",Value="بلاک"},
          new SelectListItem {Text="گٹھی",Value="گٹھی"}
          };
                ViewBag.ListItem = ObjItem;
            }
            else
            {
                List<SelectListItem> ObjItem = new List<SelectListItem>()
            {
                    new SelectListItem {Text="Can ",Value="Can "},
                    new SelectListItem {Text="Dozen",Value="Dozen"},
                    new SelectListItem {Text="Each",Value="Each"},
                    new SelectListItem {Text="Foot",Value="Foot"},
                    new SelectListItem {Text="Gram",Value="Gram" },
                    new SelectListItem {Text="Kilogram",Value="Kilogram" },
                    new SelectListItem {Text="Liter",Value="Liter" },
                    new SelectListItem {Text="Meter",Value="Meter" },
                    new SelectListItem {Text="Pair",Value="Pair"},
                    new SelectListItem {Text="Pack",Value="Pack" },
                    new SelectListItem {Text="Piece",Value="Piece" },
                    new SelectListItem {Text="Rim",Value="Rim" },
                    new SelectListItem {Text="Roll",Value="Roll" },
                    new SelectListItem {Text="Set",Value="Set" },
                    new SelectListItem {Text="Yard",Value="Yard"},
          };
                ViewBag.ListItem = ObjItem;
            }
            List<SelectListItem> ObjCurrency = new List<SelectListItem>()
            {
          new SelectListItem {Text=RHome.SupplierServices,Value="1"},
          new SelectListItem {Text=RHome.SupplierGoods,Value="2" },
          new SelectListItem {Text=RHome.Repair,Value="3"},
            };
            ViewBag.ListCurrency = ObjCurrency;
           
            if (Id == null)
            {               
                ViewBag.ListEmployee = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();          
                ViewBag.Supplier = blSupplier.GetAllSupplier().Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();
                ViewBag.ListServicesType = blServiceType.GetAllServicesTypes().Select(a => new { Value = a.ServicesId, Text = a.Title }).ToList();
                ViewBag.ListAssetType = blAssetType.GetAllAsset().Select(a => new { Value = a.AssetID, Text = a.AssetName }).ToList();
                if (Session["GetDepartmentID"] != null)
                {
                    ViewBag.Department = blSupplier.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                    ViewBag.ListItems = blItem.GetAllItems().Where(x => x.Status == "Active" && x.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.ID, Text = a.ItemName }).ToList();
                }
                else
                {
                    ViewBag.Department = blSupplier.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                    ViewBag.ListItems = blItem.GetAllItems().Where(x => x.Status == "Active").Select(a => new { Value = a.ID, Text = a.ItemName }).ToList();
                }
                ViewBag.ListSection = blSection.GetAllSections().Select(a => new { Value = a.SectionId, Text = a.Title }).ToList();
                objPurchase.PurchaseOrderMaster.RequestBy = 0;
                ViewBag.PageType = "Add";
                return View(objPurchase);
            }
            else {
               
                BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchase = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();

                List<SelectListItem> ObjCurrency1 = new List<SelectListItem>()
            {
          new SelectListItem {Text=RHome.SupplierServices,Value="1"},
          new SelectListItem {Text=RHome.SupplierGoods,Value="2" },
          new SelectListItem {Text=RHome.Repair,Value="3"},
            };
                ViewBag.ListCurrency = ObjCurrency1;

                Entity.PurchaseOrderMaster Order = blPurchase.GetMasterOrder(Id);
                //Getting Employee List for Dropdown
                ViewBag.ListEmployee = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                //Getting Items List for Dropdown
                ViewBag.ListItems = blItem.GetAllItems().Select(a => new { Value = a.ID, Text = a.ItemName }).ToList();
                ViewBag.ListServicesType = blServiceType.GetAllServicesTypes().Select(a => new { Value = a.ServicesId, Text = a.Title }).ToList();
                ViewBag.ListAssetType = blAssetType.GetAllAsset().Select(a => new { Value = a.AssetID, Text = a.AssetName }).ToList();
                ViewBag.Supplier = blSupplier.GetAllSupplier().Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();
                ViewBag.Department = blSupplier.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                ViewBag.ListSection = blSection.GetAllSections().Select(a => new { Value = a.SectionId, Text = a.Title }).ToList();
                objPurchase.PurchaseOrderMaster.PurchaseOrderMasterID = Order.PurchaseOrderMasterID;
                objPurchase.PurchaseOrderMaster.RequestNumber = Order.RequestNumber;
                objPurchase.PurchaseOrderMaster.SupplierId = Order.SupplierId;
                objPurchase.PurchaseOrderMaster.RequestBy = Order.RequestBy;
                objPurchase.PurchaseOrderMaster.CreatedDate = Order.CreatedDate.Date;
                objPurchase.PurchaseOrderMaster.DepartmentId = Order.DepartmentId;
                objPurchase.PurchaseOrderMaster.SupplierTypes = Order.SupplierTypes;
                objPurchase.PurchaseOrderMaster.SectionID = Order.SectionID;
                if (Order.SupplierTypes == "Repair")
                {
                    objPurchase.PurchaseOrderMaster.SupplierTypes = "3";
                }
                if (Order.SupplierTypes == "Goods")
                {
                    objPurchase.PurchaseOrderMaster.SupplierTypes = "2";
                }
                if (Order.SupplierTypes == "Services")
                {
                    objPurchase.PurchaseOrderMaster.SupplierTypes = "1";
                }
                //objPurchase.PurchaseOrderMaster.RequestBy = Order.
                ViewBag.OrderDate = objPurchase.PurchaseOrderMaster.CreatedDate;
                ViewBag.MasterId = Order.PurchaseOrderMasterID;
                ViewBag.PageType = "Edit";
                Session["OrderId"] = Order.PurchaseOrderMasterID;
                return View(objPurchase);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(BusinessObject.Module.PurchaseOrder.PurchaseOrder objOrder)
        {

            var Msg = "";
            BusinessLogic.Module.Item.Items blItem = new BusinessLogic.Module.Item.Items();
            objOrder.PurchaseOrderMaster.CreatedDate = objOrder.PurchaseOrderMaster.CreatedDate.Date + DateTime.Now.TimeOfDay;
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            if (Session["GetDivisionID"] != null)
            {
                //objOrder.PurchaseOrderMaster.DivisionID = (int)Session["GetDivisionID"];
            }
            string RequestNumber = "";
            var result = blOrder.UpdatePurchaseOrder(objOrder, CurrentUser.UserID,out RequestNumber);
            Session["PurchaseMasterId"] = result;
            Session["OrderId"] = result;

            // Getting Item List for Dropdown
            List<SelectListItem> ItemList = new List<SelectListItem>();
            var DDItem = blItem.GetAllItems().ToList();
            for (int i = 0; i < DDItem.Count; i++)
            {
                ItemList.Add(new SelectListItem
                {
                    Value = DDItem[i].ID.ToString(),
                    Text = DDItem[i].ItemName.ToString()
                });
            }
            return Json(new { result, Msg = Msg, ItemList,RequestNumber }, JsonRequestBehavior.AllowGet);
        }

        // Getting Order Count
        [HttpGet]
        public JsonResult GetPurchaseOrderCount()
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var Count = blOrder.GetPurchaseOrderCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        // Getting Item Rate
        [HttpGet]
        public JsonResult GetItemRate(int? Id)
        {
            var Msg = "";
            decimal? Rate = 0;
            BusinessLogic.Module.Item.Items blItem = new BusinessLogic.Module.Item.Items();
            var Count = blItem.GetItembyId(Id);
            //if (Count.LastUpdateUnitPrice == null)
            //{
                Rate = Count.Price;
            //}
            //else
            //{
            //    Rate = Count.LastUpdateUnitPrice;
            //}
            var UnitMeasures = Count.UnitMeasures;
            var ItemInstock = Count.ItemInStock;
            var UnitQuantity = Count.UnitQuantity;
            //return Json(Rate, JsonRequestBehavior.AllowGet);
            return Json(new { Rate, Msg = Msg, UnitMeasures, ItemInstock, UnitQuantity }, JsonRequestBehavior.AllowGet);
        }

        // Delete Item
        [HttpPost]
        public JsonResult DeletePurchaseItem(int Id)
        {

            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var Item = blPurchaseOrder.DeletePurchaseItem(Id);


            return Json(Item, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]

        //Update Quantity
        public JsonResult UpdateOrder(int Id, string Quantity, string Type, string UnitPrice , string UnitId, string OrderId)
        {
            var Msg = "";
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var Item = blPurchaseOrder.UpdateOrder(Id, Quantity, Type, UnitPrice, int.Parse(UnitId),OrderId);
            if (Item == true && Type == "Pending")
                Msg = RHome.POQuantityMSg;
            else
                Msg = RHome.POItemUpdateMsg;
            return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }

        //Update Comments
        public JsonResult UpdateCommentsItemwise(int ItemId, int PurchasedetailId ,string Remarks ,string SupplierTypes)
        {
            var Msg = "";
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var Item = blPurchaseOrder.UpdateComments(ItemId , PurchasedetailId, Remarks , SupplierTypes);
            if (Item ==  "Pending")
                Msg = RHome.POItemUpdateMsg;

            return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateServiceOrder(int Id, string Quantity, string Type, string UnitPrice, string UnitId, string OrderId)
        {
            var Msg = "";
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var Item = blPurchaseOrder.UpdateServiceOrder(Id, Quantity, Type, UnitPrice, int.Parse(UnitId), OrderId);
            if (Item == true && Type == "Pending")
                Msg = RHome.POQuantityMSg;
            else
                Msg = RHome.POItemUpdateMsg;
            return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateAssetOrder(int Id, string Quantity, string Type, string UnitPrice, string UnitId, string OrderId)
        {
            var Msg = "";
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var Item = blPurchaseOrder.UpdateAssetOrder(Id, Quantity, Type, UnitPrice, int.Parse(UnitId), OrderId);
            if (Item == true && Type == "Pending")
                Msg = RHome.POQuantityMSg;
            else
                Msg = RHome.POItemUpdateMsg;
            return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }

        //Last Po Order Number
        [HttpGet]
        public JsonResult GetLastPoOrderNUm(int? Id,int? DepartmentId, string ItemOrderType)
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = blOrder.GetLastPOOrderNumDetail(Id, DepartmentId, ItemOrderType);

            return Json(List, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetTopThreePOorderDetails(int? Id, string ItemOrderType)
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = blOrder.GetTopThreePOorderDetail(Id, ItemOrderType);

            return Json(List, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetTopThreeIssuanceOrderDetails(int? Id, string ItemOrderType)
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = blOrder.GetTopThreeIssuanceOrderDetails(Id, ItemOrderType);

            return Json(List, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Update Status 
        //Update Order Status
        [HttpPost]
        public JsonResult OrderStatusUpdate(string Status, string Id)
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
                Msg = RHome.POReceivedMsg;
            else if (Item == "Payment" || Item == "MergedPayments")
                Msg = RHome.POPaymentMsg;
            else if (Item == "PendingOrder")
                Msg = RHome.PendingOrderApproveListPurchaseMsg;
            else if (Item == "Generate")
                Msg = RHome.POGenerateOrder;
            else if (Item == "Delete")
                Msg = RHome.PODeleteOrderMsg;
            else if (Item == "ApprovedForFinanace")
                Msg = RHome.Orderpaymentprocess;
            //else if (Item == "NotReceived")
            //    Msg = RHome.PONotReceived;
            //else if (Item == "NotApprove")
            //    Msg = RHome.POPaymentMsg;
            //else
            //    Msg = RHome.PORejectMsg;
            return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }

        //Update Items Status
        [HttpPost]
        public JsonResult ItemStatusUpdate(string Status, int Id,int ItemId, string OrderId)
        {
            var Msg = "";
           
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var OrderItem = blPurchaseOrder.GetAllPurchaseDetailOrder().Where(x => x.PurchaseOrderMasterID == int.Parse(OrderId)).ToList();
            var OrderApproveList = blPurchaseOrder.GetAllApproveDetailList(OrderId);
            var Item = blPurchaseOrder.ItemStatusUpdate(Status, Id, CurrentUser.UserID, ItemId);
            if (Item == "Accepted")
                Msg = RHome.POAccptedMsg;
            else if (Item == "Received")
            {
                Msg = RHome.POItemReceivedMsg;
            }
            else if (Item == "Pending")
                if (OrderApproveList.Count == 1)
                    Msg = "DistoryOrder";
                else
                    Msg = RHome.POPendingMsg;
            else
            {
                if (OrderItem.Count == 1)
                    Msg = RHome.PORejectMsg; 
                else
                    Msg = RHome.PORejectMsg;

            }
                return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult PendingOrderUpdate(string Status)
        {
            var Msg = "";
            int Id =int.Parse(Session["OrderId"].ToString());
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var Item = blPurchaseOrder.UpdatePendingOrder(Status, Id, CurrentUser.UserID);
            if (Item == "Pending")
                Msg = RHome.POPendingMsg;
            Session["OrderId"] = null;
            return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Pending Order List
        public ActionResult PendingOrderList()
        {
            List<SelectListItem> ObjCurrency = new List<SelectListItem>()
            {
          new SelectListItem {Text=RHome.POReview,Value=RHome.POReview },
          new SelectListItem {Text=RHome.POTalkInDetail,Value=RHome.POTalkInDetail},
          new SelectListItem {Text=RHome.POHoldNow,Value=RHome.POHoldNow},
            };          
            List<SelectListItem> OrderTypesList = new List<SelectListItem>()
            {
          new SelectListItem {Text= RHome.PODeletedOrder,Value="1"},
          new SelectListItem {Text= RHome.PORejectedOrder,Value="2" },
          new SelectListItem {Text= RHome.POAllOrder,Value="3"},       
            };
            ViewBag.ListCurrency = ObjCurrency;
            ViewBag.OrderTypes = OrderTypesList;
            return View();
        }

        //List for Orders
        [HttpGet]
        public JsonResult GetAllPendingList(string SearchID)
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            if (Session["GetDepartmentID"] != null)
            {
                var List = blPurchaseOrder.GetAllPendingOrder(SearchID).Where(x => x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]);
                foreach (var item in List)
                {
                    item.CreatedDate = item.CreatedDate.Date;
                }
                Session["SearchID"] = SearchID;
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var List = blPurchaseOrder.GetAllPendingOrder(SearchID);
                foreach (var item in List)
                {
                    item.CreatedDate = item.CreatedDate.Date;
                }
                Session["SearchID"] = SearchID;
                return Json(List, JsonRequestBehavior.AllowGet);
            }
        }
        //List for OrderDetail
        [HttpGet]
        public JsonResult GetAllPendingOrderDetail(int Id)
        {
            string _SessionId = "";
            if (Session["SearchID"] == null)
            {
                _SessionId = "";
            }
            else
            {
                _SessionId = Session["SearchID"].ToString();
            }
            
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = blPurchaseOrder.GetAllPendingOrderDetail(Id, _SessionId);
            return Json(List, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Purchase Order List
        public ActionResult PurchaseOrderList()
        {
            TempData["OrderID"] = Request.QueryString["POid"];
            TempData["ViewMode"] = Request.QueryString["ViewMode"];
            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
            ViewBag.Supplier = blSupplier.GetAllSupplier().Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();
            ViewBag.Title = RHome.OrderDetailTitle;
            return View();
        }

        //List for Orders
        [HttpGet]
        public JsonResult GetAllPurchaseMasterOrderList()
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();

            var List = new List<Entity.GetAllPurchaseMasterOrder_Result>();
            var OrderId = TempData["OrderID"];
            if (Session["GetDepartmentID"] != null)
            {
                if (OrderId == null)
                    List = blPurchaseOrder.GetAllPurchaseMasterList().Where(x => x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).ToList();
                else
                    List = blPurchaseOrder.GetAllPurchaseMasterList().Where(x => x.RequestNumber == OrderId.ToString()).Where(x => x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).ToList();
                foreach (var item in List)
                {
                    item.CreatedDate = item.CreatedDate.Date;
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            else
            {
                if (OrderId == null)
                    List = blPurchaseOrder.GetAllPurchaseMasterList();
                else
                    List = blPurchaseOrder.GetAllPurchaseMasterList().Where(x => x.RequestNumber == OrderId.ToString()).ToList();
                foreach (var item in List)
                {
                    item.CreatedDate = item.CreatedDate.Date;
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
        }

        //List for OrderDetail
        [HttpGet]
        public JsonResult GetAllPurchaseDetailOrderList(int Id)
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            if (Session["PurchaseMasterId"] != null)
                Id = int.Parse(Session["PurchaseMasterId"].ToString());
            var List = blPurchaseOrder.GetAllPurchaseDetailList(Id);
            Session["PurchaseMasterId"] = null;
            return Json(List, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Approve Order List

        public ActionResult ApproveOrderList()
        {
            TempData["OrderID"] = Request.QueryString["POid"];
            TempData["ViewMode"] = Request.QueryString["ViewMode"];
            ViewBag.Title = RHome.OrderDetailTitle;
            return View();
        }

        //List for Orders
        [HttpGet]
        public JsonResult GetAllApproveOrderList()
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = new List<Entity.GetAllApproveOrder_Result>();
            var OrderId = TempData["OrderID"];
            if (Session["GetDepartmentID"] != null)
            {
                if (OrderId == null)
                    List = blPurchaseOrder.GetAllApproveOrderList().Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).ToList();
                else
                    List = blPurchaseOrder.GetAllApproveOrderList().Where(x => x.MergeOrderID == OrderId.ToString()).Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).ToList();
                foreach (var item in List)
                {
                    item.ModifiedDate = item.ModifiedDate.Value.Date;
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            else
            {
                if (OrderId == null)
                    List = blPurchaseOrder.GetAllApproveOrderList();
                else
                    List = blPurchaseOrder.GetAllApproveOrderList().Where(x => x.MergeOrderID == OrderId.ToString()).ToList();
                foreach (var item in List)
                {
                    item.ModifiedDate = item.ModifiedDate.Value.Date;
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
        }

        //List for OrderDetail
        [HttpGet]
        public JsonResult GetAllApproveItemList(string Id)
        {

            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = blPurchaseOrder.GetAllApproveDetailList(Id);
            Session["PurchaseMasterId"] = null;
            return Json(List, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Received Order List

        public ActionResult ReceivedOrderList()
        {
            TempData["OrderID"] = Request.QueryString["POid"];
            TempData["ViewMode"] = Request.QueryString["ViewMode"];
            ViewBag.Title = RHome.OrderDetailTitle;
            return View();
        }

        //List for Orders
        [HttpGet]
        public JsonResult GetAllReceivedOrderList()
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = new List<Entity.GetAllReceivedOrder_Result>();

            List = blPurchaseOrder.GetAllReceivedOrderList().Where(x => x.DivisionID == (int)Session["GetDivisionID"]).OrderByDescending(x => x.InvoiceNumber).ToList();
            foreach (var item in List)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllReceivedItemListInvNum(string Id)
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = blPurchaseOrder.GetAllReceivedDetailOrderByInvNumber(Id);
            return Json(List, JsonRequestBehavior.AllowGet);
        }
   
        [HttpGet]
        public JsonResult GetAllReceivedItemList(string Id)
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = blPurchaseOrder.GetAllReceivedDetailList(Id);
            Session["PurchaseMasterId"] = null;
            return Json(List, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Payment Approved List

        public ActionResult PaymentApprovedList()
        {
            TempData["OrderID"] = Request.QueryString["POid"];
            TempData["ViewMode"] = Request.QueryString["ViewMode"];
            ViewBag.Title = RHome.ReceivedOrderDetailTitle;
            return View();
        }

        //List for Orders
        [HttpGet]
        public JsonResult GetAllPaymentOrderByInvNumList()
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = new List<Entity.GetAllPaymentOrderByInvNum_Result>();
            List = blPurchaseOrder.GetAllPaymentOrdersByInvNum().Where(x => x.DivisionID == (int)Session["GetDivisionID"]).OrderByDescending(x => x.InvoiceNumber).ToList();
            foreach (var item in List)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
                if (Session["Lang"].ToString() == "ur-PK")
                {
                    if (item.PaymentMode.ToLower().ToString() == "pending")

                    {
                        item.PaymentMode = RHome.POPending;
                    }
                    else
                    {
                        item.PaymentMode = RHome.POPaid;
                    }
                }
            }
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllPaymentApprovedList(string Id)
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = blPurchaseOrder.GetAllPaymentOrderList(Id);
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        //List for OrderDetail
        [HttpGet]
        public JsonResult GetAllPaymentApprovedItemList(string Id)
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = blPurchaseOrder.GetAllPaymentDetailList(Id);
            Session["PurchaseMasterId"] = null;
            return Json(List, JsonRequestBehavior.AllowGet);
        }
        #endregion
        [HttpGet]
        public JsonResult PaymentProcess(string Id)
        {
            try
            {
                BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var response = blPurchaseOrder.PaymentProcessUpdate(Id);
            return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }

        } 
        

        #region Generate Order List

        public ActionResult GenerateOrderList()
        {
            TempData["OrderID"] = Request.QueryString["POid"];
            TempData["ViewMode"]= Request.QueryString["ViewMode"];
            ViewBag.Title = RHome.OrderDetailTitle;

            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            ViewBag.EmployeeList = blEmployee.GetAllEmployees().Where(x => x.IsDeleted == false).Select(a => new { Value = a.EmployeeId, Text = a.Name });

            return View();
        }

        //List for Orders
        [HttpGet]
        public JsonResult GetAllGenerateOrderList()
        {
            var List = new List<Entity.GetAllGenerateMasterOrder_Result>();
            var OrderId = TempData["OrderID"];
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            if (Session["GetDepartmentID"] != null)
            {
                if (OrderId == null)
                    List = blPurchaseOrder.GetAllGenerateOrderList().Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).ToList();
                else
                    List = blPurchaseOrder.GetAllGenerateOrderList().Where(x => x.MergeOrderID == OrderId.ToString()).Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).ToList();
                foreach (var item in List)
                {
                    item.ModifiedDate = item.ModifiedDate.Value.Date;
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            else
            {
                if (OrderId == null)
                    List = blPurchaseOrder.GetAllGenerateOrderList();
                else
                    List = blPurchaseOrder.GetAllGenerateOrderList().Where(x => x.MergeOrderID == OrderId.ToString()).ToList();
                foreach (var item in List)
                {
                    item.ModifiedDate = item.ModifiedDate.Value.Date;
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
        }

        //List for OrderDetail
        [HttpGet]
        public JsonResult GetAllGenerateItemList(string MergeId)
        {

            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = blPurchaseOrder.GetAllGenerateDetailList(MergeId);
            Session["PurchaseMasterId"] = null;
            return Json(List, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Request Approved For Finance list

        public ActionResult RequestApprovedForFinance()
        {
            

            //BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            ViewBag.EmployeeList = blEmployee.GetAllEmployees().Where(x => x.IsDeleted == false).Select(a => new { Value = a.EmployeeId, Text = a.Name });

            return View();
        }

        //List for Approved For Finance Orders
        [HttpGet]
        public JsonResult GetAllApprovedForFinanceList()
        {
            var List = new List<Entity.GetAllApprovedForFinanceOrder_Result>();
            var OrderId = TempData["OrderID"];
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            if (Session["GetDepartmentID"] != null)
            {
                if (OrderId == null)
                    List = blPurchaseOrder.GetAllApprovedForFinanceOrderList().Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"]).ToList();
                else
                    List = blPurchaseOrder.GetAllApprovedForFinanceOrderList().Where(x => x.MergeOrderID == OrderId.ToString()).Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"]).ToList();
                foreach (var item in List)
                {
                    item.ModifiedDate = item.ModifiedDate.Value.Date;
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            else
            {
                if (OrderId == null)
                    List = blPurchaseOrder.GetAllApprovedForFinanceOrderList();
                else
                    List = blPurchaseOrder.GetAllApprovedForFinanceOrderList().Where(x => x.MergeOrderID == OrderId.ToString()).ToList();
                foreach (var item in List)
                {
                    item.ModifiedDate = item.ModifiedDate.Value.Date;
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
        }

        //List for Approved For Finance Order Detail
        [HttpGet]
        public JsonResult GetAllItemDetailApprovedForFinanceList(string MergeId)
        {

            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = blPurchaseOrder.GetAllApprovedForFinanceDetailOrderList(MergeId);
            Session["PurchaseMasterId"] = null;
            return Json(List, JsonRequestBehavior.AllowGet);
        }
        #endregion

        # region Physical Verification List

        public ActionResult PhysicalVerificationList()
        {
            TempData["OrderID"] = Request.QueryString["POid"];
            TempData["ViewMode"] = Request.QueryString["ViewMode"];
            ViewBag.Title = RHome.OrderDetailTitle;

            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
            ViewBag.Supplier = blSupplier.GetAllSupplier().Where(x => x.Status == "Active").Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();

            return View();
        }

        //List for Orders
        [HttpGet]
        public JsonResult GetAllPhysicalVerificationList()
        {
            var List = new List<Entity.GetAllGenerateMasterOrder_Result>();
            var OrderId = TempData["OrderID"];
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            if (Session["GetDepartmentID"] != null)
            {
                if (OrderId == null)
                    List = blPurchaseOrder.GetAllGenerateOrderList().Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"]).ToList();
                else
                    List = blPurchaseOrder.GetAllGenerateOrderList().Where(x => x.MergeOrderID == OrderId.ToString()).Where(x => x.UserDepartmentId == (int)Session["GetDepartmentID"]).ToList();
                foreach (var item in List)
                {
                    item.ModifiedDate = item.ModifiedDate.Value.Date;
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            else
            {
                if (OrderId == null)
                    List = blPurchaseOrder.GetAllGenerateOrderList();
                else
                    List = blPurchaseOrder.GetAllGenerateOrderList().Where(x => x.MergeOrderID == OrderId.ToString()).ToList();
                foreach (var item in List)
                {
                    item.ModifiedDate = item.ModifiedDate.Value.Date;
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
        }

        //List for OrderDetail
        [HttpGet]
        public JsonResult GetAllPhysicalVerificationItemList(string MergeId)
        {

            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = blPurchaseOrder.GetAllGenerateDetailList(MergeId);
            Session["PurchaseMasterId"] = null;
            return Json(List, JsonRequestBehavior.AllowGet);
        }
        #endregion

        [HttpGet]
        public JsonResult PrintOrder(string OrderId, string Type)
        {
            try
            {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            obj = blPurchaseOrder.GetOrderDatailForPrint(OrderId, Type,CurrentUser,Culture);                
            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception Err)
            {
                return Json(Err.Message.ToString(), JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetSupplier()
        {
            try
            {
                BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();

                var List = blSupplier.GetAllSupplier();
                List<SelectListItem> SupplierList = new List<SelectListItem>();
                for (int i = 0; i < List.Count; i++)
                {
                    SupplierList.Add(new SelectListItem
                    {
                        Value = List[i].ID.ToString(),
                        Text = List[i].CompanyName.ToString()
                    });
                }


                return Json(SupplierList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult UpdateSupplier(string Id, string Supplier,string AdvanceAmount,string Remarks)
        {
            try
            {
                BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();

                var List = blPurchaseOrder.UpdateSupplier(Id , Supplier, AdvanceAmount , Remarks);

                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetEmployeeByDepart(string Id)
        {
            try
            {
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

                var List = blEmployee.GetEmployeeListbyDepart(Convert.ToInt32(Id)).Select(a=> new  {Value=a.EmployeeId, Text=a.FirstName +" "+a.LastName }).ToList();
                

                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult MergeOrder(string lst)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                StringBuilder builder = new StringBuilder();
                List<BusinessObject.CommonID> myDeserializedObjList = (List<BusinessObject.CommonID>)Newtonsoft.Json.JsonConvert.DeserializeObject(lst, typeof(List<BusinessObject.CommonID>));
                foreach (var item in myDeserializedObjList)
                {
                    builder.Append(item.Id).Append(",");
                }
                string str = builder.ToString();
                str = str.TrimEnd(',');
                BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
                var result = blPurchaseOrder.MergeOrder(str, CurrentUser.UserID);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetItemByDepart(int Id)
        {
            try
            {
                //BusinessLogic.Module.Item.Items blEmployee = new BusinessLogic.Module.Item.Items();
                BusinessLogic.Module.Item.Items blItem = new BusinessLogic.Module.Item.Items();
                var List = blItem.GetItemListbyDepart(Id).Select(a => new { Value = a.ID, Text = a.ItemName_en + "(" + a.ItemName_ur +")"}).ToList();            
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetSupplierServices(string Name)
        {
            try
            {
                BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
                var List = blSupplier.GetSupplierbyServices(Name).Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetServiceCharges(int? Id)
        {
            var Msg = "";
            BusinessLogic.Module.Settings.ServicesType blServiceType = new BusinessLogic.Module.Settings.ServicesType();
            var Count = blServiceType.GetServicesTypeCharges(Id);
            var ServicesCharges = Count.ServiceCharges;
            //var UnitMeasures = Count.UnitMeasures;
            return Json(ServicesCharges, JsonRequestBehavior.AllowGet);
            //return Json(new { ServicesCharges, Msg = Msg, UnitMeasures }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSupplierEditable(string MergeOrderID)
        {
            try
            {
                BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
                BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
                var _List = blSupplier.GetSupplierbyEditable(MergeOrderID).Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();
                var _Stype = blSupplier.GetSupplierbyEditable(MergeOrderID).Select(a => a.SupplierTypes).FirstOrDefault();
                var _adv = blPurchaseOrder.GetAllGenerateOrderList().Where(x => x.MergeOrderID == MergeOrderID).Select(x => x.AdvPaymentAmount).FirstOrDefault();
                return Json(new {List = _List, SupplierType = _Stype  , AdvAmount =_adv}, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetSectionByDepartments(string Id)
        {
            try
            {
                BusinessLogic.Module.Settings.Section blSection = new BusinessLogic.Module.Settings.Section();
                var List = blSection.GetAllSections().Where(x => x.DepartmentId == Convert.ToInt32(Id)).Select(a => new { Value = a.SectionId, Text = a.Title }).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        //Update Quantity
        public JsonResult UpdateChargesAmount(string OrderNum,string OrderType, string FarePrice, string LaborPrice, string CommissionPrice, string MiscellaneousPrice, string DiscountPrice)
        {
            var Msg = "";
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var Item = blPurchaseOrder.UpdateAmoutCharges(OrderNum, OrderType, FarePrice, LaborPrice, CommissionPrice, MiscellaneousPrice, DiscountPrice);           
            Msg = RHome.POItemUpdateMsg;
            return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAdvancePaymentAndRemarks(string MergeOrderID)
        {
            try
            {
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
                BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
                var response = blPurchaseOrder.GetAllPurchaseOrderMaster().Where(x=> x.MergeOrderID == MergeOrderID).ToList();
                var EmployeeName = blEmployee.GetAllEmployees().Where(x => x.IsDeleted == false && x.EmployeeId == response[0].VerifiedBy).Select(a => a.Name).FirstOrDefault();
                var fresponse = response.Select(p => new {
                    EmployeeName = EmployeeName,
                    AdvPaymentAmount = p.AdvPaymentAmount,
                    Explanation = p.Explanation
                }).FirstOrDefault();
                return Json(fresponse, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }

        }

        [HttpGet]
        public JsonResult RepairOutsideOrderPrintDetail(string RepairReqNo)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                obj = blPurchaseOrder.RepairOrderPrint(RepairReqNo, CurrentUser, Culture);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception Err)
            {
                return Json(Err.Message.ToString(), JsonRequestBehavior.AllowGet);
            }
        }
    }



}
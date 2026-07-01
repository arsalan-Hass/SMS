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
    public class ItemsReceiptAdjustmentController : BaseController
    {
        #region Order Add/Edit/Delete

        [HttpGet]
        public ActionResult AddEdit(int? Id)
        {
            BusinessLogic.Module.Item.Items blItem = new BusinessLogic.Module.Item.Items();
            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Settings.ServicesType blServiceType = new BusinessLogic.Module.Settings.ServicesType();
            BusinessLogic.Module.Settings.Asset blAssetType = new BusinessLogic.Module.Settings.Asset();
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchase = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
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
                ViewBag.ListDeprtmentEmployee = blEmployee.GetAllEmployees().Where(a => a.DepartmentCode == "DPT-0006" || a.EmployeeCode == "EMP-00064").Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                ViewBag.Supplier = blSupplier.GetAllSupplier().Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();
                ViewBag.ListServicesType = blServiceType.GetAllServicesTypes().Select(a => new { Value = a.ServicesId, Text = a.Title }).ToList();
                ViewBag.ListAssetType = blAssetType.GetAllAsset().Select(a => new { Value = a.AssetID, Text = a.AssetName }).ToList();
                if (Session["GetDepartmentID"] != null)
                {
                    ViewBag.Department = blSupplier.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                    ViewBag.ListItems = blItem.GetAllItems().Where(x => x.Status == "Active" && x.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.ID, Text = a.ItemName }).ToList();
                    ViewBag.ListEmployeeIssuer = blEmployee.GetAllEmployees().Where(a => a.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                    ViewBag.ListItemReceiptNo = blPurchase.GetAllPurchaseOrderMaster().Where(x => x.IsAnonymous == true && x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).Select(a => new { Value = a.PurchaseOrderMasterID, Text = a.ItemReceiptNo }).ToList();
                    ViewBag.ListRequestOrderNo = blPurchase.GetAllPurchaseOrderMaster().Where(x => x.MergeOrderID != null && x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).OrderBy(x => x.MergeOrderID).Select(a => new { Value = a.MergeOrderID, Text = a.MergeOrderID }).Distinct().ToList();

                }
                else
                {
                    ViewBag.Department = blSupplier.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                    ViewBag.ListItems = blItem.GetAllItems().Where(x => x.Status == "Active").Select(a => new { Value = a.ID, Text = a.ItemName }).ToList();
                    ViewBag.ListEmployeeIssuer = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                    ViewBag.ListItemReceiptNo = blPurchase.GetAllPurchaseOrderMaster().Where(x => x.IsAnonymous == true).Select(a => new { Value = a.PurchaseOrderMasterID, Text = a.ItemReceiptNo }).ToList();
                    ViewBag.ListRequestOrderNo = blPurchase.GetAllPurchaseOrderMaster().Where(x => x.MergeOrderID != null).OrderBy(x => x.MergeOrderID).Select(a => new { Value = a.MergeOrderID, Text = a.MergeOrderID }).Distinct().ToList();

                }

                //ViewBag.ListItemReceiptNo = blPurchase.GetAllPurchaseOrderMaster().Where(x => x.IsAnonymous == true).Select(a => new { Value = a.PurchaseOrderMasterID, Text = a.ItemReceiptNo }).ToList();
                //ViewBag.ListRequestOrderNo = blPurchase.GetAllPurchaseOrderMaster().Where(x => x.MergeOrderID != null).OrderBy(x => x.MergeOrderID).Select(a => new { Value = a.MergeOrderID, Text = a.MergeOrderID }).Distinct().ToList();
                objPurchase.PurchaseOrderMaster.RequestBy = 0;
                ViewBag.PageType = "Add";
                return View(objPurchase);
            }
            else {
               
                //BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchase = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();

               

                Entity.PurchaseOrderMaster Order = blPurchase.GetMasterOrder(Id);
                //Getting Employee List for Dropdown
                ViewBag.ListEmployee = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                ViewBag.ListDeprtmentEmployee = blEmployee.GetAllEmployees().Where(a => a.DepartmentCode == "DPT-0006").Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                //Getting Items List for Dropdown
                ViewBag.ListItems = blItem.GetAllItems().Select(a => new { Value = a.ID, Text = a.ItemName }).ToList();
                ViewBag.ListServicesType = blServiceType.GetAllServicesTypes().Select(a => new { Value = a.ServicesId, Text = a.Title }).ToList();
                ViewBag.ListAssetType = blAssetType.GetAllAsset().Select(a => new { Value = a.AssetID, Text = a.AssetName }).ToList();
                ViewBag.Supplier = blSupplier.GetAllSupplier().Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();
                ViewBag.Department = blSupplier.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                objPurchase.PurchaseOrderMaster.PurchaseOrderMasterID = Order.PurchaseOrderMasterID;
                objPurchase.PurchaseOrderMaster.RequestNumber = Order.RequestNumber;
                objPurchase.PurchaseOrderMaster.SupplierId = Order.SupplierId;
                objPurchase.PurchaseOrderMaster.RequestBy = Order.RequestBy;
                objPurchase.PurchaseOrderMaster.CreatedDate = Order.CreatedDate.Date;
                objPurchase.PurchaseOrderMaster.DepartmentId = Order.DepartmentId;
                objPurchase.PurchaseOrderMaster.SupplierTypes = Order.SupplierTypes;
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
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var result = blOrder.UpdatePurchaseAdjOrder(objOrder, CurrentUser.UserID);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AdjAddMsg;
            }
            else
            {
                //Msg = RHome.ItemUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);


        }

        //List for OrderDetail
        [HttpGet]
        public JsonResult GetAllPurchaseDetailAdjOrderList(string MergeOrderId)
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = blPurchaseOrder.GetAllPurchaseDetailAdjOrder(MergeOrderId);
            return Json(List, JsonRequestBehavior.AllowGet);
        }
        #endregion
        // Getting Order Count
        public JsonResult GetPurchaseOrderAdjustmentCount()
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var Count = blOrder.GetPurchaseOrderAdjustmentCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetItemRate(int? Id)
        {
            var Msg = "";
            BusinessLogic.Module.Item.Items blItem = new BusinessLogic.Module.Item.Items();
            var Count = blItem.GetItembyId(Id);
            var Rate = Count.Price;
            var UnitMeasures = Count.UnitMeasures;
            //return Json(Rate, JsonRequestBehavior.AllowGet);
            return Json(new { Rate, Msg = Msg, UnitMeasures }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetEmployeeByDepart(int Id)
        {
            try
            {
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

                var List = blEmployee.GetEmployeeListbyDepart(Id).Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName }).ToList();


                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetReceiptAutoFillData(int Id)
        {
            try
            {
                BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchase = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
                var List = blPurchase.GetAllPurchaseOrderMaster().Where(a => a.PurchaseOrderMasterID == Id).ToList();
                var MergeOrderId = blPurchase.GetAllPurchaseOrderMaster().Where(a => a.PurchaseOrderMasterID == Id).Select(a => a.MergeOrderID).FirstOrDefault();
                Session["MergeOrdeId"] = MergeOrderId;
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetPOOrderAutoFillData(string Id)
        {
            try
            {
                BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchase = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
                var List = blPurchase.GetAllPurchaseOrderMaster().Where(a => a.MergeOrderID == Id).ToList();
                Session["MergeOrdeId"] = Id;
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult UpdateOrder(int Id, string Quantity, string Type, string UnitPrice, string UnitId, string OrderId , string OldQuantity)
        {
            var Msg = "";
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var Item = blPurchaseOrder.UpdateAdjustmentOrder(Id, Quantity, Type, UnitPrice, int.Parse(UnitId), OrderId , OldQuantity);
            if (Item == true && Type == "Approve")
                Msg = RHome.POQuantityMSg;
            else
                Msg = RHome.POItemUpdateMsg;
            return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }



    }
      
    
    
}
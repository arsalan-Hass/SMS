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
    public class ItemRequirementOrderController : BaseController
    {
        #region Order Add/Edit/Delete

        public ActionResult ItemRequirementOrderList()
        {
            return View();
        }

        [HttpGet]
        public ActionResult AddEdit()
        {
            BusinessLogic.Module.Item.Items blItem = new BusinessLogic.Module.Item.Items();
            BusinessLogic.Module.Settings.Section blSection = new BusinessLogic.Module.Settings.Section();
            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Settings.ServicesType blServiceType = new BusinessLogic.Module.Settings.ServicesType();
            BusinessLogic.Module.Settings.Asset blAssetType = new BusinessLogic.Module.Settings.Asset();
            BusinessObject.Module.ItemRequirementOrder.ItemItemRequirementOrder objItemReq = new BusinessObject.Module.ItemRequirementOrder.ItemItemRequirementOrder();
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchase = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            objItemReq.RequirementItemMaster = new Entity.RequirementItemOrderMaster();
            objItemReq.RequirementItemDetail = new Entity.RequirementItemOrderDetail();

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
          new SelectListItem {Text=RHome.Currency,Value=RHome.Currency },
          new SelectListItem {Text=RHome.Approval,Value=RHome.Approval},
          new SelectListItem {Text=RHome.Borrowed,Value=RHome.Borrowed},
            };
            ViewBag.ListCurrency = ObjCurrency;

            ViewBag.ListEmployee = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();          
                ViewBag.Supplier = blSupplier.GetAllSupplier().Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();
                ViewBag.ListServicesType = blServiceType.GetAllServicesTypes().Select(a => new { Value = a.ServicesId, Text = a.Title }).ToList();
                ViewBag.ListAssetType = blAssetType.GetAllAsset().Select(a => new { Value = a.AssetID, Text = a.AssetName }).ToList();
                if (Session["GetDepartmentID"] != null)
                {
                    ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                    ViewBag.ListItems = blItem.GetAllItems().Where(x => x.Status == "Active" && x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).Select(a => new { Value = a.ID, Text = a.ItemName }).ToList();
                ViewBag.ListRequestOrderNo = blPurchase.GetAllPurchaseOrderMaster().Where(x => x.IsAnonymous == false && x.IsCompleteIssuance == false && x.MergeOrderID != null && x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).OrderByDescending(x => x.MergeOrderID).Select(a => new { Value = a.MergeOrderID, Text = a.MergeOrderID }).Distinct().OrderByDescending(x => x.Text).ToList();
            }
                else
                {
                    ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                    ViewBag.ListItems = blItem.GetAllItems().Where(x => x.Status == "Active").Select(a => new { Value = a.ID, Text = a.ItemName }).ToList();
                ViewBag.ListRequestOrderNo = blPurchase.GetAllPurchaseOrderMaster().Where(x => x.IsAnonymous == false && x.IsCompleteIssuance == false && x.MergeOrderID != null).OrderByDescending(x => x.MergeOrderID).Select(a => new { Value = a.MergeOrderID, Text = a.MergeOrderID }).Distinct().OrderByDescending(x => x.Text).ToList();
            }
            ViewBag.ListSection = blSection.GetAllSections().Select(a => new { Value = a.SectionId, Text = a.Title }).ToList();
            
            ViewBag.PageType = "Add";
                return View();
                        
        }

        public JsonResult SaveAddEdit(BusinessObject.Module.ItemRequirementOrder.ItemItemRequirementOrder objItemReq, string List)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder blItemRQOrder = new BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder();          
            if (Session["GetDivisionID"] != null)
            {
                //objItemReq.RequirementItemMaster.RQDivisionID = (int)Session["GetDivisionID"];
            }
            var response = blItemRQOrder.UpdateItemRequirementOrder(objItemReq, List, CurrentUser.UserID);
            return Json(response, JsonRequestBehavior.AllowGet);
        }
      
        public JsonResult GetAllRequirementItemDetailList(string MergeOrderId)
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = blPurchaseOrder.GetAllPurchaseDetailAdjOrder(MergeOrderId).Where(x => x.IsDeleted == false);
            Session["PurchaseMasterId"] = null;
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetItemRequirementOrderCount()
        {
            BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder blItemRQOrder = new BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder();
            var Count = blItemRQOrder.GetItemRequirementOrderCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetItemRate(int? Id)
        {
            var Msg = "";
            decimal? Rate = 0;
            BusinessLogic.Module.Item.Items blItem = new BusinessLogic.Module.Item.Items();
            var Count = blItem.GetItembyId(Id);
            if (Count.LastUpdateUnitPrice == null)
            {
                Rate = Count.Price;
            }
            else
            {
                Rate = Count.LastUpdateUnitPrice;
            }
            var UnitMeasures = Count.UnitMeasures;
            var ItemInstock = Count.ItemInStock;
            //return Json(Rate, JsonRequestBehavior.AllowGet);
            return Json(new { Rate, Msg = Msg, UnitMeasures, ItemInstock }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLastItemRQOrderNUm(int? Id , int? RqDepartmentId)
        {
            BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder blItemRQOrder = new BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder();
            var List = blItemRQOrder.GetLastItemRQOrderNumDetail(Id, RqDepartmentId);

            return Json(List, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetEmployeesByDepart(string Id)
        {
            try
            {
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

                var List = blEmployee.GetEmployeeListbyDepart(Convert.ToInt32(Id)).Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName }).ToList();


                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult PrintOrder(string OrderId)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder blItemRQOrder = new BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            obj = blItemRQOrder.ItemsRequirementOrder(OrderId, CurrentUser, Culture);
            
            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteItemRequirementsOrder(int Id)
        {

            BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder blItemRQOrder = new BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder();
            var Item = blItemRQOrder.DeleteItemRequirementOrder(Id);


            return Json(Item, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public JsonResult GetPOOrderAutoFillData(string Id)
        {
            try
            {
                BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchase = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
                var List = blPurchase.GetAllPurchaseOrderMaster().Where(a => a.MergeOrderID == Id && a.IsAnonymous == false).ToList();
                Session["MergeOrdeId"] = Id;
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetEmployeeByDepart(int Id)
        {
            try
            {
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();              
                var List = blEmployee.GetEmployeeListbyDepart(Id).Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName }).ToList();
                //BusinessLogic.Module.Settings.Department blDepartmentnit = new BusinessLogic.Module.Settings.Department();
                //var List = blDepartmentnit.GetAllDepartments().Where(x => x.DepartmentId == Id).Select(a => new { Value = a.DepartmentId, Text = a.ResponseName }).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetSectionByDepartment(string Id)
        {
            try
            {
                BusinessLogic.Module.Settings.Section blSection = new BusinessLogic.Module.Settings.Section();                              
                var List = blSection.GetAllSections().Where(x => x.DepartmentId == Convert.ToInt32(Id)).Select(a => new { Value = a.SectionId, Text = a.Title}).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public JsonResult GetAllRequirementItemMaster(string StartDate, string EndDate)
        {
            BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder blItemRQOrder = new BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder();
            if (Session["GetDepartmentID"] != null)
            {
                var check = blItemRQOrder.GetAllItemRequirementMaster(StartDate, EndDate).Where(x => x.RQDepartmentId == (int)Session["GetDepartmentID"]).OrderByDescending(x => x.RQRequestNumber);
                foreach (var item in check)
                {
                    if (item.RQIssuanceProcess == "Currency")
                    {
                        item.RQIssuanceProcess = RHome.Currency;
                    }
                    else if (item.RQIssuanceProcess == "Approval")
                    {
                        item.RQIssuanceProcess = RHome.Approval;
                    }
                    else if (item.RQIssuanceProcess == "Credit")
                    {
                        item.RQIssuanceProcess = RHome.Borrowed;
                    }
                    if(item.ReqStatus == "Pending")
                    {
                        item.ReqStatus = RHome.POPending;
                    }
                    else if (item.ReqStatus == "Issued")
                    {
                        item.ReqStatus = RHome.Issued;
                    }

                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var check = blItemRQOrder.GetAllItemRequirementMaster(StartDate, EndDate).OrderByDescending(x => x.RQRequestNumber);
                foreach (var item in check)
                {
                    if (item.RQIssuanceProcess == "Currency")
                    {
                        item.RQIssuanceProcess = RHome.Currency;
                    }
                    else if (item.RQIssuanceProcess == "Approval")
                    {
                        item.RQIssuanceProcess = RHome.Approval;
                    }
                    else if (item.RQIssuanceProcess == "Credit")
                    {
                        item.RQIssuanceProcess = RHome.Borrowed;
                    }
                    if (item.ReqStatus == "Pending")
                    {
                        item.ReqStatus = RHome.POPending;
                    }
                    else if (item.ReqStatus == "Issued")
                    {
                        item.ReqStatus = RHome.Issued;
                    }

                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetIssuanceItemByMasterId(int Id)
        {
            BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder blItemRQOrder = new BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder();
            var check = blItemRQOrder.GetAllItemRequirementMasterById(Id);          
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult PrintOrderList(string OrderId)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder blItemRQOrder = new BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            obj = blItemRQOrder.ItemsRequirementOrderList(OrderId, CurrentUser, Culture);

            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
        }

    }



}
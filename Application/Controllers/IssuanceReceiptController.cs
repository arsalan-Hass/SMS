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
    public class IssuanceReceiptController : BaseController
    {
        #region Order Add/Edit/Delete

        [HttpGet]
        public ActionResult AddEdit(int? Id)
        {
            BusinessObject.Module.Settings.IssuanceItem objItem = new BusinessObject.Module.Settings.IssuanceItem();
            BusinessLogic.Module.Settings.IssuanceItem blIssuenceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();
            BusinessLogic.Module.Settings.ItemType blItemType = new BusinessLogic.Module.Settings.ItemType();
            BusinessLogic.Module.Settings.ItemSubType blItemSubType = new BusinessLogic.Module.Settings.ItemSubType();
            BusinessLogic.Module.Settings.Unit blUnit = new BusinessLogic.Module.Settings.Unit();
            BusinessLogic.Module.Settings.Division blDivision = new BusinessLogic.Module.Settings.Division();
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Settings.JobTitle blJobTitle = new BusinessLogic.Module.Settings.JobTitle();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchase = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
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
                ViewBag.ListUnitMeasure = ObjItem;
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
                ViewBag.ListUnitMeasure = ObjItem;
            }

            List<SelectListItem> ObjCurrency = new List<SelectListItem>()
            {
          new SelectListItem {Text=RHome.Currency,Value=RHome.Currency },
          new SelectListItem {Text=RHome.Approval,Value=RHome.Approval},
          new SelectListItem {Text=RHome.Borrowed,Value=RHome.Borrowed},
            };
            ViewBag.ListCurrency = ObjCurrency;


            ViewBag.ListItemType = blItemType.GetAllItemType().Select(a => new { Value = a.ItemTypeId, Text = a.Title }).ToList();
            ViewBag.ListSubItemType = blItemType.GetAllItemSubType().Select(a => new { Value = a.ItemSubTypeId, Text = a.Title }).ToList();
            ViewBag.ListUnit = blUnit.GetAllUnits().Select(a => new { Value = a.UnitId, Text = a.Title }).ToList();
            ViewBag.ListDivision = blDivision.GetAllDivision().Select(a => new { Value = a.DivisionId, Text = a.Title }).ToList();
            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                ViewBag.ListItem = blItems.GetAllItems().Where(x => x.Status == "Active" && x.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.ID, Text = a.ItemName }).ToList();
                ViewBag.ListEmployeeIssuer = blEmployee.GetAllEmployees().Where(a => a.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                ViewBag.ListRequestOrderNo = blPurchase.GetAllPurchaseOrderMaster().Where(x => x.IsAnonymous == false && x.IsCompleteIssuance == false && x.MergeOrderID != null && x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).OrderBy(x => x.MergeOrderID).Select(a => new { Value = a.MergeOrderID, Text = a.MergeOrderID }).Distinct().ToList();
                ViewBag.ListItemReceiptNo = blPurchase.GetAllPurchaseOrderMaster().Where(x => x.IsAnonymous == true && x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).Select(a => new { Value = a.PurchaseOrderMasterID, Text = a.ItemReceiptNo }).ToList();
            }
            else
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                ViewBag.ListItem = blItems.GetAllItems().Where(x => x.Status == "Active").Select(a => new { Value = a.ID, Text = a.ItemName }).ToList();
                ViewBag.ListEmployeeIssuer = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                ViewBag.ListRequestOrderNo = blPurchase.GetAllPurchaseOrderMaster().Where(x => x.IsAnonymous == false && x.IsCompleteIssuance == false && x.MergeOrderID != null).OrderByDescending(x => x.MergeOrderID).Select(a => new { Value = a.MergeOrderID, Text = a.MergeOrderID }).Distinct().ToList();
                ViewBag.ListItemReceiptNo = blPurchase.GetAllPurchaseOrderMaster().Where(x => x.IsAnonymous == true).OrderByDescending(x => x.MergeOrderID).Select(a => new { Value = a.PurchaseOrderMasterID, Text = a.ItemReceiptNo }).ToList();
            }
           
            
            ViewBag.ListDeprtmentEmployee = blEmployee.GetAllEmployees().Where(a => a.DepartmentCode == "DPT-0006" || a.EmployeeCode == "EMP-00064").Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
            ViewBag.ListJobTitle = blJobTitle.GetAllJobTitle().Select(a => new { Value = a.JobTitleId, Text = a.Title }).ToList();
            ViewBag.ListEmployee = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
            //ListEmployee
            // ViewBag.ListEmployeeIssuer = blEmployee.GetAllEmployees().Where(a => a.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
            if (Id == null)
            {

                //ViewBag.ListItem = new List<SelectListItem>();
                ViewBag.Heading = RHome.IssuanceItemTitle;
                return View(objItem);
            }
            else
            {
                var obj = blIssuenceItem.GetIssuanceItembyId(Id);
                var EmpList = blIssuenceItem.GetRefrenceByEmployees((int)obj.EmployeeId);
                var ItemTypes = blItems.GetItembyId(obj.ItemID);
                ViewBag.ListItem = blItems.GetAllItems().Where(x => x.ID == obj.ItemID).Select(a => new { Value = a.ID, Text = a.ItemName }).ToList(); ;
                ViewBag.Page = "Edit";
                ViewBag.Heading = RHome.UpdateDept;
                objItem.Quantity = obj.Quantity;
                objItem.ItemID = obj.ItemID;
                objItem.EmployeeID = obj.IssuedTo;
                objItem.ItemTypeID = ItemTypes.ItemTypeId;
                objItem.ItemSubTypeID = ItemTypes.ItemSubTypeId;
                objItem.UnitID = EmpList.UnitId;
                objItem.DivisionID = EmpList.DivisionId;
                objItem.DepartmentID = EmpList.DepartmentId;
                objItem.JobTitleID = EmpList.JobTitleId;
                objItem.ItemIssuanceID = obj.ItemIssuanceID;
                objItem.IssuedTo = EmpList.EmployeeId;
                objItem.UnitMeasures = obj.UnitMeasures;
                ViewBag.Heading = RHome.IssuanceUpdateTitle;
                return View(objItem);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(BusinessObject.Module.Settings.IssuanceItem objItem, string List, string ReciptNo)
        {
            try
            {
                #region User Status Records
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
                objItem.IssuanceReceiptNo = ReciptNo;
                var MergeOrderId = (Session["MergeOrdeId"].ToString());
                if (Session["GetDivisionID"] != null)
                {
                    objItem.DivisionID = (int)Session["GetDivisionID"];
                }
                var response = blIssuanceItem.IssuanceReceiptItem(objItem, List, CurrentUser.UserID , MergeOrderId);

                #endregion

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }


        }

        //List for OrderDetail
        [HttpGet]
        public JsonResult GetAllPurchaseDetailAdjOrderList(string MergeOrderId)
        {
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var List = blPurchaseOrder.GetAllPurchaseDetailAdjOrder(MergeOrderId).Where(x => x.IsDeleted == false);
            Session["PurchaseMasterId"] = null;
            return Json(List, JsonRequestBehavior.AllowGet);
        }
        #endregion
        // Getting Order Count
        public JsonResult GetIssuanceItemCount()
        {
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            var Count = blIssuanceItem.GetIssuanceItemCount();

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

        public JsonResult GetItemQuantity(int Id)
        {
            //Get List All Departments
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            var Item = blIssuanceItem.GetItemQuantity(Id);

            var stock = Item.ItemInStock;
            var price = Item.Price;
            var UnitMeasures = Item.UnitMeasures;
            return Json(new { stock, price, UnitMeasures }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetIssuanceCollectiveOrderCount()
        {
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            var Count = blIssuanceItem.GetIssuanceCollectiveOrderCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetReceiptAutoFillData(int Id)
        {
            try
            {
                BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchase = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
                var List = blPurchase.GetAllPurchaseOrderMaster().Where(a => a.PurchaseOrderMasterID == Id && a.IsAnonymous == true).ToList();
                var MergeOrderId = blPurchase.GetAllPurchaseOrderMaster().Where(a => a.PurchaseOrderMasterID == Id && a.IsAnonymous == true).Select(a => a.MergeOrderID).FirstOrDefault();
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
                var List = blPurchase.GetAllPurchaseOrderMaster().Where(a => a.MergeOrderID == Id && a.IsAnonymous == false).ToList();
                Session["MergeOrdeId"] = Id;
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult UpdateOrder(int Id, string Quantity, string MergeOrderId)
        {
            var Msg = "";
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            var Item = blIssuanceItem.UpdateApproveQty(Id, Quantity, MergeOrderId);
            if (Item == true)
                Msg = RHome.POQuantityMSg;
            else
                Msg = RHome.POItemUpdateMsg;
            return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeletePurchaseDetailIssuanceItem(int Id , string MOId , string SupplierTypes)
        {

            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            var POMID = blPurchaseOrder.GetAllPurchaseOrderMaster().Where(x => x.MergeOrderID == MOId).Select(a => a.PurchaseOrderMasterID).FirstOrDefault();
            var Item = blPurchaseOrder.DeletePurchaseDetailIssuanceItem(Id, POMID , SupplierTypes);


            return Json(Item, JsonRequestBehavior.AllowGet);
        }

    }
      
    
    
}
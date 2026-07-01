using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class ReportsController : Controller
    {
        // GET: Reports

        #region Items Report

        public ActionResult ItemsReport()
        {
            BusinessObject.Module.ReportFilters.SearchFilter obj = new BusinessObject.Module.ReportFilters.SearchFilter();
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Settings.ItemType blItemType = new BusinessLogic.Module.Settings.ItemType();
            BusinessLogic.Module.Settings.ItemSubType blItemSubType = new BusinessLogic.Module.Settings.ItemSubType();
            List<SelectListItem> ObjItem = new List<SelectListItem>()
            {
          new SelectListItem {Text="Active",Value="Active" },
          new SelectListItem {Text="InActive",Value="InActive"},
            };
            if (Session["Lang"].ToString() == "ur-PK")
            {
                List<SelectListItem> UnitMeasure = new List<SelectListItem>()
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
                ViewBag.UnitMearsures = UnitMeasure;
            }
            else
            {
                List<SelectListItem> UnitMeasure = new List<SelectListItem>()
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
                ViewBag.UnitMearsures = UnitMeasure;
            }
            ViewBag.ListStatus = ObjItem;
            ViewBag.ListItemType = blItemType.GetAllItemTypes().Select(a => new { Value = a.ItemTypeId, Text = a.Title }).ToList();
            ViewBag.ListItemSubType = blItemSubType.GetAllItemSubTypes().Select(a => new { Value = a.ItemSubTypeId, Text = a.Title }).ToList();

            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
            }
            else
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title });
            }

            obj.FilterFor = "ForItems";
            return View(obj);
        }

        [HttpGet]
        public JsonResult GetSubItemType(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Settings.ItemSubType blItemSubType = new BusinessLogic.Module.Settings.ItemSubType();

                var List = blItemSubType.GetAllItemSubTypebyId(Id).Select(a => new { Value = a.ItemSubTypeId, Text = a.Title }).ToList();

                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult ExportItems(BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            string Type = "";
            BusinessLogic.Module.Item.Items blItem = new BusinessLogic.Module.Item.Items();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            string SearchClause = blItem.ItemsFilterClause(objSearch);
            if (SearchClause == "where 1 = 1 ")
                Type = "All";
            else
                Type = "Search";

            obj = blItem.ItemDetailReport(Type, SearchClause, Culture, objSearch);

            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
        }

        #endregion Items Report

        #region Employee Report

        public ActionResult EmployeeReport()
        {
            BusinessObject.Module.ReportFilters.SearchFilter obj = new BusinessObject.Module.ReportFilters.SearchFilter();
            BusinessLogic.Module.Settings.Unit blUnit = new BusinessLogic.Module.Settings.Unit();
            BusinessLogic.Module.Settings.JobTitle blJobTitle = new BusinessLogic.Module.Settings.JobTitle();

            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();

            ViewBag.Unit = blUnit.GetUnit().Select(a => new { Value = a.UnitId, Text = a.Title });
            ViewBag.ListJob = blJobTitle.GetAllJobTitle().Select(a => new { Value = a.JobTitleId, Text = a.Title });
            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
            }
            else
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title });
            }

            obj.FilterFor = "ForEmployee";
            return View(obj);
        }

        [HttpGet]
        public JsonResult GetDivision(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
                var List = blEmployee.GetDivision(Id).Select(a => new { Value = a.DivisionId, Text = a.Title }).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetJob(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                Int32 DivisionID = 0;
                BusinessLogic.Module.Settings.JobTitle blJobTitle = new BusinessLogic.Module.Settings.JobTitle();
                if (Session["GetDivisionID"] != null)
                {
                    DivisionID = (int)Session["GetDivisionID"];
                }
                var List = blJobTitle.GetAllJobTitlebyDepart(Id, DivisionID).Select(a => new { Value = a.JobTitleId, Text = a.Title });
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult ExportEmployee(BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            BusinessLogic.Module.Reports.Filter blFilter = new BusinessLogic.Module.Reports.Filter();
            string Filexls = "";
            var cultur = CultureInfo.CurrentCulture.Name;
            string Type = "";
            string contentType = "";
            int UserDepartmentId = 0;
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            if (Session["GetDepartmentID"] != null)
            {
                UserDepartmentId = (int)Session["GetDepartmentID"];
            }
            string SearchClause = blFilter.EmployeeFilterClause(objSearch, UserDepartmentId);
            if (SearchClause == "where 1 = 1 ")
                Type = "All";
            else
                Type = "Search";

            if (cultur == "ur-PK")
                Filexls = "Employee_Urdu.xls";
            else
                Filexls = "Employee.xls";

            var List = blFilter.GetReportEmployee(Type, SearchClause);

            string filepath = AppDomain.CurrentDomain.BaseDirectory + "/Files/ReportsTemplete/" + Filexls;
            byte[] filedata = blFilter.ExportEmployee(List, CurrentUser, "Files\\ReportsTemplete\\" + Filexls);
            contentType = MimeMapping.GetMimeMapping(filepath);

            return File(filedata, contentType, "EmployeeReport.xls");
        }

        #endregion Employee Report

        #region Issuance Report

        public ActionResult IssuanceReport()
        {
            BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();
            BusinessLogic.Module.User.Users blUsers = new BusinessLogic.Module.User.Users();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ItemsList = blItems.GetAllItems().Where(x => x.Status == "Active" && x.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.ID, Text = a.ItemName });
            }
            else
            {
                ViewBag.ItemsList = blItems.GetAllItems().Where(x => x.Status == "Active").Select(a => new { Value = a.ID, Text = a.ItemName });
            }
            ViewBag.UsersList = blUsers.GetAllUsers().Select(a => new { Value = a.UserID, Text = a.Fullname });
            ViewBag.EmployeeList = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name });
            return View();
        }

        public ActionResult issuanceReceivedItemReport()
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();
            BusinessLogic.Module.User.Users blUsers = new BusinessLogic.Module.User.Users();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

            ViewBag.UsersList = blUsers.GetAllUsers().Select(a => new { Value = a.UserID, Text = a.Fullname });
            ViewBag.EmployeeList = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name });
            List<SelectListItem> ObjCurrency = new List<SelectListItem>()
            {
          new SelectListItem {Text=RHome.Currency,Value=RHome.Currency },
          new SelectListItem {Text=RHome.Approval,Value=RHome.Approval},
          new SelectListItem {Text=RHome.Borrowed,Value=RHome.Borrowed},
            };

            List<SelectListItem> ObjDiscount = new List<SelectListItem>()
            {
          new SelectListItem {Text="Discount ",Value="Discount " },
          new SelectListItem {Text="Non Discount",Value="Non Discount"},
            };
            ViewBag.ListDiscount = ObjDiscount;

            ViewBag.ListCurrency = ObjCurrency.ToList();
            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                ViewBag.ItemsList = blItems.GetAllItems().Where(x => x.Status == "Active" && x.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.ID, Text = a.ItemName });
            }
            else
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title });
                ViewBag.ItemsList = blItems.GetAllItems().Select(a => new { Value = a.ID, Text = a.ItemName });
            }
            return View();
        }

        public ActionResult StockStatusItemReport()
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();

            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                ViewBag.ItemsList = blItems.GetAllItems().Where(x => x.Status == "Active" && x.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.ID, Text = a.ItemName });
            }
            else
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title });
                ViewBag.ItemsList = blItems.GetAllItems().Select(a => new { Value = a.ID, Text = a.ItemName });
            }
            return View();
        }

        public ActionResult HistoricReceiptsReport()
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchase = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                ViewBag.ItemsList = blItems.GetAllItems().Where(x => x.Status == "Active" && x.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.ID, Text = a.ItemName });
            }
            else
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title });
                ViewBag.ItemsList = blItems.GetAllItems().Select(a => new { Value = a.ID, Text = a.ItemName });
            }
            ViewBag.ListRequestOrderNo = blPurchase.GetAllPurchaseOrderMaster().Where(x => x.MergeOrderID != null).OrderBy(x => x.MergeOrderID).Select(a => new { Value = a.MergeOrderID, Text = a.MergeOrderID }).Distinct().ToList();
            return View();
        }

        public ActionResult IssuanceLoanStatusReport()
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();
            BusinessLogic.Module.User.Users blUsers = new BusinessLogic.Module.User.Users();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            List<SelectListItem> ObjCurrency = new List<SelectListItem>()
            {
          new SelectListItem {Text=RHome.OutstandingCredit,Value="1" },
          new SelectListItem {Text=RHome.CompletePaymentLoan,Value="2"},
          new SelectListItem {Text=RHome.BothLoanIssunace,Value="3"},
            };
            ViewBag.ListCurrency = ObjCurrency.ToList();
            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
            }
            else
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title });
            }
            ViewBag.UsersList = blUsers.GetAllUsers().Select(a => new { Value = a.UserID, Text = a.Fullname });
            ViewBag.EmployeeList = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name });
            ViewBag.ListIssuanceReturn = blIssuanceItem.GetAllIssuanceRequestNum().Where(a => a.IsCompletedReturn == false).OrderByDescending(x => x.RequestNumber).Select(a => new { Value = a.RequestNumber, Text = a.RequestNumber }).ToList();
            return View();
        }

        public ActionResult ComprehensiveReportForExpenses()
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();
            BusinessLogic.Module.User.Users blUsers = new BusinessLogic.Module.User.Users();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
            BusinessLogic.Module.Settings.Section blSection = new BusinessLogic.Module.Settings.Section();
            BusinessLogic.Module.Settings.ServicesType blServiceType = new BusinessLogic.Module.Settings.ServicesType();
            BusinessLogic.Module.Settings.Asset blAssetType = new BusinessLogic.Module.Settings.Asset();
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();

            ViewBag.UsersList = blUsers.GetAllUsers().Select(a => new { Value = a.UserID, Text = a.Fullname });
            ViewBag.EmployeeList = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name });
            ViewBag.Supplier = blSupplier.GetAllSupplier().Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();
            ViewBag.ListSection = blSection.GetAllSections().Select(a => new { Value = a.SectionId, Text = a.Title }).ToList();
            ViewBag.ListServicesType = blServiceType.GetAllServicesTypes().Select(a => new { Value = a.ServicesId, Text = a.Title }).ToList();
            ViewBag.ListAssetType = blAssetType.GetAllAsset().Select(a => new { Value = a.AssetID, Text = a.AssetName }).ToList();
            ViewBag.ListItems = blExpenseHeadTypes.GetAllExpenseHeadType().Select(a => new { Value = a.ExpenseHeadID, Text = a.ExpenseHeadTitle }).ToList();

            List<SelectListItem> ObjCurrency = new List<SelectListItem>()
            {
          new SelectListItem {Text=RHome.SupplierServices,Value="1"},
          new SelectListItem {Text=RHome.SupplierGoods,Value="2" },
          new SelectListItem {Text=RHome.Repair,Value="3"},
           new SelectListItem {Text=RHome.ExpenseHeadTittle,Value="4"},
            };
            ViewBag.ListCurrency = ObjCurrency;
            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                ViewBag.ItemsList = blItems.GetAllItems().Where(x => x.Status == "Active" && x.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.ID, Text = a.ItemName });
            }
            else
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title });
                ViewBag.ItemsList = blItems.GetAllItems().Select(a => new { Value = a.ID, Text = a.ItemName });
            }
            return View();
        }

        [HttpPost]
        public ActionResult ExportIssuance(BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            string Type = "";
            int UserDepartmentId = 0;
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            BusinessLogic.Module.Reports.Filter blFilter = new BusinessLogic.Module.Reports.Filter();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            if (Session["GetDepartmentID"] != null)
            {
                UserDepartmentId = (int)Session["GetDepartmentID"];
            }
            string SearchClause = blFilter.IssuanceFilterClause(objSearch, UserDepartmentId);
            if (SearchClause == "where 1 = 1 ")
                Type = "All";
            else
                Type = "Search";
            obj = blIssuanceItem.IssuanceDetailReport(Type, SearchClause, Culture, objSearch);

            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ExportIssuanceReceivedItem(BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            string TotalAmount = "";
            string TotalItemQty = "";
            string TotalItemQtyPO = "";
            string TotalPriceItemWise = "";
            string IssuanceAmountReceived = "";
            string RemainingAmount = "";
            string Type = "";
            var ReportType = "";
            int UserDepartmentId = 0;
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            TotalAmount = RHome.POTotal;//TotalAmount;
            TotalItemQty = RHome.TotalItemQty;
            TotalItemQtyPO = RHome.TotalItemQtyPO;
            TotalPriceItemWise = RHome.TotalPriceItemWise;
            IssuanceAmountReceived = RHome.IssuanceAmountReceived;
            RemainingAmount = RHome.RemainingAmount;
            if (Session["GetDepartmentID"] != null)
            {
                UserDepartmentId = (int)Session["GetDepartmentID"];
            }
            string SearchClause = blPurchaseOrder.IssuanceReceivedItemFilterClause(objSearch, UserDepartmentId);
            if (SearchClause == "where 1 = 1 ")
                Type = "All";
            else
                Type = "Search";

            if (objSearch.IssuranceReceivedReport == 1)
            {
                ReportType = RHome.IssuanceRbtn;
            }
            else if (objSearch.IssuranceReceivedReport == 2)
            {
                ReportType = RHome.Returnrbtn;
            }
            else if (objSearch.IssuranceReceivedReport == 3)
            {
                ReportType = RHome.ReceivedRbtn;
            }
            else if (objSearch.IssuranceReceivedReport == 4)
            {
                ReportType = RHome.IssuanceReturnrbtn;
            }
            else
            {
                ReportType = RHome.BothRbtn;
            }

            obj = blPurchaseOrder.GetReportIssuanceReceivedItem(Type, SearchClause, Culture, RemainingAmount, IssuanceAmountReceived, TotalAmount, TotalItemQty, TotalItemQtyPO, TotalPriceItemWise, ReportType, objSearch);

            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ExportStockStatusItemReports(BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            string TotalAmount = "";
            string TotalItemQty = "";
            string TotalPriceItemWise = "";
            string Type = "";
            int UserDepartmentId = 0;
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            TotalAmount = RHome.TotalAmount;
            TotalItemQty = RHome.TotalItemQty;
            TotalPriceItemWise = RHome.TotalPriceItemWise;
            if (Session["GetDepartmentID"] != null)
            {
                UserDepartmentId = (int)Session["GetDepartmentID"];
            }
            if (objSearch.isCheckedFastMovingItem == true)
            {
                objSearch.IsFastMovingItem = "No";
            }
            else
            {
                objSearch.IsFastMovingItem = "Yes";
            }
            string SearchClause = blPurchaseOrder.StockStatusReportItemFilterClause(objSearch, UserDepartmentId);
            if (SearchClause == "where 1 = 1 ")
                Type = "All";
            else
                Type = "Search";

            obj = blPurchaseOrder.StockStatusReportPrint(Type, SearchClause, Culture, objSearch);

            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ExportHistoricReceiptsReport(BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            string TotalAmount = "";
            string TotalItemQty = "";
            string TotalPriceItemWise = "";
            string Type = "";
            int UserDepartmentId = 0;
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchaseOrder = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            TotalAmount = RHome.TotalAmount;
            TotalItemQty = RHome.TotalItemQty;
            TotalPriceItemWise = RHome.TotalPriceItemWise;
            if (Session["GetDepartmentID"] != null)
            {
                UserDepartmentId = (int)Session["GetDepartmentID"];
            }
            string SearchClause = blPurchaseOrder.HistoricReceiptsFilterClause(objSearch, UserDepartmentId);
            if (SearchClause == "where 1 = 1 ")
                Type = "All";
            else
                Type = "Search";

            obj = blPurchaseOrder.HistoricReceiptsReport(Type, SearchClause, Culture);

            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ExportIssuanceLoanStatus(BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            string TotalAmount = "";
            string TotalIssuanceAmount = "";
            string TotalPriceItemWise = "";
            string Type = "";
            int UserDepartmentId = 0;
            string RemainingAmount = "";
            string GrandTotalReportEnd = "";
            var ReportType = "";
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            TotalAmount = RHome.POTotal;
            TotalIssuanceAmount = RHome.TotalAmount;
            TotalPriceItemWise = RHome.TotalPriceItemWise;
            RemainingAmount = RHome.RemainingAmount;
            GrandTotalReportEnd = RHome.GrandTotalReportEnd;
            if (Session["GetDepartmentID"] != null)
            {
                UserDepartmentId = (int)Session["GetDepartmentID"];
            }
            string SearchClause = blIssuanceItem.IssuanceLoanStatusFilterClause(objSearch, UserDepartmentId);
            string SearchClauseSumm = blIssuanceItem.IssuanceLoanStatusSummaryFilterClause(objSearch, UserDepartmentId);
            if (SearchClause == "where 1 = 1 ")
                Type = "Search";
            else
                Type = "Search";

            if (SearchClauseSumm == "where 1 = 1 ")
                Type = "Search";
            else
                Type = "Search";
            if (objSearch.IssuanceProcess == "1")
            {
                ReportType = RHome.OutstandingCredit;
            }
            else if (objSearch.IssuanceProcess == "2")
            {
                ReportType = RHome.CompletePaymentLoan;
            }
            else
            {
                ReportType = RHome.BothLoanIssunace;
            }

            obj = blIssuanceItem.IssuanceLoanReportPrint(Type, SearchClause, SearchClauseSumm, Culture, TotalAmount, TotalIssuanceAmount, RemainingAmount, GrandTotalReportEnd, ReportType, objSearch);

            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ExportComprehensiveExpenseReport(BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            string TotalAmount = "";
            string TotalItemQty = "";
            string TotalPriceItemWise = "";
            string Type = "";
            int UserDepartmentId = 0;
            BusinessLogic.Module.Settings.ExpenseHeadTypes blExpenseHeadTypes = new BusinessLogic.Module.Settings.ExpenseHeadTypes();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            TotalAmount = RHome.TotalAmount;
            TotalItemQty = RHome.TotalItemQty;
            TotalPriceItemWise = RHome.TotalPriceItemWise;
            if (Session["GetDepartmentID"] != null)
            {
                UserDepartmentId = (int)Session["GetDepartmentID"];
            }
            string SearchClause = blExpenseHeadTypes.ComprehensiveReportFilterClause(objSearch, UserDepartmentId);
            if (SearchClause == "where 1 = 1 ")
                Type = "All";
            else
                Type = "Search";

            obj = blExpenseHeadTypes.ComprehensiveExpenseReportPrint(Type, SearchClause, Culture, objSearch);

            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
        }

        #endregion Issuance Report

        #region Order Report

        public ActionResult PendingApproveOrderReport()
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Reports.Filter blFilter = new BusinessLogic.Module.Reports.Filter();
            BusinessLogic.Module.User.Users blUsers = new BusinessLogic.Module.User.Users();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

            ViewBag.UsersList = blUsers.GetAllUsers().Select(a => new { Value = a.UserID, Text = a.Fullname });
            ViewBag.EmployeeList = blEmployee.GetEmployeeList().Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName });
            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
            }
            else
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title });
            }

            List<SelectListItem> ReportType = new List<SelectListItem>();
            ReportType.Add(new SelectListItem() { Text = "Summery", Value = "1" });
            ReportType.Add(new SelectListItem() { Text = "Detail", Value = "2" });

            BusinessObject.Module.ReportFilters.SearchFilter objSearch = new BusinessObject.Module.ReportFilters.SearchFilter();
            objSearch.OrderStatus = 1;
            ViewBag.ReportType = ReportType;
            ViewBag.ReportTitle = @RHome.PendingPurchaseApproveOrder;
            return View("/Views/Reports/OrderReport.cshtml", objSearch);
        }

        public ActionResult PendingGenerateOrderReport()
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Reports.Filter blFilter = new BusinessLogic.Module.Reports.Filter();
            BusinessLogic.Module.User.Users blUsers = new BusinessLogic.Module.User.Users();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

            ViewBag.UsersList = blUsers.GetAllUsers().Select(a => new { Value = a.UserID, Text = a.Fullname });
            ViewBag.EmployeeList = blEmployee.GetEmployeeList().Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName });
            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
            }
            else
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title });
            }

            List<SelectListItem> ReportType = new List<SelectListItem>();
            ReportType.Add(new SelectListItem() { Text = "Summery", Value = "1" });
            ReportType.Add(new SelectListItem() { Text = "Detail", Value = "2" });

            BusinessObject.Module.ReportFilters.SearchFilter objSearch = new BusinessObject.Module.ReportFilters.SearchFilter();
            objSearch.OrderStatus = 7;
            ViewBag.ReportType = ReportType;
            ViewBag.ReportTitle = @RHome.PendingGenerateOrder;
            return View("/Views/Reports/OrderReport.cshtml", objSearch);
        }

        public ActionResult ReceivedOrderReport()
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Reports.Filter blFilter = new BusinessLogic.Module.Reports.Filter();
            BusinessLogic.Module.User.Users blUsers = new BusinessLogic.Module.User.Users();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

            ViewBag.UsersList = blUsers.GetAllUsers().Select(a => new { Value = a.UserID, Text = a.Fullname });
            ViewBag.EmployeeList = blEmployee.GetEmployeeList().Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName });
            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
            }
            else
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title });
            }

            List<SelectListItem> ReportType = new List<SelectListItem>();
            ReportType.Add(new SelectListItem() { Text = "Summery", Value = "1" });
            ReportType.Add(new SelectListItem() { Text = "Detail", Value = "2" });

            BusinessObject.Module.ReportFilters.SearchFilter objSearch = new BusinessObject.Module.ReportFilters.SearchFilter();
            objSearch.OrderStatus = 4;
            ViewBag.ReportType = ReportType;
            ViewBag.ReportTitle = @RHome.ReceivedOrder;
            return View("/Views/Reports/OrderReport.cshtml", objSearch);
        }

        public ActionResult PendingPayemnteOrderReport()
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Reports.Filter blFilter = new BusinessLogic.Module.Reports.Filter();
            BusinessLogic.Module.User.Users blUsers = new BusinessLogic.Module.User.Users();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

            ViewBag.UsersList = blUsers.GetAllUsers().Select(a => new { Value = a.UserID, Text = a.Fullname });
            ViewBag.EmployeeList = blEmployee.GetEmployeeList().Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName });
            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
            }
            else
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title });
            }

            List<SelectListItem> ReportType = new List<SelectListItem>();
            ReportType.Add(new SelectListItem() { Text = "Summery", Value = "1" });
            ReportType.Add(new SelectListItem() { Text = "Detail", Value = "2" });

            BusinessObject.Module.ReportFilters.SearchFilter objSearch = new BusinessObject.Module.ReportFilters.SearchFilter();
            objSearch.OrderStatus = 5;
            ViewBag.ReportType = ReportType;
            ViewBag.ReportTitle = @RHome.PendingPaymentOrder;
            return View("/Views/Reports/OrderReport.cshtml", objSearch);
        }

        [HttpPost]
        public ActionResult ExportOrders(BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            string Filexls = "";
            var cultur = CultureInfo.CurrentCulture.Name;
            string Type = "";
            int UserDepartmentId = 0;
            string contentType = "";
            var DatailList = new List<Entity.OrderDetailReport_Result>();
            var SummaryList = new List<Entity.OrderSummaryReport_Result>();
            BusinessLogic.Module.Reports.Filter blFilter = new BusinessLogic.Module.Reports.Filter();
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            if (Session["GetDepartmentID"] != null)
            {
                UserDepartmentId = (int)Session["GetDepartmentID"];
            }
            string SearchClause = blFilter.OrdersFilterClause(objSearch, UserDepartmentId);
            string Quantity = blFilter.OrderQuanityClause(objSearch);
            if (SearchClause == "where 1 = 1 ")
                Type = "All";
            else
                Type = "Search";
            if (objSearch.ReportType == 1)
            {
                if (cultur == "ur-PK")
                    Filexls = "OrderSammary_Urdu.xls";
                else
                    Filexls = "OrderSammary.xls";

                SummaryList = blFilter.GetOrderSummaryReport(Type, SearchClause, Quantity);

                string filepath = AppDomain.CurrentDomain.BaseDirectory + "/Files/ReportsTemplete/" + Filexls;
                byte[] filedata = blFilter.ExportOrderSummary(SummaryList, CurrentUser, "Files\\ReportsTemplete\\" + Filexls);
                contentType = MimeMapping.GetMimeMapping(filepath);

                return File(filedata, contentType, "OrderSummaryReport.xls");
            }
            else
            {
                if (cultur == "ur-PK")
                    Filexls = "OrderDetail_Urdu.xls";
                else
                    Filexls = "OrderDetail.xls";

                DatailList = blFilter.GetOrderDetailReport(Type, SearchClause, Quantity);

                string filepath = AppDomain.CurrentDomain.BaseDirectory + "/Files/ReportsTemplete/" + Filexls;
                byte[] filedata = blFilter.ExportOrderDatail(DatailList, CurrentUser, "Files\\ReportsTemplete\\" + Filexls);
                contentType = MimeMapping.GetMimeMapping(filepath);

                return File(filedata, contentType, "OrderDetailReport.xls");
            }
        }

        [HttpGet]
        public JsonResult GetEmployee(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

                var List = blEmployee.GetEmployeeList().Where(x => x.DepartmentId == Id).Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName }).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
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

        #endregion Order Report

        #region Loan Report

        public ActionResult LoanPaymentTransaction()
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.User.Users blUsers = new BusinessLogic.Module.User.Users();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            BusinessLogic.Module.Settings.PaymentLoan blPaymentLoan = new BusinessLogic.Module.Settings.PaymentLoan();

            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
            }
            else
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title });
            }
            ViewBag.UsersList = blUsers.GetAllUsers().Select(a => new { Value = a.UserID, Text = a.Fullname });
            ViewBag.EmployeeList = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name });
            ViewBag.ListIssuanceReturn = blPaymentLoan.GetAllIssuancePayment().Select(a => new { Value = a.RequestNumber, Text = a.RequestNumber }).ToList();
            return View();
        }

        public JsonResult ExportPaymentLoanTransaction(BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            string Type = "";
            int UserDepartmentId = 0;
            BusinessLogic.Module.Settings.PaymentLoan blPaymentLoan = new BusinessLogic.Module.Settings.PaymentLoan();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            if (Session["GetDepartmentID"] != null)
            {
                UserDepartmentId = (int)Session["GetDepartmentID"];
            }
            string SearchClause = blPaymentLoan.PaymentLoanTransactionFilterClause(objSearch, UserDepartmentId);
            if (SearchClause == "where 1 = 1 ")
                Type = "Search";
            else
                Type = "Search";
            obj = blPaymentLoan.PaymentLoanTransactionReportPrint(Type, SearchClause, Culture, objSearch);

            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
        }

        #endregion Loan Report

        #region Supplier
        public ActionResult SupplierReports()
        {
            BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();
            BusinessLogic.Module.User.Users blUsers = new BusinessLogic.Module.User.Users();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            return View();
        }
        public ActionResult SupplierListReport(BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            string Type = "";
            int UserDepartmentId = 0;
            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
            BusinessLogic.Module.Reports.Filter blFilter = new BusinessLogic.Module.Reports.Filter();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            if (Session["GetDepartmentID"] != null)
            {
                UserDepartmentId = (int)Session["GetDepartmentID"];
            }
            string SearchClause = blFilter.SupplierFilterClause(objSearch, UserDepartmentId);
            if (SearchClause == "where 1 = 1 ")
                Type = "All";
            else
                Type = "Search";
            obj = blSupplier.SupplierDetailReport(Type, SearchClause, Culture, objSearch);

            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);

        }
        #endregion

        #region MilkSaleConsumption
        public ActionResult MilkSaleConsumptionMonthlyReport()
        {
            return View();
        }
        public JsonResult ExportMilkSaleConsumptionMonthlyReport(BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            try
            {               
                                             
                BusinessLogic.Module.Settings.MilkSaleConsumption blAccount = new BusinessLogic.Module.Settings.MilkSaleConsumption();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                //string SearchClause = blAccount.ReportAccountTransationFilterClause(objSearch, UserDepartmentId);
                obj = blAccount.MilkSaleConsumptionMonthlyReport(Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult MilkSaleConsumptionMonthlyStaffReport()
        {
            return View();
        }
        public JsonResult ExportMilkSaleConsumptionMonthlyStaffReports(BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            try
            {

                BusinessLogic.Module.Settings.MilkSaleConsumption blAccount = new BusinessLogic.Module.Settings.MilkSaleConsumption();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                //string SearchClause = blAccount.ReportAccountTransationFilterClause(objSearch, UserDepartmentId);
                obj = blAccount.MilkSaleConsumptionStaffMonthlyReport(Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion
    }
}
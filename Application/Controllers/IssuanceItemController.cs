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
    public class IssuanceItemController : Controller
    {
        // GET: IssuanceItem
        public ActionResult IssuanceItemList()
        {
            return View();
        }

        public ActionResult AddEdit(int? id)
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
            var Culture = CultureInfo.CurrentCulture.ToString();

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

            List<SelectListItem> ObjDiscount = new List<SelectListItem>()
            {
          new SelectListItem {Text="10",Value="10" },
          new SelectListItem {Text="20",Value="20"},
          new SelectListItem {Text="30",Value="30"},
          new SelectListItem {Text="40",Value="40" },
            };
            ViewBag.ListDiscount = ObjDiscount;


            ViewBag.ListItemType = blItemType.GetAllItemType().Select(a => new { Value = a.ItemTypeId, Text = a.Title }).ToList();
            ViewBag.ListSubItemType = blItemType.GetAllItemSubType().Select(a => new { Value = a.ItemSubTypeId, Text = a.Title }).ToList();
            ViewBag.ListUnit = blUnit.GetAllUnits().Select(a => new { Value = a.UnitId, Text = a.Title }).ToList();
            ViewBag.ListDivision = blDivision.GetAllDivision().Select(a => new { Value = a.DivisionId, Text = a.Title }).ToList();
            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                if(Culture == "en-US")
                { 
                ViewBag.ListItem = blItems.GetAllItems().Where(x => x.Status == "Active" && x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).Select(a => new { Value = a.ID, Text = a.ItemName_en }).ToList();
                }
                else
                {
                    ViewBag.ListItem = blItems.GetAllItems().Where(x => x.Status == "Active" && x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).Select(a => new { Value = a.ID, Text = a.ItemName_ur }).ToList();
                }
                ViewBag.ListEmployeeIssuer = blEmployee.GetAllEmployees().Where(a => a.DepartmentId == (int)Session["GetDepartmentID"] && a.DepartmentCode == ("DPT-0006")).Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
            }
            else
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                if (Culture == "en-US")
                {
                    ViewBag.ListItem = blItems.GetAllItems().Where(x => x.Status == "Active").Select(a => new { Value = a.ID, Text = a.ItemName_en }).ToList();
                }
                else
                {
                    ViewBag.ListItem = blItems.GetAllItems().Where(x => x.Status == "Active").Select(a => new { Value = a.ID, Text = a.ItemName_ur }).ToList();
                }
                    ViewBag.ListEmployeeIssuer = blEmployee.GetAllEmployees().Where(a => a.DepartmentCode == "DPT-0006").Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
            }
            ViewBag.ListJobTitle = blJobTitle.GetAllJobTitle().Select(a => new { Value = a.JobTitleId, Text = a.Title }).ToList();
            ViewBag.ListEmployee = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
            //ListEmployee
           // ViewBag.ListEmployeeIssuer = blEmployee.GetAllEmployees().Where(a => a.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
            if (id == null)
            {
           
                //ViewBag.ListItem = new List<SelectListItem>();
                ViewBag.Heading = RHome.IssuanceItemTitle;
                return View(objItem);
            }
            else
            {
                var obj = blIssuenceItem.GetIssuanceItembyId(id);
                var EmpList = blIssuenceItem.GetRefrenceByEmployees((int)obj.EmployeeId);
                var ItemTypes = blItems.GetItembyId(obj.ItemID);
                ViewBag.ListItem =blItems.GetAllItems().Where(x=>x.ID == obj.ItemID).Select(a => new { Value = a.ID, Text = a.ItemName }).ToList(); ;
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
        public JsonResult SaveAddEdit(BusinessObject.Module.Settings.IssuanceItem objItem)
        {

            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            if (Session["GetDivisionID"] != null)
            {
                objItem.DivisionID = (int)Session["GetDivisionID"];
            }
            var result = blIssuanceItem.UpdateIssuanceItem(objItem, CurrentUser.UserID);
            Session["IssuanceMaster"] = result;           
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteDepartment(int Id)
        {
            //Delete Department Data
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();

            var result = blDepartment.DeleteDepartment(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        //[HttpGet]
        //public JsonResult GetAllDepartments()
        //{
        //    //Get List All Departments
        //    BusinessLogic.Module.Settings.Department blDepartmentnit = new BusinessLogic.Module.Settings.Department();
        //    var check = blDepartmentnit.GetAllDepartments();
        //    foreach (var item in check)
        //    {
        //        item.CreatedDate = item.CreatedDate.Value.Date;
        //    }
        //    return Json(check, JsonRequestBehavior.AllowGet);
        //}

        //[HttpGet]
        //public JsonResult DepartmentAction(string lst, string type)
        //{
        //    List<BusinessObject.CommonID> myDeserializedObjList = (List<BusinessObject.CommonID>)Newtonsoft.Json.JsonConvert.DeserializeObject(lst, typeof(List<BusinessObject.CommonID>));

        //    try
        //    {
        //        var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
        //        BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();

        //        //Change Status of Department
        //        var response = blDepartment.DepartmentStatusChange(myDeserializedObjList, type, CurrentUser.UserID);

        //        return Json(response, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("false", JsonRequestBehavior.AllowGet);
        //    }
        //}

        //[HttpGet]
        //public JsonResult GetDepartmentCount()
        //{
        //    BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();

        //    //Get Department counter
        //    var Count = blDepartment.GetDepartmentCount();

        //    return Json(Count, JsonRequestBehavior.AllowGet);
        //}

        [HttpGet]
        public JsonResult GetAllIssuanceItem()
        {
            //Get List All Departments
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            var check = blIssuanceItem.GetAllIssuanceItems();
            foreach (var item in check)
            {
                item.IssueDate = item.IssueDate.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllIssuanceItemMaster(string StartDate, string EndDate)
        {
            //Get List All Departments
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
          
            if (Session["GetDepartmentID"] != null)
            {
               var check = blIssuanceItem.GetAllIssuanceItemMasterDetails(StartDate, EndDate).Where(x => x.DepartmentId == (int)Session["GetDepartmentID"]);
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var check = blIssuanceItem.GetAllIssuanceItemMasterDetails(StartDate, EndDate);
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }         
        }

        [HttpGet]
        public JsonResult GetIssuanceItemByMasterId(int Id)
        {
            //Get List All Departments
           
            if (Session["IssuanceMaster"] != null)
                Id = int.Parse(Session["IssuanceMaster"].ToString());

            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            var check = blIssuanceItem.GetIssuanceItemByMasterId(Id);
            Session["IssuanceMaster"] = null;
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetItemQuantity(int Id)
        {
            //Get List All Departments
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            var Item = blIssuanceItem.GetItemQuantity(Id);

            var stock = Item.ItemInStock;
            var price = Item.Price;
            var UnitMeasures = Item.UnitMeasures;
            return Json(new{ stock, price, UnitMeasures }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetItemQuantityRate(int Id)
        {
            //Get List All Departments
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            var Rate = blIssuanceItem.GetItemQuantityRate(Id);
            
            return Json(Rate, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetItemBySubType(int Id)
        {
            try
            {
                //Get DivisionList bind Division dropdown values
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();

                var List = blIssuanceItem.GetItemBySubType(Id);
                List<SelectListItem> ItemList = new List<SelectListItem>();
                for (int i = 0; i < List.Count; i++)
                {
                    ItemList.Add(new SelectListItem
                    {
                        Value = List[i].ID.ToString(),
                        Text = List[i].ItemName_en.ToString() + " " + List[i].ItemName_ur.ToString()
                    });
                }
                return Json(ItemList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public JsonResult GetItemByItemType(int Id)
        {
            try
            {
                //Get DivisionList bind Division dropdown values
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();

                var List = blIssuanceItem.GetItemByItemType(Id);
                List<SelectListItem> ItemList = new List<SelectListItem>();
                for (int i = 0; i < List.Count; i++)
                {
                    ItemList.Add(new SelectListItem
                    {
                        Value = List[i].ID.ToString(),
                        Text = List[i].ItemName_en.ToString() + " " + List[i].ItemName_ur.ToString()
                    });
                }
                return Json(ItemList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetEmployeesById(int Id, string By)
        {
            try
            {
                //Get DivisionList bind Division dropdown values
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();

                var List = blIssuanceItem.GetEmployeeById(Id,By);
                List<SelectListItem> ItemList = new List<SelectListItem>();
                for (int i = 0; i < List.Count; i++)
                {
                    ItemList.Add(new SelectListItem
                    {
                        Value = List[i].EmployeeId.ToString(),
                        Text = List[i].FirstName.ToString() + " " + List[i].LastName.ToString()
                    });
                }
                return Json(ItemList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetIssuanceItemCount()
        {
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            var Count = blIssuanceItem.GetIssuanceItemCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetIssuanceReturnItemCount()
        {
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            var Count = blIssuanceItem.GetIssuanceReturnItemCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult PrintIssuedItem(int IssuedId)
        {

            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            //BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            var obj = blIssuanceItem.GetIssuanceItemsForPrint(IssuedId);
            //BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();
            //string mimeType = "application/pdf";
            //Response.AppendHeader("Content-Disposition", "inline; filename=" + obj.OrderNo +".pdf");
            ////string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            ////string filepath = FolderPath + "OrderPrint/"+obj.OrderNo+".pdf";
            ////var fileStream = new FileStream(filepath,
            ////                       FileMode.Open,
            ////                       FileAccess.Read
            ////                     );
            ////var fsResult = new FileStreamResult(fileStream, "application/pdf");

            return Json(obj, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetEmployeeByDepart(int Id)
        {
            try
            {
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

                //var List = blEmployee.GetEmployeeListbyDepart(Id).Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName }).ToList();
                var List = blEmployee.GetEmployeeListwithoutDepart(Id).Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName }).ToList();

                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult PrintIssuanceItem(int IssuanceId)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            obj = blIssuanceItem.IssuanceItemPrint(IssuanceId, Culture);
            //BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();
            //string mimeType = "application/pdf";
            //Response.AppendHeader("Content-Disposition", "inline; filename=" + obj.OrderNo +".pdf");
            ////string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            ////string filepath = FolderPath + "OrderPrint/"+obj.OrderNo+".pdf";
            ////var fileStream = new FileStream(filepath,
            ////                       FileMode.Open,
            ////                       FileAccess.Read
            ////                     );
            ////var fsResult = new FileStreamResult(fileStream, "application/pdf");
            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult IssuanceReturn()
        {
            BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                ViewBag.ListItem = blItems.GetAllItems().Where(x => x.Status == "Active" && x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).Select(a => new { Value = a.ID, Text = a.ItemName }).ToList();
                ViewBag.ListIssuanceReturn = blIssuanceItem.GetAllIssuanceItemMaster("", "").Where(x=> x.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.RequestNumber, Text = a.RequestNumber }).ToList();
            }
            else
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                ViewBag.ListItem = blItems.GetAllItems().Where(x => x.Status == "Active").Select(a => new { Value = a.ID, Text = a.ItemName }).ToList();
                ViewBag.ListIssuanceReturn = blIssuanceItem.GetAllIssuanceItemMaster("", "").Select(a => new { Value = a.RequestNumber, Text = a.RequestNumber }).ToList();
            }
            ViewBag.ListEmployee = blEmployee.GetAllEmployees().Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
            //ViewBag.ListEmployeeIssuer = blEmployee.GetAllEmployees().Where(a => a.DepartmentId == (int)Session["GetDepartmentID"]).Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
            

            return View();
        }


        [HttpPost]
        public JsonResult SaveIssuanceReturn(BusinessObject.Module.Settings.IssuanceReturn objReturnItem)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            if (Session["GetDivisionID"] != null)
            {
                objReturnItem.DivisionID = (int)Session["GetDivisionID"];
            }
            var result = blIssuanceItem.IssuanceReturnItem(objReturnItem, CurrentUser.UserID);
           
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDepartmentReturnPerson(int Id)
        {
            try
            {

                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
                var List = blIssuanceItem.GetDepartmentReturnPerson(Id);

                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetItemAndDepartment(string IssuanceNumber)
        {
            try
            {
                var Msg = "";
                BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
                BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();
                var List = blIssuanceItem.GetItemAndDepartmentIssuanceWise(IssuanceNumber);
                
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }
    }
}
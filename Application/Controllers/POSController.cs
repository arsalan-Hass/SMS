using REPPortal.Content.Texts;
using REPPortal.Helpers;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class POSController : BaseController
    {
        #region POSManagement

        #region POS

        [AjaxAuthorize]
        public ActionResult POSAddEdit(int? id)
        {
            try
            {
                if (id == null)
                {
                    ViewBag.Heading = RHome.POS;

                    //BusinessObject.Module.POS.POS Item = new BusinessObject.Module.POS.POS();
                    Entity.POSIssuance Item = new Entity.POSIssuance();
                    BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
                    if (Session["GetDepartmentID"] != null)
                    {
                        ViewBag.ListDepartment = blDepartment.GetDepartment().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                    }
                    else
                    {
                        ViewBag.ListDepartment = blDepartment.GetDepartment().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                    }
                    return View(Item);
                }
                else
                {
                    ViewBag.Heading = RHome.POS;
                    BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
                    //BusinessObject.Module.POS.POS Item = new BusinessObject.Module.POS.POS();
                    Entity.POSIssuance Item = new Entity.POSIssuance();
                    BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();

                    if (Session["GetDepartmentID"] != null)
                    {
                        ViewBag.ListDepartment = blDepartment.GetDepartment().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                    }
                    else
                    {
                        ViewBag.ListDepartment = blDepartment.GetDepartment().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                    }

                    Item = blPOS.GetPOSbyID(id);

                    return View(Item);
                }
            }
            catch (Exception ex) { return View("Error"); }
        }

        [AjaxAuthorize]
        public ActionResult POSList()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "POSList")]
        public JsonResult GetAllPOS()
        {
            try
            {
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
                var check = blPOS.GetAllPOS();
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpPost]
        public JsonResult POSAddEdit(Entity.POSIssuance obj)
        {
            try
            {
                int id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();

                var result = blPOS.POSAddEdit(obj, CurrentUser.UserID, out id);
                if (result == 1) // 1 for Add Item; 2 for update item
                {
                    Msg = RHome.AddPOSIssuance;
                }
                else
                {
                    Msg = RHome.UpdatePOSIssuance;
                }
                return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetPOSCount()
        {
            try
            {
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
                var Count = blPOS.GetPOSCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeletePOS(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
                var result = blPOS.DeletePOS(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion POS

        #region POSCardIssuance

        [AjaxAuthorize]
        public ActionResult POSCardIssuanceAddEdit(int? id, string type)
        {
            try
            {
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
                var Culture = CultureInfo.CurrentCulture.ToString();
                if (Culture == "en-US")
                {
                    ViewBag.ListAccountType = blPOS.GetAccountType().Where(x => x.IsActive == true).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_en }).ToList();
                }
                else
                {
                    ViewBag.ListAccountType = blPOS.GetAccountType().Where(x => x.IsActive == true).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_ur }).ToList();
                }
                if (id == null)
                {
                    ViewBag.Heading = RHome.POSCardIssuance;
                    BusinessObject.Module.POS.POSCardIssuance Item = new BusinessObject.Module.POS.POSCardIssuance();
                    Item.POSCardIssuances = new Entity.POSCardIssuance();
                    return View(Item);
                }
                else
                {
                    ViewBag.Heading = RHome.POSCardIssuance;
                    BusinessObject.Module.POS.POSCardIssuance Item = new BusinessObject.Module.POS.POSCardIssuance();
                    Item.POSCardIssuances = blPOS.GetPOSCardIssuancebyID(id);
                    if (Item.POSCardIssuances.Status == "Active")
                    { Item.isChecked = true; }
                    else { Item.isChecked = false; }
                    if (type == "Edit")
                    {
                        ViewBag.Page = "Edit";
                    }
                    return View(Item);
                }
            }
            catch (Exception ex) { return View("Error"); }
        }

        [AjaxAuthorize]
        public ActionResult POSCardIssuanceList()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "POSCardIssuanceList")]
        public JsonResult GetAllPOSCardIssuance()
        {
            try
            {
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
                var check = blPOS.GetAllPOSCardIssuance();
                if (Session["Lang"].ToString() == "ur-PK")
                {
                    foreach (var User in check)
                    {
                        if (User.Status.ToLower().ToString() == "active")
                        {
                            User.Status = RHome.Active;
                        }
                        else
                        {
                            User.Status = RHome.InActive;
                        }
                    }
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpPost]
        public JsonResult POSCardIssuanceAddEdit(BusinessObject.Module.POS.POSCardIssuance obj)
        {
            try
            {
                int Id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();

                var result = blPOS.POSCardIssuanceAddEdit(obj, CurrentUser.UserID, out Id);
                if (result == 1)
                {
                    Msg = RHome.FormAddMsg;
                }
                else if (result == 5)
                {
                    Msg = RHome.MsgPOSCardIssue;
                }
                else
                {
                    Msg = RHome.TryAgainMsg;
                }

                return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetPOSCardIssuanceCount()
        {
            try
            {
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
                var Count = blPOS.GetPOSCardIssuanceCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeletePOSCardIssuance(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
                var result = blPOS.DeletePOSCardIssuance(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetFetchData(string Number, string Type)
        {
            try
            {
                BusinessLogic.Module.POS.POS bl = new BusinessLogic.Module.POS.POS();
                var result = bl.GetFetchData(Number, Type);

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult POSCardIssuancesStatus(string lst, string type)
        {
            List<BusinessObject.CommonID> myDeserializedObjList = (List<BusinessObject.CommonID>)Newtonsoft.Json.JsonConvert.DeserializeObject(lst, typeof(List<BusinessObject.CommonID>));

            try
            {
                #region User Status Records

                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.POS.POS blItems = new BusinessLogic.Module.POS.POS();

                var response = blItems.POSCardIssuanceStatusChange(myDeserializedObjList, type, CurrentUser.UserID);

                #endregion User Status Records

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetJamiaListbyDepart(int Id)
        {
            try
            {
                BusinessLogic.Module.POS.POS blEmployee = new BusinessLogic.Module.POS.POS();

                //var List = blEmployee.GetEmployeeListbyDepart(Id).Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName }).ToList();
                var List = blEmployee.GetJamiaListbyDepart(Id).Select(a => new { Value = a.DropId, Text = a.DropVal }).ToList();

                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult FetchCardNumber(string CardNumber)
        {
            try
            {
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
                var result = blPOS.FetchCardNumber(CardNumber);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion POSCardIssuance

        #region POS Paymnet

        [AjaxAuthorize]
        public ActionResult POSPaymentAddEdit(int? id, string type)
        {
            try
            {
                var Culture = CultureInfo.CurrentCulture.ToString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
                BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();
                if (CurrentUser.UserID == 15297)
                {
                    ViewBag.ListItem = blItems.GetAllItems().Where(x => (x.DepartmentId == 136 || x.DepartmentId == 137) && x.Status == "Active").Select(a => new { Value = a.ID, Text = a.ItemCode +" "+ a.ItemName_ur }).ToList();
                }
                else
                {
                    ViewBag.ListItem = blItems.GetAllItems().Where(x => (x.DepartmentId == 110 || x.DepartmentId == 124 || x.DepartmentId == 125 || x.DepartmentId == 130 || x.DepartmentId == 133 || x.DepartmentId == 136 || x.DepartmentId == 137 || x.DepartmentId == 162) && x.Status == "Active").Select(a => new { Value = a.ID, Text = a.ItemCode + " " + a.ItemName_ur }).ToList();
                }
                    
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
          new SelectListItem {Text="گٹھی",Value="گٹھی"},
          new SelectListItem {Text="گیلن",Value="گیلن"},
          new SelectListItem {Text="کوارٹر",Value="کوارٹر"},
          new SelectListItem {Text="من",Value="من"},
          new SelectListItem {Text="ایکڑ",Value="ایکڑ"}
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
                if (id == null)
                {
                    ViewBag.Heading = RHome.POSPaymentAdd;

                    BusinessObject.Module.POS.POSPayment Item = new BusinessObject.Module.POS.POSPayment();
                    Item.POSPayments = new Entity.POSPayment();
                    BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
                    //if (Culture == "en-US")
                    //{
                    //   // ViewBag.ListShopName = blPOS.GetGeneralLedger().Select(a => new { Value = a.LedgerAccount, Text = a.Gen_Led_Tiltle }).ToList();
                    //}
                    //else
                    //{
                    //   // ViewBag.ListShopName = blPOS.GetGeneralLedger().Select(a => new { Value = a.LedgerAccount, Text = a.Gen_Led_Tiltle }).ToList();
                    //}
                    Item.GLAccount = blPOS.GetGeneralLedger();
                    //Session["UserID"] = CurrentUser.UserID;
                    ViewBag.UserID = CurrentUser.UserID;
                    return View(Item);
                }
                else
                {
                    ViewBag.Heading = RHome.POSPaymentAdd;                   
                    BusinessObject.Module.POS.POSPayment Item = new BusinessObject.Module.POS.POSPayment();
                    Item.POSPayments = new Entity.POSPayment();
                    BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();

                    //if (Culture == "en-US")
                    //{
                    //    ViewBag.ListShopName = blPOS.GetGeneralLedger().Select(a => new { Value = a.LedgerAccount, Text = a.Gen_Led_Tiltle }).ToList();
                    //}
                    //else
                    //{
                    //    ViewBag.ListShopName = blPOS.GetGeneralLedger().Select(a => new { Value = a.LedgerAccount, Text = a.Gen_Led_Tiltle }).ToList();
                    //}

                    Item = blPOS.GetPOSPaymentbyID(id);

                    if (!string.IsNullOrEmpty(Item.PictureSrc))
                    {
                        string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + Item.PictureSrc.Replace("/Files/", "");
                        if (System.IO.File.Exists(path))
                        {
                            byte[] imageByteData = System.IO.File.ReadAllBytes(path);
                            string imageBase64Data = Convert.ToBase64String(imageByteData);
                            string imageDataURL = string.Format("data:image/jpeg;base64,{0}", imageBase64Data);
                            ViewBag.ImageData = imageDataURL;
                            Item.PictureSrc = ViewBag.ImageData;
                        }
                        else
                        {
                            ViewBag.ImageData = "";
                            Item.PictureSrc = ViewBag.ImageData;
                        }

                        //  result.PictureSrc = "";
                    }
                    if (type == "Edit")
                    {
                        ViewBag.Page = "Edit";
                    }
                    if (type == "View")
                    {
                        ViewBag.Page = "View";
                    }
                    ViewBag.UserID = CurrentUser.UserID;
                    Item.GLAccount = blPOS.GetGeneralLedger();
                    ViewBag.MasterId = Item.POSPayments.POSPaymentID;
                    return View(Item);
                }
            }
            catch (Exception ex) { return View("Error"); }
        }

        [AjaxAuthorize]
        public ActionResult POSPaymentList()
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            ViewBag.UserID = CurrentUser.UserID;
            return View();
        }

        [AjaxAuthorize(actionName: "POSPaymentList")]
        public JsonResult GetAllPOSPayment()
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
                if (CurrentUser.UserLoginID == "ummulkitab" || CurrentUser.UserLoginID == "FAdmUser1")
                {                   
                    var check = blPOS.GetAllPOSPayment().Where(x => x.CreatedBy == 14287 || x.CreatedBy == 14293).ToList();
                    return Json(check, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var check = blPOS.GetAllPOSPayment();
                    return Json(check, JsonRequestBehavior.AllowGet);
                }
                
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpPost]
        public JsonResult POSPaymentAddEdit(BusinessObject.Module.POS.POSPayment obj, string POSDetailList)
        {
            try
            {
                int id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
                var Culture = CultureInfo.CurrentCulture.ToString();
                var result = blPOS.POSPaymentAddEdit(obj , POSDetailList, CurrentUser.UserID, out id);

                if (result >= 0 && result != -5 && result != -6)
                {
                    BusinessObject.OrderReceipt obj2 = new BusinessObject.OrderReceipt();
                    obj2 = blPOS.POSPaymentPrint(result, Culture);
                    return Json(obj2.OrderNo, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    if (result == -5) // 1 for Add Item; 2 for update item
                    {
                        Msg = RHome.MsgBalance;
                    }
                    else if (result == -6)
                    {
                        Msg = RHome.MsgAccountExits;
                    }
                    else
                    {
                        Msg = RHome.TryAgainMsg;
                    }
                    return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetPOSPaymentCount()
        {
            try
            {
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
                var Count = blPOS.GetPOSPaymentCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetFetchByCardNumber(string CardNumber)

        {
            try
            {
                BusinessLogic.Module.POS.POS blObj = new BusinessLogic.Module.POS.POS();
                var result = blObj.GetFetchByCardNumber(CardNumber);
                if (!string.IsNullOrEmpty(result.PictureSrc))
                {
                    string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + result.PictureSrc.Replace("/Files/", "");
                    if (System.IO.File.Exists(path))
                    {
                        byte[] imageByteData = System.IO.File.ReadAllBytes(path);
                        string imageBase64Data = Convert.ToBase64String(imageByteData);
                        string imageDataURL = string.Format("data:image/jpeg;base64,{0}", imageBase64Data);
                        ViewBag.ImageData = imageDataURL;
                        result.PictureSrc = ViewBag.ImageData;
                    }
                    else
                    {
                        ViewBag.ImageData = "";
                        result.PictureSrc = ViewBag.ImageData;
                    }
                }
                if (!string.IsNullOrEmpty(result.SignatureSrc))
                {
                    string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages\\" + result.SignatureSrc.Replace("/Files/", "");
                    if (System.IO.File.Exists(path))
                    {
                        byte[] imageByteData = System.IO.File.ReadAllBytes(path);
                        string imageBase64Data = Convert.ToBase64String(imageByteData);
                        string imageDataURL = string.Format("data:image/jpeg;base64,{0}", imageBase64Data);
                        ViewBag.SignatureData = imageDataURL;
                        result.SignatureSrc = ViewBag.SignatureData;
                    }
                    else
                    {
                        ViewBag.ImageSignatureDataData = "";
                        result.SignatureSrc = ViewBag.SignatureData;
                    }

                    //  result.PictureSrc = "";
                }

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult POSPaymentPrint(int SpecimenSignatureID)
        {
            try
            {
                string Type = "Search";
                int UserDepartmentId = 0;
                BusinessLogic.Module.POS.POS blObj = new BusinessLogic.Module.POS.POS();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                obj = blObj.POSPaymentPrint(SpecimenSignatureID, Culture);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetItemQuantity(string ItemBarCode)
        {
            //Get List All Departments
            BusinessLogic.Module.Settings.IssuanceItem blIssuanceItem = new BusinessLogic.Module.Settings.IssuanceItem();
            var Item = blIssuanceItem.GetAllItemDetail(ItemBarCode);
            if (Item != null)
            {
                var stock = Item.ItemInStock;
                var price = Item.Price;
                var UnitMeasures = Item.UnitMeasures;
                var ItemName = Item.ItemName_ur;
                var ItemIDS = Item.ID;
                return Json(new { stock, price, UnitMeasures, ItemName , ItemIDS }, JsonRequestBehavior.AllowGet);
            }
            else
            {

                return Json("false", JsonRequestBehavior.AllowGet);
            }

           
        }

        [HttpGet]
        public JsonResult GetIssuanceItemByMasterId(int Id)
        {
            //Get List All Departments

            if (Session["IssuanceMaster"] != null)
                Id = int.Parse(Session["IssuanceMaster"].ToString());

            BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
            var check = blPOS.GetAllPOSPaymentByMasterId(Id);
            Session["IssuanceMaster"] = null;
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeletePOSPayments(int Id ,string CradNumber, string GLAccNo)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
                var result = blPOS.DeletePOSPayment(Id, CradNumber, GLAccNo, CurrentUser.UserID);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }


        #endregion POS Paymnet

        #region POS Card Activation

        [AjaxAuthorize]
        public ActionResult POSCardActivationAddEdit(int? id)
        {
            try
            {
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
                var Culture = CultureInfo.CurrentCulture.ToString();
                if (Culture == "en-US")
                {
                    ViewBag.ListAccountType = blPOS.GetAccountType().Where(x => x.IsActive == true).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_en }).ToList();
                }
                else
                {
                    ViewBag.ListAccountType = blPOS.GetAccountType().Where(x => x.IsActive == true).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_ur }).ToList();
                }
                if (id == null)
                {
                    ViewBag.Heading = RHome.POSCardActivate;
                    BusinessObject.Module.POS.POSCardActivation Item = new BusinessObject.Module.POS.POSCardActivation();
                    Item.POSCardActivations = new Entity.POSCardActivation();
                    return View(Item);
                }
                else
                {
                    ViewBag.Heading = RHome.POSCardActivate;
                    BusinessObject.Module.POS.POSCardActivation Item = new BusinessObject.Module.POS.POSCardActivation();
                    Item.POSCardActivations = blPOS.GetPOSCardActivationbyID(id);
                    if (Item.POSCardActivations.POSCardStatus == "Active") { Item.isChecked = true; } else { Item.isChecked = false; }
                    return View(Item);
                }
            }
            catch (Exception ex) { return View("Error"); }
        }

        [HttpPost]
        public JsonResult POSCardActivationAddEdit(BusinessObject.Module.POS.POSCardActivation obj)
        {
            try
            {
                int Id;
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();

                var result = blPOS.POSCardActivationAddEdit(obj, CurrentUser.UserID, out Id);
                if (result == 1)
                {
                    Msg = RHome.FormAddMsg;
                }
                else if (result == 5)
                {
                    Msg = RHome.MsgPOSCardIssue;
                }
                else
                {
                    Msg = RHome.TryAgainMsg;
                }

                return Json(new { result, Msg = Msg, Id }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetPOSCardActivationCount()
        {
            try
            {
                BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
                var Count = blPOS.GetPOSCardActivationCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion POS Card Activation

        #endregion POSManagement
    }
}
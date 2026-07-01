using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class ItemController : BaseController
    {
        // GET: Item
        public ActionResult ItemList()
        {
           // GetAllItems();
            return View();
        }

        public ActionResult AddEdit(int? id)
        {
            ViewBag.UrlItemId = id;
            BusinessLogic.Module.Settings.Project blProject = new BusinessLogic.Module.Settings.Project();
            BusinessLogic.Module.Settings.ItemType blItemType = new BusinessLogic.Module.Settings.ItemType();
            BusinessLogic.Module.Settings.ItemSubType blItemSubType = new BusinessLogic.Module.Settings.ItemSubType();
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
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
            List<SelectListItem> ObjStoreLocation = new List<SelectListItem>()
            {
              new SelectListItem {Text=RHome.ItemLocationRoom,Value="1" },
              new SelectListItem {Text=RHome.ItemLocationLine,Value="2"},
               new SelectListItem {Text=RHome.ItemLocationRack,Value="3"},
            };
            ViewBag.ListStoreLocation = ObjStoreLocation;

            if (id == null)
            {
                ViewBag.Heading = RHome.AddItem;

                //ViewBag.ListItemType = blItemType.GetAllItemTypes().Select(a => new { Value = a.ItemTypeId, Text = a.Title }).ToList();
                //ViewBag.ListItemSubType = new List<SelectListItem>();
                if (Session["GetDepartmentID"] != null)
                {
                    ViewBag.ListDepartment = blDepartment.GetDepartment().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                }
                else
                {
                    ViewBag.ListDepartment = blDepartment.GetDepartment().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                }
                ViewBag.ListProject = blProject.GetAllProjects().Select(a => new { Value = a.ProjectId, Text = a.Title }).ToList();
                Entity.Item _item = new Entity.Item();
                _item.ID = 0;
                return View(_item);
            }
            else
            {
                ViewBag.Heading = RHome.UpdateItem;
                BusinessLogic.Module.Item.Items blItem = new BusinessLogic.Module.Item.Items();
                var Item = blItem.GetItembyId(id);
                ViewBag.ListProject = blProject.GetAllProjects().Select(a => new { Value = a.ProjectId, Text = a.Title }).ToList();

                //ViewBag.ListItemType = blItemType.GetAllItemTypeById(Item.ItemTypeId).Select(a => new { Value = a.ItemTypeId, Text = a.Title }).ToList();
                //ViewBag.ListItemType = blItemType.GetAllItemTypes().Select(a => new { Value = a.ItemTypeId, Text = a.Title }).ToList();
                //ViewBag.ListItemSubType = blItemSubType.GetAllItemSubTypebyId(Item.ItemTypeId).Select(a => new { Value = a.ItemSubTypeId, Text = a.Title }).ToList();
                if (Session["GetDepartmentID"] != null)
                {
                    ViewBag.ListDepartment = blDepartment.GetDepartment().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                }
                else
                {
                    ViewBag.ListDepartment = blDepartment.GetDepartment().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                }

                ViewBag.Page = "Edit";
                return View(Item);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(BusinessObject.Module.Items.Item objItem)
        {
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Item.Items blItem = new BusinessLogic.Module.Item.Items();
            if(Session["GetDivisionID"] !=null)
            {
                objItem.DivisionID = (int)Session["GetDivisionID"];
            }
            var result = blItem.UpdateItem(objItem, CurrentUser.UserID);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.ItemAddMsg;
            }
            else
            {
                Msg = RHome.ItemUpdateMsg;
            }
            return Json(new { result , Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteItem(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Item.Items blItem = new BusinessLogic.Module.Item.Items();

            var result = blItem.DeleteItem(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllItems()
        {
            BusinessLogic.Module.Item.Items blItem = new BusinessLogic.Module.Item.Items();
            if (Session["GetDepartmentID"] != null)
            {                
                var check = blItem.GetAllItems().Where(x => x.Status == "Active").ToList();
                foreach (var item in check)
                {
                    item.ItemName = item.ItemName_en;
                    item.CreatedDate = item.CreatedDate.Value.Date;                   
                }
                if (Session["Lang"].ToString() == "ur-PK")
                {
                    foreach (var User in check)
                    {
                        User.ItemName = User.ItemName_ur;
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
                return new JsonResult()
                {
                    Data = check,
                    MaxJsonLength = Int32.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
                //return Json(check, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var check = blItem.GetAllItems().Where(x => x.Status == "Active").ToList(); ;
                foreach (var item in check)
                {
                    item.ItemName = item.ItemName_en;
                    item.CreatedDate = item.CreatedDate.Value.Date;
                }
                if (Session["Lang"].ToString() == "ur-PK")
                {
                    foreach (var User in check)
                    {
                        User.ItemName = User.ItemName_ur;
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
                return new JsonResult()
                {
                    Data = check,
                    MaxJsonLength = Int32.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
                // return Json(check, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult ItemsStatus(string lst, string type)
        {
            List<BusinessObject.CommonID> myDeserializedObjList = (List<BusinessObject.CommonID>)Newtonsoft.Json.JsonConvert.DeserializeObject(lst, typeof(List<BusinessObject.CommonID>));

            try
            {
                #region User Status Records
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();

                var response = blItems.ItemStatusChange(myDeserializedObjList, type, CurrentUser.UserID);

                #endregion

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetItemCount()
        {
            BusinessLogic.Module.Item.Items blItems = new BusinessLogic.Module.Item.Items();
            var Count = blItems.GetItemCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSubItemType(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Settings.ItemSubType blItemSubType = new BusinessLogic.Module.Settings.ItemSubType();
                var List = blItemSubType.GetAllItemSubTypebyId(Id).Select(a=> new {Value=a.ItemSubTypeId, Text= a.Title });               
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetItemType(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Settings.ItemType blItemSubType = new BusinessLogic.Module.Settings.ItemType();
                var List = blItemSubType.GetAllItemTypeByDeptID(Id).Select(a => new { Value = a.ItemTypeId, Text = a.Title });
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult SaveItemImportDocument(HttpPostedFileBase PathItem)
        {
            try
            {
                var Culture = CultureInfo.CurrentCulture.ToString();
                Entity.InventoryManagementEntities context = new Entity.InventoryManagementEntities();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                DataSet ds = new DataSet();
                if (PathItem.ContentLength > 0)
                {
                    var Dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                    string fileExtension = System.IO.Path.GetExtension(PathItem.FileName);
                    if (fileExtension == ".xls" || fileExtension == ".xlsx")
                    {
                        string filename = DateTime.Now.ToString("ddMMyyyHmmss") + PathItem.FileName;
                        string fileLocation = Dir + filename;
                        if (System.IO.File.Exists(fileLocation))
                        {
                            System.IO.File.Delete(fileLocation);
                        }
                        PathItem.SaveAs(fileLocation);
                        string excelConnectionString = string.Empty;
                        excelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
                        fileLocation + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                        //connection String for xls file format.
                        if (fileExtension == ".xls")
                        {
                            excelConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" +
                            fileLocation + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                        }
                        //connection String for xlsx file format.
                        else if (fileExtension == ".xlsx")
                        {
                            excelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
                            fileLocation + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                        }
                        OleDbConnection excelConnection = new OleDbConnection(excelConnectionString);
                        excelConnection.Open();
                        DataTable dt = new DataTable();

                        dt = excelConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                        if (dt == null)
                        {
                            return null;
                        }
                        String[] excelSheets = new String[dt.Rows.Count];
                        int t = 0;
                        //excel data saves in temp file here.
                        foreach (DataRow row in dt.Rows)
                        {
                            excelSheets[t] = row["TABLE_NAME"].ToString();
                            t++;
                        }
                        OleDbConnection excelConnection1 = new OleDbConnection(excelConnectionString);

                        string query = string.Format("Select * from [{0}]", excelSheets[0]);

                        using (OleDbDataAdapter dataAdapter = new OleDbDataAdapter(query, excelConnection1))
                        {
                            dataAdapter.Fill(ds);
                        }
                        int ProjectID = 0;
                        int ItemSubTypeID = 0;
                        int ItemTypeID = 0;
                        int DepartmentID = 0;
                        if (Culture == "en-US")
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                var ItemCode = ds.Tables[0].Rows[i][2].ToString();
                                var ProjectName = ds.Tables[0].Rows[i][6].ToString();
                                var ItemSubTypeName = ds.Tables[0].Rows[i][7].ToString();
                                var ItemTypeName = ds.Tables[0].Rows[i][8].ToString();
                                var DepartmentName = ds.Tables[0].Rows[i][11].ToString();

                                var ProjectList = context.Projects.Where(x => x.Title == ProjectName).FirstOrDefault();
                                if (ProjectList != null)
                                {
                                    ProjectID = ProjectList.ProjectId;
                                }
                                else
                                {
                                    return Json(new { resultID = 2, Msg = "Project Name Does Not Exist" }, JsonRequestBehavior.AllowGet);
                                }
                                var DepartmentList = context.Departments.Where(x => x.Title == DepartmentName).FirstOrDefault();
                                if (DepartmentList != null)
                                {
                                    DepartmentID = DepartmentList.DepartmentId;
                                }
                                else
                                {
                                    return Json(new { resultID = 2, Msg = "Department Name Does Not Exist" }, JsonRequestBehavior.AllowGet);
                                }

                                var ItemList = context.Items.Where(x => x.ItemCode == ItemCode && x.IsDeleted == false).FirstOrDefault();
                                if (ItemList == null)
                                {
                                    Entity.Item Item = new Entity.Item();
                                    Item.ItemName_en = ds.Tables[0].Rows[i][0].ToString();
                                    Item.ItemName_ur = ds.Tables[0].Rows[i][1].ToString();
                                    Item.ItemCode = ds.Tables[0].Rows[i][2].ToString();
                                    Item.Price = Convert.ToDecimal(ds.Tables[0].Rows[i][3]);
                                    Item.UnitMeasures = ds.Tables[0].Rows[i][4].ToString();
                                    Item.UnitQuantity = Convert.ToInt32(ds.Tables[0].Rows[i][5]);
                                    Item.ProjectID = ProjectID;
                                    Item.ItemSubTypeId = ItemSubTypeID;
                                    Item.ItemTypeId = ItemTypeID;
                                    Item.CreatedDate = DateTime.Now;
                                    Item.CreatedBy = CurrentUser.UserID;
                                    Item.IsDeleted = false;
                                    Item.Status = ds.Tables[0].Rows[i][9].ToString();
                                    Item.ItemInStock = ds.Tables[0].Rows[i][10].ToString() == null ? 0 : Convert.ToInt32(ds.Tables[0].Rows[i][10]);
                                    Item.DepartmentID = DepartmentID;
                                    Item.ItemInStoreType = ds.Tables[0].Rows[i][12].ToString();
                                    Item.LocationInStoreId = Convert.ToInt32(ds.Tables[0].Rows[i][13].ToString());
                                    Item.LocationInStoreDetail = ds.Tables[0].Rows[i][14].ToString();

                                    context.Items.Add(Item);
                                    context.SaveChanges();
                                    //return 1;
                                }
                                else
                                {
                                    //var objitem = context.Items.Where(x => x.ID == item_.ID).FirstOrDefault();
                                    ItemList.ItemName_en = ds.Tables[0].Rows[i][0].ToString();
                                    ItemList.ItemName_ur = ds.Tables[0].Rows[i][1].ToString();
                                    ItemList.ItemCode = ds.Tables[0].Rows[i][2].ToString();
                                    ItemList.Price = Convert.ToDecimal(ds.Tables[0].Rows[i][3]);
                                    ItemList.UnitMeasures = ds.Tables[0].Rows[i][4].ToString();
                                    ItemList.UnitQuantity = ds.Tables[0].Rows[i][5].ToString() == string.Empty ? 0 : Convert.ToInt32(ds.Tables[0].Rows[i][5]);
                                    ItemList.ProjectID = ProjectID;
                                    ItemList.ItemSubTypeId = ItemSubTypeID;
                                    ItemList.ItemTypeId = ItemTypeID;
                                    ItemList.ModifiedDate = DateTime.Now;
                                    ItemList.ModifiedBy = CurrentUser.UserID;
                                    ItemList.Status = ds.Tables[0].Rows[i][9].ToString();
                                    ItemList.ItemInStock = ds.Tables[0].Rows[i][10].ToString() == null ? 0 : Convert.ToInt32(ds.Tables[0].Rows[i][10]);
                                    ItemList.DepartmentID = DepartmentID;
                                    ItemList.ItemInStoreType = ds.Tables[0].Rows[i][12].ToString();
                                    ItemList.LocationInStoreId = Convert.ToInt32(ds.Tables[0].Rows[i][13].ToString());
                                    ItemList.LocationInStoreDetail = ds.Tables[0].Rows[i][14].ToString();
                                    context.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                var ItemCode = ds.Tables[0].Rows[i][12].ToString();
                                var ProjectName = ds.Tables[0].Rows[i][8].ToString();
                                var ItemSubTypeName = ds.Tables[0].Rows[i][7].ToString();
                                var ItemTypeName = ds.Tables[0].Rows[i][6].ToString();
                                var DepartmentName = ds.Tables[0].Rows[i][3].ToString();

                                var ProjectList = context.Projects.Where(x => x.Title == ProjectName).FirstOrDefault();
                                if (ProjectList != null)
                                {
                                    ProjectID = ProjectList.ProjectId;
                                }
                                else
                                {
                                    return Json(new { resultID = 2, Msg = "Project Name Does Not Exist" }, JsonRequestBehavior.AllowGet);
                                }                           
                                var DepartmentList = context.Departments.Where(x => x.Title == DepartmentName).FirstOrDefault();
                                if (DepartmentList != null)
                                {
                                    DepartmentID = DepartmentList.DepartmentId;
                                }
                                else
                                {
                                    return Json(new { resultID = 2, Msg = "Department Name Does Not Exist" }, JsonRequestBehavior.AllowGet);
                                }

                                var ItemList = context.Items.Where(x => x.ItemCode == ItemCode).FirstOrDefault();
                                if (ItemList == null)
                                {
                                    Entity.Item Item = new Entity.Item();
                                    Item.ItemName_en = ds.Tables[0].Rows[i][14].ToString();
                                    Item.ItemName_ur = ds.Tables[0].Rows[i][13].ToString();
                                    Item.ItemCode = ds.Tables[0].Rows[i][12].ToString();
                                    Item.Price = Convert.ToDecimal(ds.Tables[0].Rows[i][11]);
                                    Item.UnitMeasures = ds.Tables[0].Rows[i][10].ToString();
                                    Item.UnitQuantity = ds.Tables[0].Rows[i][9].ToString() == string.Empty ? 0 :  Convert.ToInt32(ds.Tables[0].Rows[i][6]);
                                    Item.ProjectID = ProjectID;
                                    Item.ItemSubTypeId = ItemSubTypeID;
                                    Item.ItemTypeId = ItemTypeID;
                                    Item.CreatedDate = DateTime.Now;
                                    Item.CreatedBy = CurrentUser.UserID;
                                    Item.IsDeleted = false;
                                    Item.Status = ds.Tables[0].Rows[i][5].ToString();
                                    Item.ItemInStock = ds.Tables[0].Rows[i][4].ToString() == string.Empty ? 0 : Convert.ToInt32(ds.Tables[0].Rows[i][1]);
                                    Item.DepartmentID = DepartmentID;
                                    Item.ItemInStoreType = ds.Tables[0].Rows[i][2].ToString();
                                    Item.LocationInStoreId = Convert.ToInt32(ds.Tables[0].Rows[i][1].ToString());
                                    Item.LocationInStoreDetail = ds.Tables[0].Rows[i][0].ToString();
                                    context.Items.Add(Item);
                                    context.SaveChanges();
                                    //return 1;
                                }
                                else
                                {
                                    //var objitem = context.Items.Where(x => x.ID == item_.ID).FirstOrDefault();
                                    ItemList.ItemName_en = ds.Tables[0].Rows[i][14].ToString();
                                    ItemList.ItemName_ur = ds.Tables[0].Rows[i][13].ToString();
                                    ItemList.ItemCode = ds.Tables[0].Rows[i][12].ToString();
                                    ItemList.Price = Convert.ToDecimal(ds.Tables[0].Rows[i][11]);
                                    ItemList.UnitMeasures = ds.Tables[0].Rows[i][10].ToString();
                                    ItemList.UnitQuantity = ds.Tables[0].Rows[i][9].ToString() == string.Empty ? 0 : Convert.ToInt32(ds.Tables[0].Rows[i][6]);
                                    ItemList.ProjectID = ProjectID;
                                    ItemList.ItemSubTypeId = ItemSubTypeID;
                                    ItemList.ItemTypeId = ItemTypeID;
                                    ItemList.CreatedDate = DateTime.Now;
                                    ItemList.CreatedBy = CurrentUser.UserID;
                                    ItemList.IsDeleted = false;
                                    ItemList.Status = ds.Tables[0].Rows[i][5].ToString();
                                    ItemList.ItemInStock = ds.Tables[0].Rows[i][4].ToString() == string.Empty ? 0 : Convert.ToInt32(ds.Tables[0].Rows[i][1]);
                                    ItemList.DepartmentID = DepartmentID;
                                    ItemList.ItemInStoreType = ds.Tables[0].Rows[i][2].ToString();
                                    ItemList.LocationInStoreId = Convert.ToInt32(ds.Tables[0].Rows[i][1].ToString());
                                    ItemList.LocationInStoreDetail = ds.Tables[0].Rows[i][0].ToString();
                                    context.SaveChanges();
                                }
                            }
                        }
                    }
                }

                return Json(new { resultID = 1, Msg = "Successfully Items Import " }, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ImportTemplate()
        {
            BusinessLogic.Module.Item.Items Blobject = new BusinessLogic.Module.Item.Items();
            var Culture = CultureInfo.CurrentCulture.ToString();
            string filepath = "";
            string contentType = "";
            byte[] filedata = null;
            if (Culture == "en-US")
            {
                filedata = Blobject.ItemImportTemplateDownload(Culture);
                filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/ItemImportTemplate.xls";
                contentType = MimeMapping.GetMimeMapping(filepath);
            }
            else
            {
                filedata = Blobject.ItemImportTemplateDownload(Culture);
                filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/ItemImportTemplateUrdu.xls";
                contentType = MimeMapping.GetMimeMapping(filepath);
            }

            return File(filedata, contentType);
        }

        public ActionResult ItemDocExport()
        {
            try
            {
                var Culture = CultureInfo.CurrentCulture.ToString();
                BusinessLogic.Module.Item.Items Blobject = new BusinessLogic.Module.Item.Items();
                string filepath = "";
                string contentType = "";
                byte[] filedata = null;
                if (Culture == "en-US")
                {
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/ItemImportTemplate.xls";
                    filedata = Blobject.Export("Templates\\ItemImportTemplate.xls", Culture);
                    contentType = MimeMapping.GetMimeMapping(filepath);
                }               
                else
                {
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/ItemImportTemplateUrdu.xls";
                    filedata = Blobject.Export("Templates\\ItemImportTemplateUrdu.xls", Culture);
                    contentType = MimeMapping.GetMimeMapping(filepath);
                }

                var cd = new System.Net.Mime.ContentDisposition
                {
                    FileName = "Export.xls",
                    Inline = true,
                };

                return File(filedata, contentType);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
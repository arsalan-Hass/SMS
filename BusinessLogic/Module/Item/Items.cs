using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HtmlAgilityPack;


namespace BusinessLogic.Module.Item
{
   public sealed class Items :DataAccess.Module.Items.Items 
    {
        #region Add/Update/Delete

        public int UpdateItem(BusinessObject.Module.Items.Item item_,int UserId)
        {
            try
            {
                return base.UpdateItems(item_, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public bool DeleteItem(int Id)
        {
            try
            {
                return base.DeleteItems(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllItems_Result> GetAllItems()
        {
            try
            {
                return base.GetAllItems();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.Item GetItembyId(int? id)
        {
            try
            {
                return base.GetItembyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new string ItemStatusChange(List<BusinessObject.CommonID> myDeserializedObjList, string type_, int id)
        {
            string message = type_ == "Change Status" ? "You can not change status of your own user" : "You can not delete your own user";
                //  Entity.User user__ = (Entity.User)System.Web.HttpContext.Current.Session[Resources.AdminSessionUsers];
                foreach (var item in myDeserializedObjList)
                {
                    if (Convert.ToInt32(item.Id) == id)
                    {
                        return message;
                        break;
                    }
                }
                base.ItemStatusChange(myDeserializedObjList, type_, id);
                return "true";
            

        }
        #endregion

        public new string GetItemCount()
        {
            try
            {
                return base.GetItemCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetTotalItems_Result> GetNoOfItems()
        {
            try
            {
                return base.GetNoOfItems();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new int GetTotolCountOfItems(int DepartmentId)
        {
            try
            {
                return base.GetTotolCountOfItems(DepartmentId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public string GetTotolCostofItems(int UserDepartmentId)
        {
            try
            {
                return base.GetTotolCostOfItems(UserDepartmentId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public byte[] ItemImportTemplateDownload(string Culture)
        {
            try
            {
                string TemplateFile = "";
                if (Culture == "en-US")
                {
                    TemplateFile = "Templates\\ItemImportTemplate.xls";
                }
                else
                {
                    TemplateFile = "Templates\\ItemImportTemplateUrdu.xls";
                }
                Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile, "bin");
                Aspose.Cells.Worksheet sheet = wb.Worksheets[0];
                //sheet = FillSheet(CurrentUser, Search, sheet, plist, type_, Filter, IsArchived);
                sheet.AutoFitColumns();
                sheet.Name = "Import Template";
                return wb.SaveToStream().ToArray();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public byte[] Export(string TemplateFile,string Culture)
        {
            try
            {
                Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile);
                Aspose.Cells.Worksheet sheet = wb.Worksheets[0];

                #region Building IdObject List



                #endregion

                sheet = FillSheet(sheet, Culture);

                return wb.SaveToStream().ToArray();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        private Aspose.Cells.Worksheet FillSheet(Aspose.Cells.Worksheet sheet , string Culture)
        {
            try
            {

                Entity.InventoryManagementEntities context = new Entity.InventoryManagementEntities();
                List <Entity.Item> _list = base.GetAllItemByExport().ToList();

                int _row = 1;
                int _col = 0;
                int headerforarchived = 1;
                if (Culture == "en-US")
                {
                    foreach (var item in _list)
                    {
                        sheet.Cells[_row, _col++].Value = item.ItemName_en;
                        sheet.Cells[_row, _col++].Value = item.ItemName_ur;
                        sheet.Cells[_row, _col++].Value = item.ItemCode;
                        sheet.Cells[_row, _col++].Value = item.Price;
                        sheet.Cells[_row, _col++].Value = item.UnitMeasures;
                        sheet.Cells[_row, _col++].Value = item.UnitQuantity;
                        var ProjectNameList = context.Projects.Where(x => x.ProjectId == item.ProjectID).FirstOrDefault();
                        if (ProjectNameList != null)
                        {
                            sheet.Cells[_row, _col++].Value = ProjectNameList.Title;
                        }
                        else
                        {
                            sheet.Cells[_row, _col++].Value = "";
                        }
                        var ItemSubTypesList = context.ItemSubTypes.Where(x => x.ItemSubTypeId == item.ItemSubTypeId).FirstOrDefault();
                        if (ItemSubTypesList != null)
                        {
                            sheet.Cells[_row, _col++].Value = ItemSubTypesList.Title;
                        }
                        else
                        {
                            sheet.Cells[_row, _col++].Value = "";
                        }
                        var ItemTypesList = context.ItemTypes.Where(x => x.ItemTypeId == item.ItemTypeId).FirstOrDefault();
                        if (ItemTypesList != null)
                        {
                            sheet.Cells[_row, _col++].Value = ItemTypesList.Title;
                        }
                        else
                        {
                            sheet.Cells[_row, _col++].Value = "";
                        }
                        sheet.Cells[_row, _col++].Value = item.Status;
                        sheet.Cells[_row, _col++].Value = item.ItemInStock;
                        var DepartmentsList = context.Departments.Where(x => x.DepartmentId == item.DepartmentID).FirstOrDefault();
                        if (DepartmentsList != null)
                        {
                            sheet.Cells[_row, _col++].Value = DepartmentsList.Title;
                        }
                        else
                        {
                            sheet.Cells[_row, _col++].Value = "";
                        }
                        _col = 0;
                        _row++;
                    }
                }
                else
                {
                    foreach (var item in _list)
                    {
                        sheet.Cells[_row, _col++].Value = item.LocationInStoreDetail;
                        sheet.Cells[_row, _col++].Value = item.LocationInStoreId;
                        sheet.Cells[_row, _col++].Value = item.ItemInStoreType;
                        var DepartmentsList = context.Departments.Where(x => x.DepartmentId == item.DepartmentID).FirstOrDefault();
                        if (DepartmentsList != null)
                        {
                            sheet.Cells[_row, _col++].Value = DepartmentsList.Title;
                        }
                        else
                        {
                            sheet.Cells[_row, _col++].Value = "";
                        }
                        sheet.Cells[_row, _col++].Value = item.ItemInStock;
                        sheet.Cells[_row, _col++].Value = item.Status;
                        var ItemTypesList = context.ItemTypes.Where(x => x.ItemTypeId == item.ItemTypeId).FirstOrDefault();
                        if (ItemTypesList != null)
                        {
                            sheet.Cells[_row, _col++].Value = ItemTypesList.Title;
                        }
                        else
                        {
                            sheet.Cells[_row, _col++].Value = "";
                        }
                        var ItemSubTypesList = context.ItemSubTypes.Where(x => x.ItemSubTypeId == item.ItemSubTypeId).FirstOrDefault();
                        if (ItemSubTypesList != null)
                        {
                            sheet.Cells[_row, _col++].Value = ItemSubTypesList.Title;
                        }
                        else
                        {
                            sheet.Cells[_row, _col++].Value = "";
                        }
                        var ProjectNameList = context.Projects.Where(x => x.ProjectId == item.ProjectID).FirstOrDefault();
                        if (ProjectNameList != null)
                        {
                            sheet.Cells[_row, _col++].Value = ProjectNameList.Title;
                        }
                        else
                        {
                            sheet.Cells[_row, _col++].Value = "";
                        }
                        sheet.Cells[_row, _col++].Value = item.UnitQuantity;
                        sheet.Cells[_row, _col++].Value = item.UnitMeasures;
                        sheet.Cells[_row, _col++].Value = item.Price;
                        sheet.Cells[_row, _col++].Value = item.ItemCode;
                        sheet.Cells[_row, _col++].Value = item.ItemName_ur;
                        sheet.Cells[_row, _col++].Value = item.ItemName_en;
                        _col = 0;
                        _row++;
                    }
                    }
                sheet.AutoFitColumns();
                return sheet;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.Item> GetItemListbyDepart(int id)
        {
            try
            {
                return base.GetItemListbyDepart(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public string ItemsFilterClause(BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            try
            {
                string SearchClause = "where 1 = 1 AND i.IsDeleted = 0 ";
                if (!(string.IsNullOrEmpty(objSearch.Status)))
                {
                    SearchClause += "AND i.Status = '" + objSearch.Status + "'";
                }
                if (!(string.IsNullOrEmpty(objSearch.UnitMeasures)))
                {
                    SearchClause += " AND i.UnitMeasures =" + objSearch.Unit;
                }
                if (objSearch.ItemType != 0)
                {
                    SearchClause += " AND i.ItemTypeId =" + objSearch.ItemType;
                }
                if (objSearch.ItemSubType != 0)
                {
                    SearchClause += " AND i.ItemSubTypeId =" + objSearch.ItemSubType;
                }
                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND cast(i.CreatedDate as Date) Between cast('" + objSearch.DateStart + "' as Date) and cast('" + objSearch.DateEnd + "' as Date)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateStart)))
                {
                    SearchClause += " AND cast(i.CreatedDate as Date) = cast('" + objSearch.DateStart + "' as Date)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND cast(i.CreatedDate as Date) = cast('" + objSearch.DateEnd + "' as Date)";
                }
                if (objSearch.Department != 0)
                {
                    SearchClause += " AND dpt.DepartmentId =" + objSearch.Department;
                }
                if(objSearch.MinItemInStock > 0  && objSearch.MaxItemInStock > 0)
                {
                    SearchClause += " AND (i.ItemInStock > '" + objSearch.MinItemInStock + "' And i.ItemInStock < '" + objSearch.MaxItemInStock + "')";
                }
                else if(objSearch.MinItemInStock > 0 && objSearch.MaxItemInStock == null)
                {
                    SearchClause += " AND (i.ItemInStock <= '" + objSearch.MinItemInStock + "')";
                }
                else if(objSearch.MaxItemInStock > 0 && objSearch.MinItemInStock == null)
                {
                    SearchClause += " AND (i.ItemInStock >= '" + objSearch.MaxItemInStock + "')";
                }
                return SearchClause;
            }
            catch (Exception)
            {

                return null;
            }
        }

        public BusinessObject.OrderReceipt ItemDetailReport(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string OrderDateII = "";
                string path_Header = "";
                string header_ = "";
                string footer_ = "";
                string path_Footer = "";
                string IssueDate = "";
                string DepartmentTittle = "";
                int DepartmentId = 0;
                var textAlign = "text-align:left;";
                var DepartmentTittle1 = "";
                var htmlDocument = new HtmlDocument();

                var List = base.GetFilterItems(type, SearchClause);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                DepartmentId = objSearch.Department;
                if (DepartmentId > 0)
                {
                    DepartmentTittle1 = GetAllDepartments().Where(p => p.DepartmentId == DepartmentId).Select(p => p.Title).FirstOrDefault();
                }
                else
                {
                    DepartmentTittle1 = "ALL";
                }
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/ItemDetailList.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/ItemDetailList_Urdu.html";
                    //path_Header = FolderPath + "OrderPrintTemplete/StockStatusHeaderUrdu.html";
                    //path_Footer = FolderPath + "OrderPrintTemplete/StockStatusFooterUrdu.html";
                    //textAlign = "text-align:right;";


                    //System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    //header_ = header.ReadToEnd();

                    //System.IO.StreamReader footer = new System.IO.StreamReader(path_Footer);
                    //footer_ = footer.ReadToEnd();
                }

                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{IssuedCurrentdate}", DateTime.Now.ToShortDateString());
                //myString = myString.Replace("{Startdate}", objSearch.DateStart.ToString());
                //String.Format("{0:MM/dd/yyyy}", dt);
                //myString = myString.Replace("{Enddate}", objSearch.DateEnd.ToString());
                //myString = myString.Replace("{DepartmentTittle}", DepartmentTittle1.ToString());
                IssueDate = DateTime.Now.ToShortDateString();
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";

                    foreach (var entry in List)
                    {

                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"6%\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.ItemCode + "</td> ";
                        if (Culture == "en-US")
                        {
                            innerHtml += "<td  width=\"12%\" style=\"text-align:center;\">" + entry.ItemName_en + "</td> ";
                        }
                        else
                        {
                            innerHtml += "<td  width=\"12%\" style=\"text-align:center;\">" + entry.ItemName_ur + "</td> ";
                        }
                       
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.UnitMeasures + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.Price + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.ItemInStock + "</td> ";
                        innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\">" + entry.Title + "</td> ";


                        innerHtml += "</tr>";

                        if (count == 10)
                        {
                            innerHtml += "<tr style='page-break-inside: avoid'>";
                            innerHtml += "</tr>";
                            ItemCount1 = 0;

                        }
                        counter++;
                        ItemCount1++;
                        count = ItemCount1;
                    }
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "IssuanceItemPrint";
                string ReportNo = " RPTITEM ";
                objPdf.HtmlToPDF("RPTITEM", myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTITEM";
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
    }
}

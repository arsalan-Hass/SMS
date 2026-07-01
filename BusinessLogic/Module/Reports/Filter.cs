using Aspose.Cells;
using Aspose.Cells.Drawing;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace BusinessLogic.Module.Reports
{
    public class Filter:DataAccess.Module.Reports.Filter
    {
        #region Search Clause
        //Employee Search
        public string EmployeeFilterClause(BusinessObject.Module.ReportFilters.SearchFilter objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1 = 1 ";
                if (objSearch.Unit != 0)
                {
                    SearchClause += "AND e.UnitId = " + objSearch.Unit;
                }
                if (objSearch.Department != 0)
                {
                    SearchClause += " AND e.DepartmentId =" + objSearch.Department;
                }
                if (objSearch.Job != 0)
                {
                    SearchClause += " AND e.JobTitleId =" + objSearch.Job;
                }
                if (UserDepartmentId != 0)
                {
                    SearchClause += " AND ur.DepartmentId =" + UserDepartmentId;
                }

                return SearchClause;
            }
            catch (Exception)
            {

                return null;
            }
        }
        //Issuance Search
        public string IssuanceFilterClause(BusinessObject.Module.ReportFilters.SearchFilter objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1 = 1 ";
                if (objSearch.IssuedBy != 0)
                {
                    SearchClause += "AND ii.IssueBy = " + objSearch.IssuedBy;
                }
                if (objSearch.IssuedTo != 0 )
                {
                    SearchClause += " AND ii.IssuedTo =" + objSearch.IssuedTo;
                }
                if (objSearch.Items != 0)
                {
                    SearchClause += " AND ii.ItemID =" + objSearch.Items;
                }
                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND cast(ii.IssueDate as Date) Between cast('" + objSearch.DateStart + "' as Date) and cast('" + objSearch.DateEnd + "' as Date)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateStart)))
                {
                    SearchClause += " AND cast(ii.IssueDate as Date) = cast('" + objSearch.DateStart + "' as Date)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND cast(ii.IssueDate as Date) = cast('" + objSearch.DateEnd + "' as Date)";
                }
                if (UserDepartmentId != 0)
                {
                    SearchClause += " AND u.DepartmentId =" + UserDepartmentId;
                }
                return SearchClause;
            }
            catch (Exception)
            {

                return null;
            }
        }
        //Order Search
        public string OrdersFilterClause(BusinessObject.Module.ReportFilters.SearchFilter objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1 = 1 ";
                if (objSearch.OrderStatus != 0)
                {
                    SearchClause += "AND pm.[Status] = " + objSearch.OrderStatus;
                }
                if (objSearch.OrderBy != 0)
                {
                    SearchClause += " AND pm.RequestBy =" + objSearch.OrderBy;
                }
                if (objSearch.ApprovedBy != 0)
                {
                    SearchClause += " AND pm.ApprovedBy =" + objSearch.ApprovedBy;
                }
                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND cast(pm.CreatedDate as Date) Between cast('" + objSearch.DateStart + "' as Date) and cast('" + objSearch.DateEnd + "' as Date)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateStart)))
                {
                    SearchClause += " AND cast(pm.CreatedDate as Date) = cast('" + objSearch.DateStart + "' as Date)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND cast(pm.CreatedDate as Date) = cast('" + objSearch.DateEnd + "' as Date)";
                }
                if (UserDepartmentId != 0)
                {
                    SearchClause += " AND u.DepartmentId =" + UserDepartmentId;
                }
                return SearchClause;
            }
            catch (Exception)
            {

                return null;
            }
        }
        //Issuance Search
        public string OrderQuanityClause(BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            try
            {
                string Quanity = "";
                if (objSearch.OrderStatus == 4 || objSearch.OrderStatus == 5)
                {
                    if (objSearch.ReportType == 1)
                    {
                        Quanity = "p.ApprovedQuantity";
                    }
                    else
                    {
                        Quanity = "pd.ApprovedQuantity";
                    }
                }
                else if (objSearch.OrderStatus == 2)
                {
                    if (objSearch.ReportType == 1)
                        Quanity = "p.ApprovedQuantity";
                    else
                        Quanity = "pd.ApprovedQuantity";
                }
                else if (objSearch.OrderStatus == 6)
                {
                    if (objSearch.ReportType == 1)
                        Quanity = "p.RequestQuantity";
                    else
                        Quanity = "pd.RequestQuantity";
                }
                else {
                    if (objSearch.ReportType == 1)
                        Quanity = "p.RequestQuantity";
                    else
                        Quanity = "pd.RequestQuantity";
                }



                return Quanity;
            }
            catch (Exception)
            {

                return null;
            }
        }

        // Supplier Search
        public string SupplierFilterClause(BusinessObject.Module.ReportFilters.SearchFilter objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1 = 1 ";              
                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND cast(s.CreatedDate as Date) Between cast('" + objSearch.DateStart + "' as Date) and cast('" + objSearch.DateEnd + "' as Date)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateStart)))
                {
                    SearchClause += " AND cast(s.CreatedDate as Date) = cast('" + objSearch.DateStart + "' as Date)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND cast(s.CreatedDate as Date) = cast('" + objSearch.DateEnd + "' as Date)";
                }               
                return SearchClause;
            }
            catch (Exception)
            {

                return null;
            }
        }
        #endregion

        #region Get Report List
        public new List<Entity.ReportEmployeer_Result> GetReportEmployee(string type, string SearchClause)
        {

            try
            {
                return base.GetReportEmployee(type, SearchClause);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
     

        public new List<Entity.OrderDetailReport_Result> GetOrderDetailReport(string type, string SearchClause, string Quantity)
        {

            try
            {
                return base.GetOrderDetailReport(type, SearchClause, Quantity);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.OrderSummaryReport_Result> GetOrderSummaryReport(string type, string SearchClause, string Quantity)
        {

            try
            {
                return base.GetOrderSummaryReport(type, SearchClause, Quantity);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.LookupType> GetOrderStatus()
        {
            try
            {
                return base.GetOrderStatus();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        
        #endregion

        #region Export ItemsReport
        public byte[] ExportItem(List<Entity.ExportItems_Result> List,Entity.User CurrentUser, string TemplateFile, string ReplaceWith = "bin")
        {
            try
            {
                Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile, ReplaceWith);
                Aspose.Cells.Worksheet sheet = wb.Worksheets[0];
               
                sheet = FillItemSheet(List, CurrentUser, sheet);
                wb.FileName = "ItemsReport";

                return wb.SaveToStream().ToArray();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


        private Aspose.Cells.Worksheet FillItemSheet(List<Entity.ExportItems_Result> List,Entity.User CurrentUser, Aspose.Cells.Worksheet sheet)
        {
            try
            {
                List<Entity.ExportItems_Result> _list;
                var cultur = CultureInfo.CurrentCulture.Name;
                _list = List;

                int _row = 9;
                int _col = 5;
                foreach (var item in _list)
                {
                    if (cultur == "ur-PK")
                    {
                        sheet.Cells[_row, _col++].Value = item.Price; // 1
                        sheet.Cells[_row, _col++].Value = item.UnitMeasures; // 1
                        sheet.Cells[_row, _col++].Value = item.ItemInStock; // 1
                        sheet.Cells[_row, _col++].Value = item.ItemSubType; //1
                        sheet.Cells[_row, _col++].Value = item.ItemType; //1
                        sheet.Cells[_row, _col++].Value = item.ItemName_ur; // 1
                    }
                    else {
                        sheet.Cells[_row, _col++].Value = item.ItemName_en; // 1
                        sheet.Cells[_row, _col++].Value = item.ItemType; //1
                        sheet.Cells[_row, _col++].Value = item.ItemSubType; //1
                        sheet.Cells[_row, _col++].Value = item.ItemInStock; // 1
                        sheet.Cells[_row, _col++].Value = item.UnitMeasures; // 1
                        sheet.Cells[_row, _col++].Value = item.Price; // 1
                    }
                    _col = 5;
                    _row++;

                }
             
                {
                    sheet.Name = "Items";
                }

               
                sheet.Protect(ProtectionType.All);
                sheet.ActiveCell = "F9";
                sheet.AutoFitColumns();
                sheet.Protect(ProtectionType.All);
                sheet.Protection.Password = CurrentUser.Password.ToString();
               
                //Prevent copying cell
                Aspose.Cells.Protection protection = sheet.Protection;
                protection.AllowSelectingUnlockedCell = false;

                return sheet;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


        #endregion

        #region Export EmployeeReport
        public byte[] ExportEmployee(List<Entity.ReportEmployeer_Result> List,Entity.User CurrentUser, string TemplateFile, string ReplaceWith = "bin")
        {
            try
            {
                Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile, ReplaceWith);
                Aspose.Cells.Worksheet sheet = wb.Worksheets[0];

                sheet = FillSheet(List, CurrentUser, sheet);
                wb.FileName = "EmployeeReport";
                return wb.SaveToStream().ToArray();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


        private Aspose.Cells.Worksheet FillSheet(List<Entity.ReportEmployeer_Result> List, Entity.User CurrentUser, Aspose.Cells.Worksheet sheet)
        {
            try
            {
                List<Entity.ReportEmployeer_Result> _list;
                var cultur = CultureInfo.CurrentCulture.Name;
                _list = List;

                int _row = 9;
                int _col = 5;
                foreach (var item in _list)
                {
                    if (cultur == "ur-PK")
                    {
                        sheet.Cells[_row, _col++].Value = item.Mobile; // 1
                        sheet.Cells[_row, _col++].Value = item.NIC; // 1
                        sheet.Cells[_row, _col++].Value = item.Job; // 1
                        sheet.Cells[_row, _col++].Value = item.Department; //1
                        sheet.Cells[_row, _col++].Value = item.EmployeeName; //1
                        sheet.Cells[_row, _col++].Value = item.EmployeeCode; // 1
                    }
                    else
                    {
                        sheet.Cells[_row, _col++].Value = item.EmployeeCode; // 1
                        sheet.Cells[_row, _col++].Value = item.EmployeeName; //1
                        sheet.Cells[_row, _col++].Value = item.Department; //1
                        sheet.Cells[_row, _col++].Value = item.Job; // 1
                        sheet.Cells[_row, _col++].Value = item.NIC; // 1
                        sheet.Cells[_row, _col++].Value = item.Mobile; // 1
                    }
                    _col = 5;
                    _row++;

                }

                {
                    sheet.Name = "Employee Report";
                }
                sheet.ActiveCell = "F9";
                sheet.AutoFitColumns();
                sheet.Protect(ProtectionType.All);
                sheet.Protection.Password = CurrentUser.Password.ToString();
                
                //Prevent copying cell
                Aspose.Cells.Protection protection = sheet.Protection;
                protection.AllowSelectingUnlockedCell = false;
                return sheet;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


        #endregion

        #region Export Issuace Report
        public byte[] ExportIssuance(List<Entity.IssuanceReport_Result> List, Entity.User CurrentUser,string TemplateFile, string ReplaceWith = "bin")
        {
            try
            {
                Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile, ReplaceWith);
                Aspose.Cells.Worksheet sheet = wb.Worksheets[0];
                
                sheet = FillIssuanceSheet(List, sheet, CurrentUser);
                wb.FileName = "IssuanceReport";
                return wb.SaveToStream().ToArray();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        private Aspose.Cells.Worksheet FillIssuanceSheet(List<Entity.IssuanceReport_Result> List, Aspose.Cells.Worksheet sheet, Entity.User CurrentUser)
        {
            try
            {
                List<Entity.IssuanceReport_Result> _list;
                var cultur = CultureInfo.CurrentCulture.Name;
                _list = List;

                int _row = 9;
                int _col = 5;
                foreach (var item in _list)
                {
                    if (cultur == "ur-PK")
                    {
                        sheet.Cells[_row, _col++].Value = item.IssuedDate.Value.ToString("MM/dd/yyyy"); // 1
                        sheet.Cells[_row, _col++].Value = item.IssuedBy; // 1
                        sheet.Cells[_row, _col++].Value = item.IssuedTo; //1
                        sheet.Cells[_row, _col++].Value = item.Quantity; //1
                        sheet.Cells[_row, _col++].Value = item.ItemName_ur; // 1
                    }
                    else
                    {
                      
                        sheet.Cells[_row, _col++].Value = item.ItemName_en; // 1
                        sheet.Cells[_row, _col++].Value = item.Quantity; //1
                        sheet.Cells[_row, _col++].Value = item.IssuedTo; //1
                        sheet.Cells[_row, _col++].Value = item.IssuedBy; // 1
                        sheet.Cells[_row, _col++].Value = item.IssuedDate.Value.ToString("MM/dd/yyyy"); // 1

                    }
                    _col = 5;
                    _row++;

                }

                {
                    sheet.Name = "Issuance Report";
                }
                sheet.ActiveCell = "F9";
                //sheet.AutoFitColumns();
                sheet.Protect(ProtectionType.All);
                sheet.Protection.Password = CurrentUser.Password.ToString();
                //Prevent copying cell

                Aspose.Cells.Protection protection = sheet.Protection;
                protection.AllowSelectingUnlockedCell = false;
                return sheet;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


        #endregion

        #region OrderDatailReport
        public byte[] ExportOrderDatail(List<Entity.OrderDetailReport_Result> List, Entity.User CurrentUser, string TemplateFile, string ReplaceWith = "bin")
        {
            try
            {
                Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile, ReplaceWith);
                Aspose.Cells.Worksheet sheet = wb.Worksheets[0];
             
                sheet = FillOrderDatailSheet(List, sheet, CurrentUser);
                wb.FileName = "OrderDetailReport";
                return wb.SaveToStream().ToArray();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


        private Aspose.Cells.Worksheet FillOrderDatailSheet(List<Entity.OrderDetailReport_Result> List, Aspose.Cells.Worksheet sheet, Entity.User CurrentUser)
        {
            try
            {
                List<Entity.OrderDetailReport_Result> _list;
                var cultur = CultureInfo.CurrentCulture.Name;
                _list = List;

                int _row = 9;
                int _col = 0;
                foreach (var item in _list)
                {
                    if (cultur == "ur-PK")
                    {

                        sheet.Cells[_row, _col++].Value = item.TotalPrice; // 1
                        sheet.Cells[_row, _col++].Value = item.Price; //1
                        sheet.Cells[_row, _col++].Value = item.RequestQuantity; //1
                        sheet.Cells[_row, _col++].Value = item.ItemName_ur; // 1
                        sheet.Cells[_row, _col++].Value = item.ApprovedBy == null ? "N/A" : item.ApprovedBy; // 1
                        sheet.Cells[_row, _col++].Value = item.RequestBy; //1
                        sheet.Cells[_row, _col++].Value = item.OrderDate.Value.ToString("MM/dd/yyyy"); // 1
                        sheet.Cells[_row, _col++].Value = item.MergeNo;
                        sheet.Cells[_row, _col++].Value = item.RequestNumber; //1
                    }
                    else
                    {
                        sheet.Cells[_row, _col++].Value = item.RequestNumber; //1
                        sheet.Cells[_row, _col++].Value = item.MergeNo; //1
                        sheet.Cells[_row, _col++].Value = item.OrderDate.Value.ToString("MM/dd/yyyy"); // 1
                        sheet.Cells[_row, _col++].Value = item.RequestBy; //1
                        sheet.Cells[_row, _col++].Value = item.ApprovedBy == null ? "N/A" : item.ApprovedBy; // 1
                        sheet.Cells[_row, _col++].Value = item.ItemName_en; // 1
                        sheet.Cells[_row, _col++].Value = item.RequestQuantity; //1
                        sheet.Cells[_row, _col++].Value = item.Price; //1
                        sheet.Cells[_row, _col++].Value = item.TotalPrice; // 1
                    }

                    _col = 0;
                    _row++;

                }

                {
                    sheet.Name = "Order Detail Report";
                }
                sheet.ActiveCell = "A9";
                //sheet.AutoFitColumns();
                sheet.Protect(ProtectionType.All);
                sheet.Protection.Password = CurrentUser.Password.ToString();

                //Prevent copying cell
                Aspose.Cells.Protection protection = sheet.Protection;
                protection.AllowSelectingUnlockedCell = false;
                return sheet;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region OrderSummaryReport
        public byte[] ExportOrderSummary(List<Entity.OrderSummaryReport_Result> List, Entity.User CurrentUser, string TemplateFile, string ReplaceWith = "bin")
        {
            try
            {
                Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile, ReplaceWith);
                Aspose.Cells.Worksheet sheet = wb.Worksheets[0];
             
                sheet = FillOrderSummarySheet(List, sheet, CurrentUser);
                return wb.SaveToStream().ToArray();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


        private Aspose.Cells.Worksheet FillOrderSummarySheet(List<Entity.OrderSummaryReport_Result> List, Aspose.Cells.Worksheet sheet, Entity.User CurrentUser)
        {
            try
            {
                List<Entity.OrderSummaryReport_Result> _list;
                var cultur = CultureInfo.CurrentCulture.Name;
                _list = List;

                int _row = 9;
                int _col = 5;
                foreach (var item in _list)
                {
                    if (cultur == "ur-PK")
                    {
                        sheet.Cells[_row, _col++].Value = item.Supplier; //1
                        sheet.Cells[_row, _col++].Value = Convert.ToDecimal(item.TotalCost); //1
                        sheet.Cells[_row, _col++].Value = item.TotalItem; //1
                        sheet.Cells[_row, _col++].Value = item.ApprovedBy == null ? "N/A" : item.ApprovedBy; // 1
                        sheet.Cells[_row, _col++].Value = item.RequestBy; //1
                        sheet.Cells[_row, _col++].Value = item.OrderDate.Value.ToString("MM/dd/yyyy"); // 1
                        sheet.Cells[_row, _col++].Value = item.MergeNo; //1
                        sheet.Cells[_row, _col++].Value = item.RequestNumber; //1
                    }
                    else {
                        sheet.Cells[_row, _col++].Value = item.RequestNumber; //1
                        sheet.Cells[_row, _col++].Value = item.MergeNo; //1
                        sheet.Cells[_row, _col++].Value = item.OrderDate.Value.ToString("MM/dd/yyyy"); // 1
                        sheet.Cells[_row, _col++].Value = item.RequestBy; //1
                        sheet.Cells[_row, _col++].Value = item.ApprovedBy == null ? "N/A" : item.ApprovedBy; // 1
                        sheet.Cells[_row, _col++].Value = item.TotalItem; //1
                        sheet.Cells[_row, _col++].Value = item.TotalCost; //1
                        sheet.Cells[_row, _col++].Value = item.Supplier; //1
                    }


                    _col = 5;
                    _row++;

                }

                {
                    sheet.Name = "Order Summary Report";
                }
                sheet.ActiveCell = "F9";
                //sheet.AutoFitColumns();
                sheet.Protect(ProtectionType.All);
                sheet.Protection.Password = CurrentUser.Password.ToString();


                Aspose.Cells.Protection protection = sheet.Protection;
                protection.AllowSelectingUnlockedCell = false;
                return sheet;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion
    }

}

using Aspose.Cells;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Dashboard
{
   public class Dashboardcs : DataAccess.Module.Dashboard.Dashboard
    {
        #region Export NoofItemsReport
        public byte[] ExportItem(List<Entity.GetTotalItems_Result> List, Entity.User CurrentUser, string TemplateFile, string ReplaceWith = "bin")
        {
            try
            {
                Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile, ReplaceWith);
                Aspose.Cells.Worksheet sheet = wb.Worksheets[0];
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                sheet = FillItemSheet(List, CurrentUser, sheet);
              

                wb.FileName = "NoOfItemsReport";
                wb.Save(FolderPath + "DashboradExport/" + "NoOfItems.pdf", SaveFormat.Pdf);
                return wb.SaveToStream().ToArray();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


        private Aspose.Cells.Worksheet FillItemSheet(List<Entity.GetTotalItems_Result> List, Entity.User CurrentUser, Aspose.Cells.Worksheet sheet)
        {
            try
            {
                List<Entity.GetTotalItems_Result> _list;
                var cultur = CultureInfo.CurrentCulture.Name;
                _list = List;

                int _row = 9;
                int _col = 5;
                int counter = 1;
                foreach (var item in _list)
                {
                    if (cultur == "ur-PK")
                    {
                        sheet.Cells[_row, _col++].Value = item.ItemName_ur; // 1
                    }
                    else
                    {
                        sheet.Cells[_row, _col++].Value = item.ItemName_en; // 1
                    }
                    _col = 5;
                    _row++;
                    counter++;

                }

                {
                    sheet.Name = "NoOfItems";
                }
                

                sheet.Protect(ProtectionType.All);
                sheet.ActiveCell = "F9";
                //sheet.AutoFitColumns();
                sheet.Protect(ProtectionType.All);
                sheet.Protection.Password = CurrentUser.Password.ToString();
                ;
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
    }
}

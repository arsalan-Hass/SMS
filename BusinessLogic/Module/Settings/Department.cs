using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
   public sealed class Department: DataAccess.Module.Settings.Department
    {

        #region Add/Update/Delete

        public new int UpdateDepartments(Entity.Department Unit_, int UserId,out int id)
        {
            try
            {
                return base.UpdateDepartments(Unit_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteDepartment(int Id)
        {
            try
            {
                return base.DeleteDepartment(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllDepartments_Result> GetAllDepartments()
        {
            try
            {
                return base.GetAllDepartments();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.Department GetDepartmentbyId(int? id)
        {
            try
            {
                return base.GetDepartmentbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string DepartmentStatusChange(List<BusinessObject.CommonID> myDeserializedObjList, string type_, int id)
        {
            string message = type_ == "Change Status" ? "You can not change status of your own user" : "You can not delete your own user";
            if (type_ == "send credentials")
            {
                foreach (var item in myDeserializedObjList)
                {
                    // var check = EmailCredentials(item.Id);
                    return "true";
                }
                return "true";
            }
            else
            {

                //  Entity.User user__ = (Entity.User)System.Web.HttpContext.Current.Session[Resources.AdminSessionUsers];
                foreach (var item in myDeserializedObjList)
                {
                    if (Convert.ToInt32(item.Id) == id)
                    {
                        return message;
                        break;
                    }

                }
                base.DepartmentStatusChange(myDeserializedObjList, type_, id);
                return "true";
            }

        }
        #endregion

        #region GetList
        public new List<Entity.Department> GetDepartment()
        {
            return base.GetDepartment();
        }
        public new List<Entity.Department> GetDepartmentbyDivision(int id)
        {
            return base.GetDepartmentbyDivision(id);
        }
        public new string GetDepartmentCount()
        {
            try
            {
                return base.GetDepartmentCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool GetDepartmentNameExistDb(string DepartmentName)
        {

            return base.GetDepartmentNameExistDb(DepartmentName);
        }

        #endregion

        public byte[] DepartmentImportTemplateDownload(string Culture)
        {
            try
            {
                string TemplateFile = "";
                if (Culture == "en-US")
                {
                    TemplateFile = "Templates\\DepartmentImportTemplate.xls";
                }
                else
                {
                    TemplateFile = "Templates\\DepartmentImportTemplateUrdu.xls";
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

        public byte[] Export( string TemplateFile, string Culture)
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

        private Aspose.Cells.Worksheet FillSheet(Aspose.Cells.Worksheet sheet, string Culture)
        {
            try
            {

                Entity.InventoryManagementEntities context = new Entity.InventoryManagementEntities();
                List<Entity.Department> _list = base.GetDepartment().ToList();

                int _row = 1;
                int _col = 0;
                int headerforarchived = 1;
                if (Culture == "en-US")
                {
                    foreach (var item in _list)
                    {
                        sheet.Cells[_row, _col++].Value = item.DepartmentCode;
                        sheet.Cells[_row, _col++].Value = item.Title;
                        sheet.Cells[_row, _col++].Value = item.Description;
                        var UnitList = context.Units.Where(x => x.UnitId == item.UnitId).FirstOrDefault();
                        if (UnitList != null)
                        {
                            sheet.Cells[_row, _col++].Value = UnitList.Title;
                        }
                        else
                        {
                            sheet.Cells[_row, _col++].Value = "";
                        }
                        var DivisionList = context.Divisions.Where(x => x.DivisionId == item.DivisionId).FirstOrDefault();
                        if (DivisionList != null)
                        {
                            sheet.Cells[_row, _col++].Value = DivisionList.Title;
                        }
                        else
                        {
                            sheet.Cells[_row, _col++].Value = "";
                        }
                        sheet.Cells[_row, _col++].Value = item.ResponseName;
                        _col = 0;
                        _row++;
                    }
                }
                else
                {
                    foreach (var item in _list)
                    {
                        sheet.Cells[_row, _col++].Value = item.ResponseName;
                        var DivisionList = context.Divisions.Where(x => x.DivisionId == item.DivisionId).FirstOrDefault();
                        if (DivisionList != null)
                        {
                            sheet.Cells[_row, _col++].Value = DivisionList.Title;
                        }
                        else
                        {
                            sheet.Cells[_row, _col++].Value = "";
                        }
                        var UnitList = context.Units.Where(x => x.UnitId == item.UnitId).FirstOrDefault();
                        if (UnitList != null)
                        {
                            sheet.Cells[_row, _col++].Value = UnitList.Title;
                        }
                        else
                        {
                            sheet.Cells[_row, _col++].Value = "";
                        }
                        sheet.Cells[_row, _col++].Value = item.Description;
                        sheet.Cells[_row, _col++].Value = item.Title;
                        sheet.Cells[_row, _col++].Value = item.DepartmentCode;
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
    }
}

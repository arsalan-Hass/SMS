using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Employee
{
   public sealed class Employee :DataAccess.Module.Employee.Employee
    {
        #region Add/Update/Delete

        public int UpdateEmployee(BusinessObject.Module.Settings.Employee Employee_, int UserId, out int Id)
        {
            try
            {
                return base.UpdateEmployees(Employee_, UserId, out Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteEmployee(int Id)
        {
            try
            {
                return base.DeleteEmployee(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllEmployees_Result> GetAllEmployees()
        {
            try
            {
                return base.GetAllEmployees();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new List<Entity.Employee> GetEmployeeList()
        {
            try
            {
                return base.GetEmployeeList();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.Employee> GetEmployeeListbyDepart(int id)
        {
            try
            {
                return base.GetEmployeeListbyDepart(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
      
        public new List<Entity.Employee> GetEmployeeListwithoutDepart(int id)
        {
            try
            {
                return base.GetEmployeeListwithoutDepart(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.Employee GetEmployeebyId(int? id)
        {
            try
            {
                return base.GetEmployeebyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string EmployeeStatusChange(List<BusinessObject.CommonID> myDeserializedObjList, string type_, int id)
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
                base.EmployeeStatusChange(myDeserializedObjList, type_, id);
                return "true";
            }

        }

        #endregion

        public new List<Entity.GetAllDivision_Result> GetDivision(int Id)
        {
            try
            {
                return base.GetDivision(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new List<Entity.Department> GetDept(int Id)
        {
            try
            {
                return base.GetDept(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public byte[] EmployeeImportTemplateDownload(string Culture)
        {
            try
            {
                string TemplateFile = "";
                if (Culture == "en-US")
                {
                    TemplateFile = "Templates\\EmployeeImportTemplate.xls";
                }
                else
                {
                    TemplateFile = "Templates\\EmployeeImportTemplateUrdu.xls";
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

        public byte[] Export(string TemplateFile, string Culture)
        {
            try
            {
                Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile);
                Aspose.Cells.Worksheet sheet = wb.Worksheets[0];

                #region Building IdObject List



                #endregion

                sheet = FillSheet(sheet,Culture);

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
                List<Entity.Employee> _list = base.GetEmployeeList().ToList();

                int _row = 1;
                int _col = 0;
                int headerforarchived = 1;
                if (Culture == "en-US")
                {
                    foreach (var item in _list)
                    {
                        sheet.Cells[_row, _col++].Value = item.EmployeeCode;
                        sheet.Cells[_row, _col++].Value = item.FirstName;
                        sheet.Cells[_row, _col++].Value = item.LastName;
                        sheet.Cells[_row, _col++].Value = item.Email;
                        sheet.Cells[_row, _col++].Value = item.NIC;
                        sheet.Cells[_row, _col++].Value = item.Phone;
                        sheet.Cells[_row, _col++].Value = item.Mobile;
                        sheet.Cells[_row, _col++].Value = item.Address;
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
                        var DepartmentList = context.Departments.Where(x => x.DepartmentId == item.DepartmentId).FirstOrDefault();
                        if (DepartmentList != null)
                        {
                            sheet.Cells[_row, _col++].Value = DepartmentList.Title;
                        }
                        else
                        {
                            sheet.Cells[_row, _col++].Value = "";
                        }
                        var JobTitleList = context.JobTitles.Where(x => x.EmployeeJobs.Any(y=>y.EmployeeID==item.EmployeeId)).Select(c=>c.Title).ToList();
                        if (JobTitleList != null)
                        {
                            sheet.Cells[_row, _col++].Value = string.Join(",", JobTitleList);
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
                        var JobTitleList = context.JobTitles.Where(x => x.EmployeeJobs.Any(y => y.EmployeeID == item.EmployeeId)).Select(c => c.Title).ToList();
                        if (JobTitleList != null)
                        {
                            sheet.Cells[_row, _col++].Value = string.Join(",", JobTitleList);
                        }
                        else
                        {
                            sheet.Cells[_row, _col++].Value = "";
                        }
                        var DepartmentList = context.Departments.Where(x => x.DepartmentId == item.DepartmentId).FirstOrDefault();
                        if (DepartmentList != null)
                        {
                            sheet.Cells[_row, _col++].Value = DepartmentList.Title;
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
                        var UnitList = context.Units.Where(x => x.UnitId == item.UnitId).FirstOrDefault();
                        if (UnitList != null)
                        {
                            sheet.Cells[_row, _col++].Value = UnitList.Title;
                        }
                        else
                        {
                            sheet.Cells[_row, _col++].Value = "";
                        }
                        sheet.Cells[_row, _col++].Value = item.Address;
                        sheet.Cells[_row, _col++].Value = item.Mobile;
                        sheet.Cells[_row, _col++].Value = item.Phone;
                        sheet.Cells[_row, _col++].Value = item.NIC;
                        sheet.Cells[_row, _col++].Value = item.Email;
                        sheet.Cells[_row, _col++].Value = item.LastName;
                        sheet.Cells[_row, _col++].Value = item.FirstName;
                        sheet.Cells[_row, _col++].Value = item.EmployeeCode;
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

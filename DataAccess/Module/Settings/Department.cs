using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
  public class Department : Base
    {

        protected int UpdateDepartments(Entity.Department Department_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Department_.DepartmentId == 0)
                    {
                        Department_.CreatedDate = DateTime.Now;
                        Department_.CreatedBy = UserId;
                        Department_.IsDeleted = false;
                        context.Departments.Add(Department_);
                        context.SaveChanges();
                        id = Department_.DepartmentId;
                        return 1;
                    }
                    else
                    {
                        var objdepartment = context.Departments.Where(x => x.DepartmentId == Department_.DepartmentId).FirstOrDefault();
                        objdepartment.DepartmentCode = Department_.DepartmentCode;
                        objdepartment.Title = Department_.Title;
                        objdepartment.Description = Department_.Description;
                        objdepartment.UnitId = Department_.UnitId;
                        objdepartment.DivisionId = Department_.DivisionId;
                        objdepartment.ResponseName = Department_.ResponseName;
                        objdepartment.ModifiedDate = DateTime.Now;
                        objdepartment.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool DeleteDepartment(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.Departments.Where(x => x.DepartmentId == Id).FirstOrDefault();
                    var objJob = context.JobTitles.Where(x => x.DepartmentId == Id).FirstOrDefault();
                    if (objJob == null)
                        objitem.IsDeleted = true;
                    else
                        return false;
                    context.SaveChanges();
                    return true;

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllDepartments_Result> GetAllDepartments()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var DepartmentList = new List<Entity.GetAllDepartments_Result>();

                    DepartmentList = context.GetAllDepartments().ToList();

                    return DepartmentList;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.Department GetDepartmentbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var DepartmentList = context.Departments.Where(x => x.DepartmentId == id).FirstOrDefault();

                    return DepartmentList;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DepartmentStatusChange(List<BusinessObject.CommonID> lst, string type, int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    foreach (var item in lst)
                    {
                        int _ID = int.Parse(item.Id);
                        Entity.Department obj = context.Departments.Where(x => x.DepartmentId == _ID).FirstOrDefault();



                        if (type == "Delete")
                        {
                            obj.IsDeleted = true;
                        }
                        context.SaveChanges();
                    }

                    return true;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected List<Entity.Department> GetDepartment()
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Departments.Where(x=>x.IsDeleted == false).ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        protected List<Entity.Department> GetDepartmentbyDivision(int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Departments.Where(x => x.DivisionId == id && x.IsDeleted == false).ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool GetDepartmentNameExistDb(string DepartmentName)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Departments.Where(x => x.Title == DepartmentName && x.IsDeleted == false).Select(x=>x.Title).Any();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetDepartmentCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetDepartmentCount().FirstOrDefault();
                    var Code = "DPT-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }
    }
}

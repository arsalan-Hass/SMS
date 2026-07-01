using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
   public class JobTitle : Base
    {
        protected int UpdateJobTitle(BusinessObject.Module.Settings.JobTitle Job_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExist = context.JobTitles.Where(x => x.Title == Job_.Title && x.DepartmentId == Job_.DepartmentId).FirstOrDefault();
                   
                    if (Job_.JobTitleId == 0)
                    {
                        if (IsExist != null)
                        {
                            id = 0;
                            return 3;
                        }
                        else
                        {
                            var obj = new Entity.JobTitle();
                            obj.JobCode = Job_.JobCode;
                            obj.DepartmentId = Job_.DepartmentId;
                            obj.Title = Job_.Title;
                            obj.Description = Job_.Description;
                            //obj.DivisionID = Job_.DivisionID;
                            obj.CreatedDate = DateTime.Now;
                            obj.CreatedBy = UserId;
                            obj.IsDeleted = false;
                            context.JobTitles.Add(obj);
                            context.SaveChanges();
                            id = obj.JobTitleId;
                            return 1;
                        }
                    }
                    else
                    {
                        var obj = context.JobTitles.Where(x => x.JobTitleId == Job_.JobTitleId).FirstOrDefault();
                        obj.JobCode = Job_.JobCode;
                        obj.DepartmentId = Job_.DepartmentId;
                        obj.Title = Job_.Title;
                        obj.Description = Job_.Description;
                        //obj.DivisionID = Job_.DivisionID;
                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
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

        protected bool DeleteJobTitle(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.JobTitles.Where(x => x.JobTitleId == Id).FirstOrDefault();
                    var objEmp = context.Employees.Where(x => x.EmployeeJobs.Any(y => y.JobTitleId == Id)).FirstOrDefault();
                    if (objEmp == null)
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
        public new List<Entity.GetAllJobTitle_Result> GetAllJobTitle()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllJobTitle_Result>();

                    List = context.GetAllJobTitle().ToList();

                    return List.ToList();
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public List<Entity.GetAllJobTitle_Result> GetAllJobTitlebyDepart(int id , Int32 DivisionId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllJobTitle_Result>();

                    List = context.GetAllJobTitle().Where(x => x.DepartmentId == id && x.DivisionID == DivisionId && x.IsDeleted == false).ToList();

                    return List.ToList();
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }


        public Entity.JobTitle GetJobTitlebyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var Section = context.JobTitles.Where(x => x.JobTitleId == id).FirstOrDefault();

                    return Section;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        
        public new string GetJobTitleCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetJobTitleCount().FirstOrDefault();
                    var Code = "JBT-" + Count;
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

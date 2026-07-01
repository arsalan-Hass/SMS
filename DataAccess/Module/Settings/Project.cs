using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
   public class Project : Base
    {
        protected int UpdateProject(Entity.Project Project_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Project_.ProjectId == 0)
                    {

                        Project_.CreatedDate = DateTime.Now;
                        Project_.CreatedBy = UserId;
                        Project_.IsDeleted = false;
                        context.Projects.Add(Project_);
                        context.SaveChanges();
                        id = Project_.ProjectId;
                        return 1;
                    }
                    else
                    {
                        var obj = context.Projects.Where(x => x.ProjectId == Project_.ProjectId).FirstOrDefault();
                        obj.Title = Project_.Title;
                        obj.Descriptions = Project_.Descriptions;
                        obj.StartDate = Project_.StartDate;
                        obj.TentativeDate = Project_.TentativeDate;
                        obj.City = Project_.City;
                        obj.MobileNo = Project_.MobileNo;
                        obj.Address = Project_.Address;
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

        protected bool DeleteProject(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.Projects.Where(x => x.ProjectId == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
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
        public new List<Entity.GetAllProjects_Result> GetAllProjects()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllProjects_Result>();
                    List = context.GetAllProjects().ToList();

                    return List.ToList();
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.Project GetProjectbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.Projects.Where(x => x.ProjectId == id).FirstOrDefault();

                    return List;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public string GetProjectCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetProjectCount().FirstOrDefault();
                    var Code = "PRO-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        protected bool GetProjectNameExistDb(string ProjectName)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Projects.Where(x => x.Title == ProjectName && x.IsDeleted == false).Select(x => x.Title).Any();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

    }
}

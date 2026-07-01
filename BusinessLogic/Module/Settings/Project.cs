using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
  public sealed class Project : DataAccess.Module.Settings.Project
    {
        #region Add/Update/Delete

        public new int UpdateProject(Entity.Project Project_, int UserId, out int id)
        {
            try
            {
                return base.UpdateProject(Project_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteProject(int Id)
        {
            try
            {
                return base.DeleteProject(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllProjects_Result> GetAllItems()
        {
            try
            {
                return base.GetAllProjects();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.Project GetProjectbyId(int? id)
        {
            try
            {
                return base.GetProjectbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        #endregion

        public new string GetProjectCount()
        {
            try
            {
                return base.GetProjectCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool GetProjectNameExistDb(string ProjectName)
        {
            return base.GetProjectNameExistDb(ProjectName);
        }
    }
}

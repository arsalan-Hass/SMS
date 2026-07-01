using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
   public sealed class JobTitle : DataAccess.Module.Settings.JobTitle
    {
        #region Add/Update/Delete

        public new int UpdateJobTitle(BusinessObject.Module.Settings.JobTitle Job_, int UserId, out int id)
        {
            try
            {
                return base.UpdateJobTitle(Job_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteJobTitle(int Id)
        {
            try
            {
                return base.DeleteJobTitle(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllJobTitle_Result> GetAllJobTitle()
        {
            try
            {
                return base.GetAllJobTitle();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new List<Entity.GetAllJobTitle_Result> GetAllJobTitlebyDepart(int id, Int32 DivisionId)
        {
            try
            {
                return base.GetAllJobTitlebyDepart(id, DivisionId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.JobTitle GetJobTitlebyId(int? id)
        {
            try
            {
                return base.GetJobTitlebyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion
        #region Get Lsit

        public new string GetJobTitleCount()
        {
            try
            {
                return base.GetJobTitleCount();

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

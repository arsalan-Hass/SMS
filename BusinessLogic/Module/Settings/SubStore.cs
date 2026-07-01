using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
    public sealed class SubStore : DataAccess.Module.Settings.SubStore
    {
        #region Add/Update/Delete

        public new int UpdateSubStore(Entity.SubStore SubStore_, int UserId)
        {
            try
            {
                return base.UpdateSubStore(SubStore_, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteSubStore(int Id)
        {
            try
            {
                return base.DeleteSubStore(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.SMS_GetAllSubStoreDetails_Result> GetAllSubStoreDetails()
        {
            try
            {
                return base.GetAllSubStoreDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.SubStore GetSubStorebyId(int? id)
        {
            try
            {
                return base.GetSubStorebyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetSubStoreCount()
        {
            try
            {
                return base.GetSubStoreCount();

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

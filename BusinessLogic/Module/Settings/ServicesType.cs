using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
   public sealed class ServicesType : DataAccess.Module.Settings.ServicesType
    {
        #region Add/Update/Delete

        public new int UpdateServicesType(Entity.ServicesType IT_, int UserId)
        {
            try
            {
                return base.UpdateServicesType(IT_, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteServicesType(int Id)
        {
            try
            {
                return base.DeleteServicesType(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllServicesType_Result> GetAllServicesType()
        {
            try
            {
                return base.GetAllServicesTypes();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.ServicesType GetServicesTypebyId(int? id)
        {
            try
            {
                return base.GetServicesTypebyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        //public new string UnitStatusChange(List<BusinessObject.CommonID> myDeserializedObjList, string type_, int id)
        //{
        //    string message = type_ == "Change Status" ? "You can not change status of your own user" : "You can not delete your own user";
        //    if (type_ == "send credentials")
        //    {
        //        foreach (var Services in myDeserializedObjList)
        //        {
        //            // var check = EmailCredentials(Services.Id);
        //            return "true";
        //        }
        //        return "true";
        //    }
        //    else
        //    {

        //        //  Entity.User user__ = (Entity.User)System.Web.HttpContext.Current.Session[Resources.AdminSessionUsers];
        //        foreach (var Services in myDeserializedObjList)
        //        {
        //            if (Convert.ToInt32(Services.Id) == id)
        //            {
        //                return message;
        //                break;
        //            }

        //        }
        //        base.UnitStatusChange(myDeserializedObjList, type_, id);
        //        return "true";
        //    }

        //}
        #endregion

        #region GetList
        //public new List<Entity.Unit> GetUnit()
        //{
        //    return base.GetUnit();
        //}

        public new string GetServicesTypeCount()
        {
            try
            {
                return base.GetServicesTypeCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllServicesType_Result> GetAllServicesTypeById(int? id)
        {
            return base.GetAllServicesTypeById(id);
        }
        #endregion

        public new Entity.ServicesType GetServicesTypeCharges(int? id)
        {
            try
            {
                return base.GetServicesTypeCharges(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
    }
}

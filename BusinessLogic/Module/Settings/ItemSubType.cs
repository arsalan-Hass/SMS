using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
   public sealed class ItemSubType : DataAccess.Module.Settings.ItemSubType
    {
        #region Add/Update/Delete

        public new int UpdateItemSubType(Entity.ItemSubType IST_, int UserId)
        {
            try
            {
                return base.UpdateItemSubType(IST_, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteItemSubType(int Id)
        {
            try
            {
                return base.DeleteItemSubType(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllItemSubType_Result> GetAllItemSubTypes()
        {
            try
            {
                return base.GetAllItemSubTypes();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.ItemSubType GetItemSubTypebyId(int? id)
        {
            try
            {
                return base.GetItemSubTypebyId(id);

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
        //        foreach (var item in myDeserializedObjList)
        //        {
        //            // var check = EmailCredentials(item.Id);
        //            return "true";
        //        }
        //        return "true";
        //    }
        //    else
        //    {

        //        //  Entity.User user__ = (Entity.User)System.Web.HttpContext.Current.Session[Resources.AdminSessionUsers];
        //        foreach (var item in myDeserializedObjList)
        //        {
        //            if (Convert.ToInt32(item.Id) == id)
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

        public new string GetItemSubTypeCount()
        {
            try
            {
                return base.GetItemSubTypeCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllItemSubType_Result> GetAllItemSubTypebyId(int? id)
        {
            return base.GetAllItemSubTypebyId(id);
        }

        public new List<Entity.ItemType> GetItemTypebyId(int? id)
        {
            try
            {
                return base.GetItemTypebyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        #endregion
    }
}

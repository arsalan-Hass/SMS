using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
   public sealed class ItemType : DataAccess.Module.Settings.ItemType
    {
        #region Add/Update/Delete

        public new int UpdateItemType(Entity.ItemType IT_, int UserId)
        {
            try
            {
                return base.UpdateItemType(IT_, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteItemType(int Id)
        {
            try
            {
                return base.DeleteItemType(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllItemType_Result> GetAllItemType()
        {
            try
            {
                return base.GetAllItemTypes();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.ItemType GetItemTypebyId(int? id)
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

        public new string GetItemTypeCount()
        {
            try
            {
                return base.GetItemTypeCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllItemType_Result> GetAllItemTypeById(int? id)
        {
            return base.GetAllItemTypeById(id);
        }

        public new List<Entity.GetAllItemType_Result> GetAllItemTypeByDeptID(int DeptID)
        {
            return base.GetAllItemTypeByDeptID(DeptID);
        }
        #endregion
    }
}

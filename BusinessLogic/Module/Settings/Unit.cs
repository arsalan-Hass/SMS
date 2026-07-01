using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
  public sealed class Unit: DataAccess.Module.Settings.Unit
    {
        #region Add/Update/Delete

        public new int UpdateUnits(Entity.Unit Unit_, int UserId)
        {
            try
            {
                return base.UpdateUnits(Unit_, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteUnit(int Id)
        {
            try
            {
                return base.DeleteUnit(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllUnits_Result> GetAllUnits()
        {
            try
            {
                return base.GetAllUnits();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.Unit GetUnitbyId(int? id)
        {
            try
            {
                return base.GetUnitbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string UnitStatusChange(List<BusinessObject.CommonID> myDeserializedObjList, string type_, int id)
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
                base.UnitStatusChange(myDeserializedObjList, type_, id);
                return "true";
            }

        }
        #endregion

        #region GetList
        public new List<Entity.Unit> GetUnit()
        {
            return base.GetUnit();
        }

        public new string GetUnitCount()
        {
            try
            {
                return base.GetUnitCount();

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

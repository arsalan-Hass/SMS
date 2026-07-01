using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
    public sealed class Division : DataAccess.Module.Settings.Division
    {

            #region Add/Update/Delete

            public new int UpdateDivision(Entity.Division Division_, int UserId)
            {
                try
                {
                    return base.UpdateDivision(Division_, UserId);

                }
                catch (Exception e)
                {
                    base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                    throw;
                }
            }

            public new bool DeleteDivision(int Id)
            {
                try
                {
                    return base.DeleteDivision(Id);

                }
                catch (Exception e)
                {
                    base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                    throw;
                }
            }
            public new List<Entity.GetAllDivision_Result> GetAllDivisions()
            {
                try
                {
                    return base.GetAllDivisions();

                }
                catch (Exception e)
                {
                    base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                    return null;
                }
            }
        public new List<Entity.GetAllDivision_Result> GetAllDivisionsbyUnit(int id)
        {
            try
            {
                return base.GetAllDivisionsbyUnit(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.Division GetDivisionbyId(int? id)
            {
                try
                {
                    return base.GetDivisionbyId(id);

                }
                catch (Exception e)
                {
                    base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                    return null;
                }
            }

            public new string DivisionStatusChange(List<BusinessObject.CommonID> myDeserializedObjList, string type_, int id)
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
                    base.DivisionStatusChange(myDeserializedObjList, type_, id);
                    return "true";
                }

            }
        #endregion
        public new string GetDivisionCount()
        {
            try
            {
                return base.GetDivisionCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }



    }
}

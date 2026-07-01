using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
   public sealed class Section : DataAccess.Module.Settings.Section
    {
        #region Add/Update/Delete

        public new int UpdateSection(Entity.Section Section_, int UserId)
        {
            try
            {
                return base.UpdateSection(Section_, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteSection(int Id)
        {
            try
            {
                return base.DeleteSection(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllSections_Result> GetAllSections()
        {
            try
            {
                return base.GetAllSections();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.Section GetSectionbyId(int? id)
        {
            try
            {
                return base.GetSectionbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string SectionStatusChange(List<BusinessObject.CommonID> myDeserializedObjList, string type_, int id)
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
                base.SectionStatusChange(myDeserializedObjList, type_, id);
                return "true";
            }

        }
        #endregion

        public new string GetSectionCount()
        {
            try
            {
                return base.GetSectionCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
    }
}

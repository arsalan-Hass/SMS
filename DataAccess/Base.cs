using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccess
{
    public abstract class Base : Entity.InventoryManagementEntities
    {
        protected void ExceptionHandler(dynamic thisobj, dynamic exobj, string CallerName, string Code = null, string OtherDetail = null)
        {
            try
            {
                DataAccess.Settings.Errors error = new DataAccess.Settings.Errors();
                error.GetValue(thisobj, exobj, CallerName, Code, OtherDetail);
            }
            catch (Exception)
            {
                throw;
            }
        }

        //public List<Entity.Get_LookupValueId_Text_Result> Get_LookupValueId_Text(string type)
        //{
        //    try
        //    {
        //        return base.Get_LookupValueId_Text(type).ToList();
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}
        //public new Entity.LookupType Get_LookupValueByText_Type(string type, string text)
        //{
        //    try
        //    {
        //        try
        //        {
        //            using (var context = new Entity.InventoryManagementEntities())
        //            {
        //                return context.LookupTypes.Where(u => u.Type == type && u.Text == text).FirstOrDefault();
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            return null;
        //        }

        //    }
        //    catch (Exception e)
        //    {
        //        return null;
        //    }
        //}

        protected new int SaveSearch(string entity, string keyWord, string searchby)
        {
            try
            {
                return base.SaveSearch(entity, keyWord, searchby);
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        protected List<Entity.Get_SavedSearchByEntityAndUser_Result> GetSavedSearchByEntityAndUser(string entity, string searchby)
        {
            try
            {
                return base.Get_SavedSearchByEntityAndUser(entity, searchby).ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        //protected new List<Entity.LookupTypeCheck_Result> LookupTypeCheck()
        //{
        //    try
        //    {
        //        return base.LookupTypeCheck().ToList();
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        public void RegisterLog(string logDescription, string logSection, string logPage, int loggedbyId, DateTime? loggingDate = null)
        {
            try
            {
                SaveActivityLog(logDescription, logSection, logPage, loggedbyId);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        //public object EmailTemplatePath(string EmailTemplate)
        //{
        //    try
        //    {
        //        using (var context = new Entity.InventoryManagementEntities())
        //        {
        //            return context.EmailTemplates.Where(x => x.Title == EmailTemplate).Select(x => new { Template = x.TemplatePath, Subject = x.Subject, MainImage = x.MainImage }).FirstOrDefault();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        //public string EmailTemplatePathbyname(string EmailName)
        //{
        //    try
        //    {
        //        using (var context = new Entity.InventoryManagementEntities())
        //        {
        //            var check_= context.EmailTemplates.Where(x => x.Title == EmailName).Select(x => new { Template = x.TemplatePath, Subject = x.Subject }).FirstOrDefault();
        //             return check_.Subject;

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        protected List<Entity.Currency> GetCurrency()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Currencies.Where(x => x.CurrencyCode != string.Empty && x.IsActive == true).ToList();
                }
            }
            catch (Exception ex)
            {
                return null;

            }
        }

    }
}
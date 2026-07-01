using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entity;
using System.Threading.Tasks;
using System.Web;

namespace DataAccess.Module.Settings
{
    public class EmailTemplate : Base
    {
        Entity.User user__ = (Entity.User)HttpContext.Current.Session["AdminRecords"];
        //protected new List<Entity.GetEmailTemplates_Result> GetEmailTemplates(int? templateID)
        //{
        //    try
        //    {
        //        return base.GetEmailTemplates(templateID).ToList();
        //    }
        //    catch (Exception ex)
        //    {
        //        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }

        //}
        //protected bool UpdateTemplate(BusinessObject.Module.Settings.EmailTemplate obj)
        //{
        //    try
        //    {
        //        Entity.EmailTemplate objTemplate = new Entity.EmailTemplate()
        //        {

        //            EmailTemplateId = obj.EmailTemplateId,
        //            StatusTypeId = obj.Status == "true" ? 1 : 0,
        //            TemplateTypeId = obj.TemplateType.ToLowerInvariant() == "broker" ? 3 : obj.TemplateType.ToLowerInvariant() == "residential" ? 1 : 2,
        //            Title = obj.Title,
        //            Subject = obj.Subject,
        //            MainImage = obj.MainImage,
        //            BackgroudImage = obj.BackgroudImage,
        //            TemplatePath = obj.TemplatePath,
        //            ModifiedBy = obj.ModifiedBy,
        //            ModifiedDate = DateTime.Now

        //        };
        //        using (var context = new Entity.InventoryManagementEntities())
        //        {
        //            context.Entry(objTemplate).State = System.Data.Entity.EntityState.Modified;
        //            if (string.IsNullOrEmpty(objTemplate.MainImage))
        //            {
        //                context.Entry(objTemplate).Property(x => x.MainImage).IsModified = false;
        //            }
        //            if (string.IsNullOrEmpty(objTemplate.BackgroudImage))
        //            {
        //                context.Entry(objTemplate).Property(x => x.BackgroudImage).IsModified = false;
        //            }
        //            context.SaveChanges();
        //            base.RegisterLog(objTemplate.Title + " template has been updated", "EmailTemplate", "Edit Template", user__.UserID);
        //            return true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }

        //}


    }
}

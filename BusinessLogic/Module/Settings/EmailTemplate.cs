using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;
using BusinessObject.Module.Settings;
using HtmlAgilityPack;



namespace BusinessLogic.Module.Settings
{
    public class EmailTemplate : DataAccess.Module.Settings.EmailTemplate
    {
        string WebsitePath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
        //public BusinessObject.Module.Settings.EmailTemplate GetEmailTemplateDetail(int? templateID)
        //{
        //    try
        //    {
        //        return base.GetEmailTemplates(templateID).Select(x => new BusinessObject.Module.Settings.EmailTemplate
        //        {
        //            Status = x.Status,
        //            EmailTemplateId = x.EmailTemplateId,
        //            Title = x.Title,
        //            Subject = x.Subject,
        //            TemplateType = x.TemplateType,
        //            TemplatePath = x.TemplatePath,
        //            MainImage = x.MainImage,
        //            BackgroudImage = x.BackgroudImage,
        //            TemplateBody = this.GetEmailBody(x.TemplatePath)

        //        }).First(); ;
        //    }
        //    catch (Exception ex)
        //    {
        //        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}
        //public List<Entity.GetEmailTemplates_Result> GetEmailTemplatesById(int? templateID)
        //{
        //    try
        //    {
        //        return base.GetEmailTemplates(templateID);
        //    }
        //    catch (Exception ex)
        //    {
        //        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}
        private string GetEmailBody(string templetePath)
        {

            if (!string.IsNullOrEmpty(templetePath))
            {
                try
                {
                    string EmailContent = string.Empty;
                    if (File.Exists(System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + templetePath))
                    {
                        StreamReader reader = new System.IO.StreamReader(System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + templetePath);
                        EmailContent = reader.ReadToEnd();
                        reader.Close();
                    }
                    return EmailContent;
                }
                catch (Exception ex)
                {
                    base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                    throw;
                }
            }
            else
            {
                return "";
            }

        }

        //public new bool UpdateTemplate(BusinessObject.Module.Settings.EmailTemplate objTemplate, string DomainName,string SchemeName)
        //{
        //    try
        //    {
        //        string fileUrl = "";
        //        string[] imageUrl;
        //        string[] imageUrlSplit;
        //        byte[] data;
        //        SaveTemplate(ref objTemplate);

        //        if (!string.IsNullOrEmpty(objTemplate.MainImage))
        //        {
        //            imageUrl = objTemplate.MainImage.Split(',');
        //            imageUrlSplit = imageUrl[0].Split(':', '/', ';');
        //            data = Convert.FromBase64String(imageUrl[1]);
        //            fileUrl = "Email/Images/" + objTemplate.TemplateType + "/" + objTemplate.EmailTemplateId;
        //            var CombinedPath = WebsitePath + fileUrl;
        //            if (!Directory.Exists(CombinedPath))
        //            {
        //                Directory.CreateDirectory(WebsitePath + fileUrl);
        //            }
        //            System.IO.File.WriteAllBytes(WebsitePath + fileUrl + "/Main." + imageUrlSplit[2], data);
        //            objTemplate.MainImage = fileUrl + "/Main." + imageUrlSplit[2];
        //            EmailTemplateImageUpdate(objTemplate, "/Files/Windrose/" + fileUrl + "/Main." + imageUrlSplit[2], DomainName, SchemeName);

        //        }
        //        if (!string.IsNullOrEmpty(objTemplate.BackgroudImage))
        //        {
        //            imageUrl = objTemplate.BackgroudImage.Split(',');
        //            imageUrlSplit = imageUrl[0].Split(':', '/', ';');
        //            data = Convert.FromBase64String(imageUrl[1]);
        //            fileUrl = "Email/Images/" + objTemplate.TemplateType + "/" + objTemplate.EmailTemplateId;
        //            if (!Directory.Exists(WebsitePath + fileUrl))
        //            {
        //                Directory.CreateDirectory(WebsitePath + fileUrl);
        //            }
        //            System.IO.File.WriteAllBytes(WebsitePath + fileUrl + "/Background." + imageUrlSplit[2], data);
        //            objTemplate.BackgroudImage = fileUrl + "/Background." + imageUrlSplit[2];
        //            EmailTemplateBkgImageUpdate(objTemplate, "/Files/Windrose/" + fileUrl + "/Background." + imageUrlSplit[2], DomainName, SchemeName);
        //        }
               

        //        return base.UpdateTemplate(objTemplate);
        //    }
        //    catch (Exception ex)
        //    {

        //        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}
        //private void SaveTemplate(ref BusinessObject.Module.Settings.EmailTemplate objTemplate)
        //{
        //    try
        //    {
        //        string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
        //        if (!Directory.Exists(path))
        //        {
        //            System.IO.Directory.CreateDirectory(path);
        //        }
        //        System.IO.File.WriteAllText(path + objTemplate.TemplatePath, objTemplate.TemplateBody);
        //    }
        //    catch (Exception ex)
        //    {
        //        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }

        //}

        //public List<Entity.EmailTemplate> GetEmailTemplateByName(string templateName, int templateId)
        //{

        //    try
        //    {
        //        using (var context = new Entity.InventoryManagementEntities())
        //        {
        //            return context.EmailTemplates.Where(t => t.Title.ToLower() == templateName.ToLower() && t.EmailTemplateId != templateId).ToList();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        return null;
        //    }
        //}
        //public void EmailTemplateImageUpdate(BusinessObject.Module.Settings.EmailTemplate Template, string ImagePath, string Domain,string SchemeName)
        //{
        //    var EmailTemplate = new HtmlDocument();
        //    string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
        //    EmailTemplate.Load(path + Template.TemplatePath);
        //   // int index = ImagePath.IndexOf("Files");
        //    // ImagePath = ImagePath.Substring(index);

        //    //HtmlNode OldChild = EmailTemplate.DocumentNode.Descendants().Where(x => (x.Id == "EmailTemplateMainImage")).FirstOrDefault();
        //    foreach (HtmlNode objNode in EmailTemplate.DocumentNode.Descendants().Where(a => a.Name == "img"))
        //    {
        //        if (objNode.Id.Trim() == "EmailTemplateMainImage")
        //        {
        //            objNode.SetAttributeValue("src", SchemeName + @"://" + Domain + @"/" + ImagePath);
        //        }
        //    }
           
        //    EmailTemplate.Save(path + Template.TemplatePath);
        //    GC.Collect();
        //}

        //public void EmailTemplateBkgImageUpdate(BusinessObject.Module.Settings.EmailTemplate Template, string ImagePath, string Domain, string SchemeName)
        //{
        //    var EmailTemplate = new HtmlDocument();
        //    string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
        //    EmailTemplate.Load(path + Template.TemplatePath);
        //    HtmlNode EmailValueChange = EmailTemplate.DocumentNode.Descendants().Where(x => (x.Id == "EmailTemplateBkgImage")).FirstOrDefault();
        //   // int index = ImagePath.IndexOf("Files");
        //   // ImagePath = ImagePath.Substring(index);
        //    string Background = @"background-image:url(" + SchemeName + "://" + Domain + @"/" + ImagePath + ");background-size:cover;background-color: #ea7423;";
        //    Background = Background.Replace(@"\", @"/");
        //    if (EmailValueChange != null)
        //        EmailTemplate.DocumentNode.Descendants().Where(x => (x.Id == "EmailTemplateBkgImage")).FirstOrDefault().SetAttributeValue("style", Background);

        //    EmailTemplate.Save(path + Template.TemplatePath);
        //    GC.Collect();
        //}
    }
}

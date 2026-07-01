using REPPortal.Properties;
using System;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class BaseController : Controller
    {
        [HttpGet]
        public JsonResult ChangeLanguage(string Lang)
        {
            Session["Lang"] = Lang;
            if (Lang == "ur-PK")
                Session["Language"] = "Urdu";
            else
                Session["Language"] = "English";
            var cultureInfo = new System.Globalization.CultureInfo(Lang);
            System.Threading.Thread.CurrentThread.CurrentUICulture = cultureInfo;
            System.Threading.Thread.CurrentThread.CurrentCulture = cultureInfo;
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        protected override void ExecuteCore()
        {
            base.ExecuteCore();
        }

        [HttpGet]
        public JsonResult SaveSearch(string KeyWord, string Entity)
        {
            int result;
            if (!(string.IsNullOrEmpty(KeyWord) && string.IsNullOrEmpty(KeyWord)))
            {
                Entity.User user__ = (Entity.User)Session[Resources.AdminSessionUsers];
                result = new BusinessLogic.CommonFunctions().SaveSearch(Entity, KeyWord, user__.UserID.ToString());
            }
            else
            {
                result = 0;
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSavedSearches(string Entity)
        {
            Entity.User user__ = (Entity.User)Session[Resources.AdminSessionUsers];
            if (user__ != null)
            {
                var result = new BusinessLogic.CommonFunctions().GetSavedSearchByEntityAndUser(Entity, user__.UserID.ToString());
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            return Json("false", JsonRequestBehavior.AllowGet);
        }

        public ActionResult LogoutBase()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Index", "Login", null);
        }

        [HttpPost]
        public JsonResult SaveDocument(Entity.Document obj, HttpPostedFileBase Path, string controller)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Document.DocumentUpload blDocument = new BusinessLogic.Module.Document.DocumentUpload();
            if (Path.ContentLength > 0)
            {
                // Random objRand = new Random(DateTime.Now.Millisecond);
                var Dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                string extension = System.IO.Path.GetExtension(Path.FileName);
                string filename = DateTime.Now.ToString("ddMMyyyHmmss") + Path.FileName;
                var filePath = Dir + filename;
                Path.SaveAs(filePath);
                obj.Path = "/Files/UploadDocument/" + filename;
                obj.Entity = controller;
                //obj.EntityId = obj.IDKey;
                obj.EntityId = int.Parse(Session["DocumentUploadID"].ToString());
            }
            blDocument.AddDocument(obj, CurrentUser.UserID);
            Session["ControllerName"] = controller;
            return Json(new { resultID = 1 }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllDocument()
        {
            string ControllerName = Session["ControllerName"].ToString();
            int id = int.Parse(Session["DocumentUploadID"].ToString());
            BusinessLogic.Module.Document.DocumentUpload blDocument = new BusinessLogic.Module.Document.DocumentUpload();
            var check = blDocument.GetAllDocument().Where(x => x.EntityId == id && x.Entity == ControllerName).ToList();

            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteDocument(int Id)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Document.DocumentUpload blDocument = new BusinessLogic.Module.Document.DocumentUpload();
            var item = blDocument.GetDocumentById(Id);
            var FileName = item.Path;
            var FilePath = FileName.Split('/');
            var filePath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/" + FilePath[3];
            System.IO.File.Delete(filePath);
            var result = blDocument.DeleteDocument(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        public string ConvertToEasternArabicNumerals(string input)
        {
            System.Text.UTF8Encoding utf8Encoder = new UTF8Encoding();
            System.Text.Decoder utf8Decoder = utf8Encoder.GetDecoder();
            System.Text.StringBuilder convertedChars = new System.Text.StringBuilder();
            char[] convertedChar = new char[1];
            byte[] bytes = new byte[] { 217, 160 };
            char[] inputCharArray = input.ToCharArray();
            foreach (char c in inputCharArray)
            {
                if (char.IsDigit(c))
                {
                    bytes[1] = Convert.ToByte(160 + char.GetNumericValue(c));
                    utf8Decoder.GetChars(bytes, 0, 2, convertedChar, 0);
                    convertedChars.Append(convertedChar[0]);
                }
                else
                {
                    convertedChars.Append(c);
                }
            }
            return convertedChars.ToString();
        }

        protected void ExceptionHandler(dynamic thisobj, dynamic exobj, string CallerName, string Code = null, string OtherDetail = null)
        {
            try
            {
                DataAccess.Settings.Errors error = new DataAccess.Settings.Errors();
                error.GetValue(thisobj, exobj, CallerName, Code, OtherDetail);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}
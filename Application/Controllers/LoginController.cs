using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using REPPortal.Properties;
using BusinessLogic;
using System.Configuration;
using REPPortal.Content.Texts;
using System.Activities.Statements;
using System.IO;

namespace REPPortal.Controllers
{
    public class LoginController : BaseController
    {
        // GET: Login
        public ActionResult Index()
        {

            try
            {
                Configuration config = WebConfigurationManager.OpenWebConfiguration("/");
                Session["Language"] = (GlobalizationSection)config.GetSection("system.web/globalization");

                return View();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
            finally
            {
                Dispose();
            }

        }



        [HttpPost]
        public JsonResult CheckPassword(BusinessObject.Module.User.User user)
        {
            var msg = "";

            try
            {
                string validity = "";
                Entity.User user__ = new Entity.User();
                BusinessLogic.Module.User.Users blUser = new BusinessLogic.Module.User.Users();
                validity = blUser.IsValid(user.UserLoginID, user.Password);
                if (validity == "Login" )
                {
                    string userPassword = user.Password;
                    user__ = blUser.GetUser(user.UserLoginID, "");
                    user__.Password = userPassword;
                    Session["GetDepartmentID"] = user__.DepartmentId;
                    Session["GetDivisionID"] = user__.DivisionID;
                    ChangeLanguage("ur-PK");
                    SetSessions_Fill(user__);
                   
                    return Json("Login", JsonRequestBehavior.AllowGet);
                }
                else if (validity == "NotAllowed")
                {
                    return Json("InActive", JsonRequestBehavior.AllowGet);
                }
                else if (validity == "locked")
                {
                    return Json("locked", JsonRequestBehavior.AllowGet);
                }
                else if (validity == "4")
                {
                    return Json("4", JsonRequestBehavior.AllowGet);
                }
                else
                {
                    user__ = blUser.GetUser(user.UserLoginID, "locked");
                    if (user__ != null)
                    {
                        if (user__.RoleID == 1)
                            return Json(blUser.LockRecord(user__), JsonRequestBehavior.AllowGet);
                        else
                            return Json("locked", JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(4, JsonRequestBehavior.AllowGet);
                    }

                }
            }
            catch (Exception ex)
            {
                return Json(new {Check=false, msg=RHome.IncorrectMsg}, JsonRequestBehavior.AllowGet);
            }
            finally
            {
                Dispose();
            }
        }

        #region Set Session

        public void SetSessions_Fill(Entity.User user__)
        {

            try
            {
                BusinessLogic.Module.User.Privilege blprivilage = new BusinessLogic.Module.User.Privilege();
                BusinessLogic.Module.User.Users bluser = new BusinessLogic.Module.User.Users();
                //user__.Role.RoleName

                List<Entity.GetMenuByPrivilages_Result> _list = (List<Entity.GetMenuByPrivilages_Result>)blprivilage.GetMenuByPrivilages("User", user__.UserID);

                Session[Resources.AdminPrivilages] = _list;
                Session[Resources.AdminSessionUsers] = user__;
            
                var test_ = bluser.UpdateUserLogs(user__.UserID);
                // Success
               
                Session[Resources.AdminPrivParents] = _list.GroupBy(a => a.MenuTitle).Select(g => g.FirstOrDefault()).ToList();

               
            }
            catch (Exception e)
            {
                throw;
            }
        }


        #endregion

        [HttpGet]
        public JsonResult EmailForgotPassword(string Email)
        {
            BusinessLogic.Module.User.Users blUser = new BusinessLogic.Module.User.Users();
            var user = blUser.CheckUserEmail(Email);

            if (user != null)
            {

                try
                {
                    string password_ = BusinessLogic.Utility.Decrypt(user.Password, true);
                    #region Old Check
                    //var myString = "";
                    //var path_ = string.Format("{0}Email/User/ForgotPassword.htm", System.Configuration.ConfigurationManager.AppSettings["Websitepath"]);

                    ////Dynamic Path Pending
                    ////var path_ = Server.MapPath(@"\Templates\ForgetPassword.htm");
                    //System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                    //string newpassword = Utility.GeneratePassword(8);
                    //string readFile = reader.ReadToEnd();
                    //myString = readFile;
                    //blUser.ChangePass(user.UserID, newpassword);
                    //myString = myString.Replace("$$$PASSWORD$$$", newpassword);
                    //BusinessLogic.Utility.SendMail(ConfigurationManager.AppSettings["From"].ToString(),
                    //                               user.Email,
                    //                               "",
                    //                               "",
                    //                               "Windrose - Reset Password Request",
                    //                               myString);

                    //reader.Close();
                    #endregion
                    string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                    var myString = "";
                    BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                    //object EmailObject = GetEmailPath.EmailTemplatePath("User Credentials Email");
                    //string path_ = FolderPath + EmailObject.GetType().GetProperty("Template").GetValue(EmailObject, null);
                    string path_ = FolderPath + "Email/User/Credentials.htm";

                    System.IO.StreamReader reader = new System.IO.StreamReader(path_);

                    string newpassword = BusinessLogic.Utility.GeneratePassword(8);
                    string readFile = reader.ReadToEnd();
                    readFile = readFile.Replace("$$$PASSWORD$$$", password_);
                    myString = readFile;

                    BusinessLogic.Utility.SendMail(ConfigurationManager.AppSettings["From"].ToString(),
                                                   user.Email,
                                                   "",
                                                   "",
                                                   "Oops! Forgot your password?",
                                                   myString);

                    reader.Close();
                }
                catch (Exception e)
                {

                    return Json(new { result = "Fail" }, JsonRequestBehavior.AllowGet);
                }


                return Json(new { result = "Success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { result = "Not Found" }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { result = "Fail" }, JsonRequestBehavior.AllowGet);
        }

        public void Logout()
        {

            RedirectToAction("LogoutBase", "Base");
        }

    }
}
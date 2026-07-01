using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using REPPortal.Content.Texts;

namespace REPPortal.Controllers
{
    public class UserController : BaseController
    {
        // GET: User
        public ActionResult EditProfile()
        {
            Entity.User user__ = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessObject.Module.User.User BOUser = new BusinessObject.Module.User.User();
            BOUser.UserID = user__.UserID;
            BOUser.Password = user__.Password;
            BOUser.UserLoginID = user__.UserLoginID;
            BOUser.PhoneNo = user__.PhoneNo;
            BOUser.Email = user__.Email;
            BOUser.FirstName = user__.FirstName;
            BOUser.LastName = user__.LastName;
            BOUser.UserRole = user__.Role.RoleName;
            BOUser.DepartmentId = user__.DepartmentId;
            if (!string.IsNullOrEmpty (user__.ProfilePictureURL))
            {
                string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + user__.ProfilePictureURL.Replace("/Files/","");
                if (System.IO.File.Exists(path))
                {
                    byte[] imageByteData = System.IO.File.ReadAllBytes(path);
                    string imageBase64Data = Convert.ToBase64String(imageByteData);
                    string imageDataURL = string.Format("data:image/jpeg;base64,{0}", imageBase64Data);
                    ViewBag.ImageData = imageDataURL;
                }
                else
                {
                    ViewBag.ImageData = "";
                }
            
                BOUser.PictureSrc = "";

            }
            
            return View(BOUser);
        }
        public ActionResult UserList()
        {


            
            return View();
        }
        public ActionResult AddEdit(int? id , bool? Type = true)
        {
            BusinessLogic.Module.User.Privilege BOUser = new BusinessLogic.Module.User.Privilege();
            BusinessLogic.Module.User.Users blUser = new BusinessLogic.Module.User.Users();
            BusinessLogic.Module.Settings.Division blDivision = new BusinessLogic.Module.Settings.Division();
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessObject.Module.User.User _User = new BusinessObject.Module.User.User();
            ViewData["ddlDepartment"] = blDepartment.GetDepartment();
            Entity.User u = new Entity.User();
            List<Entity.User_Role_Privileges_Result> _list = new List<Entity.User_Role_Privileges_Result>();
            if (id==null)
            {
                _list = BOUser.GetUserRole("User", 0, "CREATE");
                u.isDeleted = false;
            }
            else
            {
                u = blUser.GetUserbyUserId((int)id,"MenuCheck");
          
                u.IsLocked = false;
                if (u.Status == "Active")
                {
                    u.isDeleted = true;
                }
                else
                {
                    u.isDeleted = false;
                }

                _list = BOUser.GetUserRole("User", (int)id, "Update");
            }
            ViewBag.ListDivision = ViewBag.ListDivision = blDivision.GetAllDivision().Where(x => x.IsDeleted == false).Select(a => new { Value = a.DivisionId, Text = a.Title }).ToList();
            ViewData["ddlRoles"] = BOUser.GetRoles();
            ViewBag.UserRoleMenu = _list;
            ViewBag.IsManagementList = (bool)Type;
            if ((bool)Type)
            {
                ViewBag.UserRoleMenuParents = _list.Where(x=> x.ModuleID == 2).GroupBy(a => a.MenuTitle).Select(g => g.FirstOrDefault()).ToList();
              
            }
            else
            {
                ViewBag.UserRoleMenuParents = _list.Where(x => x.ModuleID == 2).GroupBy(a => a.MenuTitle).Select(g => g.FirstOrDefault()).ToList();
            
            }
            

            if (id == null)
            {
                
                ViewBag.Title = RHome.AddUser;
                ViewBag.RequiredMsg = RHome.Required;
            }
            else
            {
                ViewBag.Title = RHome.EditUser;
            }
            Entity.User Loggedin = (Entity.User)Session[Resources.AdminSessionUsers];
            if (u.UserID == Loggedin.UserID)
            {
                ViewBag.LoggedinUser = "DontAllow";
            }
            else
            {
                ViewBag.LoggedinUser = "Allow";
            }
            return View(u);
        }

            [HttpGet]
            public JsonResult GetAllUsers()
            {
                BusinessLogic.Module.User.Users blUser = new BusinessLogic.Module.User.Users();
                var check = blUser.GetAllUsers();
                foreach (var User in check)
                {
                    if (User.lastLogin != null)
                    {
                       // User.LastLoginString = User.lastLogin.Value.ToString("ddd, MMM d, yyyy h:mmtt");
                    User.lastLogin = User.lastLogin.Value.Date;
                }
                    else
                    {
                        User.LastLoginString = "N/A";
                    }
            }
            if (Session["Lang"].ToString() == "ur-PK")
            {
                foreach (var User in check)
                {
                    if (User.Status.ToLower().ToString() == "active")
                    {
                        User.Status = RHome.Active;
                    }
                    else
                    {
                        User.Status = RHome.InActive;
                    }
                }
            }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
        [HttpGet]
        public JsonResult CheckDuplicate(string userEmail, int userID)
        {
            BusinessLogic.Module.User.Users blUser = new BusinessLogic.Module.User.Users();
            var check = blUser.GetAllUsers().Where(x => x.Email.ToLower() == userEmail.ToLower() && x.UserID != userID).ToList();
            if (check.Count() > 0)
            {
                return Json(true, JsonRequestBehavior.AllowGet);
            }
            return Json(false, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult CheckUserName(string userName, int userID)
            {
            BusinessLogic.Module.User.Users blUser = new BusinessLogic.Module.User.Users();
            var users = blUser.GetAllUsers();
            //New user 
            if (userID == 0)
            {
                if (users.Where(x => x.UserLoginID.ToLower() == userName.ToLower()).Any())
                {
                    return Json(true, JsonRequestBehavior.AllowGet);
                }

            }
            else // Existing user
            {
                if (users.Where(x => x.UserLoginID.ToLower() == userName.ToLower() && x.UserID != userID).Any())
                {
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
            }
            return Json(false, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult Save(BusinessObject.Module.User.User objuser)
        {


            BusinessLogic.Module.User.Users blUser = new BusinessLogic.Module.User.Users();

            string fileUrl = "";
            if (!string.IsNullOrEmpty(objuser.PictureSrc))
            {
                string[] imageUrl;
                imageUrl = objuser.PictureSrc.Split(',');
                string[] imageUrlSplit = imageUrl[0].Split(':', '/', ';');

                byte[] data = Convert.FromBase64String(imageUrl[1]);
                // fileUrl = "/Files/Windrose/ProfilePicture/"+ DateTime.Now.ToString("ddMMyyyHmmss") + '.' + imageUrlSplit[2];
                var path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "ProfilePicture/";
                var fileName = DateTime.Now.ToString("ddMMyyyHmmss") + '.' + imageUrlSplit[2];
                if (!System.IO.Directory.Exists(path))
                {
                    System.IO.Directory.CreateDirectory(path);
                }
                System.IO.File.WriteAllBytes(path + fileName, data);
                objuser.PictureSrc = "/Files/ProfilePicture/" + fileName;
               
            }

            var checking = blUser.UpdateUser(objuser);
            Entity.User user_ = new Entity.User();
            if (checking)
            {
               user_ = blUser.GetUserbyUserId(objuser.UserID,"UserCheck");
                user_.Role = blUser.GetUserRoleById(user_.RoleID);
                user_.Password = BusinessLogic.Utility.Decrypt(user_.Password, true);
            }
            //Entity.User user_ = (Entity.User)Session[REPPortal.Properties.Resources.AdminSessionUsers];
            if (!string.IsNullOrEmpty(fileUrl))
            {
                user_.ProfilePictureURL = fileUrl;
            }
           
            Session[REPPortal.Properties.Resources.AdminSessionUsers] = user_;

            return Json(new { result = "true", Image = objuser.PictureSrc }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveAddEdit(Entity.User user, string List)
        {
            BusinessLogic.Module.User.Users blUser = new BusinessLogic.Module.User.Users();
            BusinessObject.Module.User.User _User = new BusinessObject.Module.User.User();
            if(_User.isManagement == true)
            {
                user.ModuleID = 2;
            }
            else
            {
                user.ModuleID = 1;
            }
            string DomainName = Request.Url.Scheme+@"://"+ Request.Url.Host + ":" + Request.Url.Port.ToString();
            var result_ = blUser.Save_UserPrivledges(user, List, DomainName);

            return Json(result_ , JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult UserStatus(string lst, string type)
        {
            List<BusinessObject.CommonID> myDeserializedObjList = (List<BusinessObject.CommonID>)Newtonsoft.Json.JsonConvert.DeserializeObject(lst, typeof(List<BusinessObject.CommonID>));

            try
            {
                #region User Status Records

                BusinessLogic.Module.User.Users blUser = new BusinessLogic.Module.User.Users();

               var response = blUser.UserStatusChange(myDeserializedObjList, type);
                
                #endregion

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        public JsonResult UnlockUser(int userId)
        {
            try
            {
                BusinessLogic.Module.User.Users blUser = new BusinessLogic.Module.User.Users();
                blUser.UnlockUser(userId);
                return Json(true, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }

        #region ExportActions

        //[HttpGet]
        //public ActionResult Export(BusinessObject.SearchFilter Search,string lst, string type)
        //{
        //    try
        //    {
        //        List<BusinessObject.CommonID> myDeserializedObjList;
        //        if (string.IsNullOrEmpty(lst))
        //        {
        //            myDeserializedObjList = new List<BusinessObject.CommonID>();
        //        }
        //        else
        //        {
        //            myDeserializedObjList= (List<BusinessObject.CommonID>)Newtonsoft.Json.JsonConvert.DeserializeObject(lst, typeof(List<BusinessObject.CommonID>));
        //        }
                
        //        BusinessLogic.Module.User.Users blUser = new BusinessLogic.Module.User.Users();
        //        string filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/UserList.xls";
        //        byte[] filedata = blUser.Export(Search,myDeserializedObjList, "Templates\\UserList.xls", type);
        //        string contentType = MimeMapping.GetMimeMapping(filepath);

        //        var cd = new System.Net.Mime.ContentDisposition
        //        {
        //            FileName = "Export.xls",
        //            Inline = true,
        //        };

        //        return File(filedata, contentType);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}



        #endregion

        #region SearchDropDown

        [HttpGet]
        public JsonResult GetSearchDropDownData(string ddl)
        {

           
            switch (ddl)
            {
                case "Role":
                    BusinessLogic.Module.User.Users BLUser = new BusinessLogic.Module.User.Users();
                    var data = BLUser.GetRolesNames();
                    return Json(data, JsonRequestBehavior.AllowGet); // Returns Grid
               
                default:
                    break;
            }


            return Json(0, JsonRequestBehavior.AllowGet); // Returns Grid
        }
        #endregion

        #region GetSearchResult

        //[HttpGet]
        //public JsonResult GetSearchResult(BusinessObject.SearchFilter Search,string CurrentSearch)
        //{

        //    try
        //   {
        //        BusinessLogic.Module.User.Users BlObject = new BusinessLogic.Module.User.Users();
        //        Search.Searchtext = CurrentSearch;
        //        var SearchList = BlObject.UsersAutoFillSearch(Search);
        //        return Json(SearchList, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}
        #endregion

        [HttpGet]
        public JsonResult ProfilePictureDelete()
        {
            Entity.User user__ = (Entity.User)Session[Resources.AdminSessionUsers];

            BusinessLogic.Module.User.Users BlObject = new BusinessLogic.Module.User.Users();


            
            Entity.User user_ = new Entity.User();
            if (BlObject.ProfilePcitureDelete(user__.UserID))
            {
                user_ = BlObject.GetUserbyUserId(user__.UserID, "UserCheck");
                user_.Role = BlObject.GetUserRoleById(user_.RoleID);
                user_.Password = BusinessLogic.Utility.Decrypt(user_.Password, true);
            }


            Session[REPPortal.Properties.Resources.AdminSessionUsers] = user_;


            return Json(BlObject.ProfilePcitureDelete(user__.UserID), JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetMenuList()
        {
            int?  id = null;
            BusinessLogic.Module.User.Privilege BOUser = new BusinessLogic.Module.User.Privilege();
            BusinessLogic.Module.User.Users blUser = new BusinessLogic.Module.User.Users();
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessObject.Module.User.User _User = new BusinessObject.Module.User.User();
            ViewData["ddlDepartment"] = blDepartment.GetDepartment();
            Entity.User u = new Entity.User();
            List<Entity.User_Role_Privileges_Result> _list = new List<Entity.User_Role_Privileges_Result>();
            if (id == null)
            {
                _list = BOUser.GetUserRole("User", 0, "CREATE");
                u.isDeleted = false;
            }
            else
            {
                u = blUser.GetUserbyUserId((int)id, "MenuCheck");

                u.IsLocked = false;
                if (u.Status == "Active")
                {
                    u.isDeleted = true;
                }
                else
                {
                    u.isDeleted = false;
                }

                _list = BOUser.GetUserRole("User", (int)id, "Update");
            }

            ViewData["ddlRoles"] = BOUser.GetRoles();
            ViewBag.UserRoleMenu = _list;

            if (_User.isManagement == true)
            {
                ViewBag.UserRoleMenuParents = _list.Where(x => x.ModuleID == 1).GroupBy(a => a.MenuTitle).Select(g => g.FirstOrDefault()).ToList();

            }
            else
            {
                ViewBag.UserRoleMenuParents = _list.Where(x => x.ModuleID == 2).GroupBy(a => a.MenuTitle).Select(g => g.FirstOrDefault()).ToList();

            }


            if (id == null)
            {
                ViewBag.Title = RHome.AddUser;
                ViewBag.RequiredMsg = RHome.Required;
            }
            else
            {
                ViewBag.Title = RHome.EditUser;
            }
            Entity.User Loggedin = (Entity.User)Session[Resources.AdminSessionUsers];
            if (u.UserID == Loggedin.UserID)
            {
                ViewBag.LoggedinUser = "DontAllow";
            }
            else
            {
                ViewBag.LoggedinUser = "Allow";
            }
            return Json(u, JsonRequestBehavior.AllowGet);
        }
    }
}
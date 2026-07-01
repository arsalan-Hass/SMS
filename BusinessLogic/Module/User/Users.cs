using Entity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.User
{
    public sealed class Users : DataAccess.Module.User.Users
    {
        #region User Validation
        public string IsValid(string username, string password, string Portal = "")
        {
            try
            {
                bool IsValid = false;


                Entity.User user = base.GetUser(username, "UserCheck");


                if (user != null && Portal == "")
                {
                    if (user.Role.RoleName == "Door to Door")
                    {
                        return "4";
                    }
                    if (user.Password == BusinessLogic.Utility.Encrypt(password, true))
                        IsValid = true;
                }
                 if (user.IsLocked == false)
                {
                    if (IsValid & user.Status == "Active")
                    {
                        base.Update(user.IsMaster,user.UserLoginID, 0, false);
                        return "Login";
                    }
                    else if (IsValid & user.Status == "Inactive")
                    {
                        return "4";
                    }
                    else if (IsValid == false)
                    {
                        if (user.LoginAttempts <4)
                        {
                            base.Update(user.IsMaster, user.UserLoginID, (int)user.LoginAttempts, false);
                            return "4";
                        }
                        else
                        {
                            base.Update(user.IsMaster,user.UserLoginID, (int)user.LoginAttempts, true);
                            return "locked";
                        }
                    }
                 
                }
                else
                {
                    return "locked";
                }
                //  Entity.User user = base.GetUserFromLogin(username, BusinessLogic.Utility.Encrypt(password, true));

                return "Error";
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


        public new  Entity.User CheckUserEmail(string Email)
        {
            try
            {

                return base.CheckUserEmail(Email);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }



        #endregion

        #region Add/Update/Delete


        public int LockRecord(Entity.User CurrentUser)
        {
            try
            {
                if (CurrentUser != null)
                {

                    int Attempt = (int)CurrentUser.LoginAttempts + 1;

                    if (Attempt > 4)
                        base.Update(CurrentUser.IsMaster,CurrentUser.UserLoginID, Attempt, true);
                    else
                        base.Update(CurrentUser.IsMaster,CurrentUser.UserLoginID, Attempt, false);

                    return Attempt;
                }

                return 1;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return 0;
            }
        }


        public bool ChangePass(int userid,string newpassword)
        {
            try
            {
                newpassword =BusinessLogic.Utility.Encrypt(newpassword, true);
                return base.ChangePassword(userid, newpassword);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public bool UpdateUser(BusinessObject.Module.User.User user_)
        {
            try
            {
                if (!string.IsNullOrEmpty(user_.passwordn))
                {
                    user_.Password = BusinessLogic.Utility.Encrypt(user_.passwordn,true);
                }
                else
                {
                    user_.Password = BusinessLogic.Utility.Encrypt(user_.Password, true);
                }

              
       

                return base.UpdateUser(user_.UserID, user_.Email, user_.FirstName,user_.LastName, user_.PhoneNo, user_.Password,user_.PictureSrc,user_.DepartmentId,user_.DivisionID);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }



        public int Save_UserPrivledges(Entity.User user, string privledges,string DomainName)
        {
            try
            {
                List<BusinessObject.Module.User.PrivledgesList> myDeserializedPrivList = (List<BusinessObject.Module.User.PrivledgesList>)Newtonsoft.Json.JsonConvert.DeserializeObject(privledges, typeof(List<BusinessObject.Module.User.PrivledgesList>));

                string privledges_ = CommonFunctions.PrivledgesListToXml(myDeserializedPrivList);
                string password_ = "";
                string status_ = "";
                if ((bool)user.isDeleted)
                {
                    status_ = "Active";
                }
                else
                { 
                    status_ = "Inactive";
                }
                if ((bool)user.IsLocked)
                {
                    int length = 4;
                    const string lowercase = "abcdefghijklmnopqrstuvwxyz";
                    const string uppercase= "ABCDEFGHIJKLMNOPQRSTYUVWXYZ";
                    const string numbers = "0123456789";
                    const string characters = "!@#$%^&*()";
                    StringBuilder res = new StringBuilder();
                    Random rnd = new Random();
                    
                    while (0 < length--)
                    {
                        res.Append(lowercase[rnd.Next(lowercase.Length)]);
                    }
                    length = 4;
                    while (0 < length--)
                    {
                        res.Append(uppercase[rnd.Next(uppercase.Length)]);
                    }
                    length = 4;
                    while (0 < length--)
                    {
                        res.Append(numbers[rnd.Next(numbers.Length)]);
                    }
                    length = 4;
                    while (0 < length--)
                    {
                        res.Append(characters[rnd.Next(characters.Length)]);
                    }
                    string password = res.ToString();


                    password_ = BusinessLogic.Utility.Encrypt(password, true);
                }
                else
                {
                    if (user.UserID == 0)
                        password_ = BusinessLogic.Utility.Encrypt(user.Password, true);

                }


                string typeq = "Create";
                if (user.UserID != 0)
                {
                    typeq = "Update";
                    password_ = user.Password;
                }
                if(user.RoleID ==1)
                {
                    user.DepartmentId = null;
                }               
                int result = base.SaveUserPrivledges(user.FirstName, user.LastName, user.Email, password_, user.RoleID, status_, user.UserLoginID, typeq, user.UserID, user.PhoneNo,user.DepartmentId,user.ModuleID,user.DivisionID, privledges_);
                if (user.UserID == 0)
                {
                    NewUserEmailCredentials(user.FirstName,user.LastName, user.Email, password_, user.UserLoginID, DomainName);
                }
                 
            
                return result;
            
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return 0;
                throw;
            }
        }

        public int Save_EmployeeUserPrivledges(Entity.User user)
        {
            try
            {
              
                string password_ = "";
                string status_ = "";
                if ((bool)user.isDeleted)
                {
                    status_ = "Active";
                }
                else
                {
                    status_ = "Inactive";
                }
                if ((bool)user.IsLocked)
                {
                    int length = 4;
                    const string lowercase = "abcdefghijklmnopqrstuvwxyz";
                    const string uppercase = "ABCDEFGHIJKLMNOPQRSTYUVWXYZ";
                    const string numbers = "0123456789";
                    const string characters = "!@#$%^&*()";
                    StringBuilder res = new StringBuilder();
                    Random rnd = new Random();

                    while (0 < length--)
                    {
                        res.Append(lowercase[rnd.Next(lowercase.Length)]);
                    }
                    length = 4;
                    while (0 < length--)
                    {
                        res.Append(uppercase[rnd.Next(uppercase.Length)]);
                    }
                    length = 4;
                    while (0 < length--)
                    {
                        res.Append(numbers[rnd.Next(numbers.Length)]);
                    }
                    length = 4;
                    while (0 < length--)
                    {
                        res.Append(characters[rnd.Next(characters.Length)]);
                    }
                    string password = res.ToString();


                    password_ = BusinessLogic.Utility.Encrypt(password, true);
                }
                else
                {
                    if (user.UserID == 0)
                        password_ = BusinessLogic.Utility.Encrypt(user.Password, true);

                }

                int result = base.SaveEmployeeUserPrivledges(user.FirstName, user.LastName, user.Email, password_, user.RoleID, status_, user.UserLoginID, user.UserID,user.PhoneNo, user.DepartmentId,user.EmployeeId);

                return result;

            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return 0;
                throw;
            }
        }

        public new string UpdateUserLogs(int userId)
        {
            return base.UpdateUserLogs(userId);
        }

        public new string UserStatusChange(List<BusinessObject.CommonID> myDeserializedObjList,string type_)
        {
            string message = type_ == "Change Status" ? "You can not change status of your own user" : "You can not delete your own user";
            if (type_== "send credentials")
            {
                foreach (var item in myDeserializedObjList)
                {
                    var check= EmailCredentials(item.Id);
                    return "true";
               }
                return "true";
            }
            else
            {
                
                Entity.User user__ = (Entity.User)System.Web.HttpContext.Current.Session["AdminRecords"];
                foreach (var item in myDeserializedObjList)
                {
                    if (Convert.ToInt32(item.Id) == user__.UserID)
                    {
                        return message;
                        break;
                    }
                    
                }
                base.UserStatusChange(myDeserializedObjList, type_);
                return "true";
            }
          
        }
        public new bool UnlockUser(int id)
        {
                return base.UnlockUser(id);
        }
        #endregion

        #region Get Objects

        public new Entity.User GetUser(string Id,string locked)
        {
            try
            {
                return base.GetUser(Id,locked);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new  Entity.User GetUserbyUserId(int Id , string MenuCheck)
        {
            try
            {

                return base.GetUserbyUserId(Id,MenuCheck);
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.Role GetUserRoleById(int RoleId)
        {
            try
            {
                return base.GetUserRoleById(RoleId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<GetAllUsers_Result> GetAllUsers()
        {
            try
            {
                return base.GetAllUsers().ToList();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        

        #endregion


        #region Export Users
        //public byte[] Export(BusinessObject.SearchFilter Search,List<BusinessObject.CommonID> list, string TemplateFile, string type_, string ReplaceWith = "bin")
        //{
        //    try
        //    {
        //        Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile, ReplaceWith);
        //        Aspose.Cells.Worksheet sheet = wb.Worksheets[0];

        //        #region Building IdObject List

        //        List<BusinessObject.IdObject> plist = new List<BusinessObject.IdObject>();
        //        BusinessObject.IdObject obj;
        //        foreach (var item in list)
        //        {
        //            obj = new BusinessObject.IdObject();
        //            obj.Id = int.Parse(item.Id);
        //            plist.Add(obj);
        //        }

        //        #endregion

        //        sheet = FillSheet(Search,sheet, plist, type_);

        //        return wb.SaveToStream().ToArray();
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}


        //private Aspose.Cells.Worksheet FillSheet(BusinessObject.SearchFilter Search,Aspose.Cells.Worksheet sheet, List<BusinessObject.IdObject> list,string type)
        //{
        //    try
        //    {
        //        List<Export_GetUsers_Result> _list;
        //        string filterclause = UserListFilter(Search);
        //        _list = base.Export_GetUsers(CommonFunctions.BusinessObjectIdObjectToXml(list), type,filterclause);

        //        int _row = 1;
        //        int _col = 0;

        //        foreach (var item in _list)
        //        {

        //            sheet.Cells[_row, _col++].Value = item.Status;
        //            sheet.Cells[_row, _col++].Value = item.Fullname;
        //            sheet.Cells[_row, _col++].Value = item.UserLoginID;
        //            sheet.Cells[_row, _col++].Value = item.RoleName;
        //            sheet.Cells[_row, _col++].Value = item.Email;
        //            sheet.Cells[_row, _col++].Value = item.lastLogin.HasValue ? item.lastLogin.Value.ToString("ddd, MMM d, yyyy h:mmtt") : "N/A";
        //            sheet.Cells[_row, _col++].Value = item.IsLocked;
        //            _col = 0;
        //            _row++;

        //        }
        //        sheet.Name = "Users";
        //        return sheet;
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}


        #endregion
        //public bool EmailForgotPassword(string Email,bool GenPass)
        //{
        //    BusinessLogic.Module.User.Users blUser = new BusinessLogic.Module.User.Users();
        //    var user = blUser.CheckUserEmail(Email);

        //    if (user != null)
        //    {

        //        try
        //        {
        //            var myString = "";

        //            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];

        //            BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
        //            object EmailObject = GetEmailPath.EmailTemplatePath("User Credentials Email");
        //            string path_ = FolderPath + EmailObject.GetType().GetProperty("Template").GetValue(EmailObject, null);
                    

        //            System.IO.StreamReader reader = new System.IO.StreamReader(path_);

        //            string newpassword = BusinessLogic.Utility.GeneratePassword(8);
        //            string readFile = reader.ReadToEnd();
        //            myString = readFile;
        //            blUser.ChangePass(user.UserID, newpassword);
        //            myString = myString.Replace("$$$PASSWORD$$$", newpassword);
        //            BusinessLogic.Utility.SendMail(ConfigurationManager.AppSettings["From"].ToString(),
        //                                           user.Email,
        //                                           "",
        //                                           "",
        //                                           "Windrose - New User Registration",
        //                                           myString);

        //            reader.Close();
        //            return true;
        //        }
        //        catch (Exception e)
        //        {
        //            return false;
        //            throw;
        //        }


        //    }
        //    else
        //    {
        //        return false;
        //    }

        //}
        string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
        public bool EmailCredentials(string UserID)
        {
            BusinessLogic.Module.User.Users blUser = new BusinessLogic.Module.User.Users();
            var user = blUser.GetUserbyUserId(int.Parse(UserID), "MenuCheck");
            string password_ = BusinessLogic.Utility.Decrypt(user.Password, true);
            if (user != null)
            {

                try
                {
                    var myString = "";
                    BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                    //object EmailObject = GetEmailPath.EmailTemplatePath("User Credentials Email");
                    //string path_ = FolderPath + EmailObject.GetType().GetProperty("Template").GetValue(EmailObject, null);

                    //Dynamic Path Pending
                    //var path_ = Server.MapPath(@"\Templates\ForgetPassword.htm");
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
                    return true;
                }
                catch (Exception e)
                {

                    throw e;
                }


            }
            else
            {
                return false;
            }

        }

        #region GetRoleNames
        public new dynamic GetRolesNames()
        {
            try
            {
                return base.GetRolesNames();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        #endregion

        #region GetSearchResult
        //public new List<UsersAutoFillSearch_Result> UsersAutoFillSearch(BusinessObject.SearchFilter Search)
        //{
        //    try
        //    {
        //        string SearchClause = UserListFilter(Search);
        //        return base.UsersAutoFillSearch(SearchClause);

        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        return null;
        //    }
        //}
        #endregion

        #region CreateSearchClauseForFilter
        private string UserListFilter(BusinessObject.SearchFilter Search)
        {
            string clause = "WHERE U.isDeleted!='1'";
            string statusclause;
            List<string> Status = new List<string>();
            if (Search.RoleIdFilter != null)
            {
                clause += " AND R.RoleID = " + Search.RoleIdFilter;
            }
            
            if (Search.ActiveStatusFilter == true && Search.InactiveStatusFilter == true)
            {
                
            }
            
            else if (Search.InactiveStatusFilter == true)
            {
                clause += "AND U.STATUS = 'Inactive' ";
            }
            else if (Search.ActiveStatusFilter == true)
            {
                clause += "AND U.STATUS = 'Active' ";
            }

            if (string.IsNullOrEmpty(Search.Searchtext))
            {

            }
            else
            {
                    clause += " AND ( Concat(U.[FirstName],' ',U.[LastName]) LIKE '%" + Search.Searchtext + "%' OR U.[Email] LIKE '%" + Search.Searchtext + "%' OR U.[UserLoginID] LIKE '%" + Search.Searchtext + "%' )";
            }
            return clause;
        }
        #endregion

        public bool NewUserEmailCredentials(string UserName, string LastName, string Email, string Password, string UserId, string Domain)
        {
            BusinessLogic.Module.User.Users blUser = new BusinessLogic.Module.User.Users();
            try
            {
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                //object EmailObject = GetEmailPath.EmailTemplatePath("New User Access");
                //string path_ = FolderPath + (string)EmailObject.GetType().GetProperty("Template").GetValue(EmailObject, null);

                string password_ = BusinessLogic.Utility.Decrypt(Password, true);
                //Dynamic Path Pending
                //var path_ = Server.MapPath(@"\Templates\ForgetPassword.htm");
                string path_ = FolderPath + "Email/User/NewUserEmail.html";
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                myString = readFile;
                myString = myString.Replace("$$$PASSWORD$$$", password_);
                myString = myString.Replace("$$$FIRSTNAME$$$", UserName);
                myString = myString.Replace("$$$USERNAME$$$", UserId);
                myString = myString.Replace("$$$URL$$$", Domain);
                myString = myString.Replace("$$$URLLINK$$$", Domain);

                BusinessLogic.Utility.SendMail(ConfigurationManager.AppSettings["From"].ToString(),
                                                   Email,
                                                   "",
                                                   "",
                                                    "Inventory Management Access",
                                                   myString);
                reader.Close();
                return true;
            }
            catch (Exception e)
            {
                return false;
                throw;
            }


        }
        public bool ProfilePcitureDelete(int Uid)
        {

            return base.ProfilePictureDelete(Uid);
        }
    }

}

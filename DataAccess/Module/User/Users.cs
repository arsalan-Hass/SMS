using Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.User
{
    public  class Users : DataAccess.Base
    {
        protected Entity.User GetUser(string Id,string locked)
        {
            Entity.User User_ = new Entity.User();
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    if (locked == "locked")
                    {
                        User_ = context.Users.Where(u => u.UserLoginID == Id && u.isDeleted == false && u.Status == "Active").Include(x => x.Role).FirstOrDefault();
                        return User_;
                    }
                    else if (locked == "check")
                    {
                        User_ = context.Users.Where(u => u.UserLoginID == Id).Include(x => x.Role).FirstOrDefault();
                        return User_;
                    }
                    else
                    {
                        User_ = context.Users.Where(u => u.UserLoginID == DbFunctions.AsUnicode(Id).TrimStart() && u.isDeleted == false && u.IsLocked == false && u.Status == "Active").Include(x=>x.Role).FirstOrDefault();
                        return User_;
                    }
                  
                }

            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        protected Entity.User GetUserbyUserId(int Id,string MenuCheck)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (MenuCheck == "UserCheck")
                    {
                        return context.Users.Where(u => u.UserID == Id && u.isDeleted == false && u.IsLocked == false).FirstOrDefault();
                    }
                    if (MenuCheck == "MenuCheck")
                    {
                        return context.Users.Where(u => u.UserID == Id).FirstOrDefault();
                    }
                    else
                    {
                        return null;
                    }
                    
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        protected Entity.Role GetUserRoleById(int RoleId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Roles.Where(u => u.RoleID == RoleId).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        protected bool Update(bool? IsMaster, string UserId, int Attempt = 0 , bool IsLocked = false)
        {
            try
            {
                if (IsMaster != true)
                {
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        Entity.User obj = context.Users.Where(x => x.UserLoginID == DbFunctions.AsUnicode(UserId) && x.isDeleted == false && x.isDeleted == false && x.Status == "Active").FirstOrDefault();
                        obj.LoginAttempts = Attempt + 1;
                        obj.IsLocked = IsLocked;
                        context.SaveChanges();

                        return true;
                    }
                }
                else
                {
                    return false;
                }
              
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        protected Entity.User CheckUserEmail(string email)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    Entity.User user = (from r in context.Users
                                                   where r.Email == email
                                                   select r).FirstOrDefault();
                    return user;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        protected bool ChangePassword(int userid,string pass)
        {
            try
            {
                
                using (var context = new Entity.InventoryManagementEntities())
                {
                    Entity.User user = (from r in context.Users
                                                   where r.UserID == userid
                                                   select r).FirstOrDefault();
                    user.Password = pass;
                    context.SaveChanges();
                    
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        protected bool UpdateUser(int userid, string email, string firstname, string lastname, string phone,string password,string picturesoruce , Nullable<int> DepartmentId,Nullable<int> DivisionID)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    Entity.User user = (from r in context.Users
                                                   where r.UserID == userid
                                                   select r).FirstOrDefault();
                    
                    user.Email = email;
                    user.FirstName = firstname;
                    user.LastName = lastname;
                    user.Password = password;
                    user.PhoneNo = phone;
                    user.DepartmentId = DepartmentId;
                    user.DivisionID = DivisionID;
                    if (!string.IsNullOrEmpty( picturesoruce))
                    {
                        user.ProfilePictureURL = picturesoruce;
                    }

                    //context.Users.Add(user);
                    context.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public string UpdateUserLogs(int userid)
        {
            try
            {
                string result = "";
                using (var context = new Entity.InventoryManagementEntities())
                {
                    Entity.User _Exist = context.Users.Where(x => x.UserID == userid).FirstOrDefault();
                        _Exist.LastLogin = DateTime.Now;
                        context.SaveChanges();
                        result = "Success";
                   
                }

                return result;
            }
            catch (Exception ex)
            {
                return "Fail";
            }
        }
        protected int SaveUserPrivledges(string firstName, string lastName, string email, string password, Nullable<int> roleId, string status, string loginID, string typeQ, int userid,string phoneno,Nullable<int> DepartmentId, Nullable<int> ModuleID, Nullable<int> DivisionID, string privledges)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    base.Save_UserPrivledges(firstName, lastName, email, password, roleId, status, loginID, typeQ,userid,phoneno,DepartmentId ,ModuleID, DivisionID, privledges, OutputId);
                    return (int)OutputId.Value;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return 0;
                throw;
            }
        }

        protected int SaveEmployeeUserPrivledges(string firstName, string lastName, string email, string password, Nullable<int> roleId, string status, string loginID, int userid, string phoneno, Nullable<int> DepartmentId, Nullable<int> EmployeeId)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    base.Save_EmployeeUserPrivledges(firstName, lastName, email, password, roleId, status, loginID, userid, phoneno, DepartmentId, EmployeeId, OutputId);
                    return (int)OutputId.Value;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return 0;
                throw;
            }
        }


        //protected List<Export_GetUsers_Result> Export_GetUsers(string userlist, string type,string filter)
        //{
        //    try
        //    {

        //        using (var context = new Entity.InventoryManagementEntities())
        //        {
        //            return base.Export_GetUsers(userlist, type,filter).ToList(); ;

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        return null;
        //        throw;
        //    }
        //}
        protected bool UserStatusChange(List<BusinessObject.CommonID> lst, string type)
        {
            try
            {
              
                using (var context = new Entity.InventoryManagementEntities())
                {
                    foreach (var item in lst)
                    {
                        int _UserID = int.Parse(item.Id);
                        Entity.User obj = context.Users.Where(x => x.UserID == _UserID).FirstOrDefault();

                        

                        if (type == "Delete")
                        {
                            obj.isDeleted = true;
                        }
                        else
                        {
                            if (obj.Status == "Active")
                                obj.Status =  "Inactive";
                            else
                                obj.Status = "Active";
                        }

                        context.SaveChanges();
                    }

                    return true;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        protected bool UnlockUser(int _UserID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                        Entity.User obj = context.Users.Where(x => x.UserID == _UserID).FirstOrDefault();
                        if (obj.IsLocked == null || obj.IsLocked == true)
                        {
                            obj.IsLocked = false;
                        obj.LoginAttempts = 0;
                        }
                        else
                        {
                        obj.IsLocked = true;
                        }  
                        context.SaveChanges();
                    return true;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        //protected Entity.User GetUserFromLogin(string username, string password)
        //{

        //    Entity.User User_ = new Entity.User();
        //    try
        //    {
        //        using (var context = new Entity.InventoryManagementEntities())
        //        {

        //                User_ = context.Users.Where(u => u.UserLoginID == username && u.Password == password && u.Status == "Active" && u.IsLocked == false).FirstOrDefault();
        //                User_.Role = context.Roles.Where(u => u.RoleID == User_.RoleID).FirstOrDefault();
        //                return User_;
        //        }

        //    }
        //    catch (Exception)
        //    {
        //        return null;
                
        //    }
        //}

        #region GetRoleNames
        protected dynamic GetRolesNames()
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.Roles.Select(x => new { Role = x.RoleName , Id = x.RoleID}).ToList();
                    //context.Utilities.Select(x => new { x.UtilityName, x.UtilityId }).ToList();
                    return List;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region GetSearchResult
        //protected new List<UsersAutoFillSearch_Result> UsersAutoFillSearch(string Search)
        //{
        //    try
        //    {

        //        using (var context = new Entity.InventoryManagementEntities())
        //        {
                    
        //            return base.UsersAutoFillSearch(Search).ToList();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}
        #endregion

        protected bool ProfilePictureDelete(int Uid)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var User = context.Users.Where(x => x.UserID == Uid).First();
                    User.ProfilePictureURL = "";
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}

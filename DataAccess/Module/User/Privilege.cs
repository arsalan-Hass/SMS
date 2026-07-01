using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.User
{
    public class Privilege : Base
    {

        #region Menu
        public List<Entity.GetMenuByPrivilages_Result> GetMenuByPrivilages(string Type, int RefId)
        {
            try
            {
                return base.GetMenuByPrivilages(Type, RefId).ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        #endregion
        protected List<Entity.Role> GetRoles()
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Roles.ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public List<Entity.User_Role_Privileges_Result> GetUserRole(string Type, int RefID, string Event)
        {
            try
            {
                List<Entity.User_Role_Privileges_Result> _obj = new List<Entity.User_Role_Privileges_Result>();
                using (var context = new Entity.InventoryManagementEntities())
                {
                    _obj = context.User_Role_Privileges(Type, RefID, Event).ToList();
                }
                return _obj;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}

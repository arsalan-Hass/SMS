using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;

namespace BusinessLogic.Module.User
{

   public class Privilege : DataAccess.Module.User.Privilege
    {
        #region Menu
        public new List<GetMenuByPrivilages_Result> GetMenuByPrivilages(string Type, int RefId)
        {
            return base.GetMenuByPrivilages(Type, RefId);
        }

        public new List<Entity.Role> GetRoles()
        {
            return base.GetRoles();
        }

        public new List<Entity.User_Role_Privileges_Result> GetUserRole(string Type, int RefID, string Event)
        {
            try
            {
                List<Entity.User_Role_Privileges_Result> _obj = new List<Entity.User_Role_Privileges_Result>();

                _obj = base.GetUserRole(Type, RefID, Event);
                return _obj;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        #endregion
    }
}

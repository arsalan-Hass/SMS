using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.User
{
    public partial class UserRolePrivileges
    {
        public string Type { get; set; }
        public int RefId { get; set; }
        public int DetId { get; set; }
        public bool View { get; set; }
        public bool Edit { get; set; }
        public bool Dele { get; set; }

    }
}

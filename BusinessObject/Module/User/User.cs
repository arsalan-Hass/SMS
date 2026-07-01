using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Threading.Tasks;

namespace BusinessObject.Module.User
{
    public partial class User
    {
        public int UserID { get; set; }
              
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public string UserRole { get; set; }

        public string UserLoginID { get; set; }

        public string OldPassword { get; set; }
        public string passwordn { get; set; }
        public string Password { get; set; }
        public string PictureSrc { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public bool isManagement { get; set; }
        public Nullable<int> DivisionID { get; set; }

    }

    public partial class UserList
    {
        public int UserID { get; set; }

        public string UserLoginID { get; set; }

        public string FirstName { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsLocked { get; set; }
        public bool isDeleted { get; set; }
        public string RoleName { get; set; }
        public string Email { get; set; }



    }
    public class PrivledgesList
    {
        
        public string Id { get; set; }
        public string Privledge { get; set; }
    }


}

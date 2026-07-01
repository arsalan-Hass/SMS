using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.User
{
    public partial class Privilege
    {
        public int PrivilegeID { get; set; }

       
        public string Type { get; set; }

        public int ReferenceID { get; set; }

        public int? DetailID { get; set; }

        public bool? ViewPermission { get; set; }

        public bool? ReadPermission { get; set; }

        public bool? WritePermission { get; set; }

        public bool? DeletePermission { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public virtual MenuDetail MenuDetail { get; set; }
    }
}

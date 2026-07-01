using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.User
{
    public partial class Form
    {
        public Form()
        {
            MenuDetails = new HashSet<MenuDetail>();
        }

        public int FormID { get; set; }

      
        public string FormName { get; set; }

        public string Status { get; set; }

   
        public string TargetLink { get; set; }

        public virtual ICollection<MenuDetail> MenuDetails { get; set; }
    }
}

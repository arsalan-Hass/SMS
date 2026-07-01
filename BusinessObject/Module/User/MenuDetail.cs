using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.User
{
    public partial class MenuDetail
    {
        public MenuDetail()
        {
            Privileges = new HashSet<Privilege>();
        }

       
        public int DetailID { get; set; }

        public int MenuID { get; set; }

        public string Title { get; set; }

   
        public string Description { get; set; }

        public int? FormID { get; set; }

        public int? SortOrder { get; set; }

        public virtual Form Form { get; set; }

        public virtual Menu Menu { get; set; }

        public virtual ICollection<Privilege> Privileges { get; set; }
    }
}

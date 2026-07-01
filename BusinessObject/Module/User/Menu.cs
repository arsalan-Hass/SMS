using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.User
{
    public partial class Menu
    {
        public Menu()
        {
            MenuDetails = new HashSet<MenuDetail>();
        }

        public int MenuID { get; set; }

     
        public string MenuTitle { get; set; }

      
        public string Description { get; set; }

      
        public string Status { get; set; }

        public int? SortOrder { get; set; }

        public virtual ICollection<MenuDetail> MenuDetails { get; set; }
    }
}

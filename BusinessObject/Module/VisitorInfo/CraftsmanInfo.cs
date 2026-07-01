using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.VisitorInfo
{
    public class CraftsmanInfo
    {
        public Entity.CraftsmanInfoMaster CraftsmanInfoMaster { get; set; }
        public List<Entity.CraftsmanInfoDetail> CraftsmanInfoDetails { get; set; }
        public List<Entity.Department> Department { get; set; }
        public string PictureSrc { get; set; }
        public List<Entity.CraftsmanInfoItemDeatil> CraftsmanInfoItemDeatils { get; set; }
    }
}

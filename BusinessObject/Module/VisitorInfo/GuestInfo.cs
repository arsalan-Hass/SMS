using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.VisitorInfo
{
    public class GuestInfo
    {
        public string GuestInfoType { get; set; }
        public Entity.GuestInfoMaster GuestInfoMaster { get; set; }
        public List<Entity.GuestInfoDetail> GuestInfoDetails { get; set; }
        public List<Entity.Department> Department { get; set; }
        public string PictureSrc { get; set; }
        public List<Entity.GuestInfoItemDeatil> GuestInfoItemDeatils { get; set; }
    }
}

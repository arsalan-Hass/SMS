using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.VisitorInfo
{
    public class WorkerLeavesInfo
    {
        public Entity.WorkerLeavesInfo WorkerLeavesInfoMasters { get; set; }
        public List<Entity.WorkerLeavesInfoDetail> WorkerLeavesInfoDetails { get; set; }
        public List<Entity.Department> Department { get; set; }
        public string PictureSrc { get; set; }
        public List<Entity.WorkerLeavesItemDeatil> WorkerLeavesInfoItemDeatils { get; set; }
        public string DateLeaveFrom { get; set; }
        public string DateLeaveTo { get; set; }      
        public string DepartureDate { get; set; }
        public string ReturnDate { get; set; }

    }
}

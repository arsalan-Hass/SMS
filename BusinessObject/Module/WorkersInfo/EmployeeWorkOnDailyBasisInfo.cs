using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.WorkersInfo
{
    public class EmployeeWorkOnDailyBasisInfo
    {
        public Entity.EmployeeWorkOnDailyBasisMaster EmployeeWorkOnDailyBasisMaster { get; set; }
        public Entity.EmployeeWorkOnDailyBasisDetail EmployeeWorkOnDailyBasisDetail { get; set; }
        public List<Entity.Department> Department { get; set; }
        public string PictureSrc { get; set; }

    }
}

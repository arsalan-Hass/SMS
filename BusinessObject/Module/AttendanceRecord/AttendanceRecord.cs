using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.AttendanceRecord
{
    public class AttendanceRecord
    {
        public Entity.AttendanceMasterRecord AttendanceMasterRecords { get; set; }

        public Entity.StaffLeaveRecordDetail StaffLeaveRecordDetails { get; set; }

        public string JamiaLocation { get; set; }
       
    }


}

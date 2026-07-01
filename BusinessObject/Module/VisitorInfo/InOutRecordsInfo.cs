using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.VisitorInfo
{
    public class InOutRecordsInfo
    {
        public Entity.InOutRecordMaster InOutRecordMasters { get; set; }
        public string InOutRecordStatusType { get; set; }
        public string InOutRecordStatusAffairs { get; set; }

    }
}

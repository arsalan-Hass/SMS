using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.SalaryCreate
{
    public class EmployeeRecord
    {
        public Entity.EmployeeMasterRecord EmployeeMasterRecords { get; set; }

        public Entity.SalaryMasterRecord SalaryMasterRecords { get; set; }

        public Entity.AllowanceRecordInfo AllowanceRecordInfos { get; set; }

        public Entity.DeductionRecordInfo DeductionRecordInfos { get; set; }
    }
}

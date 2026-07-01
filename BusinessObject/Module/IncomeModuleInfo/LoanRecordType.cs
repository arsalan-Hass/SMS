using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.IncomeModuleInfo
{
    public class LoanRecordType
    {
        public Entity.LoanRecordTypeMaster LoanRecordTypeMasters { get; set; }

        public List<Entity.Currency> Currency { get; set; }

        public Entity.AmountRecordsInfo AmountRecordsInfos { get; set; }
    }
}

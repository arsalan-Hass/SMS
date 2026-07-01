using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.JournalVoucher
{
    public class MonthlySalaryTransfer
    {
        public Entity.MonthlySalaryTransferMaster MonthlySalaryTransferMaster { get; set; }
        public Entity.MonthlySalaryTransferDetail MonthlySalaryTransferDetail { get; set; }

        public string MonthlySalaryAccountNoTo { get; set; }
        public string MonthlySalaryAccountTitleTo  { get; set; }

    }
}

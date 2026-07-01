using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.JournalVoucher
{
    public class CashInterAccountTransfer
    {
        public Entity.CashInterAccountTransferMaster CashInterAccountTransferMaster { get; set; }
        public Entity.CashInterAccountTransferDetail CashInterAccountTransferDetail { get; set; }
        public string CashInterTransferAccountNoTo { get; set; }
        public string CashInterTransferAccountTitleTo { get; set; }
        public decimal CashInterTransferAmountTo  { get; set; }
        public decimal TotalAmountBalance { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.JournalVoucher
{
    public class CashDepositAccount
    {
        public Entity.CashDepositAccountMaster CashDepositAccountMaster { get; set; }
        public Entity.CashDepositAccountDetail CashDepositAccountDetail { get; set; }
        public List<Entity.Currency> Currency { get; set; }
        public string AccountBalance { get; set; }
    }
}

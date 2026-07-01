using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.JournalVoucher
{
    public class CashPaymentAccount
    {
        public Entity.CashPaymentAccountMaster CashPaymentAccountMaster { get; set; }
        public Entity.CashPaymentAccountDetail CashPaymentAccountDetail { get; set; }
        public List<Entity.Currency> Currency { get; set; }
        public string AccountBalance { get; set; }

    }
}

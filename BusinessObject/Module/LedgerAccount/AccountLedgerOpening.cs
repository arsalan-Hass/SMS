using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.LedgerAccount
{
    public class AccountLedgerOpening
    {
        public Entity.GeneralLedgerAccount GeneralLedgerAccounts { get; set; }
        public List<Entity.Currency> Currency { get; set; }
        public List<Entity.Supplier> Supplier { get; set; }
        public string type { get; set; }
        public bool isCreditChecked { get; set; }
        public int SupplierIDs { get; set; }
        public bool IsSupplierCheck { get; set; }

    }
}

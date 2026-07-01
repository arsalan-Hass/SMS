using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.LedgerAccount
{
   public class AccountLedgerTransfer
    {
        public Entity.GeneralLedgerAccountTransfer GLAccountTransfer { get; set; }
        public List<Entity.Currency> Currency { get; set; }
        public string GLAccountBalance { get; set; }
        public string type { get; set; }
    }
}

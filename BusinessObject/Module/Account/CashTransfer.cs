using System.Collections.Generic;

namespace BusinessObject.Module.Account
{
    public class CashTransfer
    {
        public Entity.AccountCashTransfer CashTransfers { get; set; }
        public List<Entity.Currency> Currency { get; set; }
        public string AccountBalance { get; set; }
    }
}
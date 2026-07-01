using System.Collections.Generic;

namespace BusinessObject.Module.Account
{
    public class CashWithdrawal
    {
        public Entity.AccountCashWithDrawal CashWithdrawals { get; set; }
        public List<Entity.Currency> Currency { get; set; }
        public string DepositorCNIC { get; set; }
        public string TransationStatus { get; set; }
        public string CurrancyName { get; set; }
        public string AccountBalance { get; set; }
        public string type { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
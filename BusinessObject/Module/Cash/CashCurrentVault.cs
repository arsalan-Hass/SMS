using System.Collections.Generic;

namespace BusinessObject.Module.Cash
{
    public class CashCurrentVault
    {
        public Entity.CashCurrentVault CashCurrentVaults { get; set; }
        public Entity.CurrencyNote CurrencyNotes { get; set; }
        public List<Entity.Currency> Currency { get; set; }
        public string Date { get; set; }
    }
}
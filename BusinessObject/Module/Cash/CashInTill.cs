using System.Collections.Generic;

namespace BusinessObject.Module.Cash
{
    public class CashInTill
    {
        public Entity.CashTill CashTills { get; set; }
        public Entity.CurrencyNoteTransation CurrencyNoteTransations { get; set; }
        public List<Entity.Currency> Currency { get; set; }
        public string TotalAmount { get; set; }
        public string Difference { get; set; }
    }
}
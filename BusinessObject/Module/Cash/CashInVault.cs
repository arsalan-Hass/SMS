using System;
using System.Collections.Generic;

namespace BusinessObject.Module.Cash
{
    public class CashInVault
    {
        public Entity.CashVault CashVaults { get; set; }
        public Entity.CurrencyNoteTransation CurrencyNoteTransations { get; set; }
        public List<Entity.Currency> Currency { get; set; }
        public string TotalAmount { get; set; }
        public string Difference { get; set; }
        public Nullable<int> DNote1 { get; set; }
        public Nullable<int> DNote2 { get; set; }
        public Nullable<int> DNote5 { get; set; }
        public Nullable<int> DNote10 { get; set; }
        public Nullable<int> DNote20 { get; set; }
        public Nullable<int> DNote50 { get; set; }
        public Nullable<int> DNote100 { get; set; }
        public Nullable<int> DNote200 { get; set; }
        public Nullable<int> DNote500 { get; set; }
        public Nullable<int> DNote1000 { get; set; }
        public Nullable<int> DNote5000 { get; set; }
        public Nullable<decimal> DAmount { get; set; }
    }
}
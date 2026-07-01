using System;
using System.Collections.Generic;

namespace BusinessObject.Module.Account
{
    public class FeeCollection
    {
        public Entity.FeeCollection FeeCollections { get; set; }
        public List<Entity.Currency> Currency { get; set; }
        public Nullable<System.DateTime> FromDate2 { get; set; }
        public Nullable<System.DateTime> ToDate2 { get; set; }
        public string AccountTitle { get; set; }
        public string AccountBalance { get; set; }
        public string Type { get; set; }
        public string GLAccountNumber { get; set; }
        public string FatherName { get; set; }
        public string CurrentAddress { get; set; }
        public string AdmissionDate { get; set; }
    }
}
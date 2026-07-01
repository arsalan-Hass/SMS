using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.Supplier
{
   public class Supplier
    {
        public int? ID { get; set; }
        public string CompanyName { get; set; }
        public string ContactPerson { get; set; }
        public string Address { get; set; }
        public string ContactNumber1 { get; set; }
        public string ContactNumber2 { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string Status { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        public bool isChecked { get; set; }
        public string SupplierCode { get; set; }
        public string SupplierTypes { get; set; }
        public bool isSupplierTypeChecked { get; set; }



    }
}

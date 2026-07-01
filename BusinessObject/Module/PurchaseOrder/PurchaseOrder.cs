using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.PurchaseOrder
{
   public class PurchaseOrder 
    {
        public Entity.PurchaseOrderMaster PurchaseOrderMaster { get; set; }
        public Entity.PurchaseOrderDetail PurchaseOrderDetail { get; set; }
        public string Type { get; set; }
        public bool isSupplierTypeChecked { get; set; }
        public string AssetStatus { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime? RepairReturnDate { get; set; }
    }
}

using System.Collections.Generic;

namespace BusinessObject.Module.POS
{
    public class POSPayment
    {
        public Entity.POSPayment POSPayments { get; set; }
        public List<Entity.GeneralLedgerAccount> GLAccount { get; set; }
        public string PictureSrc { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Classes { get; set; }
        public string AccountNumber { get; set; }
        public string DepartmentName { get; set; }
        public decimal? Balance { get; set; }
        public string SignatureSrc { get; set; }
        public int? ItemID { get; set; }       
        public decimal? Quantity { get; set; }
        public string UnitMeasures { get; set; }
        public decimal? ItemInStock { get; set; }
        public decimal? Rate { get; set; }
        public decimal? TotalAmount { get; set; }
        public string ItemBarCode { get; set; }
        public int? DepartmentId { get; set; }
    }
}
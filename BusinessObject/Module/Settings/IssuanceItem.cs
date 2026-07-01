using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.Settings
{
   public class IssuanceItem
    {
        public string ItemIssuanceCode { get; set; }
        public int ItemIssuanceID { get; set; }
        public int ItemID { get; set; }
        public int? ItemTypeID { get; set; }
        public int? ItemSubTypeID { get; set; }
        public decimal? Quantity { get; set; }
        public int IssueBy { get; set; }
        public int IssuedTo { get; set; }
        public int? UnitID { get; set; }
        public int? DivisionID { get; set; }
        public int? DepartmentID { get; set; }
        public int? JobTitleID { get; set; }
        public int EmployeeID { get; set; }
        public string RequestNumber { get; set; }
        public string UnitMeasures { get; set; }
        public string Explanation { get; set; }
        public string IssuanceReceiptNo { get; set; }
        public string SerialNo { get; set; }
        public decimal? TotalAmount { get; set; }
        public string IssuanceProcess { get; set; }
        public int ApprovedBy { get; set; }
        public decimal? ItemInStock { get; set; }
        public System.DateTime IssuanceStockDate { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string AdjustmentOrderNo { get; set; }
        public int? DiscountRate { get; set; }
        public decimal? IssuanceAmountReceived { get; set; }
       
    }
}

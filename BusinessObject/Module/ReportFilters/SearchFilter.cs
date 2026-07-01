using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.ReportFilters
{
   public class SearchFilter
    {
        public string FilterFor { get; set; }
        public string Status { get; set; }
        public int ItemType{ get; set; }
        public int ItemSubType{ get; set; }
        public string UnitMeasures { get; set; }
        public string DateStart { get; set; }
        public string DateEnd { get; set; }
        public int Unit { get; set; }
        public int Job { get; set; }
        public int Department { get; set; }
        public int IssuedBy { get; set; }
        public int IssuedTo { get; set; }
        public int Items { get; set; }
        public int OrderStatus { get; set; }
        public int ReportType { get; set; }
        public int OrderBy { get; set; }
        public int ApprovedBy { get; set; }
        public string IssuanceReceiptNo { get; set; }
        public int IssuranceReceivedReport { get; set; }
        public string IssuanceProcess { get; set; }
        public string Discount { get; set; }
        public string OrderNumber { get; set; }
        public decimal? MinItemInStock { get; set; }
        public decimal? MaxItemInStock { get; set; }
        public bool isCheckedFastMovingItem { get; set; }
        public string IsFastMovingItem { get; set; }
        public bool isCheckedStockOutItem { get; set; }
        public string SupplierTypes { get; set; }
        public Nullable<int> SectionID { get; set; }
        public Nullable<int> ServicesId { get; set; }
        public Nullable<int> AssetId { get; set; }
        public Nullable<int> ExpensePaymentTitleID { get; set; }
        public string RequestNumber { get; set; }


    }
}

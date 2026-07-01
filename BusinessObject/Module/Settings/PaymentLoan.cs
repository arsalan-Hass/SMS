using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.Settings
{
   public class PaymentLoan
    {
        public int PaymentLoanId { get; set; }
        public string PaymentLoanCode { get; set; }
        public string PaymentIssuanceNo { get; set; }
        public string PaymentIssuanceProcess { get; set; }
        public decimal? PaymentTotalIssuance { get; set; }
        public decimal? PaymentPaidAmount { get; set; }
        public decimal? PaymentCurrentAmount { get; set; }
        public decimal? PaymentTotalReceivedAmount { get; set; }
        public decimal? PaymentBalanceAmount { get; set; }
        public System.DateTime PaymentReceivedDate { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public string PaymentPayerName { get; set; }
    }
}

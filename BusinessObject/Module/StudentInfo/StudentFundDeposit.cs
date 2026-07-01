using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BusinessObject.Module.StudentInfo
{
    public class StudentFundDeposit
    {
        public int StudentFundDepositID { get; set; }
        public string StudentFundDepositCode { get; set; }
        public int StudentID { get; set; }
        public string StudentCode { get; set; }

        public string StudentName { get; set; }
        public Nullable<System.DateTime> DateOfRemittance { get; set; }
        public Nullable<decimal> StudentFundDepositAmount { get; set; }
        public string StudentFundDepositTransID { get; set; }
        public string ResponseName { get; set; }
        public Nullable<System.DateTime> DateOfEnrollment { get; set; }
        public Nullable<System.DateTime> DateOfReceive { get; set; }
        public string ReceiptNo { get; set; }
        public string RecoveryEntry { get; set; }
        public string CashSenderName { get; set; }
        public string CashSenderMobileNo { get; set; }
        public string Notes { get; set; }
        public string Gender { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        public Nullable<System.DateTime> CreatedAt { get; set; }
        public Nullable<System.DateTime> ModifiedAt { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }


      
        public string StudentFatherName { get; set; }
        public string Class { get; set; }
        public string Area { get; set; }

        public List<ViewModelStudentFundDepositItemDeatil> StudentFundDepositItemDeatils { get; set; }
    }
    public class ViewModelStudentFundDepositItemDeatil
    {
        public int StudentFundDepositItemDetailID { get; set; }
        public int StudentFundDepositID { get; set; }
        public string StudentFundDepositItemName { get; set; }
        public string StudentFundDepositWherSafeURL { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        public Nullable<System.DateTime> CreatedAt { get; set; }
        public Nullable<System.DateTime> ModifiedAt { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public HttpPostedFileBase WhereToSafeURL { get; set; }
    }
}

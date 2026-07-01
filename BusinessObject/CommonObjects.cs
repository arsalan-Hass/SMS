using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject
{
    public class DropDown
    {
        public string value { get; set; }
        public string text { get; set; }
    }
    public class SearchFilter
    {
        // Activity Log Filter
        public string SectionFilter { get; set; }
        public string PageFilter { get; set; }
        public string UserIdFilter { get; set; }
        public string Roles { get; set; }

        // Promo List Filter Prop
        public string Searchtext { get; set; }
        public string BrokerAccessFilter { get; set; }
        public DateTime? StartDateFilter { get; set; }
        public DateTime? ExpireDateFilter { get; set; }

        // Common Search Statuses
        public bool? ActiveStatusFilter { get; set; }
        public bool? InactiveStatusFilter { get; set; }

        public bool? CompleteStatusFilter { get; set; }
        public bool? EmailedStatusFilter { get; set; }
        public bool? PendingStatusFilter { get; set; }
        public bool? FailedStatusFilter { get; set; }
        public bool? LateStatusFilter { get; set; }
        public bool? DeclinedStatusFilter { get; set; }

        // User List Search Filter Prop
        public int? RoleIdFilter { get; set; }

        // Product List Search Filter Prop
        public int? FilterProductType { get; set; }

        // Broker Search Props
        public string Master { get; set; }
        public string Agent { get; set; }
        public string SubAgent { get; set; }


        // Common Search Props
        public DateTime? FilterArchiveStartDate { get; set; }
        public DateTime? FilterArhiveEndDate { get; set; }

        public DateTime? ActualArchiveStartDate { get; set; }
        public DateTime? ActualArhiveEndDate { get; set; }

        public int? FilterUtilityId { get; set; }
        public int? FilterTermMin { get; set; }
        public int? FilterTermMax { get; set; }
        public int? FilterProductId { get; set; }
        public int? FilterPromoCodeId { get; set; }

    }
    public class CommonObjects
    {
    }
    public class CommonID
    {

        public string Id { get; set; }

    }
    public class PromoImport
    {

        public string Id { get; set; }
        public string Action { get; set; }
    }
    public class EnrollmentDeserialize
    {

        public int Id { get; set; }
        public string Action { get; set; }
    }
    public class PromoImportAddEdit
    {
        public int Id { get; set; }
        public int? Amount { get; set; }
        public int ApplyToAll { get; set; }
        public int BrokerAccess { get; set; }
        public int? BrokerId { get; set; }
        public int CommissionType { get; set; }
        public int CreditCheck { get; set; }
        public string Description { get; set; }
        public int DiscountAdder { get; set; }
        public System.DateTime ExpirationDate { get; set; }
        public int PromoCodeId { get; set; }
        public int Mils { get; set; }
        public int MilsPercent { get; set; }
        public int PromoApplyType { get; set; }
        public int PromoCodeInfo { get; set; }
        public string Promotion { get; set; }
        public string PromotionCode { get; set; }
        public System.DateTime StartDate { get; set; }
        public int State { get; set; }
        public int Status { get; set; }
        public string Terms { get; set; }
        public string UtilityIds { get; set; }
        public int PromoType { get; set; }

    }
    public class ProductImportAddEdit {

        public Nullable<int> productId;
        public Nullable<int> enrollmentTypeId;
        public Nullable<int> customerTypeId;
        public string zone;
        public Nullable<int> statusTypeId;
        public Nullable<int> isBundled;
        public string title;
        public Nullable<int> utilityId;
        public Nullable<int> productCategoryTypeId;
        public string description;
        public string eSGPricePlan;
        public Nullable<int> terms;
        public Nullable<decimal> renewable;
        public string eFLVersion;
        public Nullable<System.DateTime> eFLDate;
        public string productCode;
        public Nullable<int> eTFTypeId;
        public Nullable<int> allowBrokers;
        public Nullable<int> isSpecificBrokers;
        public Nullable<bool> isDuplicate;
        public Nullable<int> duplicateSourceId;
        public Nullable<int> isMarkup;
        public Nullable<int> mils;
        public Nullable<int> createdBy;
        public Nullable<decimal> loadFactorAssumption;
        public Nullable<decimal> eTF;
        public Nullable<decimal> baseCharge;
        public Nullable<decimal> kWHEnergyCharge;
        public Nullable<decimal> kWHRate1;
        public Nullable<decimal> kWHRate2;
        public Nullable<decimal> kWHRate3;
        public Nullable<decimal> minUsageCharge;
        public Nullable<int> t1MinUsage;
        public Nullable<int> t1MaxUsage;
        public Nullable<int> t1Rate;
        public Nullable<int> t2MinUsage;
        public Nullable<int> t2MaxUsage;
        public Nullable<int> t2Rate;
        public Nullable<int> eUCMinUsage;
        public Nullable<int> eUCMaxUsage;
        public Nullable<int> eUCRate;
        public Nullable<decimal> indexedEnergyRate;
        public Nullable<decimal> indexedEnergyCap;
        public Nullable<decimal> additionalEnergyRate_;
        public string productRefID;
        public string Action;
    }
    public class IdObject
    {

        public Int32? Id { get; set; }
    }
    public class PromoTdsps
    {

        public Int32 Id { get; set; }
        public string Status { get; set; }
    }
    public class ExcelImport
    {

        public Int32 Pk { get; set; }
        public List<string> Columnlist { get; set; }
        public List<dynamic> RowsList { get; set; }

    }
    public class TdspHoliday
    {

        public int Id { get; set; }
        public string HolidayName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Action { get; set; }
        public int? tdspID { get; set; }
        public bool? IsActive { get; set; }
        public int? CreatedBy { get; set; }
        public int? ModifiedBy { get; set; }
        public int? HolidayTypeId { get; set; }

    }
    public class SplitName
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string SalutationName { get; set; }

        public static SplitName ParseName(string name)
        {
            SplitName nm = new SplitName();

            string fullName = name;

            if (fullName.Contains(","))
            {
                string[] names = fullName.Split(',');
                nm.LastName = names[0];
                if (names[1].Contains(" "))
                {
                    string[] names2 = names[1].Split(' ');
                    nm.FirstName = names2[1];
                    nm.MiddleName = names2[2];
                }
                else
                {
                    nm.FirstName = names[1];
                }
            }
            else
            {
                if (fullName.Contains(" "))
                {
                    string[] names = fullName.Split(' ');
                    nm.LastName = names[0];
                    nm.FirstName = names[1];
                }
            }

            return nm;
        }
    }
    public class SelectList {
        public string Value { get; set; }
        public string Text { get; set; }
    }
    public partial class DocModel {
        public Document DocumentModel { get; set; }
    }

    public class OrderReceipt{
        public string OrderNo { get; set; }
        public byte[] Pdf{ get; set; }
    }

    public class ItemReceivedOrder
    {

        public string RequestNumber { get; set; }
        public string ItemReceiptNo { get; set; }
        public DateTime? RequestDate { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int? ItemId { get; set; }
        public string Name { get; set; }
        public string UnitMeasures { get; set; }
        public decimal? RequestQuantity { get; set; }
        public decimal? Rate { get; set; }
        public int? SupplierId { get; set; }
        public int? EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public int? ReceivedBy { get; set; }
        public string Explanation { get; set; }
        public int? SectionID { get; set; }
        public string SectionName { get; set; }
        public decimal? Commission { get; set; }
        public decimal? Labor { get; set; }
        public decimal? Fare { get; set; }
        public decimal? Miscellaneous { get; set; }
        public int? DivisionID { get; set; }


    }

    public class IssuanceReceiptItem
    {

       
        public string ID { get; set; }
        public string UnitMeasures { get; set; }
        public decimal? ApprovedQuantity { get; set; }
        public decimal? TotalRate { get; set; }
    }

    public class IssuanceCompleteReturn
    {

        public string ID { get; set; }
        public decimal? ApprovedQuantity { get; set; }
        public decimal? IssuanceQuantity { get; set; }
    }

    public class ItemRequirementOrder
    {
        public string ID { get; set; }
        public string UnitMeasures { get; set; }
        public decimal? ApprovedQuantity { get; set; }
        public decimal? Rate { get; set; }     
        public decimal? TotalRate { get; set; }
    }

    public class IssuanceRequirementItem
    {
        public string ID { get; set; }
        public string UnitMeasures { get; set; }
        public decimal? ApprovedQuantity { get; set; }
        public decimal? Rate { get; set; }
        public decimal? TotalRate { get; set; }
    }

    public class CommonMergeID
    {
        public string Id { get; set; }
        public string Name { get; set; }

    }

    public class POSPaymentDetailItem
    {
        public string ID { get; set; }
        public string UnitMeasures { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Rate { get; set; }
        public decimal? TotalRate { get; set; }
        public string ItemBarCode { get; set; }
    }


    public class StudentExamObtainedMarks
    {
        public string RegistrationNumber { get; set; }
        public string RollNumber { get; set; }
        public string StudentName { get; set; }
        public string FatherName { get; set; }
        public decimal? ObtainedMark  { get; set; }
        public decimal? VerbalMark { get; set; }
    
    }

    public class StudentDailyAttendances
    {
        public string StudentCode { get; set; }
        public string StudentName { get; set; }
        public string FatherName { get; set; }
        public string StudentAttendaceStatus { get; set; }
        public DateTime? StudentDailyAttendanceDate { get; set; }

    }

    public class StudentExamObtainedMarksMonthly
    {
      
        public string StudentCode { get; set; }
        public string StudentName { get; set; }
        public string FatherName { get; set; }
        public decimal? VerbalMarkMonthly { get; set; }
        public decimal? TotalMarkMonthly { get; set; }
        public decimal? ObtainedMarkMonthly { get; set; }
        public decimal? PercentageMarkMonthly { get; set; }

    }

}

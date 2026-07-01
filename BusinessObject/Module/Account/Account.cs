using System;
using System.Collections.Generic;
using System.Web;

namespace BusinessObject.Module.Account
{
    public class Account
    {
        public Entity.Account Accounts { get; set; }
        public Entity.AccountVerifier AccountVerifiers { get; set; }
        public Entity.AccountHeirsInfo AccountHeirsInfos { get; set; }
        public List<Entity.AccountType> AccountType { get; set; }
        public List<Entity.Currency> Currency { get; set; }
        public List<Entity.Department> Department { get; set; }
        public List<Entity.Account> AccountsList { get; set; }
        public List<Entity.BankSpecimenSignature> BankSpecimenSignature { get; set; }
        public string Name { get; set; }
        public string FatherName { get; set; }
        public Nullable<System.DateTime> Dob { get; set; }
        public Nullable<int> DepartmentID { get; set; }
        public string Area { get; set; }
        public int DropId { get; set; }
        public string FieldCode { get; set; }
        public string DropVal { get; set; }
        public string PictureSrc { get; set; }
        public bool isChecked { get; set; }
        public string AccountBalance { get; set; }
        public string signature { get; set; }
        public string signatureBase64 { get; set; }
        public string PageTypes { get; set; }
        public Nullable<System.DateTime> AdmissionDate { get; set; }
        public string WorkerDailyBasisStatus { get; set; }
        public string CardNumber { get; set; }
        public List<AccountDocumentViewModel> AccountDocuments { get; set; }
        public List<HttpPostedFileBase> UploadedFiles { get; set; }
        public List<BankSpecimenSignatureViewModel> BankSpecimenSignatures { get; set; }
    }

    public class BankSpecimenSignatureViewModel
    {
        public long SpecimenSignatureID { get; set; }
        public string AccountTitle { get; set; }
        public string AccountNumber { get; set; }
        public string CustomerNo { get; set; }
        public Nullable<System.DateTime> SpecimenSignatureDate { get; set; }
        public string ToBeOperated { get; set; }
        public string SignatureWithJointly { get; set; }
        public string SpecimenSignatureStamp1 { get; set; }
        public string SpecimenSignatureStamp2 { get; set; }
        public string SpecimenSignatureStamp3 { get; set; }
        public string SpecimenSignatureStamp4 { get; set; }
        public string SignatureApprovedBy { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        public Nullable<System.DateTime> CreatedAt { get; set; }
        public Nullable<System.DateTime> ModifiedAt { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> AccountID { get; set; }
        public string SpecimenSignaturePath { get; set; }

        public virtual Account Account { get; set; }
        public string ImageBytes { get; set; }
    }
}
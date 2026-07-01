using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace DataAccess.Module.Account
{
    public class Account : DataAccess.Base
    {
        #region Account

        protected int AddUpdateAccount(BusinessObject.Module.Account.Account Obj_, int UserId, out int Id)
        {
            try
            {
                if (Obj_.isChecked)
                {
                    Obj_.Accounts.CreditType = "NO";
                }
                else
                {
                    Obj_.Accounts.CreditType = "YES";
                }
                if (!string.IsNullOrEmpty(Obj_.PictureSrc))
                {
                    string[] imageUrl;
                    imageUrl = Obj_.PictureSrc.Split(',');
                    string[] imageUrlSplit = imageUrl[0].Split(':', '/', ';');
                    byte[] data = Convert.FromBase64String(imageUrl[1]);
                    var path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "ProfilePicture/";
                    var fileName = DateTime.Now.ToString("ddMMyyyHmmss") + '.' + imageUrlSplit[2];
                    if (!System.IO.Directory.Exists(path))
                    {
                        System.IO.Directory.CreateDirectory(path);
                    }
                    System.IO.File.WriteAllBytes(path + fileName, data);
                    Obj_.Accounts.ProfilePictureURL = "/Files/ProfilePicture/" + fileName;
                }

                if (Obj_.BankSpecimenSignature != null && Obj_.BankSpecimenSignature.Count > 0)
                {
                    Obj_.BankSpecimenSignature.ForEach((s) =>
                    {   
                        if(s.SpecimenSignaturePath != null)
                        { 
                            string guid = Guid.NewGuid().ToString();
                            byte[] photo = Convert.FromBase64String(s.SpecimenSignaturePath);

                            var dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages/";

                            if (!System.IO.Directory.Exists(dir))
                            {
                                System.IO.Directory.CreateDirectory(dir);
                            }
                            using (System.IO.FileStream fs = System.IO.File.Create(Path.Combine(dir, string.Format("Img_{0}.png", guid))))
                            {
                                fs.Write(photo, 0, photo.Length);
                                //fs.Flush();
                            }
                            string base64ImageRepresentation = string.Format("Img_{0}.png", guid);


                            s.SpecimenSignaturePath = base64ImageRepresentation;

                        }
                        Obj_.Accounts.AccSampleSignature = Obj_.BankSpecimenSignature.LastOrDefault().SpecimenSignaturePath;
                    });
                   
                }
               
                if (Obj_.Accounts.AccSampleSignature != null)
                {
                    //string guid = Guid.NewGuid().ToString();
                    //byte[] photo = Convert.FromBase64String(Obj_.Accounts.AccSampleSignature);

                    //var dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages/";

                    //if (!System.IO.Directory.Exists(dir))
                    //{
                    //    System.IO.Directory.CreateDirectory(dir);
                    //}
                    //using (System.IO.FileStream fs = System.IO.File.Create(Path.Combine(dir, string.Format("Img_{0}.png", guid))))
                    //{
                    //    fs.Write(photo, 0, photo.Length);
                    //    //fs.Flush();
                    //}
                    //string base64ImageRepresentation = string.Format("Img_{0}.png", guid);
                    //Obj_.Accounts.AccSampleSignature = base64ImageRepresentation;
                }
                //if (Obj_.Accounts.AccountTypID == 5) { Obj_.Accounts.AccountTitle = Obj_.Accounts.CompanyName; }

                using (var context = new Entity.InventoryManagementEntities())
                {
                    ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                    var IsExist_NIC = context.Accounts.Where(x => x.Nic == Obj_.Accounts.Nic && x.Nic != null).FirstOrDefault();
                    var IsExist_NTN = context.Accounts.Where(x => x.NTN == Obj_.Accounts.NTN && x.NTN != null).FirstOrDefault();
                    var IsExist_Account = context.Accounts.Where(x => x.FieldCode == Obj_.Accounts.FieldCode && x.FieldCode != null).FirstOrDefault();
                    //var IsExist_Account = context.Accounts.Where(x => x.AccountNumber == Obj_.Accounts.AccountNumber && x.AccountNumber != null).FirstOrDefault();
                    if (IsExist_NIC != null && Obj_.Accounts.AccountID == 0)
                    {
                        Id = -2;
                        return Id; // for NIC Exist
                    }
                    else if (IsExist_NTN != null && Obj_.Accounts.AccountID == 0)
                    {
                        Id = -3;
                        return Id; // for NTN Exist
                    }
                    else if (IsExist_Account != null && Obj_.Accounts.AccountID == 0)
                    {
                        Id = -4;
                        return Id; // for IsExist_Account
                    }
                    else
                    {
                        foreach (var item in Obj_.AccountsList)
                        {
                            if (item.FieldCodeName != null)
                            {
                                context.SMS_Save_Account(
                                Obj_.Accounts.AccountID,
                                Obj_.Accounts.AccountCode,
                                Obj_.Accounts.AccountTypID,
                                Obj_.Accounts.AccountNumber,
                                Obj_.Accounts.AccountTitle,
                                Obj_.Accounts.CreditType,
                                Obj_.Accounts.CreditAmount,
                                Obj_.Accounts.Naration,
                                Obj_.Accounts.ReferenceNo,
                                Obj_.Accounts.CurrencyID,
                                Obj_.Accounts.Purpose,
                                Obj_.Accounts.AccountStatus = "Active",
                                Obj_.Accounts.AccSampleSignature,
                                Obj_.Accounts.ProfilePictureURL,
                                Obj_.Accounts.DepartmentId,
                                Obj_.Accounts.FieldCode,
                                Obj_.Accounts.NTN,
                                item.FieldCodeName,
                                item.FieldCodeFatherName,
                                item.FieldCodeMotherName,
                                item.FieldCodeDOB,
                                item.FieldCodeCNIC,
                                item.FieldCodeMobile,
                                item.FieldCodeAddress,
                                item.IsActive,
                                item.IsDeleted,
                                DateTime.Now,
                                DateTime.Now,
                                UserId,
                                UserId,
                                Obj_.AccountVerifiers.AccVerifierName,
                                Obj_.AccountVerifiers.AccvVrifierGuardianName,
                                Obj_.AccountVerifiers.AccVerifierNIC,
                                Obj_.AccountVerifiers.AccountNumber,
                                Obj_.AccountVerifiers.AccVerifierAddress,
                                Obj_.AccountVerifiers.AccVerifierPhoneNo,
                                Obj_.AccountHeirsInfos.AccHeirsName,
                                Obj_.AccountHeirsInfos.AccHeirsGuardianName,
                                Obj_.AccountHeirsInfos.AccHeirsNIC,
                                Obj_.AccountHeirsInfos.RelationshipWithAccountHolder,
                                Obj_.AccountHeirsInfos.AccHeirsAddress,
                                Obj_.AccountHeirsInfos.AccHeirsPhoneNo,
                                OutputId);
                                if(Obj_.PageTypes == "Edit")
                                {
                                    Obj_.BankSpecimenSignature = Obj_.BankSpecimenSignature.Where(a => a.AccountID == null).ToList();
                                    Obj_.Accounts.AccSampleSignature = Obj_.BankSpecimenSignature.FirstOrDefault().SpecimenSignaturePath;
                                }
                                Obj_.BankSpecimenSignature.ForEach(c => c.AccountID = Convert.ToInt32(OutputId.Value));                                                               
                                context.BankSpecimenSignatures.AddRange(Obj_.BankSpecimenSignature); 
                                
                                context.SaveChanges();
                                

                            }
                        }
                        if ((int)OutputId.Value != 0)
                        {
                            Id = (int)OutputId.Value;
                        }
                        else
                        {
                            Id = 0;
                        }
                        return Id;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected List<Entity.AccountType> GetAccountType()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.AccountTypes.Where(x => x.IsActive != false).ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected List<Entity.Currency> GetCurrency()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Currencies.Where(x => x.CurrencyCode != string.Empty && x.IsActive == true).Distinct().ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected List<Entity.Department> GetDepartment()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Departments.Where(x => x.DepartmentCode != string.Empty).ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetAccountCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetAccountCount().FirstOrDefault();
                    var Code = "ACC-" + Count;

                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public new string GetAccountNumberCount()
        {
            try
            {
                string reference = "01";
                int count_ = 0;
                using (var context = new Entity.InventoryManagementEntities())
                {
                    count_ = context.Accounts.ToList().Count() + 1;
                }
               
                for (int i = count_.ToString().Length; i < 8; i++)
                {
                    reference += "0";
                }
                reference += count_.ToString();
                if (reference == "0000")
                {
                    reference = "0001";
                }
                return reference;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public List<Entity.SMS_GetAllAccount_Result> GetAllAccounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllAccount_Result>();
                    List = context.SMS_GetAllAccount().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.Account.Account GetAccountbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var AccountModel = new BusinessObject.Module.Account.Account();
                    AccountModel.Accounts = context.Accounts.Where(x => x.AccountID == ID).FirstOrDefault();
                    AccountModel.AccountVerifiers = context.AccountVerifiers.Where(x => x.AccountID == ID).FirstOrDefault();
                    AccountModel.AccountHeirsInfos = context.AccountHeirsInfoes.Where(x => x.AccountID == ID).FirstOrDefault();
                    AccountModel.BankSpecimenSignature = context.BankSpecimenSignatures.Where(x => x.AccountID == ID).ToList();
                    var AccountModelS = new BusinessObject.Module.Account.Account();

                    if (AccountModel.Accounts != null)
                    {
                        if (AccountModel.Accounts.ProfilePictureURL != null)
                        {
                            AccountModel.PictureSrc = AccountModel.Accounts.ProfilePictureURL;
                        }
                        if (AccountModel.Accounts.AccountTypID == 1 || AccountModel.Accounts.AccountTypID == 2)
                        {
                            string FieldCode = AccountModel.Accounts.FieldCode;
                            var obj = context.Students.Where(x => x.StdCode == FieldCode && x.IsDeleted != true).FirstOrDefault();

                            if (obj != null)
                            {
                                //AccountModel.Accounts.AccountTitle = obj.Name;
                                AccountModel.Accounts.Phone = obj.Mobile;
                                AccountModel.Accounts.Nic = obj.NIC;
                                AccountModel.FatherName = obj.FatherName;
                                AccountModel.Dob = obj.Dob;
                                AccountModel.Area = obj.CurrentAddress;
                                AccountModel.Name = obj.Name;
                                AccountModel.FieldCode = obj.StdCode;
                                //   AccountModel.DepartmentName = obj.CurrentAddress;
                            }
                        }
                        if (AccountModel.Accounts.AccountTypID == 3)
                        {
                            string FieldCode = AccountModel.Accounts.FieldCode;
                            var obj = context.Staffs.Where(x => x.StaffJamiaCode == FieldCode && x.IsDeleted != true).FirstOrDefault();

                            if (obj != null)
                            {
                                AccountModel.Accounts.AccountTitle = obj.FirstName;
                                AccountModel.Accounts.Phone = obj.Mobile;
                                AccountModel.Accounts.Nic = obj.NIC;
                                AccountModel.FatherName = obj.FatherName;
                                AccountModel.Dob = obj.Dob;
                                AccountModel.Area = obj.CurrentAddress;
                                // AccountModel.DepartmentID = obj.DepartID;
                            }
                        }
                        if (AccountModel.Accounts.AccountTypID == 4)
                        {
                            string FieldCode = AccountModel.Accounts.FieldCode;
                            var obj = context.WorkersInfoes.Where(x => x.WorkerCode == FieldCode && x.IsDeleted != true).FirstOrDefault();

                            if (obj != null)
                            {
                                AccountModel.Accounts.AccountTitle = obj.WorkerName;
                                AccountModel.Accounts.Phone = obj.WorkerMobileNo;
                                AccountModel.Accounts.Nic = obj.WorkerNIC;
                                AccountModel.FatherName = obj.WorkerFatherName;
                                AccountModel.Dob = obj.WorkerDOB;
                                AccountModel.Area = obj.WorkerCurrentAddress;
                                //  AccountModel.DepartmentName = obj.CurrentAddress;
                            }
                        }
                        if (AccountModel.Accounts.AccountTypID == 5)
                        {
                            string FieldCode = AccountModel.Accounts.FieldCode;
                            var obj = context.Suppliers.Where(x => x.SupplierCode == FieldCode && x.IsDeleted != true).FirstOrDefault();
                            if (obj != null)
                            {
                                AccountModel.Accounts.AccountTitle = obj.CompanyName;
                                AccountModel.FieldCode = obj.SupplierCode;

                                //  AccountModel.Accounts.Phone = obj.ContactNumber1;
                                // AccountModel.Accounts.Nic = obj;
                                // AccountModel.FatherName = obj;
                                //  AccountModel.Dob = obj.;
                                //   AccountModel.Area = obj.Address;
                                //  AccountModel.DepartmentName = obj.CurrentAddress;
                            }
                        }
                        if (AccountModel.Accounts.AccountTypID == 6)
                        {
                            string FieldCode = AccountModel.Accounts.FieldCode;
                            var obj = context.Employees.Where(x => x.EmployeeCode == FieldCode && x.IsDeleted != true).FirstOrDefault();

                            if (obj != null)
                            {
                                AccountModel.Accounts.AccountTitle = obj.FirstName;
                                AccountModel.Accounts.Phone = obj.Phone;
                                AccountModel.Accounts.Nic = obj.NIC;
                                // AccountModel.FatherName = obj.;
                                //  AccountModel.Dob = obj.dob;
                                AccountModel.Area = obj.Address;
                                AccountModel.DepartmentID = obj.Department.DepartmentId;
                            }
                        }
                    }

                    return AccountModel;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteAccount(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.Accounts.Where(x => x.AccountID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected Entity.BankSpecimenSignature SpecimenSignaturePrintbyAccount(int AccountID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.Accounts.Include(x => x.BankSpecimenSignatures).Where(x => x.AccountID == AccountID && x.IsDeleted != true).FirstOrDefault();
                    var GetFetchByAccount_ = new Entity.BankSpecimenSignature();

                    if (obj != null)
                    {
                        GetFetchByAccount_.AccountNumber = obj.AccountNumber;
                        GetFetchByAccount_.AccountTitle = obj.AccountTitle;
                        GetFetchByAccount_.CustomerNo = obj.Phone;
                        GetFetchByAccount_.SpecimenSignatureDate = obj.CreatedAt;
                        //GetFetchByAccount_.ToBeOperated = obj.ToBeOperated;
                        GetFetchByAccount_.SpecimenSignatureStamp1 = obj.BankSpecimenSignatures.FirstOrDefault().SpecimenSignaturePath;
                        GetFetchByAccount_.SpecimenSignatureStamp2 = obj.BankSpecimenSignatures.FirstOrDefault().SpecimenSignaturePath;
                        GetFetchByAccount_.SpecimenSignatureStamp3 = obj.BankSpecimenSignatures.FirstOrDefault().SpecimenSignaturePath;
                        GetFetchByAccount_.SpecimenSignatureStamp4 = obj.BankSpecimenSignatures.FirstOrDefault().SpecimenSignaturePath;
                        //GetFetchByAccount_.SignatureApprovedBy = obj.SignatureApprovedBy;

                        //GetFetchByAccount_.CurrencyIn                                = obj.CurrencyIn;
                    }
                    return GetFetchByAccount_;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool AccountClosing(string AccountNumber, string Reason)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.Accounts.Where(x => x.AccountNumber == AccountNumber /*&& x.IsActive != true*/ && x.IsDeleted != true).FirstOrDefault();
                    if (objitem != null)
                    {
                        objitem.IsActive = false;
                        objitem.AccountStatus = "Closed";
                        context.SaveChanges();
                        return true;
                    }
                    else { return false; }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool AccountActivation(string AccountNumber, string Reason, string AccountStatus)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitemIsDeleted = context.Accounts.Where(x => x.AccountNumber == AccountNumber && x.IsDeleted != true).FirstOrDefault();

                    if (objitemIsDeleted != null)
                    {
                        // objitemIsDeleted.IsActive = false;
                        if (AccountStatus == "Active")
                        { objitemIsDeleted.AccountStatus = "Active"; }
                        else if (AccountStatus == "InActive")
                        { objitemIsDeleted.AccountStatus = "InActive"; }
                        context.SaveChanges();
                        return true;
                    }
                    else { return false; }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion Account

        #region CashDeposit

        protected int AddEditCashDeposit(BusinessObject.Module.Account.CashDeposit Obj_, int UserId, out int Id)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                        if (Obj_.CashDeposits.CashDepositType == "GLAccount")
                        {
                            var IsExist_Account = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == Obj_.CashDeposits.AccountNumber && Obj_.CashDeposits.AccountNumber != null).FirstOrDefault();
                            var CheckTillUserDate_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashDeposits.CurrencyID && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.ModifiedAt).FirstOrDefault();
                            var BalanceTillUser_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashDeposits.CurrencyID && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.Amount).FirstOrDefault();
                            var UserName = context.Users.Where(u => u.UserID == UserId && u.isDeleted == false && u.IsLocked == false).Select(x => x.UserLoginID).FirstOrDefault();
                            DateTime today = DateTime.Today;
                            DateTime oDate = Convert.ToDateTime(CheckTillUserDate_);
                            var EndOfDay_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.IsDeleted != true && x.CurrencyID == Obj_.CashDeposits.CurrencyID).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.EndOfDay).FirstOrDefault();
                            if (oDate.ToShortDateString() == today.ToShortDateString() && EndOfDay_ == true)
                            {
                                Id = -22;
                                return Id;
                            }
                            if (IsExist_Account == null && Obj_.CashDeposits.CashDepositID == 0)
                            {
                                Id = -7;
                                return Id; // for NIC Exist
                            }
                            //else if (oDate.ToShortDateString() != today.ToShortDateString() && BalanceTillUser_ > 1 && EndOfDay_ != true)
                            //{
                            //    Id = -16;
                            //    return Id;
                            //}
                            else
                            {
                                context.SMS_Save_CashDeposit_GeneralLedger(
                                Obj_.CashDeposits.CashDepositCode,
                                DateTime.Now,
                                Obj_.CashDeposits.Amount,
                                Obj_.CashDeposits.CurrencyID,
                                Obj_.CashDeposits.IsDeleted,
                                DateTime.Now,
                                DateTime.Now,
                                UserId,
                                UserId,
                                Obj_.CashDeposits.AccountNumber,
                                Obj_.CashDeposits.AccountTitle,
                                Obj_.CashDeposits.Narration,
                                Obj_.CashDeposits.CashDeposit_Slip,
                                Obj_.CashDeposits.Acc_Trans_ID,
                                Obj_.CashDeposits.CashDepositType,
                                UserName,
                                OutputId);
                                if (Obj_.CashDeposits.CashDepositID != 0)
                                {
                                    Id = (int)Obj_.CashDeposits.CashDepositID;
                                    var CashTills = context.CashTills.Where(x => x.CashTill_Code == Obj_.CashDeposits.CashDepositCode && x.IsDeleted != true).FirstOrDefault();
                                    CashTills.Amount = Obj_.CashDeposits.Amount;
                                    CashTills.ModifiedAt = DateTime.Now;
                                    CashTills.ModifiedBy = UserId;
                                    context.SaveChanges();
                                }
                                else
                                {
                                    if ((int)OutputId.Value != 0)
                                    {
                                        Id = (int)OutputId.Value;
                                        var CashTillAccounts = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashDeposits.CurrencyID).FirstOrDefault();
                                        CashTillAccounts.EndOfDay = false;
                                        CashTillAccounts.ModifiedAt = DateTime.Now;
                                        CashTillAccounts.ModifiedBy = UserId;

                                        var CashTill = new Entity.CashTill();
                                        CashTill.Gen_Led_Trans_ID = Id;
                                        CashTill.CashTill_Code = Obj_.CashDeposits.CashDepositCode;
                                        CashTill.CreatedAt = DateTime.Now;
                                        CashTill.CreatedBy = UserId;
                                        CashTill.CurrencyID = Obj_.CashDeposits.CurrencyID;
                                        CashTill.Amount = Obj_.CashDeposits.Amount;
                                        CashTill.IsDeleted = false;
                                        context.CashTills.Add(CashTill);
                                        context.SaveChanges();
                                    }
                                    else
                                    {
                                        Id = 0;
                                    }
                                }
                                dbTran.Commit();
                                return Id;
                            }
                        }
                        else
                        {
                            var IsExist_Account = context.Accounts.Where(x => x.AccountNumber == Obj_.CashDeposits.AccountNumber && Obj_.CashDeposits.AccountNumber != null).FirstOrDefault();
                            var CheckTillUserDate_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashDeposits.CurrencyID && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.ModifiedAt).FirstOrDefault();
                            var BalanceTillUser_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashDeposits.CurrencyID && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.Amount).FirstOrDefault();
                            var UserName = context.Users.Where(u => u.UserID == UserId && u.isDeleted == false && u.IsLocked == false).Select(x => x.UserLoginID).FirstOrDefault();
                            DateTime today = DateTime.Today;
                            DateTime oDate = Convert.ToDateTime(CheckTillUserDate_);
                            var EndOfDay_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.IsDeleted != true && x.CurrencyID == Obj_.CashDeposits.CurrencyID).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.EndOfDay).FirstOrDefault();
                            if (oDate.ToShortDateString() == today.ToShortDateString() && EndOfDay_ == true)
                            {
                                Id = -22;
                                return Id;
                            }
                            if (IsExist_Account == null && Obj_.CashDeposits.CashDepositID == 0)
                            {
                                Id = -7;
                                return Id; // for NIC Exist
                            }
                            //else if (oDate.ToShortDateString() != today.ToShortDateString() && BalanceTillUser_ > 0 && EndOfDay_ != true)
                            //{
                            //    //Id = -16;
                            //    //return Id;
                            //}
                            else
                            {
                                context.SMS_Save_CashDeposit(
                                Obj_.CashDeposits.CashDepositCode,
                                DateTime.Now,
                                Obj_.CashDeposits.Amount,
                                Obj_.CashDeposits.CurrencyID,
                                Obj_.CashDeposits.IsDeleted,
                                DateTime.Now,
                                DateTime.Now,
                                UserId,
                                UserId,
                                Obj_.CashDeposits.AccountNumber,
                                Obj_.CashDeposits.AccountTitle,
                                Obj_.CashDeposits.Narration,
                                Obj_.CashDeposits.CashDeposit_Slip,
                                Obj_.CashDeposits.Acc_Trans_ID,
                                Obj_.CashDeposits.CashDepositType,
                                UserName,
                                OutputId);
                                if (Obj_.CashDeposits.CashDepositID != 0)
                                {
                                    Id = (int)Obj_.CashDeposits.CashDepositID;
                                    var CashTills = context.CashTills.Where(x => x.CashTill_Code == Obj_.CashDeposits.CashDepositCode && x.IsDeleted != true).FirstOrDefault();
                                    CashTills.Amount = Obj_.CashDeposits.Amount;
                                    CashTills.ModifiedAt = DateTime.Now;
                                    CashTills.ModifiedBy = UserId;
                                    context.SaveChanges();
                                }
                                else
                                {
                                    if ((int)OutputId.Value != 0)
                                    {
                                        Id = (int)OutputId.Value;
                                        var CashTillAccounts = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashDeposits.CurrencyID).FirstOrDefault();
                                        CashTillAccounts.EndOfDay = false;
                                        CashTillAccounts.ModifiedAt = DateTime.Now;
                                        CashTillAccounts.ModifiedBy = UserId;

                                        var CashTill = new Entity.CashTill();
                                        CashTill.Gen_Led_Trans_ID = Id;
                                        CashTill.CashTill_Code = Obj_.CashDeposits.CashDepositCode;
                                        CashTill.CreatedAt = DateTime.Now;
                                        CashTill.CreatedBy = UserId;
                                        CashTill.CurrencyID = Obj_.CashDeposits.CurrencyID;
                                        CashTill.Amount = Obj_.CashDeposits.Amount;
                                        CashTill.IsDeleted = false;
                                        context.CashTills.Add(CashTill);
                                        context.SaveChanges();
                                    }
                                    else
                                    {
                                        Id = 0;
                                    }
                                }
                                dbTran.Commit();
                                return Id;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        dbTran.Rollback();
                        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                        throw;
                    }
                }
            }
        }

        public new string GetCashDepositCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetCashDepositCount().FirstOrDefault();
                    var Code = "CashD-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetAllCashDeposit_Result> GetAllCashDeposit()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCashDeposit_Result>();
                    List = context.SMS_GetAllCashDeposit().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.Account.CashDeposit GetCashDepositbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new BusinessObject.Module.Account.CashDeposit();
                    List.CashDeposits = context.AccountCashDeposits.Where(x => x.CashDepositID == ID).FirstOrDefault();
                    //var List = new Entity.AccountCashDeposit();
                    if (List.CashDeposits != null)
                    {
                        var Balance_ = context.Accounts.Where(x => x.AccountNumber == List.CashDeposits.AccountNumber && x.Balance != null && x.CurrencyID == List.CashDeposits.CurrencyID).OrderByDescending(x => x.AccountID).Select(a => a.Balance).FirstOrDefault();
                        List.AccountBalance = Balance_.ToString();
                    }
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteCashDeposit(int Id, int CurrentUser)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        var objitem = context.AccountCashDeposits.Where(x => x.CashDepositID == Id).FirstOrDefault();
                        objitem.IsDeleted = true;
                        objitem.ModifiedAt = DateTime.Now;
                        objitem.ModifiedBy = CurrentUser;
                        var AccountTransactions = context.AccountTransactions.Where(x => x.Acc_Trans_Code == objitem.CashDepositCode).ToList();
                        if (AccountTransactions != null)
                        {
                            foreach (var e in AccountTransactions)
                            {
                                e.IsDeleted = true;
                                e.Balance = e.Balance - objitem.Amount;
                                e.ModifiedAt = DateTime.Now;
                                e.ModifiedBy = CurrentUser;
                            }
                        }
                        var Accounts = context.Accounts.Where(x => x.AccountNumber == objitem.AccountNumber).FirstOrDefault();
                        Accounts.Balance = Accounts.Balance - objitem.Amount;
                        Accounts.ModifiedAt = DateTime.Now;
                        Accounts.ModifiedBy = CurrentUser;
                        context.SaveChanges();
                        dbTran.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        dbTran.Rollback();
                        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                        throw;
                    }
                }
            }
        }

        public List<Entity.GetAllCashDepostDetail_Result> GetAllCashDepostDetailList(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllCashDepostDetail_Result>();

                    List = context.GetAllCashDepostDetail().Where(x => x.CashDepositID == id && x.IsDeleted == false).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool UpdateCashDepositAmount(int CDDetailID, int CDMasterID, string CashDepositAccount ,string CashDepositCode , string CashDepositType, string CDAmount, int UserId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (CashDepositType == "CUAccount")
                    {
                        var objitem = context.AccountCashDepositDetails.Where(x => x.CashDepositDetailID == CDDetailID).FirstOrDefault();
                        var AccCashdeposit = context.AccountCashDeposits.Where(x => x.CashDepositID == CDMasterID && x.AccountNumber == CashDepositAccount).FirstOrDefault();
                        var CashTills = context.CashTills.Where(x => x.Gen_Led_Trans_ID == objitem.CashDepositID && x.CashTill_Code == CashDepositCode && x.IsDeleted != true).FirstOrDefault();
                        var _Accounts = context.Accounts.Where(x => x.AccountNumber == CashDepositAccount && CashDepositAccount != null).FirstOrDefault();
                        var CashTillAccounts = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == _Accounts.CurrencyID).FirstOrDefault();
                        var _AccountTransaction = context.AccountTransactions.Where(x => x.Acc_Trans_Code == CashDepositCode).Count();
                        var _AccountTransactionUpdateAmount = context.AccountTransactions.Where(x => x.Acc_Trans_Code == CashDepositCode).ToList();
                        var __AccountTransactionAccwiseCount = context.AccountTransactions.Where(x => x.AccountNumber == CashDepositAccount).Count();
                        decimal? finalBalance = _Accounts.Balance - _AccountTransactionUpdateAmount[0].Amount;
                        decimal? GLCashTillfinalBalance = (CashTillAccounts.Amount - _AccountTransactionUpdateAmount[0].Amount) + Convert.ToDecimal(CDAmount);
                        if (objitem != null)
                        {
                            objitem.Amount = Convert.ToDecimal(CDAmount);
                            CashTills.Amount = Convert.ToDecimal(CDAmount);
                            CashTills.ModifiedAt = DateTime.Now;
                            CashTills.ModifiedBy = UserId;
                            //CashTillAccounts.Amount = Convert.ToDecimal(CDAmount);
                            AccCashdeposit.Amount = Convert.ToDecimal(CDAmount);
                            _Accounts.ModifiedAt = DateTime.Now;
                            _Accounts.ModifiedBy = UserId;
                            if (_AccountTransaction > 0)
                            {
                                foreach (var e in _AccountTransactionUpdateAmount)
                                {
                                    e.Amount = Convert.ToDecimal(CDAmount);
                                    e.Balance = finalBalance + Convert.ToDecimal(CDAmount);
                                    e.ModifiedAt = DateTime.Now;
                                    e.ModifiedBy = UserId;
                                }
                                _Accounts.Balance = _AccountTransactionUpdateAmount[0].Balance;
                                CashTillAccounts.Amount = GLCashTillfinalBalance;
                            }
                            context.SaveChanges();
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }

                    else
                    {
                        var objitem = context.AccountCashDepositDetails.Where(x => x.CashDepositDetailID == CDDetailID).FirstOrDefault();
                        var AccCashdeposit = context.AccountCashDeposits.Where(x => x.CashDepositID == CDMasterID && x.AccountNumber == CashDepositAccount).FirstOrDefault();
                        var CashTills = context.CashTills.Where(x => x.Gen_Led_Trans_ID == objitem.CashDepositID && x.CashTill_Code == CashDepositCode && x.IsDeleted != true).FirstOrDefault();
                        var _GLAccounts = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == CashDepositAccount && CashDepositAccount != null).FirstOrDefault();
                        var CashTillAccounts = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == _GLAccounts.CurrencyID).FirstOrDefault();
                        var _GLAccountTransaction = context.GeneralLedgerTransations.Where(x => x.Gen_Led_Trans_Code == CashDepositCode).Count();
                        var _GLAccountTransactionUpdateAmount = context.GeneralLedgerTransations.Where(x => x.Gen_Led_Trans_Code == CashDepositCode).ToList();
                        var __GLAccountTransactionAccwiseCount = context.GeneralLedgerTransations.Where(x => x.LedgerAccount == CashDepositAccount).Count();
                        decimal? GLfinalBalance = _GLAccounts.Balance - _GLAccountTransactionUpdateAmount[0].Amount;
                        decimal? GLCashTillfinalBalance = (CashTillAccounts.Amount - _GLAccountTransactionUpdateAmount[0].Amount) + Convert.ToDecimal(CDAmount);
                        if (objitem != null)
                        {
                            objitem.Amount = Convert.ToDecimal(CDAmount);
                            CashTills.Amount = Convert.ToDecimal(CDAmount);
                            CashTills.ModifiedAt = DateTime.Now;
                            CashTills.ModifiedBy = UserId;
                            //CashTillAccounts.Amount = Convert.ToDecimal(CDAmount);
                            AccCashdeposit.Amount = Convert.ToDecimal(CDAmount);
                            _GLAccounts.ModifiedAt = DateTime.Now;
                            _GLAccounts.ModifiedBy = UserId;
                            if (_GLAccountTransaction > 0)
                            {
                                foreach (var e in _GLAccountTransactionUpdateAmount)
                                {
                                    e.Amount = Convert.ToDecimal(CDAmount);
                                    e.Balance = GLfinalBalance + Convert.ToDecimal(CDAmount);
                                    e.ModifiedAt = DateTime.Now;
                                    e.ModifiedBy = UserId;
                                }
                                _GLAccounts.Balance = _GLAccountTransactionUpdateAmount[0].Balance;
                                CashTillAccounts.Amount = GLCashTillfinalBalance;
                            }
                            context.SaveChanges();
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    }
                   
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion CashDeposit

        #region CashWithdrawal

        protected int CashWithdrawalAddEdit(BusinessObject.Module.Account.CashWithdrawal Obj_, int UserId, out int Id)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));

                        //var IsExist_Account = context.Accounts.Where(x => x.AccountNumber == Obj_.CashWithdrawals.AccountNumber && Obj_.CashWithdrawals.AccountNumber != null).FirstOrDefault();
                        //if (IsExist_Account == null && Obj_.CashWithdrawals.CashWithDrawalID == 0)
                        //{
                        //    Id = -7;
                        //    return Id; // for NIC Exist
                        //}
                        //else
                        //{
                        if (Obj_.CashWithdrawals.CashWithdrawalType == "CUAccount")
                        {
                            var IsExist_Account = context.Accounts.Where(x => x.AccountNumber == Obj_.CashWithdrawals.AccountNumber && Obj_.CashWithdrawals.AccountNumber != null).FirstOrDefault();
                            if (IsExist_Account == null && Obj_.CashWithdrawals.CashWithDrawalID == 0)
                            {
                                Id = -7;
                                return Id; // for NIC Exist
                            }
                            var Balance_ = context.Accounts.Where(x => x.AccountNumber == Obj_.CashWithdrawals.AccountNumber && x.Balance != null).OrderByDescending(x => x.AccountID).Select(a => a.Balance).FirstOrDefault();
                            if (Obj_.CashWithdrawals.Amount >= Balance_ && Obj_.CashWithdrawals.CashWithDrawalID == 0)
                            {
                                Id = -5;
                                return Id;
                            }
                            var UserName = context.Users.Where(u => u.UserID == UserId && u.isDeleted == false && u.IsLocked == false).Select(x => x.UserLoginID).FirstOrDefault();
                            var BalanceTillUser_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashWithdrawals.CurrencyID && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.Amount).FirstOrDefault();
                            var CheckTillUserDate_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashWithdrawals.CurrencyID && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.ModifiedAt).FirstOrDefault();
                            DateTime today = DateTime.Today;
                            DateTime oDate = Convert.ToDateTime(CheckTillUserDate_);
                            var EndOfDay_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.IsDeleted != true && x.CurrencyID == Obj_.CashWithdrawals.CurrencyID).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.EndOfDay).FirstOrDefault();
                            if (oDate.ToShortDateString() == today.ToShortDateString() && EndOfDay_ == true)
                            {
                                Id = -22;
                                return Id;
                            }
                            if (oDate.ToShortDateString() == today.ToShortDateString() && EndOfDay_ == false && BalanceTillUser_ < 0)
                            {
                                Id = -23;
                                return Id;
                            }
                            //if (oDate.ToShortDateString() != today.ToShortDateString() && BalanceTillUser_ > 0)
                            //if (BalanceTillUser_ <= Obj_.CashWithdrawals.Amount)
                            //{
                            //    Id = -16;
                            //    return Id;
                            //}

                            if (Obj_.CashWithdrawals.Amount >= BalanceTillUser_ && Obj_.CashWithdrawals.CashWithDrawalID == 0)
                            {
                                Id = -15;
                                return Id;
                            }
                            context.SMS_Save_CashWithDrawal(
                            DateTime.Now,
                            Obj_.CashWithdrawals.AccountNumber,
                            Obj_.CashWithdrawals.AccountTitle,
                            Obj_.CashWithdrawals.Amount,
                            Obj_.CashWithdrawals.CurrencyID,
                            Obj_.CashWithdrawals.WithdrawalInstrument_Type,
                            Obj_.CashWithdrawals.Narration,
                            Obj_.CashWithdrawals.Reason_Purpose,
                            Obj_.CashWithdrawals.Cheque_SlipNo,
                            Obj_.CashWithdrawals.CheckSlip_Date,
                            Obj_.CashWithdrawals.Acc_Trans_ID,
                            Obj_.CashWithdrawals.IsDeleted,
                            DateTime.Now,
                            DateTime.Now,
                            UserId,
                            UserId,
                            Obj_.CashWithdrawals.CashWithDrawalCode,
                            Obj_.CashWithdrawals.CashWithdrawalType,
                            UserName,
                            OutputId);
                        }
                        else if (Obj_.CashWithdrawals.CashWithdrawalType == "GLAccount")
                        {
                            var IsExist_Account = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == Obj_.CashWithdrawals.AccountNumber && Obj_.CashWithdrawals.AccountNumber != null).FirstOrDefault();
                            if (IsExist_Account == null && Obj_.CashWithdrawals.CashWithDrawalID == 0)
                            {
                                Id = -7;
                                return Id; // for NIC Exist
                            }
                            var BalanceGL_ = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == Obj_.CashWithdrawals.AccountNumber && x.Balance != null).OrderByDescending(x => x.Gen_Led_ID).Select(a => a.Balance).FirstOrDefault();
                            if (Obj_.CashWithdrawals.Amount >= BalanceGL_ && Obj_.CashWithdrawals.CashWithDrawalID == 0)
                            {
                                Id = -5;
                                return Id;
                            }
                            var BalanceTillUser_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashWithdrawals.CurrencyID && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.Amount).FirstOrDefault();
                            var CheckTillUserDate_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashWithdrawals.CurrencyID && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.ModifiedAt).FirstOrDefault();
                            DateTime today = DateTime.Today;
                            DateTime oDate = Convert.ToDateTime(CheckTillUserDate_);
                            var EndOfDay_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.IsDeleted != true && x.CurrencyID == Obj_.CashWithdrawals.CurrencyID).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.EndOfDay).FirstOrDefault();
                            var UserName = context.Users.Where(u => u.UserID == UserId && u.isDeleted == false && u.IsLocked == false).Select(x => x.UserLoginID).FirstOrDefault();
                            if (oDate.ToShortDateString() == today.ToShortDateString() && EndOfDay_ == true)
                            {
                                Id = -22;
                                return Id;
                            }
                            if (oDate.ToShortDateString() == today.ToShortDateString() && EndOfDay_ == false && BalanceTillUser_ < 0)
                            {
                                Id = -23;
                                return Id;
                            }
                            //if (oDate.ToShortDateString() != today.ToShortDateString() && BalanceTillUser_ > 0)
                            //{
                            //    Id = -16;
                            //    return Id;
                            //}

                            if (Obj_.CashWithdrawals.Amount >= BalanceTillUser_ && Obj_.CashWithdrawals.CashWithDrawalID == 0)
                            {
                                Id = -15;
                                return Id;
                            }
                            context.SMS_Save_CashWithDrawal_LedgerAccount(
                            DateTime.Now,
                            Obj_.CashWithdrawals.AccountNumber,
                            Obj_.CashWithdrawals.AccountTitle,
                            Obj_.CashWithdrawals.Amount,
                            Obj_.CashWithdrawals.CurrencyID,
                            Obj_.CashWithdrawals.WithdrawalInstrument_Type,
                            Obj_.CashWithdrawals.Narration,
                            Obj_.CashWithdrawals.Reason_Purpose,
                            Obj_.CashWithdrawals.Cheque_SlipNo,
                            Obj_.CashWithdrawals.CheckSlip_Date,
                            Obj_.CashWithdrawals.Acc_Trans_ID,
                            Obj_.CashWithdrawals.IsDeleted,
                            DateTime.Now,
                            DateTime.Now,
                            UserId,
                            UserId,
                            Obj_.CashWithdrawals.CashWithDrawalCode,
                            Obj_.CashWithdrawals.CashWithdrawalType,
                            UserName,
                            OutputId);
                        }
                        if (Obj_.CashWithdrawals.CashWithDrawalID != 0)
                        {
                            Id = (int)Obj_.CashWithdrawals.CashWithDrawalID;
                        }
                        else
                        {
                            if ((int)OutputId.Value != 0)
                            {
                                Id = (int)OutputId.Value;
                                var CashVault = new Entity.CashVault();
                                CashVault.CashVault_Code = Obj_.CashWithdrawals.CashWithDrawalCode;
                                CashVault.CreatedAt = DateTime.Now;
                                CashVault.CreatedBy = UserId;
                                CashVault.CurrencyID = Obj_.CashWithdrawals.CurrencyID;
                                CashVault.Amount = Obj_.CashWithdrawals.Amount;
                                CashVault.IsDeleted = false;
                                context.CashVaults.Add(CashVault);
                                context.SaveChanges();
                            }
                            else
                            {
                                Id = 0;
                            }
                        }
                        dbTran.Commit();
                        return Id;
                    }
                    catch (Exception ex)
                    {
                        dbTran.Rollback();
                        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                        throw;
                    }
                }
            }
        }

        public new string GetCashWithdrawalCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetCashWithDrawalCount().FirstOrDefault();
                    var Code = "CashW-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetAllCashWithDrawal_Result> GetAllCashWithdrawal()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCashWithDrawal_Result>();
                    List = context.SMS_GetAllCashWithDrawal().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.Account.CashWithdrawal GetCashWithdrawalbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new BusinessObject.Module.Account.CashWithdrawal();
                    List.CashWithdrawals = context.AccountCashWithDrawals.Where(x => x.CashWithDrawalID == ID).FirstOrDefault();
                    if (List.CashWithdrawals != null)
                    {
                        var Balance_ = context.Accounts.Where(x => x.AccountNumber == List.CashWithdrawals.AccountNumber && x.Balance != null && x.CurrencyID == List.CashWithdrawals.CurrencyID).OrderByDescending(x => x.AccountID).Select(a => a.Balance).FirstOrDefault();
                        List.AccountBalance = Balance_.ToString();
                    }
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteCashWithdrawal(int Id, int CurrentUser)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        var objitem = context.AccountCashWithDrawals.Where(x => x.CashWithDrawalID == Id).FirstOrDefault();
                        objitem.IsDeleted = true;
                        objitem.ModifiedAt = DateTime.Now;
                        objitem.ModifiedBy = CurrentUser;
                        if (objitem.CashWithdrawalType == "CUAccount")
                        {
                            var AccountTransactions = context.AccountTransactions.Where(x => x.Acc_Trans_Code == objitem.CashWithDrawalCode).ToList();
                            if (AccountTransactions != null)
                            {
                                foreach (var e in AccountTransactions)
                                {
                                    e.IsDeleted = true;
                                    e.Balance = e.Balance + objitem.Amount;
                                    e.ModifiedAt = DateTime.Now;
                                    e.ModifiedBy = CurrentUser;
                                }
                            }
                            var Accounts = context.Accounts.Where(x => x.AccountNumber == objitem.AccountNumber).FirstOrDefault();
                            Accounts.Balance = Accounts.Balance + objitem.Amount;
                            Accounts.ModifiedAt = DateTime.Now;
                            Accounts.ModifiedBy = CurrentUser;
                        }
                        else if (objitem.CashWithdrawalType == "GLAccount")
                        {
                            var AccountTransactions = context.GeneralLedgerAccounts.Where(x => x.Gen_Led_Code == objitem.CashWithDrawalCode).ToList();
                            if (AccountTransactions != null)
                            {
                                foreach (var e in AccountTransactions)
                                {
                                    e.IsDeleted = true;
                                    e.Balance = e.Balance + objitem.Amount;
                                    e.ModifiedAt = DateTime.Now;
                                    e.ModifiedBy = CurrentUser;
                                }
                            }
                            var Accounts = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == objitem.AccountNumber).FirstOrDefault();
                            Accounts.Balance = Accounts.Balance + objitem.Amount;
                            Accounts.ModifiedAt = DateTime.Now;
                            Accounts.ModifiedBy = CurrentUser;
                        }
                        context.SaveChanges();
                        dbTran.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        dbTran.Rollback();
                        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                        throw;
                    }
                }
            }
        }

        public List<Entity.SMS_GetAllCashWithDrawalDetail_Result> GetAllCashWithDrawalDetailList(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCashWithDrawalDetail_Result>();

                    List = context.SMS_GetAllCashWithDrawalDetail().Where(x => x.CashWithDrawalID == id && x.IsDeleted == false).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool UpdateCashWithdrawalAmount(int CWDDetailID, int CWDMasterID, string CashWithDrawlAccount, string CashWithDrawlCode, string CashWithDrawlType, string CWDAmount, int UserId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (CashWithDrawlType == "CUAccount")
                    {
                        var objitem = context.AccountCashWithDrawalDetails.Where(x => x.CashWithDrawalDetailID == CWDDetailID).FirstOrDefault();
                        var AccCashwithdrawal = context.AccountCashWithDrawals.Where(x => x.CashWithDrawalID == CWDMasterID && x.AccountNumber == CashWithDrawlAccount).FirstOrDefault();
                        var CashVault = context.CashVaults.Where(x => x.CashVault_Code == CashWithDrawlCode && x.IsDeleted != true).FirstOrDefault();
                        var _Accounts = context.Accounts.Where(x => x.AccountNumber == CashWithDrawlAccount && CashWithDrawlAccount != null).FirstOrDefault();
                        var CashTillAccounts = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == _Accounts.CurrencyID).FirstOrDefault();
                        var _AccountTransaction = context.AccountTransactions.Where(x => x.Acc_Trans_Code == CashWithDrawlCode).Count();
                        var _AccountTransactionUpdateAmount = context.AccountTransactions.Where(x => x.Acc_Trans_Code == CashWithDrawlCode).ToList();
                        var __AccountTransactionAccwiseCount = context.AccountTransactions.Where(x => x.AccountNumber == CashWithDrawlAccount).Count();
                        decimal? finalBalance = _Accounts.Balance + _AccountTransactionUpdateAmount[0].Amount;
                        decimal? GLCashTillfinalBalance = (CashTillAccounts.Amount + _AccountTransactionUpdateAmount[0].Amount) - Convert.ToDecimal(CWDAmount);
                        if (objitem != null)
                        {
                            objitem.Amount = Convert.ToDecimal(CWDAmount);
                            CashVault.Amount = Convert.ToDecimal(CWDAmount);
                            CashVault.ModifiedAt = DateTime.Now;
                            CashVault.ModifiedBy = UserId;
                            //CashTillAccounts.Amount = Convert.ToDecimal(CDAmount);
                            AccCashwithdrawal.Amount = Convert.ToDecimal(CWDAmount);
                            _Accounts.ModifiedAt = DateTime.Now;
                            _Accounts.ModifiedBy = UserId;
                            if (_AccountTransaction > 0)
                            {
                                foreach (var e in _AccountTransactionUpdateAmount)
                                {
                                    e.Amount = Convert.ToDecimal(CWDAmount);
                                    e.Balance = finalBalance - Convert.ToDecimal(CWDAmount);
                                    e.ModifiedAt = DateTime.Now;
                                    e.ModifiedBy = UserId;
                                }
                                _Accounts.Balance = _AccountTransactionUpdateAmount[0].Balance;
                                CashTillAccounts.Amount = GLCashTillfinalBalance;
                            }
                            context.SaveChanges();
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }

                    else
                    {
                        var objitem = context.AccountCashWithDrawalDetails.Where(x => x.CashWithDrawalDetailID == CWDDetailID).FirstOrDefault();
                        var AccCashwithdrawal = context.AccountCashWithDrawals.Where(x => x.CashWithDrawalID == CWDMasterID && x.AccountNumber == CashWithDrawlAccount).FirstOrDefault();
                        var CashVault = context.CashVaults.Where(x => x.CashVault_Code == CashWithDrawlCode && x.IsDeleted != true).FirstOrDefault();
                        var _GLAccounts = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == CashWithDrawlAccount && CashWithDrawlAccount != null).FirstOrDefault();
                        var CashTillAccounts = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == _GLAccounts.CurrencyID).FirstOrDefault();
                        var _GLAccountTransaction = context.GeneralLedgerTransations.Where(x => x.Gen_Led_Trans_Code == CashWithDrawlCode).Count();
                        var _GLAccountTransactionUpdateAmount = context.GeneralLedgerTransations.Where(x => x.Gen_Led_Trans_Code == CashWithDrawlCode).ToList();
                        var __GLAccountTransactionAccwiseCount = context.GeneralLedgerTransations.Where(x => x.LedgerAccount == CashWithDrawlAccount).Count();
                        decimal? GLfinalBalance = _GLAccounts.Balance + _GLAccountTransactionUpdateAmount[0].Amount;
                        decimal? GLCashTillfinalBalance = (CashTillAccounts.Amount + _GLAccountTransactionUpdateAmount[0].Amount) - Convert.ToDecimal(CWDAmount);
                        if (objitem != null)
                        {
                            objitem.Amount = Convert.ToDecimal(CWDAmount);
                            CashVault.Amount = Convert.ToDecimal(CWDAmount);
                            CashVault.ModifiedAt = DateTime.Now;
                            CashVault.ModifiedBy = UserId;
                            //CashTillAccounts.Amount = Convert.ToDecimal(CDAmount);
                            AccCashwithdrawal.Amount = Convert.ToDecimal(CWDAmount);
                            _GLAccounts.ModifiedAt = DateTime.Now;
                            _GLAccounts.ModifiedBy = UserId;
                            if (_GLAccountTransaction > 0)
                            {
                                foreach (var e in _GLAccountTransactionUpdateAmount)
                                {
                                    e.Amount = Convert.ToDecimal(CWDAmount);
                                    e.Balance = GLfinalBalance - Convert.ToDecimal(CWDAmount);
                                    e.ModifiedAt = DateTime.Now;
                                    e.ModifiedBy = UserId;
                                }
                                _GLAccounts.Balance = _GLAccountTransactionUpdateAmount[0].Balance;
                                CashTillAccounts.Amount = GLCashTillfinalBalance;
                            }
                            context.SaveChanges();
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    }

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


        #endregion CashWithdrawal

        #region CashTransfer

        protected int CashTransferAddEdit(BusinessObject.Module.Account.CashTransfer Obj_, int UserId, out int Id)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));

                using (var context = new Entity.InventoryManagementEntities())
                {
                    decimal? Balance_ = 0;
                    if (Obj_.CashTransfers.Acc_Transfer_PaymentTypes == "1" || Obj_.CashTransfers.Acc_Transfer_PaymentTypes == "3")
                    {
                        Balance_ = context.Accounts.Where(x => x.AccountNumber == Obj_.CashTransfers.AccountNumberFrom && x.Balance != null).OrderByDescending(x => x.AccountID).Select(a => a.Balance).FirstOrDefault();
                    }
                    else
                    {
                        Balance_ = context.SMS_GetAllGeneralLedgerAccount().Where(x => x.LedgerAccount == Obj_.CashTransfers.AccountNumberFrom && x.Balance != null).OrderByDescending(x => x.Gen_Led_ID).Select(a => a.Balance).FirstOrDefault();
                    }
                    if (Obj_.CashTransfers.AccountNumberFrom == Obj_.CashTransfers.AccountNumberTo)
                    {
                        Id = 6;
                        return Id;
                    }
                    else if (Balance_ == null)
                    {
                        Id = 0;
                        return Id;
                    }
                    else if (Balance_  < Obj_.CashTransfers.Amount)
                    {
                        Id = 5;
                        return Id;
                    }
                   
                    
                    else
                    {
                        if (Obj_.CashTransfers.Acc_Transfer_PaymentTypes == "1")
                        {
                            Obj_.CashTransfers.Acc_Transfer_PaymentTypes = "Customer To Customer";
                        }
                        else if (Obj_.CashTransfers.Acc_Transfer_PaymentTypes == "2")
                        {
                            Obj_.CashTransfers.Acc_Transfer_PaymentTypes = "Ledger To Ledger";
                        }
                        else if (Obj_.CashTransfers.Acc_Transfer_PaymentTypes == "3")
                        {
                            Obj_.CashTransfers.Acc_Transfer_PaymentTypes = "Customer To Ledger";
                        }
                        else if (Obj_.CashTransfers.Acc_Transfer_PaymentTypes == "4")
                        {
                            Obj_.CashTransfers.Acc_Transfer_PaymentTypes = "Ledger To Customer";
                        }
                        else if (Obj_.CashTransfers.Acc_Transfer_PaymentTypes == "5")
                        {
                            Obj_.CashTransfers.Acc_Transfer_PaymentTypes = "Till To Till";
                        }
                        else if (Obj_.CashTransfers.Acc_Transfer_PaymentTypes == "6")
                        {
                            Obj_.CashTransfers.Acc_Transfer_PaymentTypes = "Vault To Ledger";
                        }
                        context.SMS_Save_CashTransfer(
                        Obj_.CashTransfers.Acc_Transfer_ID,
                        Obj_.CashTransfers.Acc_Transfer_Code,
                        Obj_.CashTransfers.Acc_Transfer_SlipNo,
                        Obj_.CashTransfers.Acc_Transfer_Date,
                        Obj_.CashTransfers.Narration,
                        Obj_.CashTransfers.Narration_Credit,
                        Obj_.CashTransfers.Purpose_Credit,
                        DateTime.Now,
                        Obj_.CashTransfers.AccountNumberFrom,
                        Obj_.CashTransfers.AccountNumberTo,
                        Obj_.CashTransfers.AccountTitleFrom,
                        Obj_.CashTransfers.AccountTitleTo,
                        Obj_.CashTransfers.Amount,
                        Obj_.CashTransfers.Purpose,
                        Obj_.CashTransfers.Acc_Transfer_Type,
                        Obj_.CashTransfers.CurrencyID,
                        Obj_.CashTransfers.Acc_Trans_ID,
                        false,
                        DateTime.Now,
                        DateTime.Now,
                        UserId,
                        UserId,
                        Obj_.CashTransfers.Acc_Transfer_PaymentTypes,
                        OutputId);

                        if ((int)OutputId.Value != 0) { Id = 1; } else { Id = 0; }

                        return Id;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetCashTransferCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetCashTransferCount().FirstOrDefault();
                    var Code = "AccTraf-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetAllCashTransfer_Result> GetAllCashTransfer()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCashTransfer_Result>();
                    List = context.SMS_GetAllCashTransfer().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.Account.CashTransfer GetCashTransferbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new BusinessObject.Module.Account.CashTransfer();
                    List.CashTransfers = context.AccountCashTransfers.Where(x => x.Acc_Transfer_ID == ID).FirstOrDefault();
                    if (List.CashTransfers != null)
                    {
                        var Balance_ = context.Accounts.Where(x => x.AccountNumber == List.CashTransfers.AccountNumberFrom && x.Balance != null && x.CurrencyID == List.CashTransfers.CurrencyID).OrderByDescending(x => x.AccountID).Select(a => a.Balance).FirstOrDefault();
                        List.AccountBalance = Balance_.ToString();
                    }
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteCashTransfer(int Id, int CurrentUser)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        var objitem = context.AccountCashTransfers.Where(x => x.Acc_Transfer_ID == Id).FirstOrDefault();
                        objitem.IsDeleted = true;
                        objitem.ModifiedAt = DateTime.Now;
                        objitem.ModifiedBy = CurrentUser;
                        var AccountTransactionsFr = context.AccountTransactions.Where(x => x.Acc_Trans_Code == objitem.Acc_Transfer_Code && x.AccountNumber == objitem.AccountNumberFrom).FirstOrDefault();
                        if (AccountTransactionsFr != null)
                        {
                            AccountTransactionsFr.Balance = AccountTransactionsFr.Balance + objitem.Amount;
                            AccountTransactionsFr.ModifiedAt = DateTime.Now;
                            AccountTransactionsFr.IsDeleted = true;
                            AccountTransactionsFr.ModifiedBy = CurrentUser;
                        }
                        var AccountsFr = context.Accounts.Where(x => x.AccountNumber == objitem.AccountNumberFrom).FirstOrDefault();
                        AccountsFr.Balance = AccountsFr.Balance + objitem.Amount;
                        AccountsFr.ModifiedAt = DateTime.Now;
                        AccountsFr.ModifiedBy = CurrentUser;

                        var AccountTransactionsTo = context.AccountTransactions.Where(x => x.Acc_Trans_Code == objitem.Acc_Transfer_Code && x.AccountNumber == objitem.AccountNumberTo).FirstOrDefault();
                        if (AccountTransactionsTo != null)
                        {
                            AccountTransactionsTo.IsDeleted = true;
                            AccountTransactionsTo.Balance = AccountTransactionsTo.Balance - objitem.Amount;
                            AccountTransactionsTo.ModifiedAt = DateTime.Now;
                            AccountTransactionsTo.ModifiedBy = CurrentUser;
                        }
                        var AccountsTo = context.AccountTransactions.Where(x => x.AccountNumber == objitem.AccountNumberTo).FirstOrDefault();
                        AccountsTo.Balance = AccountsTo.Balance - objitem.Amount;
                        AccountsTo.ModifiedAt = DateTime.Now;
                        AccountsTo.ModifiedBy = CurrentUser;
                        context.SaveChanges();
                        dbTran.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        dbTran.Rollback();
                        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                        throw;
                    }
                }
            }
        }

        #endregion CashTransfer

        #region FeeCollection

        protected int FeeCollectionAddEdit(BusinessObject.Module.Account.FeeCollection Obj_, int UserId, string FeeCollectCode, out int Id)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    FeeCollectCode = "";
                    try
                    {
                        var IsExistPOM = context.FeeCollections.Where(x => x.FeeCollect_Code == Obj_.FeeCollections.FeeCollect_Code && x.CreatedBy != UserId).FirstOrDefault();
                        //var IsExistPOD = context.PurchaseOrderDetails.Where(x => x.PurchaseOrderMasterID == IsExistPOM.PurchaseOrderMasterID).ToList();
                        if (IsExistPOM != null)
                        {
                            var Count = context.SMS_GetFeeCollectionCount().FirstOrDefault();
                            Obj_.FeeCollections.FeeCollect_Code = "CashF-" + Count;
                            FeeCollectCode = Obj_.FeeCollections.FeeCollect_Code;
                        }
                        ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));

                        if (Obj_.Type == "Cheque" && Obj_.FeeCollections.FeeCollectID == 0)
                        {
                            var ChequeVerified_ = context.FeeCollections.Where(x => x.CollectionCode == Obj_.FeeCollections.CollectionCode && x.AccountNumber == Obj_.FeeCollections.AccountNumber && x.IsDeleted != true && x.CollectType == "Cheque" || x.CollectionCode == Obj_.FeeCollections.CollectionCode && x.AccountNumber == Obj_.FeeCollections.AccountNumber && x.IsDeleted != true && x.CollectType == "چیک").FirstOrDefault();
                            if (ChequeVerified_ != null)
                            {
                                Id = -9;
                                return Id;
                            }
                        }
                        if (Obj_.FeeCollections.Gender == "عورت" || Obj_.FeeCollections.Gender == "Female")
                        {
                            Obj_.GLAccountNumber = "9900000023";
                        }
                        else
                        {
                            Obj_.GLAccountNumber = "01fee00001";
                        }
                        var CheckTillUserDate_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.FeeCollections.CurrencyID && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.ModifiedAt).FirstOrDefault();
                        var BalanceTillUser_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.FeeCollections.CurrencyID && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.Amount).FirstOrDefault();

                        DateTime today = DateTime.Today;
                        DateTime oDate = Convert.ToDateTime(CheckTillUserDate_);
                        var EndOfDay_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.IsDeleted != true && x.CurrencyID == Obj_.FeeCollections.CurrencyID).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.EndOfDay).FirstOrDefault();
                        if (oDate.ToShortDateString() == today.ToShortDateString() && EndOfDay_ == true)
                        {
                            Id = -22;
                            return Id;
                        }
                        
                        var Balance_ = context.Accounts.Where(x => x.AccountNumber == Obj_.FeeCollections.AccountNumber && x.Balance != null).OrderByDescending(x => x.AccountID).Select(a => a.Balance).FirstOrDefault();
                        if (Obj_.FeeCollections.Amount >= Balance_ && Obj_.Type != "Cash")
                        {
                            Id = -5;
                            return Id;
                        }
                        //else if (oDate.ToShortDateString() != today.ToShortDateString() && Obj_.Type == "Cash" && BalanceTillUser_ > 0)
                        //{
                        //    //Id = -16;
                        //   // return Id;
                        //}
                        else
                        {
                            context.SMS_Save_FeeCollection(
                            Obj_.FeeCollections.FeeCollectID,
                            Obj_.FeeCollections.FeeCollect_Code,
                            Obj_.FeeCollections.CollectType,
                            Obj_.FeeCollections.CollectionCode,
                            Obj_.FeeCollections.AccountNumber,
                            Obj_.FeeCollections.ChequeDate,
                            Obj_.FeeCollections.CurrencyID,
                            Obj_.FeeCollections.Amount,
                            Obj_.FeeCollections.Balance,
                            Obj_.FeeCollections.StudCode,
                            Obj_.FeeCollections.StudName,
                            Obj_.FeeCollections.StudClass,
                            Obj_.FeeCollections.FeeHead,
                            Obj_.FeeCollections.FeeType,
                            Obj_.FeeCollections.FeeFromDate,
                            Obj_.FeeCollections.FreeToDate,
                            Obj_.FeeCollections.Remarks,
                            Obj_.FeeCollections.Acc_Trans_ID,
                            Obj_.GLAccountNumber,
                            Obj_.FeeCollections.Gender,
                            //"01fee00001",
                            false,
                            DateTime.Now,
                            DateTime.Now,
                            UserId,
                            UserId,
                            OutputId);
                        }
                        if (Obj_.FeeCollections.FeeCollectID != 0)
                        {
                            dbTran.Commit();
                            return Id = (int)OutputId.Value;//updated
                        }
                        else
                        {
                            if ((int)OutputId.Value != 0)
                            {
                                Id = 1;
                                if (Obj_.Type == "Cash" && Obj_.FeeCollections.FeeCollectID == 0)
                                {
                                    var CashTillAccounts = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.FeeCollections.CurrencyID).FirstOrDefault();
                                    CashTillAccounts.EndOfDay = false;
                                    CashTillAccounts.ModifiedAt = DateTime.Now;
                                    CashTillAccounts.ModifiedBy = UserId;
                                    var CashTill = new Entity.CashTill();
                                    CashTill.CashTill_Code = Obj_.FeeCollections.FeeCollect_Code;
                                    CashTill.CreatedAt = DateTime.Now;
                                    CashTill.CreatedBy = UserId;
                                    CashTill.CurrencyID = Obj_.FeeCollections.CurrencyID;
                                    CashTill.Amount = Obj_.FeeCollections.Amount;
                                    CashTill.IsDeleted = false;
                                    context.CashTills.Add(CashTill);
                                    context.SaveChanges();
                                }
                            }
                            else
                            {
                                Id = 0;
                            }
                        }
                        dbTran.Commit();
                        return (int)OutputId.Value;
                    }
                    catch (Exception ex)
                    {
                        dbTran.Rollback();
                        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                        throw;
                    }
                }
            }
        }

        protected int FeeMasterCollectionUpdateDetail(Entity.FeeMasterCollection objFeeMasterCollection_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (objFeeMasterCollection_.FeeMasterID == 0)
                    {

                        objFeeMasterCollection_.CreatedAt = DateTime.Now;
                        objFeeMasterCollection_.CreatedBy = UserId;
                        objFeeMasterCollection_.IsDeleted = false;
                        context.FeeMasterCollections.Add(objFeeMasterCollection_);
                        context.SaveChanges();
                        id = objFeeMasterCollection_.FeeMasterID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.FeeMasterCollections.Where(x => x.FeeMasterID == objFeeMasterCollection_.FeeMasterID).FirstOrDefault();
                        obj.Class = objFeeMasterCollection_.Class;
                        obj.Amount = objFeeMasterCollection_.Amount;
                        obj.FeesApplicableFromDate = objFeeMasterCollection_.FeesApplicableFromDate;
                        obj.FeesApplicableToDate = objFeeMasterCollection_.FeesApplicableToDate;
                        obj.ModifiedAt = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected int FeeDiscountMasterUpdateDetail(Entity.FeeDiscountMaster objFeeDiscountMaster_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (objFeeDiscountMaster_.FeeDiscountMasterID == 0)
                    {

                        objFeeDiscountMaster_.CreatedAt = DateTime.Now;
                        objFeeDiscountMaster_.CreatedBy = UserId;
                        objFeeDiscountMaster_.IsDeleted = false;
                        context.FeeDiscountMasters.Add(objFeeDiscountMaster_);
                        context.SaveChanges();
                        id = objFeeDiscountMaster_.FeeDiscountMasterID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.FeeDiscountMasters.Where(x => x.FeeDiscountMasterID == objFeeDiscountMaster_.FeeDiscountMasterID).FirstOrDefault();
                        obj.FeeDiscountStdCode = objFeeDiscountMaster_.FeeDiscountStdCode;
                        obj.FeeDiscountStdName = objFeeDiscountMaster_.FeeDiscountStdName;
                        obj.FeeDiscountClass = objFeeDiscountMaster_.FeeDiscountClass;
                        obj.FeeDiscountPercentage = objFeeDiscountMaster_.FeeDiscountPercentage;
                        obj.FeeDiscountStartDate = objFeeDiscountMaster_.FeeDiscountStartDate;
                        obj.FeeDiscountEndDate = objFeeDiscountMaster_.FeeDiscountEndDate;
                        obj.ModifiedAt = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetFeeCollectionCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetFeeCollectionCount().FirstOrDefault();
                    var Code = "CashF-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public new string GetFeeMasterCollectionCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetFeeMasterCollectionCount().FirstOrDefault();
                    var Code = "FeeM-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public new string GetFeeDiscountCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetFeeDiscountMasterCount().FirstOrDefault();
                    var Code = "CashDisc-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetAllFeeCollect_Result> GetAllFeeCollection()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllFeeCollect_Result>();
                    List = context.SMS_GetAllFeeCollect().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllFeeMasterCollectionDetails_Result> GetAllFeeMasterCollectionDetail()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllFeeMasterCollectionDetails_Result>();
                    List = context.SMS_GetAllFeeMasterCollectionDetails().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllFeeDiscountMasterDetails_Result> GetAllFeeDiscountMasterDetail()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllFeeDiscountMasterDetails_Result>();
                    List = context.SMS_GetAllFeeDiscountMasterDetails().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.Account.FeeCollection GetFeeCollectionbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new BusinessObject.Module.Account.FeeCollection();
                    List.FeeCollections = context.FeeCollections.Where(x => x.FeeCollectID == ID).FirstOrDefault();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteFeeCollection(int Id, int CurrentUser)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        var LedgerAccountNumber = "";
                        var objitem = context.FeeCollections.Where(x => x.FeeCollectID == Id).FirstOrDefault();
                        if (objitem.CreatedBy == CurrentUser)
                        {
                            objitem.IsDeleted = true;
                            objitem.ModifiedAt = DateTime.Now;
                            objitem.ModifiedBy = CurrentUser;

                            var DeleteCashTillAccounts = context.CashTillAccounts.Where(x => x.CreatedBy == CurrentUser && x.CurrencyID == objitem.CurrencyID).FirstOrDefault();
                            if (DeleteCashTillAccounts != null && DeleteCashTillAccounts.Amount > 0)
                            {
                                DeleteCashTillAccounts.Amount = DeleteCashTillAccounts.Amount - objitem.Amount;
                                DeleteCashTillAccounts.ModifiedAt = DateTime.Now;
                            }
                        }
                        else
                        {
                            dbTran.Commit();
                            return false;

                        }
                        var AccountTransactions = context.AccountTransactions.Where(x => x.Acc_Trans_Code == objitem.FeeCollect_Code).ToList();
                        if (AccountTransactions != null && AccountTransactions.Count != 0)
                        {
                            foreach (var e in AccountTransactions)
                            {
                                e.IsDeleted = true;
                                e.Balance = e.Balance + objitem.Amount;
                                e.ModifiedAt = DateTime.Now;
                                e.ModifiedBy = CurrentUser;
                            }
                            var Accounts = context.Accounts.Where(x => x.AccountNumber == objitem.AccountNumber).FirstOrDefault();
                            Accounts.Balance = Accounts.Balance + objitem.Amount;
                            Accounts.ModifiedAt = DateTime.Now;
                            Accounts.ModifiedBy = CurrentUser;
                        }

                        var GeneralLedgerTransations = context.GeneralLedgerTransations.Where(x => x.Gen_Led_Trans_Code == objitem.FeeCollect_Code).ToList();
                        if (GeneralLedgerTransations != null && GeneralLedgerTransations.Count != 0)
                        {
                            foreach (var e in GeneralLedgerTransations)
                            {
                                if (e.CashType == "Credit")
                                {
                                    LedgerAccountNumber = e.LedgerAccount;
                                }
                                e.IsDeleted = true;
                                e.Balance = e.Balance - objitem.Amount;
                                e.ModifiedAt = DateTime.Now;
                                e.ModifiedBy = CurrentUser;
                            }
                            var Accounts = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == LedgerAccountNumber).FirstOrDefault();
                            Accounts.Balance = Accounts.Balance - objitem.Amount;
                            Accounts.ModifiedAt = DateTime.Now;
                            Accounts.ModifiedBy = CurrentUser;
                        }

                        context.SaveChanges();
                        dbTran.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        dbTran.Rollback();
                        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                        throw;
                    }
                }
            }
        }

        public Entity.FeeMasterCollection GetFeeMasterCollectionDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.FeeMasterCollections.Where(x => x.FeeMasterID == id).FirstOrDefault();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.FeeDiscountMaster GetFeeDiscountMastersDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.FeeDiscountMasters.Where(x => x.FeeDiscountMasterID == id).FirstOrDefault();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteFeeDiscountMasters(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.FeeDiscountMasters.Where(x => x.FeeDiscountMasterID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool DeleteFeeMasterCollection(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.FeeMasterCollections.Where(x => x.FeeMasterID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion FeeCollection

        #region SpecimenSignature

        protected int SpecimenSignature(BusinessObject.Module.Account.SpecimenSignature Obj_, int UserId, out int Id)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExist_Account = context.Accounts.Where(x => x.AccountNumber == Obj_.SpecimenSignatures.AccountNumber && x.IsDeleted != true).FirstOrDefault();
                    var IsExist_SpecimenSignatures = context.BankSpecimenSignatures.Where(x => x.AccountNumber == Obj_.SpecimenSignatures.AccountNumber && x.IsDeleted != true).FirstOrDefault();
                    if (IsExist_Account.AccSampleSignature != null)
                    {
                        Obj_.SpecimenSignatures.SpecimenSignatureStamp1 = IsExist_Account.AccSampleSignature;
                        Obj_.SpecimenSignatures.SpecimenSignatureStamp2 = IsExist_Account.AccSampleSignature;
                        Obj_.SpecimenSignatures.SpecimenSignatureStamp3 = IsExist_Account.AccSampleSignature;
                        Obj_.SpecimenSignatures.SpecimenSignatureStamp4 = IsExist_Account.AccSampleSignature;
                    }
                    if (Obj_.SpecimenSignatures.SignatureApprovedBy != null)
                    {
                        string guid = Guid.NewGuid().ToString();
                        byte[] photo = Convert.FromBase64String(Obj_.SpecimenSignatures.SignatureApprovedBy);

                        var dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages/";

                        if (!System.IO.Directory.Exists(dir))
                        {
                            System.IO.Directory.CreateDirectory(dir);
                        }
                        using (System.IO.FileStream fs = System.IO.File.Create(Path.Combine(dir, string.Format("Img_{0}.png", guid))))
                        {
                            fs.Write(photo, 0, photo.Length);
                            //fs.Flush();
                        }
                        string base64ImageRepresentation = string.Format("Img_{0}.png", guid);
                        Obj_.SpecimenSignatures.SignatureApprovedBy = base64ImageRepresentation;
                    }
                    if (IsExist_Account == null)
                    {
                        Id = 7;
                        return Id; // Not Account Exist
                    }
                    else if (IsExist_Account != null && IsExist_SpecimenSignatures != null)
                    {
                        Id = 8;
                        return Id; // for IsExist_SpecimenSignatures Exist
                    }
                    else
                    {
                        context.SMS_Save_SpecimenSignature(
                        Obj_.SpecimenSignatures.SpecimenSignatureID,
                        Obj_.SpecimenSignatures.AccountTitle,
                        Obj_.SpecimenSignatures.AccountNumber,
                        Obj_.SpecimenSignatures.CustomerNo,
                        Obj_.SpecimenSignatures.SpecimenSignatureDate.ToString(),
                        Obj_.SpecimenSignatures.ToBeOperated,
                        Obj_.SpecimenSignatures.SignatureWithJointly,
                        Obj_.SpecimenSignatures.SpecimenSignatureStamp1,
                        Obj_.SpecimenSignatures.SpecimenSignatureStamp2,
                        Obj_.SpecimenSignatures.SpecimenSignatureStamp3,
                        Obj_.SpecimenSignatures.SpecimenSignatureStamp4,
                        Obj_.SpecimenSignatures.SignatureApprovedBy,
                        Obj_.SpecimenSignatures.IsActive,
                        false,
                        DateTime.Now,
                        DateTime.Now,
                        UserId,
                        UserId,
                        OutputId);
                        if ((int)OutputId.Value != 0) { Id = 1; } else { Id = 0; }
                        return Id;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected Entity.BankSpecimenSignature GetFetchBySpecimenSignature(int SpecimenSignatureID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.BankSpecimenSignatures.Where(x => x.SpecimenSignatureID == SpecimenSignatureID && x.IsDeleted != true).FirstOrDefault();
                    var GetFetchByAccount_ = new Entity.BankSpecimenSignature();

                    if (obj != null)
                    {
                        GetFetchByAccount_.AccountNumber = obj.AccountNumber;
                        GetFetchByAccount_.AccountTitle = obj.AccountTitle;
                        GetFetchByAccount_.CustomerNo = obj.CustomerNo;
                        GetFetchByAccount_.SpecimenSignatureDate = obj.SpecimenSignatureDate;
                        GetFetchByAccount_.ToBeOperated = obj.ToBeOperated;
                        GetFetchByAccount_.SpecimenSignatureStamp1 = obj.SpecimenSignatureStamp1;
                        GetFetchByAccount_.SpecimenSignatureStamp2 = obj.SpecimenSignatureStamp2;
                        GetFetchByAccount_.SpecimenSignatureStamp3 = obj.SpecimenSignatureStamp3;
                        GetFetchByAccount_.SpecimenSignatureStamp4 = obj.SpecimenSignatureStamp4;
                        GetFetchByAccount_.SignatureApprovedBy = obj.SignatureApprovedBy;

                        //GetFetchByAccount_.CurrencyIn                                = obj.CurrencyIn;
                    }
                    return GetFetchByAccount_;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<Entity.SMS_GetALLSpecimenSignatureList_Result> GetALLSpecimenSignatureList()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetALLSpecimenSignatureList_Result>();
                    List = context.SMS_GetALLSpecimenSignatureList().ToList();

                    foreach (var item in List)
                    {
                        item.SpecimenSignatureDate = item.SpecimenSignatureDate.Value.Date;
                    }

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteSpecimenSignature(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.BankSpecimenSignatures.Where(x => x.SpecimenSignatureID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion SpecimenSignature

        #region Cheque Book Issue

        public new string GetChequeBookIssueCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetChequeBookIssueCount().FirstOrDefault();
                    var Code = "CBI-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        protected int ChequeBookIssueAddEdit(BusinessObject.Module.Account.ChequeBook Obj_, int UserId, out int Id)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Balance_ = context.Accounts.Where(x => x.AccountNumber == Obj_.ChequeBookIssues.AccountNumber && x.Balance != null).OrderByDescending(x => x.AccountID).Select(a => a.Balance).FirstOrDefault();
                    if (Obj_.ChequeBookIssues.ChequeBookCharges >= Balance_ && Obj_.ChequeBookIssues.ChequeBookIssueID == 0 || Balance_ == null)
                    {
                        Id = -5;
                        return Id;
                    }
                    context.SMS_Save_ChequeBookIssues(
                    Obj_.ChequeBookIssues.AccountNumber,
                    Obj_.ChequeBookIssues.AccountTitle,
                    Obj_.ChequeBookIssues.ChequeBookIssueCode,
                    Obj_.ChequeBookIssues.ChequeBookIssueDate,
                    Obj_.ChequeBookIssues.ChequeBookCharges,
                    Obj_.ChequeBookIssues.Balance,
                    Obj_.ChequeBookIssues.ChequeBookNoFrom,
                    Obj_.ChequeBookIssues.ChequeBookNoTo,
                    166,
                    DateTime.Now,
                    DateTime.Now,
                    UserId,
                    UserId,
                    OutputId);

                    if (Obj_.ChequeBookIssues.ChequeBookIssueID != 0)
                    {
                        return Id = 2;
                    }
                    else
                    {
                        if ((int)OutputId.Value != 0) { Id = 1; } else { Id = 0; }
                    }
                    return Id;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<Entity.SMS_GetALLChequeBookIssue_Result> GetALLChequeBookIssue()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetALLChequeBookIssue_Result>();
                    List = context.SMS_GetALLChequeBookIssue().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.Account.ChequeBook GetChequeBookIssuebyID(int? ID)
        {
            try
            {
                {
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var List = new BusinessObject.Module.Account.ChequeBook();
                        List.ChequeBookIssues = context.ChequeBookIssues.Where(x => x.ChequeBookIssueID == ID).FirstOrDefault();
                        if (List.ChequeBookIssues != null)
                        {
                            var Balance_ = context.Accounts.Where(x => x.AccountNumber == List.ChequeBookIssues.AccountNumber && x.Balance != null).OrderByDescending(x => x.AccountID).FirstOrDefault();
                            List.AccountBalance = Balance_.Balance.ToString();
                            List.AccountTitle = Balance_.AccountTitle;
                        }
                        return List;
                    }
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteChequeBookIssue(int Id, int CurrentUser)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        var objitem = context.ChequeBookIssues.Where(x => x.ChequeBookIssueID == Id).FirstOrDefault();
                        if (objitem != null)
                        {
                            objitem.IsActive = false;
                            objitem.ModifiedAt = DateTime.Now;
                            objitem.ModifiedBy = CurrentUser;
                            var AccountTransactions = context.AccountTransactions.Where(x => x.Acc_Trans_Code == objitem.ChequeBookIssueCode && x.IsDeleted != true).ToList();
                            if (AccountTransactions != null)
                            {
                                foreach (var e in AccountTransactions)
                                {
                                    e.IsDeleted = true;
                                    e.Balance = e.Balance + objitem.ChequeBookCharges;
                                    e.ModifiedAt = DateTime.Now;
                                    e.ModifiedBy = CurrentUser;
                                }
                            }
                            var GeneralLedgerTransation = context.GeneralLedgerTransations.Where(x => x.Gen_Led_Trans_Code == objitem.ChequeBookIssueCode && x.IsDeleted != true).ToList();
                            if (GeneralLedgerTransation != null)
                            {
                                foreach (var e in GeneralLedgerTransation)
                                {
                                    e.IsDeleted = true;
                                    e.Balance = e.Balance - objitem.ChequeBookCharges;
                                    e.ModifiedAt = DateTime.Now;
                                    e.ModifiedBy = CurrentUser;
                                }
                            }
                            var Accounts = context.Accounts.Where(x => x.AccountNumber == objitem.AccountNumber).FirstOrDefault();
                            Accounts.Balance = Accounts.Balance + objitem.ChequeBookCharges;
                            Accounts.ModifiedAt = DateTime.Now;
                            Accounts.ModifiedBy = CurrentUser;

                            var GLAccounts = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == "07mis00001").FirstOrDefault();
                            GLAccounts.Balance = GLAccounts.Balance - objitem.ChequeBookCharges;
                            GLAccounts.ModifiedAt = DateTime.Now;
                            GLAccounts.ModifiedBy = CurrentUser;
                        }
                        context.SaveChanges();
                        dbTran.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        dbTran.Rollback();
                        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                        throw;
                    }
                }
            }
        }

        #endregion Cheque Book Issue

        #region Search

        protected BusinessObject.Module.Account.Account GetFetchByAccount(string AccountNumber, int CurrencyID, string CashDepositType)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GetFetchByAccount_ = new BusinessObject.Module.Account.Account();
                    if (CashDepositType == "CUAccount")
                    {
                        var obj = context.Accounts.Where(x => x.AccountNumber == AccountNumber && x.CurrencyID == CurrencyID && x.IsDeleted != true).FirstOrDefault();
                        if (obj != null)
                        {
                            GetFetchByAccount_.Name = obj.AccountTitle;
                            GetFetchByAccount_.FieldCode = obj.FieldCode;
                            GetFetchByAccount_.AccountBalance = obj.Balance.ToString();
                            if (obj.AccSampleSignature != null)
                            {
                                GetFetchByAccount_.signature = obj.AccSampleSignature.ToString();
                                string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages\\" + GetFetchByAccount_.signature.Replace("/Files/", " ");
                                byte[] imageArray = System.IO.File.ReadAllBytes(@path);
                                GetFetchByAccount_.signatureBase64 = "data:image/png;base64," + Convert.ToBase64String(imageArray);
                            }
                        }
                    }
                    else if (CashDepositType == "GLAccount")
                    {
                        //var obj = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == AccountNumber && x.CurrencyID == CurrencyID && x.IsDeleted != true).FirstOrDefault();
                        var obj = context.SMS_GetAllGeneralLedgerAccount().Where(x => x.LedgerAccount == AccountNumber && x.CurrencyID == CurrencyID && x.IsDeleted != true).FirstOrDefault();
                        if (obj != null)
                        {
                            // var Balance_ = context.GeneralLedgerTransations.Where(x => x.LedgerAccount == AccountNumber && x.Balance != null && x.CurrencyID == CurrencyID).OrderByDescending(x => x.Gen_Led_Trans_ID).Select(a => a.Balance).FirstOrDefault();
                            GetFetchByAccount_.Name = obj.Gen_Led_Tiltle;
                            GetFetchByAccount_.AccountBalance = obj.Balance.ToString();
                            //GetFetchByAccount_.CurrencyIn                                = obj.CurrencyIn;
                        }
                    }
                    return GetFetchByAccount_;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected BusinessObject.Module.Account.Account GetFetchByAccountByJV(string AccountNumber, int CurrencyID, string CashDepositType)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GetFetchByAccount_ = new BusinessObject.Module.Account.Account();                    
                    if (CashDepositType == "GLAccount")
                    {                       
                        var obj = context.SMS_GetAllGeneralLedgerAccount().Where(x => x.LedgerAccount == AccountNumber && x.CurrencyID == CurrencyID && x.IsDeleted != true).FirstOrDefault();
                        if (obj != null)
                        {
                            // var Balance_ = context.GeneralLedgerTransations.Where(x => x.LedgerAccount == AccountNumber && x.Balance != null && x.CurrencyID == CurrencyID).OrderByDescending(x => x.Gen_Led_Trans_ID).Select(a => a.Balance).FirstOrDefault();
                            GetFetchByAccount_.Name = obj.Gen_Led_Tiltle;
                            GetFetchByAccount_.AccountBalance = obj.Balance.ToString();
                            //GetFetchByAccount_.CurrencyIn                                = obj.CurrencyIn;
                        }
                        else
                        {
                            var objAcc = context.Accounts.Where(x => x.AccountNumber == AccountNumber && x.CurrencyID == CurrencyID && x.IsDeleted != true).FirstOrDefault();
                            if (objAcc != null)
                            {
                                GetFetchByAccount_.Name = objAcc.AccountTitle;
                                GetFetchByAccount_.FieldCode = objAcc.FieldCode;
                                GetFetchByAccount_.AccountBalance = objAcc.Balance.ToString();
                                if (objAcc.AccSampleSignature != null)
                                {
                                    GetFetchByAccount_.signature = objAcc.AccSampleSignature.ToString();
                                    string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages\\" + GetFetchByAccount_.signature.Replace("/Files/", " ");
                                    byte[] imageArray = System.IO.File.ReadAllBytes(@path);
                                    GetFetchByAccount_.signatureBase64 = "data:image/png;base64," + Convert.ToBase64String(imageArray);
                                }
                            }

                        }
                    }
                    return GetFetchByAccount_;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected BusinessObject.Module.Account.ChequeBook FetchChequeNumber(string ChequeNumber, string type)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GetFetchByAccount_ = new BusinessObject.Module.Account.ChequeBook();
                    Int32 ChequeNumber_ = Convert.ToInt32(ChequeNumber);
                    if (type == "ChequeBookNoFrom")
                    {
                        var obj = context.GetFetchChequeNumber(ChequeNumber_).ToList();
                        if (obj[0] > 0)
                        {
                            //var l = obj.Count();
                            GetFetchByAccount_.CheckPoint = true;
                        }
                    }
                    else if (type == "ChequeBookNoTo")
                    {
                        var obj = context.GetFetchChequeNumber(ChequeNumber_).ToList();
                        if (obj[0] > 0)
                        {
                            GetFetchByAccount_.CheckPoint = true;
                        }
                    }
                    return GetFetchByAccount_;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected Entity.Financial GetFetchByCodeNo(string FormType, string CodeNo)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GetFetchByCodeNo_ = new Entity.Financial();

                    if (FormType == "1")
                    {
                        var obj = context.Students.Where(x => x.SerialNumber == CodeNo && x.IsDeleted != true).FirstOrDefault();
                        if (obj != null)
                        {
                            GetFetchByCodeNo_.Name = obj.Name;
                            GetFetchByCodeNo_.FatherName = obj.FatherName;
                            GetFetchByCodeNo_.Nic = obj.NIC;
                            GetFetchByCodeNo_.Address = obj.CurrentAddress;
                            GetFetchByCodeNo_.Dob = obj.Dob;
                            GetFetchByCodeNo_.Mobile = obj.Mobile;

                            // GetFetchByCodeNo_.Area = obj.Name;
                        }
                    }
                    else if (FormType == "3")
                    {
                        var obj = context.Staffs.Where(x => x.StaffCode == CodeNo && x.IsDeleted != true).FirstOrDefault();
                        if (obj != null)
                        {
                            GetFetchByCodeNo_.Name = obj.FirstName;
                            GetFetchByCodeNo_.FatherName = obj.FatherName;
                            GetFetchByCodeNo_.Nic = obj.NIC;
                            GetFetchByCodeNo_.Address = obj.CurrentAddress;
                            GetFetchByCodeNo_.Dob = obj.Dob;
                            GetFetchByCodeNo_.Mobile = obj.Mobile;

                            // GetFetchByCodeNo_.Area = obj.Name;
                        }
                    }
                    else if (FormType == "2")
                    {
                        var obj = context.WorkersInfoes.Where(x => x.WorkerCode == CodeNo && x.IsDeleted != true).FirstOrDefault();
                        if (obj != null)
                        {
                            GetFetchByCodeNo_.Name = obj.WorkerName;
                            GetFetchByCodeNo_.FatherName = obj.WorkerFatherName;
                            GetFetchByCodeNo_.Nic = obj.WorkerNIC;
                            GetFetchByCodeNo_.Address = obj.WorkerCurrentAddress;
                            GetFetchByCodeNo_.Dob = obj.WorkerDOB;
                            GetFetchByCodeNo_.Mobile = obj.WorkerMobileNo;

                            // GetFetchByCodeNo_.Area = obj.Name;
                        }
                    }

                    return GetFetchByCodeNo_;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected int FetchByCHEQUE(string AccountNumber, string Number)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    int checkpoint = 0;
                    var objChequebeforeFee = context.FeeCollections.Where(x => x.AccountNumber == AccountNumber && x.CollectionCode == Number && x.IsDeleted != true).FirstOrDefault();
                    var objChequebeforWithdrawal = context.AccountCashWithDrawals.Where(x => x.AccountNumber == AccountNumber && x.Cheque_SlipNo == Number && x.IsDeleted != true).FirstOrDefault();
                    if (objChequebeforeFee == null && objChequebeforWithdrawal == null)
                    {
                        var GetFetchData_ = new BusinessObject.Module.Account.FeeCollection();
                        var obj = context.ChequeBookIssues.Where(x => x.AccountNumber == AccountNumber && x.IsActive != false).FirstOrDefault();
                        if (obj != null)
                        {
                            long from = Convert.ToInt64(obj.ChequeBookNoFrom);
                            long To = Convert.ToInt64(obj.ChequeBookNoTo);
                            long fetchNo = Convert.ToInt64(Number);
                            for (long i = from; i < To; i++)
                            {
                                if (from == fetchNo)
                                {
                                    checkpoint = 1;
                                    break;
                                }
                                else { from++; }
                            }
                        }
                    }
                    else
                    {
                        checkpoint = 2;
                    }
                    return checkpoint;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected BusinessObject.Module.Account.FeeCollection FetchByPOS(string Number)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GetFetchData_ = new BusinessObject.Module.Account.FeeCollection();
                    GetFetchData_.FeeCollections = new Entity.FeeCollection();
                    var obj = context.POSCardIssuances.Where(x => x.CardNumber == Number && x.IsActive != false).FirstOrDefault();
                    if (obj != null)
                    {
                        var obj2 = context.Accounts.Where(x => x.AccountNumber == obj.BankAccNo && x.IsActive != false).FirstOrDefault();
                        if (obj2 != null && (obj.UserType == "1" || obj.UserType == "2"))
                        {
                            var obj3 = context.Students.Where(x => x.StdCode == obj.UserCode && x.IsDeleted != true).FirstOrDefault();
                            var GetFetchByAccount_ = new Entity.Student();
                            GetFetchData_.FeeCollections.AccountNumber = obj2.AccountNumber.ToString();
                            GetFetchData_.AccountTitle = obj2.AccountTitle;
                            GetFetchData_.AccountBalance = obj2.Balance.ToString();
                            GetFetchData_.FeeCollections.StudCode = obj.UserCode.ToString();
                            GetFetchData_.FeeCollections.StudName = obj.UserName.ToString();
                            GetFetchData_.FeeCollections.StudClass = obj3.CurrentClass.ToString();
                            GetFetchData_.FatherName = obj3.FatherName.ToString();
                            GetFetchData_.CurrentAddress = obj3.CurrentAddress.ToString();
                        }
                        else
                        {                                                                            
                                GetFetchData_.FeeCollections.AccountNumber = obj2.AccountNumber.ToString();
                                GetFetchData_.AccountTitle = obj2.AccountTitle;
                                GetFetchData_.AccountBalance = obj2.Balance.ToString();              
                            
                        }
                    }
                    return GetFetchData_;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected Entity.Student GetFetchByStudentCode(string Number)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.Students.Where(x => x.StdCode == Number && x.IsDeleted != true).FirstOrDefault();
                    var GetFetchByAccount_ = new Entity.Student();

                    if (obj != null)
                    {
                        GetFetchByAccount_.Name = obj.Name;
                        GetFetchByAccount_.CurrentClass = obj.CurrentClass;
                        GetFetchByAccount_.Gender = obj.Gender;
                        GetFetchByAccount_.FatherName = obj.FatherName;
                        GetFetchByAccount_.AdmissionDate = obj.AdmissionDate;
                    }
                    return GetFetchByAccount_;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected Entity.FeeCollection GetFetchData(string Number, string Type)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GetFetchByAccount_ = new Entity.FeeCollection();

                    if (Type == "Pos")
                    {
                        var obj = context.Accounts.Where(x => x.AccountNumber == Number && x.IsDeleted != true).FirstOrDefault();

                        if (obj != null)
                        {
                            // GetFetchByAccount_.AccountTitle = obj.AccountTitle;
                            GetFetchByAccount_.AccountNumber = obj.AccountNumber;
                            //GetFetchByAccount_.StudCode = obj.Name;
                            //GetFetchByAccount_.StudName = obj.Class;
                        }
                    }
                    return GetFetchByAccount_;
                    //   var obj = context.Students.Where(x => x.StdCode == Number && x.IsDeleted != true).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected BusinessObject.Module.Account.Account GetFetchData2(string Number, string Type)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GetFetchByAccount_ = new BusinessObject.Module.Account.Account();
                    var objCardIssuance = context.POSCardIssuances.Where(x => x.UserCode == Number && x.IsActive != false).FirstOrDefault();
                    GetFetchByAccount_.Accounts = new Entity.Account();

                    if (Type == "1" || Type == "2")
                    {
                        var obj = context.Students.Where(x => x.StdCode == Number && x.IsDeleted != true).FirstOrDefault();

                        if (obj != null)
                        {
                            GetFetchByAccount_.Accounts.FieldCodeName = obj.Name;
                            GetFetchByAccount_.Accounts.AccountTitle = obj.Name;
                            GetFetchByAccount_.Accounts.FieldCodeFatherName = obj.FatherName;
                            GetFetchByAccount_.Accounts.FieldCodeMotherName = obj.MotherName;
                            GetFetchByAccount_.AdmissionDate = obj.AdmissionDate;
                            GetFetchByAccount_.Accounts.FieldCodeDOB = obj.Dob;
                            GetFetchByAccount_.Accounts.FieldCodeCNIC = obj.NIC;
                            GetFetchByAccount_.Accounts.FieldCodeMobile = obj.EmergencyPhone;
                            GetFetchByAccount_.Accounts.FieldCodeAddress = obj.CurrentAddress;
                            GetFetchByAccount_.Accounts.ProfilePictureURL = obj.StdProfilePictureURL;
                        }
                    }
                    else if (Type == "3")
                    {
                        var obj = context.Staffs.Where(x => x.StaffJamiaCode == Number && x.IsDeleted != true).FirstOrDefault();

                        if (obj != null)
                        {
                            GetFetchByAccount_.Accounts.FieldCodeName = obj.FirstName + ' ' + obj.LastName;
                            GetFetchByAccount_.Accounts.AccountTitle = obj.FirstName + ' ' + obj.LastName;
                            GetFetchByAccount_.Accounts.FieldCodeFatherName = obj.FatherName;
                            GetFetchByAccount_.Accounts.FieldCodeMotherName = obj.MotherName;
                            GetFetchByAccount_.Accounts.FieldCodeDOB = obj.Dob;
                            GetFetchByAccount_.Accounts.FieldCodeCNIC = obj.NIC;
                            GetFetchByAccount_.Accounts.FieldCodeMobile = obj.Mobile;
                            GetFetchByAccount_.Accounts.FieldCodeAddress = obj.CurrentAddress;
                            GetFetchByAccount_.Accounts.ProfilePictureURL = obj.StaffProfilePictureURL;
                        }
                    }
                    else if (Type == "4")
                    {
                        var obj = context.WorkersInfoes.Where(x => x.JamiaCode == Number && x.IsDeleted != true).FirstOrDefault();

                        if (obj != null)
                        {
                            GetFetchByAccount_.Accounts.FieldCodeName = obj.WorkerName;
                            GetFetchByAccount_.Accounts.AccountTitle = obj.WorkerName;
                            GetFetchByAccount_.Accounts.FieldCodeFatherName = obj.WorkerFatherName;
                            GetFetchByAccount_.Accounts.FieldCodeMotherName = "";
                            GetFetchByAccount_.Accounts.FieldCodeDOB = obj.WorkerDOB;
                            GetFetchByAccount_.Accounts.FieldCodeCNIC = obj.WorkerNIC;
                            GetFetchByAccount_.Accounts.FieldCodeMobile = obj.WorkerMobileNo;
                            GetFetchByAccount_.Accounts.FieldCodeAddress = obj.WorkerCurrentAddress;
                            GetFetchByAccount_.Accounts.ProfilePictureURL = obj.WorkerProfilePictureURL;
                            GetFetchByAccount_.Accounts.DepartmentId = obj.DepartmentID;
                            GetFetchByAccount_.WorkerDailyBasisStatus = obj.WorkerDailyBasisStatus;
                            GetFetchByAccount_.CardNumber = objCardIssuance == null ? "" : objCardIssuance.CardNumber;
                        }
                    }
                    else if (Type == "5")
                    {
                        var obj = context.Suppliers.Where(x => x.SupplierCode == Number && x.IsDeleted != true).FirstOrDefault();

                        if (obj != null)
                        {
                            GetFetchByAccount_.Accounts.AccountTitle = obj.CompanyName;
                            // GetFetchByAccount_.PictureSrc = obj.StdProfilePictureURL;
                            //  GetFetchByAccount_.Accounts.Phone = obj.ContactNumber1;
                            // GetFetchByAccount_.Accounts.Nic = obj;
                            // GetFetchByAccount_.FatherName = obj;
                            //  GetFetchByAccount_.Dob = obj.;
                            //   GetFetchByAccount_.Area = obj.Address;
                            //  GetFetchByAccount_.DepartmentName = obj.CurrentAddress;
                        }
                    }

                    else if (Type == "10")
                    {
                        var EmployyeId = context.Employees.Where(x => x.FirstName +" "+x.LastName == Number && x.IsDeleted != true).FirstOrDefault();
                        Int32 _EmployeeId = EmployyeId.EmployeeId;
                        var obj = context.Employees.Where(x => x.EmployeeId == _EmployeeId && x.IsDeleted != true).FirstOrDefault();

                        if (obj != null)
                        {
                            GetFetchByAccount_.Accounts.FieldCodeName = obj.FirstName + ' ' + obj.LastName;
                            GetFetchByAccount_.Accounts.FieldCodeCNIC = obj.NIC;
                            GetFetchByAccount_.Accounts.FieldCodeMobile = obj.Mobile;
                            GetFetchByAccount_.Accounts.FieldCodeAddress = obj.Address;
                        }
                    }

                    return GetFetchByAccount_;
                    //   var obj = context.Students.Where(x => x.StdCode == Number && x.IsDeleted != true).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<Entity.SMS_GetALLAccountTransactionLogs_Result> GetAllAccountLog()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetALLAccountTransactionLogs_Result>();
                    List = context.SMS_GetALLAccountTransactionLogs().ToList();

                    foreach (var item in List)
                    {
                        item.CreatedDate = item.CreatedDate.Value.Date;
                    }

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected Entity.Account GetFetchByNic(string Nic, string AcctType)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (AcctType == "1")
                    {
                        var obj = context.Students.Where(x => x.NIC == Nic && x.IsDeleted != true).FirstOrDefault();
                        var GetFetchByNic_ = new Entity.Account();

                        if (obj != null)
                        {
                            GetFetchByNic_.AccountTitle = obj.Name;
                            GetFetchByNic_.CurrAddress = obj.CurrentAddress;
                            GetFetchByNic_.Phone = obj.Mobile;
                        }
                        return GetFetchByNic_;
                    }
                    else if (AcctType == "2")
                    {
                        var obj = context.Staffs.Where(x => x.NIC == Nic && x.IsDeleted != true).FirstOrDefault();
                        var GetFetchByNic_ = new Entity.Account();
                        if (obj != null)
                        {
                            GetFetchByNic_.AccountTitle = obj.FirstName;
                            GetFetchByNic_.CurrAddress = obj.CurrentAddress;
                            GetFetchByNic_.Phone = obj.Mobile;
                        }
                        return GetFetchByNic_;
                    }
                    else
                    {
                        var GetFetchByNic_ = new Entity.Account();
                        return GetFetchByNic_;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected Entity.Account GetFetchByPhone(string Phone, string AcctType)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (AcctType == "1")
                    {
                        var obj = context.Students.Where(x => x.Mobile == Phone && x.IsDeleted != true).FirstOrDefault();
                        var GetFetchByNic_ = new Entity.Account();

                        if (obj != null)
                        {
                            GetFetchByNic_.AccountTitle = obj.Name;
                            GetFetchByNic_.CurrAddress = obj.CurrentAddress;
                            GetFetchByNic_.Phone = obj.Mobile;
                        }
                        return GetFetchByNic_;
                    }
                    else if (AcctType == "2")
                    {
                        var obj = context.Staffs.Where(x => x.Mobile == Phone && x.IsDeleted != true).FirstOrDefault();
                        var GetFetchByNic_ = new Entity.Account();
                        if (obj != null)
                        {
                            GetFetchByNic_.AccountTitle = obj.FirstName;
                            GetFetchByNic_.CurrAddress = obj.CurrentAddress;
                            GetFetchByNic_.Phone = obj.Mobile;
                        }
                        return GetFetchByNic_;
                    }
                    else
                    {
                        var GetFetchByNic_ = new Entity.Account();
                        return GetFetchByNic_;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<BusinessObject.Module.Account.Account> GetJamiaListbyDepart(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<BusinessObject.Module.Account.Account>();
                    if (id == 1)
                    {
                        var Students = context.Students.Where(x => x.IsDeleted == false && x.StdCode != null && (x.Gender == "Male" || x.Gender == "مرد")).OrderByDescending(x => x.StdID).Select(a => new { Value = a.StdID, Text = a.StdCode }).ToList();
                        List = Students.Select(p => new BusinessObject.Module.Account.Account
                        {
                            DropId = p.Value,
                            DropVal = p.Text
                        }).ToList();
                    }
                    else if (id == 2)
                    {
                        var Students = context.Students.Where(x => x.IsDeleted == false && x.StdCode != null && (x.Gender == "Female" || x.Gender == "عورت")).OrderByDescending(x => x.StdID).Select(a => new { Value = a.StdID, Text = a.StdCode }).ToList();
                        List = Students.Select(p => new BusinessObject.Module.Account.Account
                        {
                            DropId = p.Value,
                            DropVal = p.Text
                        }).ToList();
                    }
                    else if (id == 3)
                    {
                        var Staffs = context.Staffs.Where(x => x.IsDeleted == false && x.StaffJamiaCode != null).OrderByDescending(x => x.StaffID).Select(a => new { Value = a.StaffID, Text = a.StaffJamiaCode }).ToList();
                        List = Staffs.Select(p => new BusinessObject.Module.Account.Account
                        {
                            DropId = p.Value,
                            DropVal = p.Text
                        }).ToList();
                    }
                    else if (id == 4)
                    {
                        var WorkersInfoes = context.WorkersInfoes.Where(x => x.IsDeleted == false && x.JamiaCode != null).OrderByDescending(x => x.WorkersID).Select(a => new { Value = a.WorkersID, Text = a.JamiaCode }).ToList();
                        List = WorkersInfoes.Select(p => new BusinessObject.Module.Account.Account
                        {
                            DropId = p.Value,
                            DropVal = p.Text
                        }).ToList();
                    }
                    else if (id == 10)
                    {
                        var WorkersInfoes = context.Employees.Where(x => x.IsDeleted == false && x.EmployeeCode != null).OrderByDescending(x => x.EmployeeId).Select(a => new { Value = a.EmployeeId, Text = a.FirstName +" "+a.LastName }).ToList();
                        List = WorkersInfoes.Select(p => new BusinessObject.Module.Account.Account
                        {
                            DropId = p.Value,
                            DropVal = p.Text
                        }).ToList();
                    }

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected Entity.BankSpecimenSignature GetSignaturesByAccount(string Number)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.BankSpecimenSignatures.Where(x => x.AccountNumber == Number && x.IsDeleted != true).FirstOrDefault();
                    var GetFetchByAccount_ = new Entity.BankSpecimenSignature();

                    if (obj != null)
                    {
                        GetFetchByAccount_.SpecimenSignatureStamp1 = obj.SpecimenSignatureStamp1;
                        GetFetchByAccount_.SpecimenSignatureStamp2 = obj.SpecimenSignatureStamp2;
                        GetFetchByAccount_.SpecimenSignatureStamp3 = obj.SpecimenSignatureStamp3;
                        GetFetchByAccount_.SpecimenSignatureStamp4 = obj.SpecimenSignatureStamp4;
                        if (obj.SpecimenSignatureStamp1 != null)
                        {
                            GetFetchByAccount_.SpecimenSignatureStamp1 = obj.SpecimenSignatureStamp1.ToString();
                            string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages\\" + GetFetchByAccount_.SpecimenSignatureStamp1.Replace("/Files/", " ");
                            byte[] imageArray = System.IO.File.ReadAllBytes(@path);
                            GetFetchByAccount_.SpecimenSignatureStamp1 = "data:image/png;base64," + Convert.ToBase64String(imageArray);
                        }
                        if (obj.SpecimenSignatureStamp2 != null)
                        {
                            GetFetchByAccount_.SpecimenSignatureStamp2 = obj.SpecimenSignatureStamp2.ToString();
                            string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages\\" + GetFetchByAccount_.SpecimenSignatureStamp2.Replace("/Files/", " ");
                            byte[] imageArray = System.IO.File.ReadAllBytes(@path);
                            GetFetchByAccount_.SpecimenSignatureStamp2 = "data:image/png;base64," + Convert.ToBase64String(imageArray);
                        }
                        if (obj.SpecimenSignatureStamp3 != null)
                        {
                            GetFetchByAccount_.SpecimenSignatureStamp3 = obj.SpecimenSignatureStamp3.ToString();
                            string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages\\" + GetFetchByAccount_.SpecimenSignatureStamp3.Replace("/Files/", " ");
                            byte[] imageArray = System.IO.File.ReadAllBytes(@path);
                            GetFetchByAccount_.SpecimenSignatureStamp3 = "data:image/png;base64," + Convert.ToBase64String(imageArray);
                        }
                        if (obj.SpecimenSignatureStamp4 != null)
                        {
                            GetFetchByAccount_.SpecimenSignatureStamp4 = obj.SpecimenSignatureStamp4.ToString();
                            string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages\\" + GetFetchByAccount_.SpecimenSignatureStamp4.Replace("/Files/", " ");
                            byte[] imageArray = System.IO.File.ReadAllBytes(@path);
                            GetFetchByAccount_.SpecimenSignatureStamp4 = "data:image/png;base64," + Convert.ToBase64String(imageArray);
                        }
                    }
                    return GetFetchByAccount_;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion Search

        #region Financial

        protected int FinancialAddEdit(BusinessObject.Module.Account.Financial Obj_, int UserId, out int Id)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                if (!string.IsNullOrEmpty(Obj_.PictureSrc))
                {
                    string[] imageUrl;
                    imageUrl = Obj_.PictureSrc.Split(',');
                    string[] imageUrlSplit = imageUrl[0].Split(':', '/', ';');
                    byte[] data = Convert.FromBase64String(imageUrl[1]);
                    var path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "ProfilePicture/";
                    var fileName = DateTime.Now.ToString("ddMMyyyHmmss") + '.' + imageUrlSplit[2];
                    if (!System.IO.Directory.Exists(path))
                    {
                        System.IO.Directory.CreateDirectory(path);
                    }
                    System.IO.File.WriteAllBytes(path + fileName, data);
                    Obj_.PictureSrc = "/Files/ProfilePicture/" + fileName;
                }
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Balance_ = context.Accounts.Where(x => x.AccountNumber == Obj_.Financials.CodeNo && x.Balance != null).OrderByDescending(x => x.AccountID).Select(a => a.Balance).FirstOrDefault();
                    if (Obj_.Financials.CodeNo == "")
                    {
                        Id = 5;
                        return Id;
                    }
                    else
                    {
                        context.SMS_Save_Financial(
                        Obj_.Financials.FinancialID,
                        Obj_.Financials.FinancialCode,
                        Obj_.Financials.AccountTypID,
                        Obj_.Financials.Name,
                        Obj_.Financials.FatherName,
                        Obj_.Financials.Dob,
                        Obj_.Financials.Area,
                        Obj_.Financials.Nic,
                        Obj_.Financials.Mobile,
                        Obj_.Financials.Department,
                        Obj_.Financials.CodeNo,
                        Obj_.Financials.Address,
                        Obj_.Financials.WorkResponsibility,
                        Obj_.Financials.OpenSalary,
                        Obj_.Financials.IntroductoryName,
                        Obj_.Financials.IntroductoryFatherName,
                        Obj_.Financials.IntroductoryNic,
                        Obj_.Financials.IntroductoryAccountNumber,
                        Obj_.Financials.IntroductoryAddress,
                        Obj_.Financials.IntroductoryMobile,
                        Obj_.Financials.IntroductorySign,
                        Obj_.Financials.NominatorName,
                        Obj_.Financials.NominatorFatherName,
                        Obj_.Financials.NominatorNic,
                        Obj_.Financials.NominatorRelation,
                        Obj_.Financials.NominatorAddress,
                        Obj_.Financials.NominatorMobile,
                        Obj_.Financials.NominatorSign,
                        Obj_.Financials.OfficeNo,
                        Obj_.Financials.OfficeDate,
                        Obj_.Financials.OfficeSign,
                        Obj_.Financials.BranchID,
                        Obj_.Financials.IsLocal,
                        Obj_.Financials.DivisionId,
                        Obj_.Financials.UnitId,
                        Obj_.Financials.DepartmentId,
                        Obj_.Financials.IsActive,
                        false,
                        DateTime.Now,
                        DateTime.Now,
                        UserId,
                        UserId,
                        Obj_.PictureSrc,
                        OutputId);
                        if ((int)OutputId.Value != 0) { Id = 1; } else { Id = 0; }
                        return Id;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetFinancialCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetFinancialCount().FirstOrDefault();
                    var Code = "Finan-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetAllFinancial_Result> GetAllFinancial()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllFinancial_Result>();
                    List = context.SMS_GetAllFinancial().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.Financial GetFinancialbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new Entity.Financial();
                    List = context.Financials.Where(x => x.FinancialID == ID).FirstOrDefault();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.Account.Financial GetFinancialbyAccountID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var ListGet = new Entity.Account();
                    var ListGetV = new Entity.AccountVerifier();
                    var ListGetH = new Entity.AccountHeirsInfo();
                    var ListGetF = new Entity.Financial();

                    var ListSet = new BusinessObject.Module.Account.Financial();
                    ListSet.Financials = ListGetF;
                    ListGet = context.Accounts.Where(x => x.AccountID == ID).FirstOrDefault();
                    ListGetV = context.AccountVerifiers.Where(x => x.AccountID == ID).FirstOrDefault();
                    ListGetH = context.AccountHeirsInfoes.Where(x => x.AccountID == ID).FirstOrDefault();

                    if (ListGet != null)
                    {
                        ListSet.Financials.ProfilePictureURL = ListGet.ProfilePictureURL;
                        ListSet.PictureSrc = ListGet.ProfilePictureURL;
                        ListSet.Financials.FinancialCode = ListGet.AccountCode;
                        ListSet.Financials.Name = ListGet.AccountTitle;
                        ListSet.Financials.CodeNo = ListGet.FieldCode;
                        ListSet.Financials.FatherName = ListGet.FieldCodeFatherName;
                        ListSet.Financials.Dob = ListGet.FieldCodeDOB;
                        ListSet.Financials.Area = ListGet.FieldCodeAddress;
                        ListSet.Financials.Nic = ListGet.FieldCodeCNIC;
                        ListSet.Financials.Mobile = ListGet.FieldCodeMobile;
                        ListSet.Financials.AccountTypID = ListGet.AccountTypID;
                        //ListSet.Financials.Mobile = ListGet.Phone;
                        //ListSet.Financials.Area = ListGet.CurrAddress;

                        ListSet.Financials.IntroductoryName = ListGetV.AccVerifierName;
                        ListSet.Financials.IntroductoryFatherName = ListGetV.AccvVrifierGuardianName;
                        ListSet.Financials.IntroductoryNic = ListGetV.AccVerifierNIC;
                        ListSet.Financials.IntroductoryMobile = ListGetV.AccVerifierPhoneNo;
                        ListSet.Financials.IntroductoryAddress = ListGetV.AccVerifierAddress;
                        ListSet.Financials.IntroductoryAccountNumber = ListGetV.AccountNumber;

                        ListSet.Financials.NominatorName = ListGetH.AccHeirsName;
                        ListSet.Financials.NominatorFatherName = ListGetH.AccHeirsGuardianName;
                        ListSet.Financials.NominatorMobile = ListGetH.AccHeirsPhoneNo;
                        ListSet.Financials.NominatorNic = ListGetH.AccHeirsNIC;
                        ListSet.Financials.NominatorRelation = ListGetH.RelationshipWithAccountHolder;
                        ListSet.Financials.NominatorAddress = ListGetH.AccHeirsAddress;
                    }
                    return ListSet;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteFinancial(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.Financials.Where(x => x.FinancialID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion Financial

        #region Document

        public new string InportDataSetAccount(DataSet ds, int UserId, string Culture)
        {
            try
            {
                int count = 0;
                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Culture == "en-US" || Culture == "ur-PK")
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            var AccountNum = ds.Tables[0].Rows[i][3].ToString();
                            string checkNull = Regex.Replace(AccountNum, @"\s+", "");
                            if (checkNull != "" && checkNull != null)
                            {
                                var AccountNumCheck = context.Accounts.Where(x => x.AccountNumber == AccountNum && x.IsDeleted != true).ToList();

                                if (AccountNumCheck.Count == 0)
                                {
                                    Entity.Account Account = new Entity.Account();
                                    //Account.StdID = 0;
                                    Account.AccountCode = ds.Tables[0].Rows[i][0].ToString();
                                    Account.AccountTypID = Convert.ToInt16(ds.Tables[0].Rows[i][1].ToString());
                                    Account.FieldCode = ds.Tables[0].Rows[i][2].ToString();
                                    Account.AccountNumber = ds.Tables[0].Rows[i][3].ToString();
                                    Account.AccountTitle = ds.Tables[0].Rows[i][4].ToString();
                                    Account.CreditAmount = Convert.ToDecimal(ds.Tables[0].Rows[i][5].ToString());
                                    Account.Naration = ds.Tables[0].Rows[i][6].ToString();
                                    Account.ReferenceNo = ds.Tables[0].Rows[i][7].ToString();
                                    Account.CurrencyID = Convert.ToInt16(ds.Tables[0].Rows[i][8].ToString());
                                    Account.Purpose = ds.Tables[0].Rows[i][9].ToString();
                                    if (Account.AccountTypID == 1 || Account.AccountTypID == 2)
                                    {
                                        string FieldCode = Account.FieldCode;
                                        var obj = context.Students.Where(x => x.StdCode == FieldCode && x.IsDeleted != true).FirstOrDefault();

                                        if (obj != null)
                                        {
                                            //AccountModel.Accounts.AccountTitle = obj.Name;
                                            Account.FieldCodeMobile = obj.EmergencyPhone;
                                            Account.FieldCodeCNIC = obj.NIC;
                                            Account.FieldCodeFatherName = obj.FatherName;
                                            Account.FieldCodeDOB = obj.Dob;
                                            Account.FieldCodeAddress = obj.CurrentAddress;
                                            Account.FieldCodeName = obj.Name;
                                            Account.FieldCode = obj.StdCode;
                                            //   AccountModel.DepartmentName = obj.CurrentAddress;
                                        }
                                    }
                                    if (Account.AccountTypID == 3)
                                    {
                                        string FieldCode = Account.FieldCode;
                                        var obj = context.Staffs.Where(x => x.StaffJamiaCode == FieldCode && x.IsDeleted != true).FirstOrDefault();

                                        if (obj != null)
                                        {
                                            Account.FieldCodeMobile = obj.Mobile;
                                            Account.FieldCodeCNIC = obj.NIC;
                                            Account.FieldCodeFatherName = obj.FatherName;
                                            Account.FieldCodeDOB = obj.Dob;
                                            Account.FieldCodeAddress = obj.CurrentAddress;
                                            Account.FieldCodeName = obj.FirstName;
                                            Account.FieldCode = obj.StaffJamiaCode;
                                        }
                                    }
                                    if (Account.AccountTypID == 4)
                                    {
                                        string FieldCode = Account.FieldCode;
                                        var obj = context.WorkersInfoes.Where(x => x.WorkerCode == FieldCode && x.IsDeleted != true).FirstOrDefault();

                                        if (obj != null)
                                        {
                                            Account.FieldCodeMobile = obj.WorkerMobileNo;
                                            Account.FieldCodeCNIC = obj.WorkerNIC;
                                            Account.FieldCodeFatherName = obj.WorkerFatherName;
                                            Account.FieldCodeDOB = obj.WorkerDOB;
                                            Account.FieldCodeAddress = obj.WorkerCurrentAddress;
                                            Account.FieldCodeName = obj.WorkerName;
                                            Account.FieldCode = obj.JamiaCode;
                                        }
                                    }
                                    Account.AccountStatus = "Active";
                                    Account.CreatedAt = DateTime.Now;
                                    Account.CreatedBy = UserId;
                                    Account.IsDeleted = false;
                                    Account.IsActive = true;
                                    context.Accounts.Add(Account);
                                    context.SaveChanges();
                                    count += 1;
                                }
                            }
                        }
                    }
                    else
                    {
                    }
                    return count.ToString();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public BusinessObject.Module.Account.CashDeposit PrintCashDeposit(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new BusinessObject.Module.Account.CashDeposit();
                    List.CashDeposits = context.AccountCashDeposits.Where(x => x.CashDepositID == ID).FirstOrDefault();
                    if (List.CashDeposits != null)
                    {
                        var ListAcct = new Entity.Account();
                        ListAcct = context.Accounts.Where(x => x.AccountNumber == List.CashDeposits.AccountNumber).FirstOrDefault();
                        var CurrencyName = context.Currencies.Where(x => x.CurrencyID == List.CashDeposits.CurrencyID && x.CurrencyCode != null).Select(a => a.CurrencyCode).FirstOrDefault();

                        if (ListAcct != null)
                        {
                            List.DepositorCNIC = ListAcct.Nic;
                        }
                        if (CurrencyName != null)
                        {
                            List.CurrancyName = CurrencyName;
                        }
                    }
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.Account.CashWithdrawal PrintCashWithdrawal(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new BusinessObject.Module.Account.CashWithdrawal();
                    List.CashWithdrawals = context.AccountCashWithDrawals.Where(x => x.CashWithDrawalID == ID).FirstOrDefault();
                    if (List.CashWithdrawals != null)
                    {
                        var ListAcct = new Entity.Account();
                        ListAcct = context.Accounts.Where(x => x.AccountNumber == List.CashWithdrawals.AccountNumber).FirstOrDefault();
                        var CurrencyName = context.Currencies.Where(x => x.CurrencyID == List.CashWithdrawals.CurrencyID && x.CurrencyCode != null).Select(a => a.CurrencyCode).FirstOrDefault();

                        if (ListAcct != null)
                        {
                            List.DepositorCNIC = ListAcct.Nic;
                        }
                        if (CurrencyName != null)
                        {
                            List.CurrancyName = CurrencyName;
                        }
                    }
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.Account.FeeCollection PrintFeeSlip(string FeeCollectCode)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new BusinessObject.Module.Account.FeeCollection();
                    List.FeeCollections = context.FeeCollections.Where(x => x.FeeCollect_Code == FeeCollectCode).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion Document

        #region Amount To Word
        public String changeToWords(String numb, bool isCurrency)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            String val = "", wholeNo = numb, points = "", andStr = "", pointStr = "";
            String endStr = (isCurrency) ? ("Only") : ("");
            try
            {
                int decimalPlace = numb.IndexOf(".");
                if (decimalPlace > 0)
                {
                    wholeNo = numb.Substring(0, decimalPlace);
                    points = numb.Substring(decimalPlace + 1);
                    if (Convert.ToInt32(points) > 0)
                    {
                        andStr = (isCurrency) ? ("and") : (".");// just to separate whole numbers from points/cents
                        endStr = (isCurrency) ? ("Cents " + endStr) : ("");
                        pointStr = translateCents(points);
                    }
                }
                if (Culture == "en-US")
                    val = String.Format("{0} {1}{2} {3}", translateWholeNumberInEng(wholeNo).Trim(), andStr, pointStr, endStr);
                else
                {
                    val = String.Format("{0} {1}{2} {3}", translateWholeNumberInUrdu(wholeNo).Trim(), andStr, pointStr, endStr);
                }
            }
            catch {; }
            return val;
        }
        private String translateWholeNumberInEng(String number)
        {
            string word = "";
            try
            {
                bool beginsZero = false;//tests for 0XX
                bool isDone = false;//test if already translated
                double dblAmt = (Convert.ToDouble(number));
                //if ((dblAmt > 0) && number.StartsWith("0"))
                if (dblAmt > 0)
                {//test for zero or digit zero in a nuemric
                    beginsZero = number.StartsWith("0");
                    int numDigits = number.Length;
                    int pos = 0;//store digit grouping
                    String place = "";//digit grouping name:hundres,thousand,etc...
                    switch (numDigits)
                    {
                        case 1://ones' range
                            word = onesInEng(number);
                            isDone = true;
                            break;
                        case 2://tens' range
                            word = tensInEng(number);
                            isDone = true;
                            break;
                        case 3://hundreds' range
                            if (beginsZero == false)
                            {
                                pos = (numDigits % 3) + 1;
                                place = " Hundred ";
                            }
                            else
                            {
                                pos = (numDigits % 3) + 1;
                                place = "";
                            }
                            break;
                        case 4://thousands' range
                        case 5:
                        case 6:
                            pos = (numDigits % 4) + 1;
                            place = " Thousand ";
                            break;
                        case 7://millions' range
                        case 8:
                        case 9:
                            pos = (numDigits % 7) + 1;
                            place = " Million ";
                            break;
                        case 10://Billions's range
                            pos = (numDigits % 10) + 1;
                            place = " Billion ";
                            break;
                        //add extra case options for anything above Billion...
                        default:
                            isDone = true;
                            break;
                    }
                    if (!isDone)
                    {//if transalation is not done, continue...(Recursion comes in now!!)
                        word = translateWholeNumberInEng(number.Substring(0, pos)) + place + translateWholeNumberInEng(number.Substring(pos));
                        //check for trailing zeros
                        if (beginsZero) word = " and " + word.Trim();
                    }
                    //ignore digit grouping names
                    if (word.Trim().Equals(place.Trim())) word = "";
                }
            }
            catch {; }
            return word.Trim();
        }

        private String translateWholeNumberInUrdu(String number)
        {
            string word = "";
            try
            {
                bool beginsZero = false;//tests for 0XX
                bool isDone = false;//test if already translated
                double dblAmt = (Convert.ToDouble(number));
                //if ((dblAmt > 0) && number.StartsWith("0"))
                if (dblAmt > 0)
                {//test for zero or digit zero in a nuemric
                    beginsZero = number.StartsWith("0");
                    int numDigits = number.Length;
                    int pos = 0;//store digit grouping
                    String place = "";//digit grouping name:hundres,thousand,etc...
                    switch (numDigits)
                    {
                        case 1://ones' range
                            word = onesInUrdu(number);
                            isDone = true;
                            break;
                        case 2://tens' range
                            word = tensInUrdu(number);
                            isDone = true;
                            break;
                        case 3://hundreds' range
                            if (beginsZero == false)
                            {
                                pos = (numDigits % 3) + 1;
                                place = " سو ";
                            }
                            else
                            {
                                pos = (numDigits % 3) + 1;
                                place = "";
                            }
                            break;
                        case 4://thousands' range
                        case 5:
                        case 6:
                            pos = (numDigits % 4) + 1;
                            place = " ہزار ";
                            break;
                        case 7://millions' range
                        case 8:
                        case 9:
                            pos = (numDigits % 7) + 1;
                            place = " دس لاکھ ";
                            break;
                        case 10://Billions's range
                            pos = (numDigits % 10) + 1;
                            place = " ارب ";
                            break;
                        //add extra case options for anything above Billion...
                        default:
                            isDone = true;
                            break;
                    }
                    if (!isDone)
                    {//if transalation is not done, continue...(Recursion comes in now!!)
                        word = translateWholeNumberInUrdu(number.Substring(0, pos)) + place + translateWholeNumberInUrdu(number.Substring(pos));
                        //check for trailing zeros
                        if (beginsZero) word = " اور " + word.Trim();
                    }
                    //ignore digit grouping names
                    if (word.Trim().Equals(place.Trim())) word = "";
                }
            }
            catch {; }
            return word.Trim();
        }

        private String tensInEng(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = null;
            switch (digt)
            {
                case 10:
                    name = "Ten";
                    break;
                case 11:
                    name = "Eleven";
                    break;
                case 12:
                    name = "Twelve";
                    break;
                case 13:
                    name = "Thirteen";
                    break;
                case 14:
                    name = "Fourteen";
                    break;
                case 15:
                    name = "Fifteen";
                    break;
                case 16:
                    name = "Sixteen";
                    break;
                case 17:
                    name = "Seventeen";
                    break;
                case 18:
                    name = "Eighteen";
                    break;
                case 19:
                    name = "Nineteen";
                    break;
                case 20:
                    name = "Twenty";
                    break;
                case 30:
                    name = "Thirty";
                    break;
                case 40:
                    name = "Fourty";
                    break;
                case 50:
                    name = "Fifty";
                    break;
                case 60:
                    name = "Sixty";
                    break;
                case 70:
                    name = "Seventy";
                    break;
                case 80:
                    name = "Eighty";
                    break;
                case 90:
                    name = "Ninety";
                    break;
                default:
                    if (digt > 0)
                    {
                        name = tensInEng(digit.Substring(0, 1) + "0") + " " + onesInEng(digit.Substring(1));
                    }
                    break;
            }
            return name;
        }

        private String tensInUrdu(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = null;
            switch (digt)
            {
                case 10:
                    name = "دس";
                    break;
                case 11:
                    name = "گیارہ";
                    break;
                case 12:
                    name = "بارہ";
                    break;
                case 13:
                    name = "تیرہ";
                    break;
                case 14:
                    name = "چودہ";
                    break;
                case 15:
                    name = "پندرہ";
                    break;
                case 16:
                    name = "سولہ";
                    break;
                case 17:
                    name = "سترہ";
                    break;
                case 18:
                    name = "اٹھارہ";
                    break;
                case 19:
                    name = "انیس";
                    break;
                case 20:
                    name = "بیس";
                    break;
                case 21:
                    name = "اکیس";
                    break;
                case 22:
                    name = "بائیس";
                    break;
                case 23:
                    name = "تائیس";
                    break;
                case 24:
                    name = "چوبیس";
                    break;
                case 25:
                    name = "پچیس";
                    break;
                case 26:
                    name = "چھببیس";
                    break;
                case 27:
                    name = "ستائیس";
                    break;
                case 28:
                    name = "اٹھائیس";
                    break;
                case 29:
                    name = "انتیس";
                    break;
                case 30:
                    name = "تیس";
                    break;
                case 31:
                    name = "اکتیس";
                    break;
                case 32:
                    name = "بتیس";
                    break;
                case 33:
                    name = "تینتیس";
                    break;
                case 34:
                    name = "چونتیس";
                    break;
                case 35:
                    name = "پینتیس";
                    break;
                case 36:
                    name = "چھتیس";
                    break;
                case 37:
                    name = "سینتیس";
                    break;
                case 38:
                    name = "اٹھتیس";
                    break;
                case 39:
                    name = "انتالیس";
                    break;
                case 40:
                    name = "چالیس";
                    break;
                case 41:
                    name = "اکتالیس";
                    break;
                case 42:
                    name = "بیالیس";
                    break;
                case 43:
                    name = "تینتالیس";
                    break;
                case 44:
                    name = "چوالیس";
                    break;
                case 45:
                    name = "پینتالس";
                    break;
                case 46:
                    name = "چھیالیس";
                    break;
                case 47:
                    name = "سینتالیس";
                    break;
                case 48:
                    name = "اڑتالیس";
                    break;
                case 49:
                    name = "انچاس";
                    break;
                case 50:
                    name = "پچاس";
                    break;
                case 51:
                    name = "اکیاون";
                    break;
                case 52:
                    name = "باون";
                    break;
                case 53:
                    name = "تریپن";
                    break;
                case 54:
                    name = "چون";
                    break;
                case 55:
                    name = "پچپن";
                    break;
                case 56:
                    name = "چھپن";
                    break;
                case 57:
                    name = "ستاون";
                    break;
                case 58:
                    name = "اٹھاون";
                    break;
                case 59:
                    name = "انسٹھ";
                    break;
                case 60:
                    name = "ساٹھ";
                    break;
                case 61:
                    name = "اکسٹھ";
                    break;
                case 62:
                    name = "باسٹھ";
                    break;
                case 63:
                    name = "تریسٹھ";
                    break;
                case 64:
                    name = "چوسٹھ";
                    break;
                case 65:
                    name = "پینسٹھ";
                    break;
                case 66:
                    name = "چھیاسٹھ";
                    break;
                case 67:
                    name = "سڑساٹھ";
                    break;
                case 68:
                    name = "اڑسٹھ";
                    break;
                case 69:
                    name = "انہتر";
                    break;
                case 70:
                    name = "ستر";
                    break;
                case 71:
                    name = "اکھتر";
                    break;
                case 72:
                    name = "بھتر";
                    break;
                case 73:
                    name = "تہتر";
                    break;
                case 74:
                    name = "چوہتر";
                    break;
                case 75:
                    name = "پچھتر";
                    break;
                case 76:
                    name = "چھہتر";
                    break;
                case 77:
                    name = "ستتر";
                    break;
                case 78:
                    name = "اٹھہتر";
                    break;
                case 79:
                    name = "اناسی";
                    break;
                case 80:
                    name = "اسی";
                    break;
                case 81:
                    name = "اکیاسی";
                    break;
                case 82:
                    name = "بیاسی";
                    break;
                case 83:
                    name = "تراسی";
                    break;
                case 84:
                    name = "چوراسی";
                    break;
                case 85:
                    name = "پچھاسي";
                    break;
                case 86:
                    name = "چھیاسی";
                    break;
                case 87:
                    name = "ستاسی";
                    break;
                case 88:
                    name = "اٹھاسی";
                    break;
                case 89:
                    name = "نواسی";
                    break;
                case 90:
                    name = "نوے";
                    break;
                case 91:
                    name = "اکانوے";
                    break;
                case 92:
                    name = "بانوے";
                    break;
                case 93:
                    name = "ترانوے";
                    break;
                case 94:
                    name = "چورانوے";
                    break;
                case 95:
                    name = "پچانوے";
                    break;
                case 96:
                    name = "چھیانوے";
                    break;
                case 97:
                    name = "ستانوے";
                    break;
                case 98:
                    name = "اٹھانوے";
                    break;
                case 99:
                    name = "ننانوے";
                    break;
                default:
                    if (digt > 0)
                    {
                        name = tensInUrdu(digit.Substring(0, 1) + "0") + " " + onesInUrdu(digit.Substring(1));
                    }
                    break;
            }
            return name;
        }


        private String onesInEng(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = "";
            switch (digt)
            {
                case 1:
                    name = "One";
                    break;
                case 2:
                    name = "Two";
                    break;
                case 3:
                    name = "Three";
                    break;
                case 4:
                    name = "Four";
                    break;
                case 5:
                    name = "Five";
                    break;
                case 6:
                    name = "Six";
                    break;
                case 7:
                    name = "Seven";
                    break;
                case 8:
                    name = "Eight";
                    break;
                case 9:
                    name = "Nine";
                    break;
            }
            return name;
        }

        private String onesInUrdu(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = "";
            switch (digt)
            {
                case 1:
                    name = "ایک";
                    break;
                case 2:
                    name = "دو";
                    break;
                case 3:
                    name = "تین";
                    break;
                case 4:
                    name = "چار";
                    break;
                case 5:
                    name = "پانچ";
                    break;
                case 6:
                    name = "چھ";
                    break;
                case 7:
                    name = "سات";
                    break;
                case 8:
                    name = "آٹھ";
                    break;
                case 9:
                    name = "نو";
                    break;
            }
            return name;
        }

        private String translateCents(String cents)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            String cts = "", digit = "", engOne = "";
            for (int i = 0; i < cents.Length; i++)
            {
                digit = cents[i].ToString();
                if (digit.Equals("0"))
                    if (Culture == "en-US")
                    {
                        engOne = "Zero";
                    }
                    else
                    {
                        engOne = "صفر";
                    }

                else
                {
                    if (Culture == "en-US")
                    {
                        engOne = onesInEng(digit);
                    }
                    else
                    {
                        engOne = onesInUrdu(digit);
                    }
                }
                cts += " " + engOne;
            }
            return cts;
        }



        #endregion
    }
}
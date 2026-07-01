using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.Linq;

namespace DataAccess.Module.LedgerAccount
{
    public class LedgerAccount : DataAccess.Base
    {
        #region Account Ledger Opening

        protected int AddEditAccountLedgerOpening(BusinessObject.Module.LedgerAccount.AccountLedgerOpening Obj_, int UserId, out int Id)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExist_Account = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == Obj_.GeneralLedgerAccounts.LedgerAccount && Obj_.GeneralLedgerAccounts.LedgerAccount != null).FirstOrDefault();
                    if (IsExist_Account != null && Obj_.GeneralLedgerAccounts.Gen_Led_ID == 0)
                    {
                        Id = -7;
                        return Id; // for NIC Exist
                    }
                    else
                    {
                        if (Obj_.GeneralLedgerAccounts.Gen_Led_ID == 0)
                        {
                            Entity.GeneralLedgerAccount GLACC = new Entity.GeneralLedgerAccount();
                            GLACC.Gen_Led_Code = Obj_.GeneralLedgerAccounts.Gen_Led_Code;
                            GLACC.LedgerAccount = Obj_.GeneralLedgerAccounts.LedgerAccount;
                            GLACC.Gen_Led_Tiltle = Obj_.GeneralLedgerAccounts.Gen_Led_Tiltle;
                            GLACC.CurrencyID = Obj_.GeneralLedgerAccounts.CurrencyID;
                            GLACC.CreditAmount = Obj_.GeneralLedgerAccounts.CreditAmount;
                            GLACC.AccountTypeCode = Obj_.GeneralLedgerAccounts.AccountTypeCode;
                            GLACC.AccountGroupCode = Obj_.GeneralLedgerAccounts.AccountGroupCode;
                            GLACC.AccountSubGroupCode = Obj_.GeneralLedgerAccounts.AccountSubGroupCode;
                            GLACC.IndividualAccountCode = Obj_.GeneralLedgerAccounts.IndividualAccountCode;

                            GLACC.SupplierID = Obj_.SupplierIDs;
                            GLACC.IsSupplierCheck = Obj_.IsSupplierCheck;

                            if (Obj_.isCreditChecked)
                            {
                                GLACC.CreditType = "YES";
                            }
                            else
                            {
                                GLACC.CreditType = "NO";
                            }
                            GLACC.CreatedAt = DateTime.Now;
                            GLACC.CreatedBy = UserId;
                            GLACC.IsActive = true;
                            GLACC.IsDeleted = false;
                            context.GeneralLedgerAccounts.Add(GLACC);
                            context.SaveChanges();
                            Id = GLACC.Gen_Led_ID;
                            return 1;
                        }
                        else
                        {
                            var objACCLedger = context.GeneralLedgerAccounts.Where(x => x.Gen_Led_ID == Obj_.GeneralLedgerAccounts.Gen_Led_ID).FirstOrDefault();
                            objACCLedger.Gen_Led_Code = Obj_.GeneralLedgerAccounts.Gen_Led_Code;
                            objACCLedger.LedgerAccount = Obj_.GeneralLedgerAccounts.LedgerAccount;
                            objACCLedger.Gen_Led_Tiltle = Obj_.GeneralLedgerAccounts.Gen_Led_Tiltle;
                            objACCLedger.CreditAmount = Obj_.GeneralLedgerAccounts.CreditAmount;

                            objACCLedger.AccountTypeCode = Obj_.GeneralLedgerAccounts.AccountTypeCode;
                            objACCLedger.AccountGroupCode = Obj_.GeneralLedgerAccounts.AccountGroupCode;
                            objACCLedger.AccountSubGroupCode = Obj_.GeneralLedgerAccounts.AccountSubGroupCode;
                            objACCLedger.IndividualAccountCode = Obj_.GeneralLedgerAccounts.IndividualAccountCode;

                            objACCLedger.ModifiedAt = DateTime.Now;
                            objACCLedger.ModifiedBy = UserId;
                            if (Obj_.isCreditChecked)
                            {
                                objACCLedger.CreditType = "YES";
                            }
                            else
                            {
                                objACCLedger.CreditType = "NO";
                            }
                            context.SaveChanges();
                            Id = 0;
                            return 2;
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

        public new string GetAccountLedgerCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetGeneralLedgerAccountCount().FirstOrDefault();
                    var Code = "GL-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public new string GetGLAccountNumberCount()
        {
            try
            {
                string reference = "99";
                int count_ = 0;
                using (var context = new Entity.InventoryManagementEntities())
                {
                    count_ = context.GeneralLedgerAccounts.ToList().Count() + 1;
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

        public List<Entity.SMS_GetAllGeneralLedgerAccount_Result> GetAllGeneralLedgerAccount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllGeneralLedgerAccount_Result>();
                    List = context.SMS_GetAllGeneralLedgerAccount().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.LedgerAccount.AccountLedgerOpening GETAccountLedgerOpeningbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var List = new Entity.GeneralLedgerAccount();
                    var List = new BusinessObject.Module.LedgerAccount.AccountLedgerOpening();
                    List.GeneralLedgerAccounts = context.GeneralLedgerAccounts.Where(x => x.Gen_Led_ID == ID).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteAccLedgerOpening(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.GeneralLedgerAccounts.Where(x => x.Gen_Led_ID == Id).FirstOrDefault();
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

        protected List<Entity.Currency> GetCurrency()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Currencies.Where(x => x.CurrencyCode != string.Empty && x.IsActive == true).ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion Account Ledger Opening

        #region Account Ledger Transfer

        protected int GLAccTransferAddEdit(BusinessObject.Module.LedgerAccount.AccountLedgerTransfer Obj_, int UserId, out int Id)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Balance_ = context.GeneralLedgerTransations.Where(x => x.LedgerAccount == Obj_.GLAccountTransfer.GLAccountNumberFrom && x.Balance != null).OrderByDescending(x => x.Gen_Led_Trans_ID).Select(a => a.Balance).FirstOrDefault();
                    if (Obj_.GLAccountTransfer.GLAccountNumberFrom == Obj_.GLAccountTransfer.GLAccountNumberTo)
                    {
                        Id = 6;
                        return Id;
                    }
                    else if (Balance_ == null)
                    {
                        Id = 0;
                        return Id;
                    }
                    else if (Obj_.GLAccountTransfer.GLAmount >= Balance_)
                    {
                        Id = 5;
                        return Id;
                    }
                    else
                    {
                        context.SMS_Save_GLAccTransfer(
                        Obj_.GLAccountTransfer.GLAcc_Transfer_ID,
                        Obj_.GLAccountTransfer.GLAcc_Transfer_Code,
                        Obj_.GLAccountTransfer.GLAcc_Transfer_DateTime,
                        Obj_.GLAccountTransfer.GLPurpose_Credit,
                        DateTime.Now,
                        Obj_.GLAccountTransfer.GLAccountNumberFrom,
                        Obj_.GLAccountTransfer.GLAccountNumberTo,
                        Obj_.GLAccountTransfer.GLAccountTitleFrom,
                        Obj_.GLAccountTransfer.GLAccountTitleTo,
                        Obj_.GLAccountTransfer.GLAmount,
                        Obj_.GLAccountTransfer.GLPurpose,
                        Obj_.GLAccountTransfer.GLAcc_Transfer_Type,
                        Obj_.GLAccountTransfer.GLCurrencyID,
                        Obj_.GLAccountTransfer.Gen_Led_Trans_ID,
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

        public BusinessObject.Module.LedgerAccount.AccountLedgerTransfer GETAccountLedgerTransferbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var List = new Entity.GeneralLedgerAccount();
                    var List = new BusinessObject.Module.LedgerAccount.AccountLedgerTransfer();
                    List.GLAccountTransfer = context.GeneralLedgerAccountTransfers.Where(x => x.GLAcc_Transfer_ID == ID).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetGLAccTransferCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetGLAccTransferCount().FirstOrDefault();
                    var Code = "GLATrans-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetAllGLAccTransfer_Result> GetAllGeneralLedgerAccountTransfer()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllGLAccTransfer_Result>();
                    List = context.SMS_GetAllGLAccTransfer().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteGLAccTransferList(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.GeneralLedgerAccountTransfers.Where(x => x.GLAcc_Transfer_ID == Id).FirstOrDefault();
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

        #endregion Account Ledger Transfer
    }
}
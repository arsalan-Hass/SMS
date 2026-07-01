using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace DataAccess.Module.JournalVoucher
{
    public class MonthlySalaryTransfer : DataAccess.Base
    {
        #region MonthlySalaryTransfer

        protected int AddEditMonthlySalaryTrans(BusinessObject.Module.JournalVoucher.MonthlySalaryTransfer ObjMST_, int UserId, out int Id)
        {           
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                                      
                    //var Status = context.LookupTypes.Where(x => x.Type == "PurchaseOrderStatus" && x.Values == "1").Select(x => x.Text).FirstOrDefault();
                    base.SMS_Save_MonthlySalaryTransfer(ObjMST_.MonthlySalaryTransferMaster.MonthlySalaryTransferCode,
                        ObjMST_.MonthlySalaryTransferMaster.MonthlySalaryAccountTypeCode,
                        ObjMST_.MonthlySalaryTransferMaster.MonthlySalaryAccountGroupCode,
                        ObjMST_.MonthlySalaryTransferMaster.MonthlySalaryAccountSubGroupCode,
                        ObjMST_.MonthlySalaryTransferMaster.MonthlySalaryIndividualAccountCode,
                        ObjMST_.MonthlySalaryTransferMaster.MonthlySalaryTransferDateTime,
                        ObjMST_.MonthlySalaryTransferMaster.MonthlySalaryTransferDuration,
                        ObjMST_.MonthlySalaryTransferMaster.MonthlySalaryTransferBalance,
                        ObjMST_.MonthlySalaryTransferMaster.MonthlySalaryTransferNarration,
                        166,
                        ObjMST_.MonthlySalaryTransferDetail.MonthlySalaryAccountNo,
                        ObjMST_.MonthlySalaryTransferDetail.MonthlySalaryAccountTitle,
                        ObjMST_.MonthlySalaryAccountNoTo,
                        ObjMST_.MonthlySalaryAccountTitleTo,
                        ObjMST_.MonthlySalaryTransferDetail.MonthlySalaryTransferAmount,
                        DateTime.Now,
                        UserId,
                        OutputId);
                    if ((int)OutputId.Value != 0)
                    {
                        decimal amount = ObjMST_.MonthlySalaryTransferDetail.MonthlySalaryTransferAmount ?? 0;

                        // 🔹 From Account (Debit Add)
                        var GLAccounts = context.GeneralLedgerAccounts
                            .FirstOrDefault(x => x.LedgerAccount == ObjMST_.MonthlySalaryTransferDetail.MonthlySalaryAccountNo);

                        if (GLAccounts == null)
                            throw new Exception("Source Ledger Account not found");

                        decimal currentBalanceFrom = GLAccounts.Balance ?? 0;
                        GLAccounts.Balance = currentBalanceFrom + amount;
                        GLAccounts.ModifiedAt = DateTime.Now;
                        GLAccounts.ModifiedBy = UserId;


                        // 🔹 To Account (Credit Subtract)
                        var GLAccountsTo = context.GeneralLedgerAccounts
                            .FirstOrDefault(x => x.LedgerAccount == ObjMST_.MonthlySalaryAccountNoTo);

                        if (GLAccountsTo == null)
                            throw new Exception("Destination Ledger Account not found");

                        decimal currentBalanceTo = GLAccountsTo.Balance ?? 0;
                        GLAccountsTo.Balance = currentBalanceTo - amount;
                        GLAccountsTo.ModifiedAt = DateTime.Now;
                        GLAccountsTo.ModifiedBy = UserId;

                        // ✅ Save once only
                        context.SaveChanges();
                    }
                    Id = (int)OutputId.Value;
                     return Id;         

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetMonthlySalaryTransCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetMonthlySalaryTransCount().FirstOrDefault();
                    var Code = "JV-" + Count;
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

        public BusinessObject.Module.JournalVoucher.MonthlySalaryTransfer GetMonthlySalaryTransbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new BusinessObject.Module.JournalVoucher.MonthlySalaryTransfer();
                    List.MonthlySalaryTransferMaster = context.MonthlySalaryTransferMasters.Where(x => x.MonthlySalaryTransferID == ID).FirstOrDefault();
                    //var List = new Entity.AccountCashDeposit();
                    //if (List.CashDeposits != null)
                    //{
                    //    var Balance_ = context.Accounts.Where(x => x.AccountNumber == List.CashDeposits.AccountNumber && x.Balance != null && x.CurrencyID == List.CashDeposits.CurrencyID).OrderByDescending(x => x.AccountID).Select(a => a.Balance).FirstOrDefault();
                    //    List.AccountBalance = Balance_.ToString();
                    //}
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteMonthlySalarayTrans(int Id ,string Accountnum, int CurrentUser)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        var objMST = context.MonthlySalaryTransferDetails.Where(x => x.MonthlySalaryTransferDetailID == Id).FirstOrDefault();
                        objMST.IsDeleted = true;
                        objMST.ModifiedAt = DateTime.Now;
                        objMST.ModifiedBy = CurrentUser;
                        if(objMST.MonthlySalaryTransferType == "Credit")
                        { 
                        var GLAccounts = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == Accountnum).FirstOrDefault();
                        GLAccounts.Balance = GLAccounts.Balance + objMST.MonthlySalaryTransferAmount;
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

        public List<Entity.SMS_GetAllMonthlySalaryTransferDetail_Result> GetAllMonthlyTransferDetailList(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllMonthlySalaryTransferDetail_Result>();

                    List = context.SMS_GetAllMonthlySalaryTransferDetail().Where(x => x.MonthlySalaryTransferID == id && x.IsDeleted == false).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllMonthlySalaryTransferMaster_Result> GetAllMonthlySalaryTransferMaster()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllMonthlySalaryTransferMaster_Result>();
                    List = context.SMS_GetAllMonthlySalaryTransferMaster().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetMonthlySalaryTransferDetailPrint_Result> GetMonthlySalaryTransferDetailPrint(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetMonthlySalaryTransferDetailPrint(ID).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion MonthlySalaryTransfer

    }
}

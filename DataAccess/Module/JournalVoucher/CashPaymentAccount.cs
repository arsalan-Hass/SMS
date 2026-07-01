using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.JournalVoucher
{
    public class CashPaymentAccount : DataAccess.Base
    {
        #region CashPaymentAccount

        protected int AddEditCashPaymentAmount(BusinessObject.Module.JournalVoucher.CashPaymentAccount ObjCPA_, int UserId, out int Id)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    ObjCPA_.CashPaymentAccountDetail.CashPaymentProjectTitle = context.Projects.Where(x => x.ProjectCode == ObjCPA_.CashPaymentAccountDetail.CashPaymentProjectCode).Select(a => a.Title).FirstOrDefault();
                    //var Status = context.LookupTypes.Where(x => x.Type == "PurchaseOrderStatus" && x.Values == "1").Select(x => x.Text).FirstOrDefault();
                    base.SMS_Save_CashPaymentAccount(ObjCPA_.CashPaymentAccountMaster.CashPaymentAccountCode,
                        ObjCPA_.CashPaymentAccountMaster.CashPaymentAccountDateTime,
                        ObjCPA_.CashPaymentAccountMaster.CashPaymentAccountType,
                        ObjCPA_.CashPaymentAccountMaster.CashPaymentAccountNarration,
                        ObjCPA_.CashPaymentAccountDetail.CashPaymentProjectCode,
                        ObjCPA_.CashPaymentAccountDetail.CashPaymentProjectTitle,
                        ObjCPA_.CashPaymentAccountDetail.CashPaymentAccountNo,
                        ObjCPA_.CashPaymentAccountDetail.CashPaymentAccountTitle,
                        ObjCPA_.CashPaymentAccountMaster.CashPaymentAccountNarration,
                        ObjCPA_.CashPaymentAccountDetail.CashPaymentAmount,
                        ObjCPA_.CashPaymentAccountMaster.CurrencyID,
                        DateTime.Now,
                        UserId,
                        OutputId);
                    if ((int)OutputId.Value != 0)
                    {
                        var GLAccounts = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == ObjCPA_.CashPaymentAccountDetail.CashPaymentAccountNo && x.IsDeleted != true).FirstOrDefault();
                        var CUAccounts = context.Accounts.Where(x => x.AccountNumber == ObjCPA_.CashPaymentAccountDetail.CashPaymentAccountNo && x.CurrencyID == 166 && x.IsDeleted != true).FirstOrDefault();

                        if (GLAccounts != null)
                        {
                            GLAccounts.Balance = GLAccounts.Balance - ObjCPA_.CashPaymentAccountDetail.CashPaymentAmount;
                            GLAccounts.ModifiedAt = DateTime.Now;
                            GLAccounts.ModifiedBy = UserId;
                            context.SaveChanges();
                        }
                        else
                        {
                            CUAccounts.Balance = CUAccounts.Balance - ObjCPA_.CashPaymentAccountDetail.CashPaymentAmount;
                            CUAccounts.ModifiedAt = DateTime.Now;
                            CUAccounts.ModifiedBy = UserId;
                            context.SaveChanges();
                        }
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

        public new string GetCashPaymentAccountCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetCashPaymentAccountCount().FirstOrDefault();
                    var Code = "JV_CPA-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetAllCashPaymentAccountDetail_Result> GetAllCashPaymentAccountDetail(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCashPaymentAccountDetail_Result>();

                    List = context.SMS_GetAllCashPaymentAccountDetail().Where(x => x.CashPaymentAccountID == id && x.IsDeleted == false).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected BusinessObject.Module.Account.Account GetFetchByAccount(string AccountNumber, int CurrencyID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GetFetchByAccount_ = new BusinessObject.Module.Account.Account();
                    var objCustomerAcc = context.Accounts.Where(x => x.AccountNumber == AccountNumber && x.CurrencyID == CurrencyID && x.IsDeleted != true).FirstOrDefault();
                    var objGLAcc = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == AccountNumber && x.CurrencyID == CurrencyID && x.IsDeleted != true).FirstOrDefault();

                    if (objCustomerAcc != null)
                    {
                        GetFetchByAccount_.Name = objCustomerAcc.AccountTitle;
                        GetFetchByAccount_.FieldCode = objCustomerAcc.FieldCode;
                        GetFetchByAccount_.AccountBalance = objCustomerAcc.Balance.ToString();
                    }

                    else if (objGLAcc != null)
                    {
                        GetFetchByAccount_.Name = objGLAcc.Gen_Led_Tiltle;
                        GetFetchByAccount_.AccountBalance = objGLAcc.Balance.ToString();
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

        protected bool DeleteCashPaymentAmount(int Id, string Accountnum, int CurrentUser)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        var objMST = context.CashPaymentAccountDetails.Where(x => x.CashPaymentAccountDetailID == Id).FirstOrDefault();
                        objMST.IsDeleted = true;
                        objMST.ModifiedAt = DateTime.Now;
                        objMST.ModifiedBy = CurrentUser;
                        var GLAccounts = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == Accountnum && x.IsDeleted != true).FirstOrDefault();
                        var CUAccounts = context.Accounts.Where(x => x.AccountNumber == Accountnum && x.CurrencyID == 166 && x.IsDeleted != true).FirstOrDefault();

                        if (GLAccounts != null)
                        {
                            GLAccounts.Balance = GLAccounts.Balance + objMST.CashPaymentAmount;
                            GLAccounts.ModifiedAt = DateTime.Now;
                            GLAccounts.ModifiedBy = CurrentUser;
                            context.SaveChanges();
                        }
                        else
                        {
                            CUAccounts.Balance = CUAccounts.Balance + objMST.CashPaymentAmount;
                            CUAccounts.ModifiedAt = DateTime.Now;
                            CUAccounts.ModifiedBy = CurrentUser;
                            context.SaveChanges();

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

        #endregion CashPaymentAccount

    }
}

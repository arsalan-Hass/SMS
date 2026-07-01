using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.JournalVoucher
{
    public class CashDepositAccount : DataAccess.Base
    {
        #region CashDepositAccount

        protected int AddEditCashDepositAccount(BusinessObject.Module.JournalVoucher.CashDepositAccount ObjCDA_, int UserId, out int Id)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    ObjCDA_.CashDepositAccountDetail.CashDepositProjectTitle = context.Projects.Where(x => x.ProjectCode == ObjCDA_.CashDepositAccountDetail.CashDepositProjectCode).Select(a => a.Title).FirstOrDefault();
                    //var Status = context.LookupTypes.Where(x => x.Type == "PurchaseOrderStatus" && x.Values == "1").Select(x => x.Text).FirstOrDefault();
                    base.SMS_Save_CashDepositAccount(ObjCDA_.CashDepositAccountMaster.CashDepositAccountCode,
                        ObjCDA_.CashDepositAccountMaster.CashDepositAccountDateTime,
                        ObjCDA_.CashDepositAccountMaster.CashDepositAccountType,
                        ObjCDA_.CashDepositAccountMaster.CashDepositAccountNarration,
                        ObjCDA_.CashDepositAccountDetail.CashDepositProjectCode,
                        ObjCDA_.CashDepositAccountDetail.CashDepositProjectTitle,                       
                        ObjCDA_.CashDepositAccountDetail.CashDepositAccountNo,
                        ObjCDA_.CashDepositAccountDetail.CashDepositAccountTitle,
                        ObjCDA_.CashDepositAccountMaster.CashDepositAccountNarration,
                        ObjCDA_.CashDepositAccountDetail.CashDepositAmount,
                        ObjCDA_.CashDepositAccountMaster.CurrencyID, 
                        DateTime.Now,
                        UserId,
                        OutputId);
                    if ((int)OutputId.Value != 0)
                    {
                        var GLAccounts = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == ObjCDA_.CashDepositAccountDetail.CashDepositAccountNo && x.IsDeleted != true).FirstOrDefault();
                        var CUAccounts = context.Accounts.Where(x => x.AccountNumber == ObjCDA_.CashDepositAccountDetail.CashDepositAccountNo && x.CurrencyID == 166 && x.IsDeleted != true).FirstOrDefault();
                       
                        if (GLAccounts != null)
                        {
                            GLAccounts.Balance = GLAccounts.Balance + ObjCDA_.CashDepositAccountDetail.CashDepositAmount;
                            GLAccounts.ModifiedAt = DateTime.Now;
                            GLAccounts.ModifiedBy = UserId;
                            context.SaveChanges();
                        }
                        else
                        {
                            CUAccounts.Balance = CUAccounts.Balance + ObjCDA_.CashDepositAccountDetail.CashDepositAmount;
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

        public new string GetCashDepositAccountCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetCashDepositAccountCount().FirstOrDefault();
                    var Code = "JV_CDA-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetAllCashDepositAccountDetail_Result> GetAllCashDepositAccountDetail(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCashDepositAccountDetail_Result>();

                    List = context.SMS_GetAllCashDepositAccountDetail().Where(x => x.CashDepositAccountID == id && x.IsDeleted == false).ToList();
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

        protected bool DeleteCashDepositAmount(int Id, string Accountnum, int CurrentUser)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        var objMST = context.CashDepositAccountDetails.Where(x => x.CashDepositAccountDetailID == Id).FirstOrDefault();
                        objMST.IsDeleted = true;
                        objMST.ModifiedAt = DateTime.Now;
                        objMST.ModifiedBy = CurrentUser;
                        var GLAccounts = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == Accountnum && x.IsDeleted != true).FirstOrDefault();
                        var CUAccounts = context.Accounts.Where(x => x.AccountNumber == Accountnum && x.CurrencyID == 166 && x.IsDeleted != true).FirstOrDefault();

                        if (GLAccounts != null)
                        {
                            GLAccounts.Balance = GLAccounts.Balance - objMST.CashDepositAmount;
                            GLAccounts.ModifiedAt = DateTime.Now;
                            GLAccounts.ModifiedBy = CurrentUser;
                            context.SaveChanges();
                        }
                        else
                        {
                            CUAccounts.Balance = CUAccounts.Balance - objMST.CashDepositAmount;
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

        #endregion CashDepositAccount

    }
}

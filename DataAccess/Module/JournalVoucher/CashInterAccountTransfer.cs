using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.JournalVoucher
{
    public class CashInterAccountTransfer : DataAccess.Base
    {
        #region CashInterAccountTransfer

        protected int AddEditCashInterAccTrans(BusinessObject.Module.JournalVoucher.CashInterAccountTransfer ObjMST_, int UserId, out int Id)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    ObjMST_.CashInterAccountTransferDetail.CashInterAccountTransferProjectTitle = context.Projects.Where(x => x.ProjectCode == ObjMST_.CashInterAccountTransferDetail.CashInterAccountTransferProjectCode).Select(a=> a.Title).FirstOrDefault();
                    //var Status = context.LookupTypes.Where(x => x.Type == "PurchaseOrderStatus" && x.Values == "1").Select(x => x.Text).FirstOrDefault();
                    base.SMS_Save_CashInterAccountTransfer(ObjMST_.CashInterAccountTransferMaster.CashInterAccountTransferCode,
                        ObjMST_.CashInterAccountTransferMaster.CashInterAccountTransferDateTime,
                        ObjMST_.CashInterAccountTransferMaster.CashInterAccountTransferNarration,
                        ObjMST_.CashInterAccountTransferDetail.CashInterAccountTransferProjectCode,
                        ObjMST_.CashInterAccountTransferDetail.CashInterAccountTransferProjectTitle,
                        ObjMST_.CashInterAccountTransferDetail.CashInterAccountTransferAccountNo,
                        ObjMST_.CashInterAccountTransferDetail.CashInterAccountTransferAccountTitle,
                        ObjMST_.CashInterAccountTransferMaster.CashInterAccountTransferNarration,
                        ObjMST_.CashInterAccountTransferDetail.CashInterAccountTransferAmount,
                        ObjMST_.CashInterTransferAccountNoTo,
                        ObjMST_.CashInterTransferAccountTitleTo,
                        ObjMST_.CashInterTransferAmountTo,
                        ObjMST_.CashInterAccountTransferDetail.CashInterAccountTransferType,
                        DateTime.Now,
                        UserId,
                        OutputId);
                    if ((int)OutputId.Value != 0)
                    {
                        var GLAccounts = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == ObjMST_.CashInterAccountTransferDetail.CashInterAccountTransferAccountNo && x.IsDeleted != true).FirstOrDefault();
                        var CUAccounts = context.Accounts.Where(x => x.AccountNumber == ObjMST_.CashInterAccountTransferDetail.CashInterAccountTransferAccountNo && x.CurrencyID == 166 && x.IsDeleted != true).FirstOrDefault();
                        var GLAccountsTO = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == ObjMST_.CashInterTransferAccountNoTo && x.IsDeleted != true).FirstOrDefault();
                        var CUAccountsTO = context.Accounts.Where(x => x.AccountNumber == ObjMST_.CashInterTransferAccountNoTo && x.CurrencyID == 166 && x.IsDeleted != true).FirstOrDefault();

                        if (GLAccounts != null)
                        { 
                        GLAccounts.Balance = GLAccounts.Balance - ObjMST_.CashInterAccountTransferDetail.CashInterAccountTransferAmount;
                        GLAccounts.ModifiedAt = DateTime.Now;
                        GLAccounts.ModifiedBy = UserId;
                        context.SaveChanges();
                        }
                        else
                        {
                            CUAccounts.Balance = CUAccounts.Balance - ObjMST_.CashInterAccountTransferDetail.CashInterAccountTransferAmount;
                            CUAccounts.ModifiedAt = DateTime.Now;
                            CUAccounts.ModifiedBy = UserId;
                            context.SaveChanges();

                        }
                        if (GLAccountsTO != null)
                        {
                            GLAccountsTO.Balance = GLAccountsTO.Balance + ObjMST_.CashInterAccountTransferDetail.CashInterAccountTransferAmount;
                            GLAccountsTO.ModifiedAt = DateTime.Now;
                            GLAccountsTO.ModifiedBy = UserId;
                            context.SaveChanges();
                        }
                        else
                        {
                            CUAccountsTO.Balance = CUAccountsTO.Balance + ObjMST_.CashInterAccountTransferDetail.CashInterAccountTransferAmount;
                            CUAccountsTO.ModifiedAt = DateTime.Now;
                            CUAccountsTO.ModifiedBy = UserId;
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

        public new string GetCashInterAccountTransCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetCashInterAccountTransCount().FirstOrDefault();
                    var Code = "JV_CIAT-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetAllCashInterAccountTransferDetail_Result> GetAllCashInterAccountTransferDetail(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCashInterAccountTransferDetail_Result>();

                    List = context.SMS_GetAllCashInterAccountTransferDetail().Where(x => x.CashInterAccountTransferID == id && x.IsDeleted == false).ToList();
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

        #endregion CashInterAccountTransfer

    }
}

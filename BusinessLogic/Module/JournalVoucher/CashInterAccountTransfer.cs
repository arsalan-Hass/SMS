using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.JournalVoucher
{
    public sealed class CashInterAccountTransfer : DataAccess.Module.JournalVoucher.CashInterAccountTransfer
    {    
        #region CashInterAccountTransfer

        public int AddEditCashInterAccTrans(BusinessObject.Module.JournalVoucher.CashInterAccountTransfer ObjCIAT_, int UserId, out int Id)
        {
            try
            {
                return base.AddEditCashInterAccTrans(ObjCIAT_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetCashInterAccountTransCount()
        {
            try
            {
                return base.GetCashInterAccountTransCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<Entity.SMS_GetAllCashInterAccountTransferDetail_Result> GetAllCashInterAccountTransferDetail(int id)
        {
            try
            {
                return base.GetAllCashInterAccountTransferDetail(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.Account.Account GetFetchByAccount(string AccountNumber, int CurrencyID)
        {
            return base.GetFetchByAccount(AccountNumber, CurrencyID);
        }

        #endregion CashInterAccountTransfer

    }
}

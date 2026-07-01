using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.JournalVoucher
{
    public sealed class CashDepositAccount : DataAccess.Module.JournalVoucher.CashDepositAccount
    {
        #region CashDepositAccount

        public int AddEditCashDepositAccount(BusinessObject.Module.JournalVoucher.CashDepositAccount ObjCDA_, int UserId, out int Id)
        {
            try
            {
                return base.AddEditCashDepositAccount(ObjCDA_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetCashDepositAccountCount()
        {
            try
            {
                return base.GetCashDepositAccountCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<Entity.SMS_GetAllCashDepositAccountDetail_Result> GetAllCashDepositAccountDetail(int id)
        {
            try
            {
                return base.GetAllCashDepositAccountDetail (id);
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

        public new bool DeleteCashDepositAmount(int Id, string Accountnum, int CurrentUser)
        {
            try
            {
                return base.DeleteCashDepositAmount(Id, Accountnum, CurrentUser);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion CashDepositAccount

    }

}

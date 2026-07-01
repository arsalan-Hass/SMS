using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.JournalVoucher
{
    public sealed class CashPaymentAccount : DataAccess.Module.JournalVoucher.CashPaymentAccount
    {
        #region CashPaymentAccount

        public int AddEditCashPaymentAmount(BusinessObject.Module.JournalVoucher.CashPaymentAccount ObjCPA_, int UserId, out int Id)
        {
            try
            {
                return base.AddEditCashPaymentAmount(ObjCPA_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetCashPaymentAccountCount()
        {
            try
            {
                return base.GetCashPaymentAccountCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<Entity.SMS_GetAllCashPaymentAccountDetail_Result> GetAllCashPaymentAccountDetail(int id)
        {
            try
            {
                return base.GetAllCashPaymentAccountDetail(id);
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

        public new bool DeleteCashPaymentAmount(int Id, string Accountnum, int CurrentUser)
        {
            try
            {
                return base.DeleteCashPaymentAmount(Id, Accountnum, CurrentUser);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion CashPaymentAccount

    }
}

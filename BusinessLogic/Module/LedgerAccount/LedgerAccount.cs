using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BusinessLogic.Module.LedgerAccount
{
    public sealed class LedgerAccount : DataAccess.Module.LedgerAccount.LedgerAccount
    {       
        #region Account Ledger Opening

        public int AddEditAccountLedgerOpening(BusinessObject.Module.LedgerAccount.AccountLedgerOpening Obj_, int UserId, out int Id)
        {
            try
            {
                return base.AddEditAccountLedgerOpening(Obj_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteAccLedgerOpening(int Id)
        {
            try
            {
                return base.DeleteAccLedgerOpening(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllGeneralLedgerAccount_Result> GetAllGeneralLedgerAccount()
        {
            try
            {
                return base.GetAllGeneralLedgerAccount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetAccountLedgerCounts()
        {
            try
            {
                return base.GetAccountLedgerCounts();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetGLAccountNumberCount()
        {
            try
            {
                return base.GetGLAccountNumberCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new BusinessObject.Module.LedgerAccount.AccountLedgerOpening GETAccountLedgerOpeningbyID(int? id)
        {
            try
            {
                return base.GETAccountLedgerOpeningbyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.Currency> GetCurrency()
        {
            return base.GetCurrency();
        }

        #endregion Account Ledger Opening

        #region Account Ledger Opening

        public int GLAccTransferAddEdit(BusinessObject.Module.LedgerAccount.AccountLedgerTransfer Obj_, int UserId, out int Id)
        {
            try
            {
                return base.GLAccTransferAddEdit(Obj_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new BusinessObject.Module.LedgerAccount.AccountLedgerTransfer GETAccountLedgerTransferbyID(int? id)
        {
            try
            {
                return base.GETAccountLedgerTransferbyID(id);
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
                return base.GetGLAccTransferCounts();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllGLAccTransfer_Result> GetAllGeneralLedgerAccountTransfer()
        {
            try
            {
                return base.GetAllGeneralLedgerAccountTransfer();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteGLAccTransferList(int Id)
        {
            try
            {
                return base.DeleteGLAccTransferList(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion Account Ledger Transfer

    }
}
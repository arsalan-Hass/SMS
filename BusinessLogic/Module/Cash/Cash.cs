using System;
using System.Collections.Generic;

namespace BusinessLogic.Module.Cash
{
    public sealed class Cash : DataAccess.Module.Cash.Cash
    {
        #region CashManagement

        #region CashInVault

        public int CashInVaultAddEdit(BusinessObject.Module.Cash.CashInVault Account_, int UserId, out int Id)
        {
            try
            {
                return base.CashInVaultAddEdit(Account_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new BusinessObject.Module.Cash.CashInVault GetCashInVaultbyID(int? id)
        {
            try
            {
                return base.GetCashInVaultbyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllCashVault_Result> GetAllCashInVault()
        {
            try
            {
                return base.GetAllCashInVault();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetCashCashInVaultCount()
        {
            try
            {
                return base.GetCashCashInVaultCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteCashInVault(int Id, int CurrentUser)
        {
            try
            {
                return base.DeleteCashInVault(Id, CurrentUser);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion CashInVault

        #region CashInTill

        public int CashInTillAddEdit(BusinessObject.Module.Cash.CashInTill Account_, int UserId, out int Id)
        {
            try
            {
                return base.CashInTillAddEdit(Account_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new BusinessObject.Module.Cash.CashInTill GetCashInTillbyID(int? id)
        {
            try
            {
                return base.GetCashInTillbyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllCashTill_Result> GetAllCashInTill()
        {
            try
            {
                return base.GetAllCashInTill();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetCashInTillCount()
        {
            try
            {
                return base.GetCashInTillCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteCashInTill(int Id, int CurrentUser)
        {
            try
            {
                return base.DeleteCashInTill(Id, CurrentUser);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion CashInTill

        #region CashCurrentVaultAddEdit 

        public int CurrentVaultAddEdit(Entity.CashCurrentVault Obj_, int UserId, out int Id)
        {
            try
            {
                return base.CurrentVaultAddEdit(Obj_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }






        #endregion CashCurrentVaultAddEdit

        #endregion CashManagement

        #region Common

        public new List<Entity.Currency> GetCurrency()
        {
            return base.GetCurrency();
        }

        public new Dictionary<string, Int32> GetDatabyCurrency(int Id)
        {
            return base.GetDatabyCurrency(Id);
        }

        public new Dictionary<string, Int64> GetDatabyCurrencyDate(int Search_Currency, string Search_Date, int UserID)
        {
            return base.GetDatabyCurrencyDate(Search_Currency, Search_Date, UserID);
        }

        public new Dictionary<string, Int32> GetCashTillbyUser(int UserID)
        {
            return base.GetCashTillbyUser(UserID);
        }

        #endregion Common

        #region

        public new List<Entity.SMS_GetAllCashTill_Result> GetAllCashINLog(int UserID)
        {
            try
            {
                return base.GetAllCashINLog(UserID);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public int EndOfDay(int UserId, out int Id)
        {
            try
            {
                return base.EndOfDay(UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion
    }
}
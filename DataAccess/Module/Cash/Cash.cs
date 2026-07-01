using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;

namespace DataAccess.Module.Cash
{
    public class Cash : DataAccess.Base
    {
        #region CashInVault

        protected int CashInVaultAddEdit(BusinessObject.Module.Cash.CashInVault Obj_, int UserId, out int Id)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        bool ValueAmountBalance;
                        ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                        var IsExist_ = context.Users.Where(x => x.UserID == UserId).FirstOrDefault();
                        var BalanceTillUser_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashVaults.CurrencyID && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.Amount).FirstOrDefault();
                        var CheckTillUserDate_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashVaults.CurrencyID && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.ModifiedAt).FirstOrDefault();
                        var EndOfDay_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.IsDeleted != true && x.CurrencyID == Obj_.CashVaults.CurrencyID).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.EndOfDay).FirstOrDefault();

                        // DateTime today = DateTime.Today;
                        DateTime today = DateTime.Today;
                        DateTime oDate = Convert.ToDateTime(CheckTillUserDate_);
                        //if (Obj_.CashVaults.CashVault_ID != 0)
                        //{
                        //    var LastAmount_ = context.CashVaults.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashVaults.CurrencyID && x.IsDeleted != true && x.CashVault_ID == Obj_.CashVaults.CashVault_ID).OrderByDescending(x => x.CashVault_ID).Select(a => a.Amount).FirstOrDefault();
                        //    decimal DiffAmount_ = Convert.ToDecimal(LastAmount_.Value - Obj_.CashVaults.Amount);
                        //    Obj_.CashVaults.Amount = DiffAmount_;
                        //}
                        if (BalanceTillUser_ == null)
                        {
                            Id = -18;
                            return Id;
                        }
                        if (oDate.ToShortDateString() == today.ToShortDateString() && EndOfDay_ == true)
                        {
                            Id = -22;
                            return Id;
                        }
                        if (BalanceTillUser_ < Obj_.CashVaults.Amount && BalanceTillUser_ != Obj_.CashVaults.Amount)
                        {
                            Id = -17;
                            return Id;
                        }
                        else
                        {
                            ValueAmountBalance = true;
                        }
                        if (IsExist_ == null)
                        {
                            Id = -2;
                            return Id; // for NIC Exist
                        }
                        else if (oDate.ToShortDateString() != today.ToShortDateString() && ValueAmountBalance != true)
                        {
                            Id = -16;
                            return Id;
                        }
                        else if (Obj_.CashVaults.Amount > BalanceTillUser_ && Obj_.CashVaults.CashVault_ID == 0)
                        {
                            Id = -15;
                            return Id;
                        }
                        else
                        {
                            context.SMS_Save_CashVault(
                            Obj_.CashVaults.CashVault_ID,
                            Obj_.CashVaults.CashVault_Code,
                            Obj_.CashVaults.Gen_Led_Trans_ID,
                            Obj_.CashVaults.Amount,
                            Obj_.CashVaults.CurrencyID,
                            Obj_.CurrencyNoteTransations.Note1,
                            Obj_.CurrencyNoteTransations.Note2,
                            Obj_.CurrencyNoteTransations.Note5,
                            Obj_.CurrencyNoteTransations.Note10,
                            Obj_.CurrencyNoteTransations.Note20,
                            Obj_.CurrencyNoteTransations.Note50,
                            Obj_.CurrencyNoteTransations.Note100,
                            Obj_.CurrencyNoteTransations.Note200,
                            Obj_.CurrencyNoteTransations.Note500,
                            Obj_.CurrencyNoteTransations.Note1000,
                            Obj_.CurrencyNoteTransations.Note5000,
                            DateTime.Now,
                            DateTime.Now,
                            UserId,
                            UserId,
                            false,
                            OutputId);
                            if ((int)OutputId.Value != 0)
                            {
                                Id = 1;
                                var CashTillAccounts = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashVaults.CurrencyID).FirstOrDefault();
                                CashTillAccounts.EndOfDay = false;
                                CashTillAccounts.ModifiedAt = DateTime.Now;
                                CashTillAccounts.ModifiedBy = UserId;
                            }
                            else
                            {
                                Id = 0;
                            }
                            context.SaveChanges();
                            dbTran.Commit();
                            return Id;
                        }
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

        public BusinessObject.Module.Cash.CashInVault GetCashInVaultbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var SetSend = new BusinessObject.Module.Cash.CashInVault();
                    var GetList1 = new Entity.CashVault();
                    var GetList2 = new Entity.CurrencyNoteTransation();
                    GetList1 = context.CashVaults.Where(x => x.CashVault_ID == ID).FirstOrDefault();
                    GetList2 = context.CurrencyNoteTransations.Where(x => x.Cash_ID == GetList1.Gen_Led_Trans_ID).FirstOrDefault();
                    SetSend.CashVaults = GetList1;
                    SetSend.CurrencyNoteTransations = GetList2;

                    return SetSend;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllCashVault_Result> GetAllCashInVault()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCashVault_Result>();
                    List = context.SMS_GetAllCashVault().ToList();

                    return List;
                }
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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetCashVaultCount().FirstOrDefault();
                    var Code = "CasVau-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        protected bool DeleteCashInVault(int Id, int CurrentUser)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        var objCashVaults = context.CashVaults.Where(x => x.CashVault_ID == Id).FirstOrDefault();
                        objCashVaults.IsDeleted = true;
                        objCashVaults.ModifiedAt = DateTime.Now;
                        objCashVaults.ModifiedBy = CurrentUser;

                        var objGeneralLedgerTransations = context.GeneralLedgerTransations.Where(x => x.Gen_Led_Trans_ID == objCashVaults.Gen_Led_Trans_ID).FirstOrDefault();
                        objGeneralLedgerTransations.IsDeleted = true;
                        objGeneralLedgerTransations.Balance = objGeneralLedgerTransations.Balance - objGeneralLedgerTransations.Amount;
                        objGeneralLedgerTransations.ModifiedAt = DateTime.Now;
                        objGeneralLedgerTransations.ModifiedBy = CurrentUser;
                        var objCurrencyNoteTransations = context.CurrencyNoteTransations.Where(x => x.Cash_ID == objCashVaults.Gen_Led_Trans_ID).FirstOrDefault();
                        objCurrencyNoteTransations.IsDeleted = true;
                        objCurrencyNoteTransations.ModifiedAt = DateTime.Now;
                        objCurrencyNoteTransations.ModifiedBy = CurrentUser;
                        var objCurrencyNotes = context.CurrencyNotes.Where(x => x.CurrencyID == objCashVaults.CurrencyID).FirstOrDefault();
                        objCurrencyNotes.Note1 = objCurrencyNotes.Note1 - objCurrencyNoteTransations.Note1;
                        objCurrencyNotes.Note2 = objCurrencyNotes.Note2 - objCurrencyNoteTransations.Note2;
                        objCurrencyNotes.Note5 = objCurrencyNotes.Note5 - objCurrencyNoteTransations.Note5;
                        objCurrencyNotes.Note10 = objCurrencyNotes.Note10 - objCurrencyNoteTransations.Note10;
                        objCurrencyNotes.Note20 = objCurrencyNotes.Note20 - objCurrencyNoteTransations.Note20;
                        objCurrencyNotes.Note50 = objCurrencyNotes.Note50 - objCurrencyNoteTransations.Note50;
                        objCurrencyNotes.Note100 = objCurrencyNotes.Note100 - objCurrencyNoteTransations.Note100;
                        objCurrencyNotes.Note200 = objCurrencyNotes.Note200 - objCurrencyNoteTransations.Note200;
                        objCurrencyNotes.Note500 = objCurrencyNotes.Note500 - objCurrencyNoteTransations.Note500;
                        objCurrencyNotes.Note1000 = objCurrencyNotes.Note1000 - objCurrencyNoteTransations.Note1000;
                        objCurrencyNotes.Note5000 = objCurrencyNotes.Note5000 - objCurrencyNoteTransations.Note5000;
                        objCurrencyNotes.Amount = objCurrencyNotes.Amount - objCurrencyNoteTransations.Amount;
                        objCurrencyNotes.ModifiedAt = DateTime.Now;
                        objCurrencyNotes.ModifiedBy = CurrentUser;

                        var objCashCurrentVaults = context.CashCurrentVaults.Where(x => x.CurrencyID == objCashVaults.CurrencyID).FirstOrDefault();
                        objCashCurrentVaults.CurrentAmount = objCashCurrentVaults.CurrentAmount - objGeneralLedgerTransations.Amount;
                        objCashCurrentVaults.ModifiedAt = DateTime.Now;
                        objCashCurrentVaults.ModifiedBy = CurrentUser;
                        dbTran.Commit();
                        context.SaveChanges();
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

        #endregion CashInVault

        #region CashInTill

        protected int CashInTillAddEdit(BusinessObject.Module.Cash.CashInTill Obj_, int UserId, out int Id)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                        var IsExist_ = context.Users.Where(x => x.UserID == UserId).FirstOrDefault();
                        if (IsExist_ == null)
                        {
                            Id = -2;
                            return Id; // for NIC Exist
                        }
                        else
                        {
                            var Balance_ = context.CashCurrentVaults.Where(x => x.CurrencyID == Obj_.CashTills.CurrencyID && x.CurrentAmount != null).OrderByDescending(x => x.CashCurrentVault_ID).Select(a => a.CurrentAmount).FirstOrDefault();
                            var Note_ = context.CurrencyNotes.Where(x => x.CurrencyID == Obj_.CashTills.CurrencyID).FirstOrDefault();
                            var BalanceTillUser_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashTills.CurrencyID && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.Amount).FirstOrDefault();
                            var CheckTillUserDate_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashTills.CurrencyID && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.ModifiedAt).FirstOrDefault();
                            var EndOfDay_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.IsDeleted != true && x.CurrencyID == Obj_.CashTills.CurrencyID).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.EndOfDay).FirstOrDefault();
                            DateTime today = DateTime.Today;
                            DateTime oDate = Convert.ToDateTime(CheckTillUserDate_);
                            if (BalanceTillUser_ == null)
                            {
                                Id = -18;
                                return Id;
                            }
                            if (oDate.ToShortDateString() == today.ToShortDateString() && EndOfDay_ == true)
                            {
                                Id = -22;
                                return Id;
                            }
                            //if (oDate.ToShortDateString() != today.ToShortDateString() && BalanceTillUser_ > 0 && EndOfDay_ != true)
                            //{
                            //    Id = -16;
                            //    return Id;
                            //}
                            //else if (Balance_ < Obj_.CashTills.Amount || Note_.Note1 < Obj_.CurrencyNoteTransations.Note1 || Note_.Note2 < Obj_.CurrencyNoteTransations.Note2 || Note_.Note5 < Obj_.CurrencyNoteTransations.Note5
                            //    || Note_.Note10 < Obj_.CurrencyNoteTransations.Note10 || Note_.Note20 < Obj_.CurrencyNoteTransations.Note20 || Note_.Note50 < Obj_.CurrencyNoteTransations.Note50
                            //    || Note_.Note100 < Obj_.CurrencyNoteTransations.Note100 || Note_.Note200 < Obj_.CurrencyNoteTransations.Note200 || Note_.Note500 < Obj_.CurrencyNoteTransations.Note500
                            //    || Note_.Note1000 < Obj_.CurrencyNoteTransations.Note1000 || Note_.Note5000 < Obj_.CurrencyNoteTransations.Note5000)
                            //{
                            //    Id = -3;
                            //    return Id; //
                            //}
                            else if (Balance_ <= Obj_.CashTills.Amount)
                            {
                                Id = -3;
                                return Id; //
                            }
                            else
                            {
                                context.SMS_Save_CashTill(
                                Obj_.CashTills.CashTill_ID,
                                Obj_.CashTills.CashTill_Code,
                                Obj_.CashTills.Gen_Led_Trans_ID,
                                Obj_.CashTills.Amount,
                                Obj_.CashTills.CurrencyID,
                                Obj_.CurrencyNoteTransations.Note1,
                                Obj_.CurrencyNoteTransations.Note2,
                                Obj_.CurrencyNoteTransations.Note5,
                                Obj_.CurrencyNoteTransations.Note10,
                                Obj_.CurrencyNoteTransations.Note20,
                                Obj_.CurrencyNoteTransations.Note50,
                                Obj_.CurrencyNoteTransations.Note100,
                                Obj_.CurrencyNoteTransations.Note200,
                                Obj_.CurrencyNoteTransations.Note500,
                                Obj_.CurrencyNoteTransations.Note1000,
                                Obj_.CurrencyNoteTransations.Note5000,
                                DateTime.Now,
                                DateTime.Now,
                                UserId,
                                UserId,
                                false,
                                OutputId);
                                if ((int)OutputId.Value != 0)
                                {
                                    Id = 1;
                                    var CashTillAccounts = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.CurrencyID == Obj_.CashTills.CurrencyID).FirstOrDefault();
                                    CashTillAccounts.EndOfDay = false;
                                    CashTillAccounts.ModifiedAt = DateTime.Now;
                                    CashTillAccounts.ModifiedBy = UserId;
                                    context.SaveChanges();
                                    dbTran.Commit();
                                }
                                else
                                {
                                    Id = 0;
                                }
                                return Id;
                            }
                        }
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

        public BusinessObject.Module.Cash.CashInTill GetCashInTillbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var SetSend = new BusinessObject.Module.Cash.CashInTill();
                    var GetList1 = new Entity.CashTill();
                    var GetList2 = new Entity.CurrencyNoteTransation();
                    GetList1 = context.CashTills.Where(x => x.CashTill_ID == ID).FirstOrDefault();
                    GetList2 = context.CurrencyNoteTransations.Where(x => x.Cash_ID == GetList1.Gen_Led_Trans_ID).FirstOrDefault();
                    SetSend.CashTills = GetList1;
                    SetSend.CurrencyNoteTransations = GetList2;
                    return SetSend;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllCashTill_Result> GetAllCashInTill()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCashTill_Result>();
                    List = context.SMS_GetAllCashTill().ToList();

                    return List;
                }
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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetCashTillCount().FirstOrDefault();
                    var Code = "CasTill-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        protected bool DeleteCashInTill(int Id, int CurrentUser)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        var objCashTills = context.CashTills.Where(x => x.CashTill_ID == Id).FirstOrDefault();
                        objCashTills.IsDeleted = true;
                        objCashTills.ModifiedAt = DateTime.Now;
                        objCashTills.ModifiedBy = CurrentUser;
                        var objGeneralLedgerTransations = context.GeneralLedgerTransations.Where(x => x.Gen_Led_Trans_ID == objCashTills.Gen_Led_Trans_ID).FirstOrDefault();
                        objGeneralLedgerTransations.IsDeleted = true;
                        objGeneralLedgerTransations.Balance = objGeneralLedgerTransations.Balance + objGeneralLedgerTransations.Amount;
                        objGeneralLedgerTransations.ModifiedAt = DateTime.Now;
                        objGeneralLedgerTransations.ModifiedBy = CurrentUser;
                        var objCurrencyNoteTransations = context.CurrencyNoteTransations.Where(x => x.Cash_ID == objCashTills.Gen_Led_Trans_ID).FirstOrDefault();
                        objCurrencyNoteTransations.IsDeleted = true;
                        objCurrencyNoteTransations.ModifiedAt = DateTime.Now;
                        objCurrencyNoteTransations.ModifiedBy = CurrentUser;
                        var objCurrencyNotes = context.CurrencyNotes.Where(x => x.CurrencyID == objCashTills.CurrencyID).FirstOrDefault();
                        objCurrencyNotes.Note1 = objCurrencyNotes.Note1 + objCurrencyNoteTransations.Note1;
                        objCurrencyNotes.Note2 = objCurrencyNotes.Note2 + objCurrencyNoteTransations.Note2;
                        objCurrencyNotes.Note5 = objCurrencyNotes.Note5 + objCurrencyNoteTransations.Note5;
                        objCurrencyNotes.Note10 = objCurrencyNotes.Note10 + objCurrencyNoteTransations.Note10;
                        objCurrencyNotes.Note20 = objCurrencyNotes.Note20 + objCurrencyNoteTransations.Note20;
                        objCurrencyNotes.Note50 = objCurrencyNotes.Note50 + objCurrencyNoteTransations.Note50;
                        objCurrencyNotes.Note100 = objCurrencyNotes.Note100 + objCurrencyNoteTransations.Note100;
                        objCurrencyNotes.Note200 = objCurrencyNotes.Note200 + objCurrencyNoteTransations.Note200;
                        objCurrencyNotes.Note500 = objCurrencyNotes.Note500 + objCurrencyNoteTransations.Note500;
                        objCurrencyNotes.Note1000 = objCurrencyNotes.Note1000 + objCurrencyNoteTransations.Note1000;
                        objCurrencyNotes.Note5000 = objCurrencyNotes.Note5000 + objCurrencyNoteTransations.Note5000;
                        objCurrencyNotes.Amount = objCurrencyNotes.Amount + objCurrencyNoteTransations.Amount;
                        objCurrencyNotes.ModifiedAt = DateTime.Now;
                        objCurrencyNotes.ModifiedBy = CurrentUser;

                        var objCashCurrentVaults = context.CashCurrentVaults.Where(x => x.CurrencyID == objCashTills.CurrencyID).FirstOrDefault();
                        objCashCurrentVaults.CurrentAmount = objCashCurrentVaults.CurrentAmount + objGeneralLedgerTransations.Amount;
                        objCashCurrentVaults.ModifiedAt = DateTime.Now;
                        objCashCurrentVaults.ModifiedBy = CurrentUser;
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

        #endregion CashInTill

        #region CashCurrentVaultAddEdit 

        protected int CurrentVaultAddEdit(Entity.CashCurrentVault Obj_, int UserId, out int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {                   
                        var objCashCurrentVault = context.CashCurrentVaults.Where(x => x.CurrencyID == Obj_.CurrencyID).FirstOrDefault();
                        objCashCurrentVault.CurrentAmount = Obj_.CurrentAmount + objCashCurrentVault.CurrentAmount;
                        objCashCurrentVault.ModifiedAt = DateTime.Now;
                        objCashCurrentVault.ModifiedBy = UserId;
                        context.SaveChanges();
                        Id = 0;
                        return 1;
                    
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion CashCurrentVaultAddEdit

        #region Common

        public new Dictionary<string, Int32> GetCashTillbyUser(int UserID)
        {
            try
            {
                //    DateTime dateSreach = new DateTime();
                //    dateSreach = Convert.ToDateTime(Search_Date);

                decimal CashTillsAmount = 0;
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var SetSend = new Dictionary<string, Int32>();
                    var GetList1 = new Entity.CashCurrentVault();
                    var CashTillAccounts = context.CashTillAccounts.Where(x => x.IsDeleted != true && x.CreatedBy == UserID).FirstOrDefault();
                    CashTillsAmount = CashTillAccounts.Amount.Value;
                    if (CashTillAccounts != null)
                    {
                        SetSend.Add("CashTillsAmount", Convert.ToInt32(CashTillsAmount));
                    }
                    return SetSend;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Dictionary<string, Int32> GetDatabyCurrency(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var SetSend = new Dictionary<string, Int32>();
                    var GetList1 = new Entity.CashCurrentVault();

                    int Gen_Led_Trans_ID = int.Parse(context.CashCurrentVaults
                    .OrderByDescending(p => p.CashCurrentVault_ID)
                    .Where(x => x.CurrencyID == Id)
                    .Select(r => r.CurrencyID)
                    .First().ToString());

                    GetList1 = context.CashCurrentVaults.Where(x => x.CurrencyID == Id).FirstOrDefault();
                    if (GetList1 != null)
                    {
                        SetSend.Add("Amount", Convert.ToInt32(GetList1.CurrentAmount));
                    }
                    var GetList2 = new Entity.CurrencyNote();
                    GetList2 = context.CurrencyNotes.Where(x => x.CurrencyID == Id).FirstOrDefault();
                    if (GetList2 != null)
                    {
                        SetSend.Add("Note1", Convert.ToInt32(GetList2.Note1));
                        SetSend.Add("Note2", Convert.ToInt32(GetList2.Note2));
                        SetSend.Add("Note5", Convert.ToInt32(GetList2.Note5));
                        SetSend.Add("Note10", Convert.ToInt32(GetList2.Note10));
                        SetSend.Add("Note20", Convert.ToInt32(GetList2.Note20));
                        SetSend.Add("Note50", Convert.ToInt32(GetList2.Note50));
                        SetSend.Add("Note100", Convert.ToInt32(GetList2.Note100));
                        SetSend.Add("Note200", Convert.ToInt32(GetList2.Note200));
                        SetSend.Add("Note500", Convert.ToInt32(GetList2.Note500));
                        SetSend.Add("Note1000", Convert.ToInt32(GetList2.Note1000));
                        SetSend.Add("Note5000", Convert.ToInt32(GetList2.Note5000));
                    }
                    return SetSend;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Dictionary<string, Int64> GetDatabyCurrencyDate(int Search_Currency, string Search_Date, int UserID)
        {
            try
            {
                DateTime dateSreach = new DateTime();
                dateSreach = Convert.ToDateTime(Search_Date);
                var CurrencyNote = new Entity.CurrencyNote();
                CurrencyNote.Note1 = 0;
                CurrencyNote.Note2 = 0;
                CurrencyNote.Note5 = 0;
                CurrencyNote.Note10 = 0;
                CurrencyNote.Note20 = 0;
                CurrencyNote.Note50 = 0;
                CurrencyNote.Note100 = 0;
                CurrencyNote.Note200 = 0;
                CurrencyNote.Note500 = 0;
                CurrencyNote.Note1000 = 0;
                CurrencyNote.Note5000 = 0;
                decimal TotalAmount = 0;
                decimal CashVaultsAmount = 0;
                decimal CashTillsAmount1 = 0;
                decimal CashTillsAmount2 = 0;
                decimal CashTillsAmount3 = 0;
                decimal CashTillsAmount4 = 0;
                decimal CashTillsAmount5 = 0;
                decimal CashTillsAmountAllUser = 0;
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var SetSend = new Dictionary<string, Int64>();
                    var GetList1 = new Entity.CashCurrentVault();

                    //var CashVaults = context.CashVaults.Where(x => x.IsDeleted != true)
                    //      .ToList()
                    //      .Where(x => DateTime.Compare(x.CreatedAt.Value.Date, dateSreach.Date) == 0)
                    //      .ToList();

                    var CashCurrentVaults = context.CashCurrentVaults.Where(x => x.IsDeleted != true && x.CurrencyID == Search_Currency).FirstOrDefault();
                    if (CashCurrentVaults == null)
                    {
                        return null;
                    }
                    CashVaultsAmount = CashCurrentVaults.CurrentAmount.Value;

                    //foreach (var item in CashVaults)
                    //{
                    //    CashVaultsAmount += item.Amount.Value;
                    //}
                    var CashTillAccounts = context.CashTillAccounts.Where(x => x.IsDeleted != true && x.CurrencyID == Search_Currency && x.CreatedBy == UserID).FirstOrDefault();
                    CashTillsAmount1 = CashTillAccounts.Amount.Value;
                    var CashTillAccountsAllUser = context.CashTillAccounts.Where(x => x.IsDeleted != true && x.CurrencyID == Search_Currency).ToList();

                    foreach (var item in CashTillAccountsAllUser)
                    {
                        CashTillsAmountAllUser += item.Amount.Value;
                    }
                    for (int i = 1; i <= CashTillAccountsAllUser.Count; i++)
                    {
                        if(i==1)
                        {
                            CashTillsAmount1 = CashTillAccountsAllUser[0].Amount.Value;
                        }
                        else if (i == 2)
                        {
                            CashTillsAmount2 = CashTillAccountsAllUser[1].Amount.Value;
                        }
                        else if(i == 3)
                        {
                            CashTillsAmount3 = CashTillAccountsAllUser[2].Amount.Value;
                        }
                        else if (i == 4)
                        {
                            CashTillsAmount4 = CashTillAccountsAllUser[3].Amount.Value;
                        }
                        else
                        {
                            CashTillsAmount5 = CashTillAccountsAllUser[4].Amount.Value;
                        }
                    }
                    //CashTillsAmount1 = CashTillAccountsAllUser[0].Amount.Value;
                    

                    TotalAmount = CashVaultsAmount + CashTillsAmountAllUser;

                    //var CurrencyNoteTransations = context.CurrencyNoteTransations.Where(x => x.IsDeleted != true)
                    //   .ToList()
                    //   .Where(x => DateTime.Compare(x.CreatedAt.Value.Date, dateSreach.Date) == 0)
                    //   .ToList();
                    var CurrencyNoteTransations = context.CurrencyNotes.Where(x => x.IsDeleted != true && x.CurrencyID == Search_Currency)
                    .ToList();
                    foreach (var e in CurrencyNoteTransations)
                    {
                        CurrencyNote.Note1 += e.Note1;
                        CurrencyNote.Note2 += e.Note2;
                        CurrencyNote.Note5 += e.Note5;
                        CurrencyNote.Note10 += e.Note10;
                        CurrencyNote.Note20 += e.Note20;
                        CurrencyNote.Note50 += e.Note50;
                        CurrencyNote.Note100 += e.Note100;
                        CurrencyNote.Note200 += e.Note200;
                        CurrencyNote.Note500 += e.Note500;
                        CurrencyNote.Note1000 += e.Note1000;
                        CurrencyNote.Note5000 += e.Note5000;
                    }
                    if (CurrencyNote != null)
                    {
                        SetSend.Add("Note1", Convert.ToInt64(CurrencyNote.Note1));
                        SetSend.Add("Note2", Convert.ToInt64(CurrencyNote.Note2));
                        SetSend.Add("Note5", Convert.ToInt64(CurrencyNote.Note5));
                        SetSend.Add("Note10", Convert.ToInt64(CurrencyNote.Note10));
                        SetSend.Add("Note20", Convert.ToInt64(CurrencyNote.Note20));
                        SetSend.Add("Note50", Convert.ToInt64(CurrencyNote.Note50));
                        SetSend.Add("Note100", Convert.ToInt64(CurrencyNote.Note100));
                        SetSend.Add("Note200", Convert.ToInt64(CurrencyNote.Note200));
                        SetSend.Add("Note500", Convert.ToInt64(CurrencyNote.Note500));
                        SetSend.Add("Note1000", Convert.ToInt64(CurrencyNote.Note1000));
                        SetSend.Add("Note5000", Convert.ToInt64(CurrencyNote.Note5000));
                        SetSend.Add("TotalAmount", Convert.ToInt64(TotalAmount));
                        SetSend.Add("CashVaultsAmount", Convert.ToInt64(CashVaultsAmount));
                        SetSend.Add("CashTillsAmount1", Convert.ToInt64(CashTillsAmount1));
                        SetSend.Add("CashTillsAmount2", Convert.ToInt64(CashTillsAmount2));
                        SetSend.Add("CashTillsAmount3", Convert.ToInt64(CashTillsAmount3));
                        SetSend.Add("CashTillsAmount4", Convert.ToInt64(CashTillsAmount4));
                        SetSend.Add("CashTillsAmount5", Convert.ToInt64(CashTillsAmount5));
                    }
                    return SetSend;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #region

        public new List<Entity.SMS_GetAllCashTill_Result> GetAllCashINLog(int UserID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    DateTime today = DateTime.Today;
                    var date = Convert.ToDateTime(today.ToShortDateString());
                    var SetSend = new List<Entity.SMS_GetAllCashTill_Result>();

                    //SetSend = context.CashTills.Where(x => x.IsDeleted != true)
                    //  .ToList()
                    //  .Where(x => DateTime.Compare(x.CreatedAt.Value.Date, date) == 0 && x.CreatedBy == UserID)
                    //  .ToList();
                    //var List = new List<Entity.SMS_GetALLAccountTransactionLogs_Result>();
                    var SMS_GetAllCashTill = context.SMS_GetAllCashTill().ToList()
                    .Where(x => DateTime.Compare(x.CreatedAt.Value.Date, date) == 0 && x.CreatedBy == UserID && x.IsDeleted != true)
                    .ToList();
                    if (SMS_GetAllCashTill != null)
                    {
                        foreach (var e in SMS_GetAllCashTill)
                        {
                            SetSend.Add(new Entity.SMS_GetAllCashTill_Result { CashTill_Code = e.CashTill_Code, Amount = e.Amount, CurrencyCode = e.CurrencyCode, CreatedAt = e.CreatedAt });
                        }
                    }

                    var SMS_GetAllCashVault = context.SMS_GetAllCashVault().ToList()
                    .Where(x => DateTime.Compare(x.CreatedAt.Value.Date, date) == 0 && x.CreatedBy == UserID && x.IsDeleted != true)
                    .ToList();
                    if (SMS_GetAllCashVault != null)
                    {
                        foreach (var e in SMS_GetAllCashVault)
                        {
                            SetSend.Add(new Entity.SMS_GetAllCashTill_Result { CashTill_Code = e.CashVault_Code, Amount = e.Amount, CurrencyCode = e.CurrencyCode, CreatedAt = e.CreatedAt });
                        }
                    }
                    if (SetSend != null)
                    {
                        SetSend.OrderByDescending(x => x.CreatedAt.Value.TimeOfDay);
                        // SetSend.Sort((x, y) => DateTime.Compare(x.CreatedAt, y.CreatedAt));
                    }
                    return SetSend;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected int EndOfDay(int UserId, out int Id)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        bool ValueAmountBalance;
                        ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                        var IsExist_ = context.Users.Where(x => x.UserID == UserId).FirstOrDefault();
                        var BalanceTillUser_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.Amount).FirstOrDefault();
                        var CheckTillUserDate_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.ModifiedAt).FirstOrDefault();
                        var EndOfDay_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.EndOfDay).FirstOrDefault();
                        var CurrencyID_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.IsDeleted != true).OrderByDescending(x => x.CashTillAccounts_ID).Select(a => a.CurrencyID).FirstOrDefault();

                        var CashVault_Code = GetCashCashInVaultCount();
                        DateTime today = DateTime.Today;
                        DateTime oDate = Convert.ToDateTime(CheckTillUserDate_);
                        if (BalanceTillUser_ == null)
                        {
                            Id = -18;
                            return Id;
                        }
                        if (oDate.ToShortDateString() == today.ToShortDateString() && EndOfDay_ == true)
                        {
                            Id = -21;
                            return Id;
                        }
                        if (BalanceTillUser_ == 0)
                        {
                            Id = -19;
                            return Id;
                        }
                        else
                        {
                            ValueAmountBalance = true;
                        }
                        if (IsExist_ == null)
                        {
                            Id = -2;
                            return Id; // for NIC Exist
                        }
                        else if (BalanceTillUser_ < 0)
                        {
                            Id = -20;
                            return Id;
                        }
                        else
                        {
                            context.SMS_Save_CashVault(
                             0,
                             CashVault_Code,
                             0,
                             BalanceTillUser_,
                             CurrencyID_,
                             0,
                             0,
                             0,
                             0,
                             0,
                             0,
                             0,
                             0,
                             0,
                             0,
                             0,
                             DateTime.Now,
                             DateTime.Now,
                             UserId,
                             UserId,
                             false,
                             OutputId);

                            if ((int)OutputId.Value != 0)
                            {
                                var CheckTillUserDateUp_ = context.CashTillAccounts.Where(x => x.CreatedBy == UserId && x.IsDeleted != true).FirstOrDefault();

                                CheckTillUserDateUp_.EndOfDay = true;
                                CheckTillUserDateUp_.ModifiedAt = DateTime.Now;
                                CheckTillUserDateUp_.ModifiedBy = UserId;
                                context.SaveChanges();
                                Id = 1;
                            }
                            else
                            {
                                Id = 0;
                            }
                            dbTran.Commit();
                            return Id;
                        }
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

        #endregion Common
        #endregion Common
    }
}
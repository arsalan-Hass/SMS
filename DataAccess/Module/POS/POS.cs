using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Globalization;
using System.Linq;

namespace DataAccess.Module.POS
{
    public class POS : DataAccess.Base
    {
        #region POS

        protected int POSAddEdit(Entity.POSIssuance Obj_, int UserId, out int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Obj_.IssuancePOSID == 0)
                    {
                        Obj_.CreatedAt = DateTime.Now;
                        Obj_.CreatedBy = UserId;
                        Obj_.IsActive = true;
                        context.POSIssuances.Add(Obj_);
                        context.SaveChanges();
                        id = Obj_.IssuancePOSID;
                        if(Obj_.LedgerAccount != string.Empty)
                        {
                            var GLA_ = new Entity.GeneralLedgerAccount();
                            var Count = context.SMS_GetGeneralLedgerAccountCount().FirstOrDefault();
                            GLA_.Gen_Led_Code = "GL-"+Count;
                            GLA_.Gen_Led_Tiltle = Obj_.IssuanceMachineNo;
                            GLA_.LedgerAccount = Obj_.LedgerAccount;
                            GLA_.CreatedAt = DateTime.Now;
                            GLA_.CreatedBy = UserId;
                            GLA_.IsActive = true;
                            GLA_.CurrencyID = 166;
                            GLA_.CreditType = "NO";
                            GLA_.IsDeleted = false;
                            GLA_.Balance =  0;
                            context.GeneralLedgerAccounts.Add(GLA_);
                            context.SaveChanges();
                        }
                        return 1;
                    }
                    else
                    {
                        var objPOSIssuances = context.POSIssuances.Where(x => x.IssuancePOSID == Obj_.IssuancePOSID).FirstOrDefault();
                        objPOSIssuances.IssuancePOSCode = Obj_.IssuancePOSCode;
                        objPOSIssuances.IssuanceMachineNo = Obj_.IssuanceMachineNo;
                        objPOSIssuances.LedgerAccount = Obj_.LedgerAccount;
                        objPOSIssuances.DepartmentID = Obj_.DepartmentID;
                        objPOSIssuances.ModifiedAt = DateTime.Now;
                        objPOSIssuances.ModifiedBy = UserId;
                        context.SaveChanges();
                        var OBJGLA_ = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == Obj_.LedgerAccount).FirstOrDefault();
                        if(OBJGLA_ != null)
                        {
                            OBJGLA_.Gen_Led_Tiltle = objPOSIssuances.IssuanceMachineNo;
                            OBJGLA_.LedgerAccount = objPOSIssuances.LedgerAccount;
                            OBJGLA_.ModifiedAt = DateTime.Now;
                            OBJGLA_.ModifiedBy = UserId;
                            context.SaveChanges();
                        }
                       
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetPOSCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetPOSCount().FirstOrDefault();
                    var Code = "POSIS-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetALLPOS_Result> GetAllPOS()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetALLPOS_Result>();
                    List = context.SMS_GetALLPOS().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.POSIssuance GetPOSbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new Entity.POSIssuance();
                    List = context.POSIssuances.Where(x => x.IssuancePOSID == ID).FirstOrDefault();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeletePOS(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.AccountPOS.Where(x => x.POSID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion POS

        #region POSCardIssuance

        protected int POSCardIssuanceAddEdit(BusinessObject.Module.POS.POSCardIssuance Obj_, int UserId, out int Id)
        {
            try
            {
                if (Obj_.isChecked)
                {
                    Obj_.POSCardIssuances.POSCreditType = "YES";
                }
                else
                {
                    Obj_.POSCardIssuances.POSCreditType = "NO";
                }
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var CardNumber_Status = context.POSCardIssuances.Where(x => x.CardNumber == Obj_.POSCardIssuances.CardNumber && x.IsActive != true).OrderByDescending(x => x.CardIssuancePOSID).Select(a => a.Status).FirstOrDefault();
                    var BankAccNo_Status = context.POSCardIssuances.Where(x => x.BankAccNo == Obj_.POSCardIssuances.BankAccNo && x.IsActive != true).OrderByDescending(x => x.CardIssuancePOSID).Select(a => a.Status).FirstOrDefault();
                    var UserCode_Status = context.POSCardIssuances.Where(x => x.UserCode == Obj_.POSCardIssuances.UserCode && x.IsActive != true).OrderByDescending(x => x.CardIssuancePOSID).Select(a => a.Status).FirstOrDefault();

                    if (CardNumber_Status != null || BankAccNo_Status != null || UserCode_Status != null && Obj_.POSCardIssuances.CardIssuancePOSID == 0)
                    {
                        Id = 5;
                        return Id;
                    }
                    else
                    {
                        context.SMS_Save_CardIssuancePOS(
                    Obj_.POSCardIssuances.CardIssuancePOSID,
                    Obj_.POSCardIssuances.CardIssuancePOSCode,
                    Obj_.POSCardIssuances.CardNumber,
                    Obj_.POSCardIssuances.UserCode,
                    Obj_.POSCardIssuances.UserName,
                    Obj_.POSCardIssuances.UserType,
                    Obj_.POSCardIssuances.BankAccNo,
                    Obj_.POSCardIssuances.TransactionLimit,
                    "Active",
                    Obj_.POSCardIssuances.CardExpiryDate,
                    Obj_.POSCardIssuances.Remarks,
                    true,
                    Obj_.POSCardIssuances.POSCreditType,
                    Obj_.POSCardIssuances.POSNIC,
                    Obj_.POSCardIssuances.POSCreditAmount,
                    Obj_.POSCardIssuances.CardIssueDate,
                    DateTime.Now,
                    DateTime.Now,
                    UserId,
                    UserId,
                    166,
                    Obj_.POSCardIssuances.CardIssuanceCharges,
                    OutputId);

                        if ((int)OutputId.Value != 0) { Id = 1; } else { Id = 0; }

                        return Id;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetPOSCardIssuanceCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetPOSCardIssuanceCount().FirstOrDefault();
                    var Code = "POSC-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetALLPOSCardIssuance_Result> GetAllPOSCardIssuance()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetALLPOSCardIssuance_Result>();
                    List = context.SMS_GetALLPOSCardIssuance().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.POSCardIssuance GetPOSCardIssuancebyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new Entity.POSCardIssuance();
                    List = context.POSCardIssuances.Where(x => x.CardIssuancePOSID == ID).FirstOrDefault();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeletePOSCardIssuance(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.POSCardIssuances.Where(x => x.CardIssuancePOSID == Id).FirstOrDefault();
                    objitem.IsActive = false;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        //protected Entity.POSCardIssuance GetFetchData(string Number, string Type)
        //{
        //    try
        //    {
        //        int id = int.Parse(Number);

        //        using (var context = new Entity.InventoryManagementEntities())
        //        {
        //            var GetFetchByAccount_ = new Entity.POSCardIssuance();

        //            if (Type == "Acc")
        //            {
        //                var obj = context.Accounts.Where(x => x.AccountNumber == Number && x.IsDeleted != true).FirstOrDefault();

        //                if (obj != null)
        //                {
        //                    GetFetchByAccount_.UserName = obj.AccountTitle;
        //                    GetFetchByAccount_.BankAccNo = obj.AccountNumber;
        //                    //GetFetchByAccount_.StudCode = obj.Name;
        //                    //GetFetchByAccount_.StudName = obj.Class;
        //                }
        //            }
        //            else if (Type == "ForStudent")
        //            {
        //                var obj = context.Students.Where(x => x.StdID == id && x.IsDeleted != true).FirstOrDefault();

        //                if (obj != null)
        //                {
        //                    if (obj.AccountID != null)
        //                    {
        //                        var query = from fac in context.Students
        //                                    join sem in context.Accounts on obj.AccountID equals sem.AccountID
        //                                    where fac.AccountID == obj.AccountID
        //                                    select new { BankAccNo = sem.AccountNumber };

        //                        GetFetchByAccount_.BankAccNo = query.ToList()[0].BankAccNo;
        //                    }
        //                    GetFetchByAccount_.UserName = obj.Name;
        //                }
        //            }
        //            else if (Type == "Teacher")
        //            {
        //                var obj = context.Staffs.Where(x => x.StaffID == id && x.IsDeleted != true).FirstOrDefault();

        //                if (obj != null)
        //                {
        //                    if (obj.AccountID != null)
        //                    {
        //                        var query = from fac in context.Students
        //                                    join sem in context.Accounts on obj.AccountID equals sem.AccountID
        //                                    where fac.AccountID == obj.AccountID
        //                                    select new { BankAccNo = sem.AccountNumber };

        //                        GetFetchByAccount_.BankAccNo = query.ToList()[0].BankAccNo;
        //                    }
        //                    GetFetchByAccount_.UserName = obj.FirstName;
        //                }
        //            }
        //            else if (Type == "ForWorker")
        //            {
        //                var obj = context.WorkersInfoes.Where(x => x.WorkersID == id && x.IsDeleted != true).FirstOrDefault();

        //                if (obj != null)
        //                {
        //                    //if (obj.AccountID != null)
        //                    //{
        //                    //    var query = from fac in context.Students
        //                    //                join sem in context.Accounts on obj.AccountID equals sem.AccountID
        //                    //                where fac.AccountID == obj.AccountID
        //                    //                select new { BankAccNo = sem.AccountNumber };

        //                    //    GetFetchByAccount_.BankAccNo = query.ToList()[0].BankAccNo;
        //                    //}
        //                    GetFetchByAccount_.UserName = obj.WorkerName;
        //                }
        //            }
        //            else if (Type == "ForDepartment")
        //            {
        //                var obj = context.Employees.Where(x => x.EmployeeId == id && x.IsDeleted != true).FirstOrDefault();

        //                if (obj != null)
        //                {
        //                    //if (obj.AccountID != null)
        //                    //{
        //                    //    var query = from fac in context.Students
        //                    //                join sem in context.Accounts on obj.AccountID equals sem.AccountID
        //                    //                where fac.AccountID == obj.AccountID
        //                    //                select new { BankAccNo = sem.AccountNumber };

        //                    //    GetFetchByAccount_.BankAccNo = query.ToList()[0].BankAccNo;
        //                    //}
        //                    GetFetchByAccount_.UserName = obj.FirstName;
        //                }
        //            }
        //            return GetFetchByAccount_;
        //            //   var obj = context.Students.Where(x => x.StdCode == Number && x.IsDeleted != true).FirstOrDefault();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}
        protected BusinessObject.Module.POS.POSCardIssuance GetFetchData(string Number, string Type)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GetFetchByAccount_ = new BusinessObject.Module.POS.POSCardIssuance();
                    GetFetchByAccount_.POSCardIssuances = new Entity.POSCardIssuance();
                    var obj = context.Accounts.Where(x => x.AccountNumber == Number && x.IsDeleted != true).FirstOrDefault();
                    var AccountType = context.Accounts.Where(x => x.AccountNumber == Number && x.IsDeleted != true).FirstOrDefault();
                    if (obj != null)
                    {
                        GetFetchByAccount_.POSCardIssuances.UserName = obj.AccountTitle;
                        GetFetchByAccount_.POSCardIssuances.BankAccNo = obj.AccountNumber;
                        GetFetchByAccount_.POSCardIssuances.UserCode = obj.FieldCode;
                        GetFetchByAccount_.POSCardIssuances.UserType = obj.AccountTypID.ToString();
                        GetFetchByAccount_.POSCardIssuances.POSNIC = obj.FieldCodeCNIC;
                    }

                    return GetFetchByAccount_;
                    //   var obj = context.Students.Where(x => x.StdCode == Number && x.IsDeleted != true).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool POSCardIssuanceStatusChange(List<BusinessObject.CommonID> lst, string type, int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    foreach (var item in lst)
                    {
                        int _ID = int.Parse(item.Id);
                        Entity.POSCardIssuance obj = context.POSCardIssuances.Where(x => x.CardIssuancePOSID == _ID).FirstOrDefault();

                        if (type == "Delete")
                        {
                            obj.IsActive = false;
                        }
                        else
                        {
                            if (obj.Status == "Active")
                                obj.Status = "InActive";
                            else
                                obj.Status = "Active";
                        }

                        context.SaveChanges();
                    }

                    return true;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        //public List<BusinessObject.Module.POS.POSCardIssuance> GetJamiaListbyDepart(int id)
        //{
        //    try
        //    {
        //        using (var context = new Entity.InventoryManagementEntities())
        //        {
        //            var List = new List<BusinessObject.Module.POS.POSCardIssuance>();
        //            if (id == 1)
        //            {
        //                var Students = context.Students.Where(x => x.IsDeleted == false).Select(a => new { Value = a.StdID, Text = a.StdCode }).ToList();
        //                List = Students.Select(p => new BusinessObject.Module.POS.POSCardIssuance
        //                {
        //                    DropId = p.Value,
        //                    DropVal = p.Text
        //                }).ToList();
        //            }
        //            else if (id == 2)
        //            {
        //                var Staffs = context.Staffs.Where(x => x.IsDeleted == false).Select(a => new { Value = a.StaffID, Text = a.StaffCode }).ToList();
        //                List = Staffs.Select(p => new BusinessObject.Module.POS.POSCardIssuance
        //                {
        //                    DropId = p.Value,
        //                    DropVal = p.Text
        //                }).ToList();
        //            }
        //            else if (id == 3)
        //            {
        //                var WorkersInfoes = context.WorkersInfoes.Where(x => x.IsDeleted == false).Select(a => new { Value = a.WorkersID, Text = a.WorkerCode }).ToList();
        //                List = WorkersInfoes.Select(p => new BusinessObject.Module.POS.POSCardIssuance
        //                {
        //                    DropId = p.Value,
        //                    DropVal = p.Text
        //                }).ToList();
        //            }
        //            else if (id == 4)
        //            {
        //                var Employees = context.Employees.Where(x => x.IsDeleted == false).Select(a => new { Value = a.EmployeeId, Text = a.EmployeeCode }).ToList();
        //                List = Employees.Select(p => new BusinessObject.Module.POS.POSCardIssuance
        //                {
        //                    DropId = p.Value,
        //                    DropVal = p.Text
        //                }).ToList();
        //            }

        //            return List.ToList();
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        return null;
        //    }
        //}
        public List<BusinessObject.Module.POS.POSCardIssuance> GetJamiaListbyDepart(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<BusinessObject.Module.POS.POSCardIssuance>();
                    if (id != 0)
                    {
                        var Students = context.Accounts.Where(x => x.AccountTypID == id && x.IsDeleted == false && x.FieldCode != null).Select(a => new { Value = a.AccountID, Text = a.FieldCode }).ToList();
                        List = Students.Select(p => new BusinessObject.Module.POS.POSCardIssuance
                        {
                            DropId = p.Value,
                            DropVal = p.Text
                        }).ToList();
                    }

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected List<Entity.AccountType> GetAccountType()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.AccountTypes.Where(x => x.IsActive != false).ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected BusinessObject.Module.POS.POSCardIssuance FetchCardNumber(string CardNumber)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GetFetchByCard_ = new BusinessObject.Module.POS.POSCardIssuance();
                    if (CardNumber != null)
                    {
                        var obj = context.GetFetchCardNumber(CardNumber).ToList();
                        if (obj[0] > 0)
                        {
                            //var l = obj.Count();
                            GetFetchByCard_.CheckPoint = true;
                        }
                    }                  
                    return GetFetchByCard_;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion POSCardIssuance

        #region POSPayment

        protected int POSPaymentAddEdit(BusinessObject.Module.POS.POSPayment Obj_, string POSPaymentDetail, int UserId, out int id)
        {
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                        if (Obj_.POSPayments.POSPaymentID == 0 && (Obj_.POSPayments.PaymentTypes == "Card" || Obj_.POSPayments.PaymentTypes == "PaperCurrency"))
                        {
                            var AccountNumber_ = context.POSCardIssuances.Where(x => x.CardNumber == Obj_.POSPayments.CardNumber && x.BankAccNo != null).Select(a => a.BankAccNo).FirstOrDefault();
                            if (AccountNumber_ != null)
                            {
                                /////////Account number should be Shop code number
                                //Obj_.AccountNumber = context.GeneralLedgerAccounts.Where(a => a.IsActive == true && a.LedgerAccount == Obj_.AccountNumber).Select(a => a.LedgerAccount).FirstOrDefault();
                                var Balance_ = context.Accounts.Where(x => x.AccountNumber == AccountNumber_ && x.Balance != null).Select(a => a.Balance).FirstOrDefault();
                                if (Obj_.POSPayments.PaymentAmount >= Balance_ || Balance_ == null)
                                {
                                    id = -5;
                                    return id;
                                }
                                else
                                {
                                    context.SMS_Save_POSPayment(
                                Obj_.POSPayments.POSPaymentCode,
                                Obj_.POSPayments.CardNumber,
                                Obj_.POSPayments.LedgerAccount,
                                Obj_.POSPayments.PaymentAmount,
                                Obj_.POSPayments.ShopID,
                                Obj_.POSPayments.PaymentTypes,
                                true,
                                DateTime.Now,
                                UserId,
                                POSPaymentDetail,
                                OutputId);

                                    if ((int)OutputId.Value != 0)
                                    {
                                        var obj = context.POSCardIssuances.Where(x => x.CardNumber == Obj_.POSPayments.CardNumber && x.Status == "Active").FirstOrDefault();
                                        if (obj != null)
                                        {
                                            var obj2 = context.Accounts.Where(x => x.AccountNumber == obj.BankAccNo && x.IsDeleted != true).FirstOrDefault();

                                            if (obj2 != null)
                                            {
                                                obj2.Balance = obj2.Balance - Obj_.POSPayments.PaymentAmount;
                                                obj2.ModifiedAt = DateTime.Now;
                                                obj2.ModifiedBy = UserId;
                                                context.SaveChanges();
                                            }
                                            var GeneralLedgerAccounts = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == Obj_.POSPayments.LedgerAccount && x.IsDeleted != true).FirstOrDefault();

                                            if (GeneralLedgerAccounts != null)
                                            {
                                                GeneralLedgerAccounts.Balance = (GeneralLedgerAccounts.Balance == null ? 0 : GeneralLedgerAccounts.Balance) + (Obj_.POSPayments.PaymentAmount);
                                                GeneralLedgerAccounts.ModifiedAt = DateTime.Now;
                                                GeneralLedgerAccounts.ModifiedBy = UserId;
                                                context.SaveChanges();
                                            }
                                        }
                                        dbTran.Commit();
                                        id = (int)OutputId.Value;
                                    }
                                    else
                                    {
                                        id = 0;
                                    }

                                    return id;
                                }
                            }
                            else
                            {
                                id = -6;
                                return id;
                            }
                        }
                        else if (Obj_.POSPayments.POSPaymentID > 0 && (Obj_.POSPayments.PaymentTypes == "Card" || Obj_.POSPayments.PaymentTypes == "PaperCurrency"))
                        {
                            var AccountNumber_ = context.POSCardIssuances.Where(x => x.CardNumber == Obj_.POSPayments.CardNumber && x.BankAccNo != null).Select(a => a.BankAccNo).FirstOrDefault();
                            if (AccountNumber_ != null)
                            {
                                /////////Account number should be Shop code number
                                Obj_.AccountNumber = context.ShopNames.Where(a => a.IsActive == true && a.ShopID == Obj_.POSPayments.ShopID).Select(a => a.ShopCodeNo).FirstOrDefault();
                                var Balance_ = context.AccountTransactions.Where(x => x.AccountNumber == AccountNumber_ && x.Balance != null).OrderByDescending(x => x.Acc_Trans_ID).Select(a => a.Balance).FirstOrDefault();
                                if (Obj_.POSPayments.PaymentAmount >= Balance_ || Balance_ == null)
                                {
                                    id = -5;
                                    return id;
                                }
                                else
                                {
                                context.SMS_Save_POSPaymentDetail(
                               Obj_.POSPayments.POSPaymentCode,
                               Obj_.POSPayments.POSPaymentID,
                               DateTime.Now,
                               UserId,
                               POSPaymentDetail,
                               OutputId);
                                    if ((int)OutputId.Value != 0)
                                    {
                                        var obj = context.POSCardIssuances.Where(x => x.CardNumber == Obj_.POSPayments.CardNumber && x.Status == "Active").FirstOrDefault();
                                        if (obj != null)
                                        {
                                            var obj2 = context.Accounts.Where(x => x.AccountNumber == obj.BankAccNo && x.IsDeleted != true).FirstOrDefault();
                                            var _PosPayment = context.POSPayments.Where(x => x.POSPaymentCode == Obj_.POSPayments.POSPaymentCode).FirstOrDefault();
                                            var GeneralLedgerAccounts = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == _PosPayment.LedgerAccount && x.IsDeleted != true).FirstOrDefault();
                                            var GeneralLedgerTransation = context.GeneralLedgerTransations.Where(x => x.LedgerAccount == _PosPayment.LedgerAccount && x.Gen_Led_Trans_Code == _PosPayment.POSPaymentCode && x.IsDeleted != true).OrderByDescending(x => x.Gen_Led_Trans_ID).FirstOrDefault();
                                            var AccountTransactions = context.AccountTransactions.Where(x => x.AccountNumber == obj.BankAccNo && x.Acc_Trans_Code == _PosPayment.POSPaymentCode && x.IsDeleted != true).FirstOrDefault();

                                            decimal? AccFinalBalance = obj2.Balance - Obj_.POSPayments.PaymentAmount;
                                            decimal? GLFinalBalance = GeneralLedgerAccounts.Balance  + Obj_.POSPayments.PaymentAmount;
                                            if (_PosPayment != null)
                                            {
                                                _PosPayment.PaymentAmount = (_PosPayment.PaymentAmount) + (Obj_.POSPayments.PaymentAmount);
                                                _PosPayment.ModifiedAt = DateTime.Now;
                                                _PosPayment.ModifiedBy = UserId;
                                                context.SaveChanges();
                                            }
                                            if (obj2 != null)
                                            {
                                                obj2.Balance = AccFinalBalance;
                                                obj2.ModifiedAt = DateTime.Now;
                                                obj2.ModifiedBy = UserId;
                                                context.SaveChanges();
                                            }                                           
                                            if (GeneralLedgerAccounts != null)
                                            {
                                                GeneralLedgerAccounts.Balance = GLFinalBalance;
                                                GeneralLedgerAccounts.ModifiedAt = DateTime.Now;
                                                GeneralLedgerAccounts.ModifiedBy = UserId;
                                                context.SaveChanges();
                                            }
                                            if (AccountTransactions != null)
                                            {
                                                AccountTransactions.Balance = AccFinalBalance;
                                                AccountTransactions.Amount = GLFinalBalance;
                                                AccountTransactions.ModifiedAt = DateTime.Now;
                                                obj2.ModifiedBy = UserId;
                                                context.SaveChanges();
                                            }
                                            if (GeneralLedgerTransation != null)
                                            {
                                                GeneralLedgerTransation.Balance = GLFinalBalance;
                                                GeneralLedgerTransation.Amount = (GeneralLedgerTransation.Amount) + (Obj_.POSPayments.PaymentAmount);
                                                GeneralLedgerTransation.ModifiedAt = DateTime.Now;
                                                GeneralLedgerAccounts.ModifiedBy = UserId;
                                                context.SaveChanges();
                                            }
                                        }
                                        dbTran.Commit();
                                        id = Obj_.POSPayments.POSPaymentID;
                                    }
                                    else
                                    {
                                        id = 0;
                                    }

                                    return id;
                                }
                            }
                            else
                            {
                                id = -6;
                                return id;
                            }
                        }
                        else
                        {
                            context.SMS_Save_POSPaymentCash(
                                Obj_.POSPayments.POSPaymentCode,
                                Obj_.POSPayments.CardNumber,
                                Obj_.POSPayments.LedgerAccount,
                                Obj_.POSPayments.PaymentAmount,
                                Obj_.POSPayments.ShopID,
                                Obj_.POSPayments.PaymentTypes,
                                true,
                                DateTime.Now,
                                UserId,
                                POSPaymentDetail,
                                OutputId);
                            dbTran.Commit();
                            id = (int)OutputId.Value;
                            return id;
                            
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

        public new string GetPOSPaymentCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetPOSPaymentCount().FirstOrDefault();
                    var Code = "POSP-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetALLPOSPayment_Result> GetAllPOSPayment()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetALLPOSPayment_Result>();
                    List = context.SMS_GetALLPOSPayment().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.POS.POSPayment GetPOSPaymentbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new BusinessObject.Module.POS.POSPayment();
                    List.POSPayments = context.POSPayments.Where(x => x.POSPaymentID == ID).FirstOrDefault();

                    if (List != null)
                    {
                        var ListCard = new Entity.POSCardIssuance();
                        ListCard = context.POSCardIssuances.Where(x => x.CardNumber == List.POSPayments.CardNumber).FirstOrDefault();
                        if (ListCard != null)
                        {
                            //var ListDepartment = new Entity.Department();
                            var ListGeneralLedgerAccount = new Entity.GeneralLedgerAccount();
                            ListGeneralLedgerAccount = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == List.POSPayments.LedgerAccount).FirstOrDefault();
                            var ListAcct = new Entity.Account();
                            ListAcct = context.Accounts.Where(x => x.AccountNumber == ListCard.BankAccNo).FirstOrDefault();
                            if (ListAcct != null)
                            {
                                List.Name = ListAcct.AccountTitle;
                                List.Code = ListAcct.FieldCode;
                                List.PictureSrc = ListAcct.ProfilePictureURL;
                                List.AccountNumber = ListAcct.AccountNumber;
                            }
                            if (ListGeneralLedgerAccount != null) { List.DepartmentName = ListGeneralLedgerAccount.Gen_Led_Tiltle ; }
                        }
                    }
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetPOSPaymentOrderDetailPrint_Result> GetPOSPaymentOrderDetailPrint(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetPOSPaymentOrderDetailPrint(ID).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected BusinessObject.Module.POS.POSPayment GetFetchByCardNumber(string CardNumber)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GetFetchByAccount_ = new BusinessObject.Module.POS.POSPayment();
                    var obj = context.POSCardIssuances.Where(x => x.CardNumber == CardNumber && x.Status == "Active").FirstOrDefault();
                    if (obj != null)
                    {
                        var obj2 = context.Accounts.Where(x => x.AccountNumber == obj.BankAccNo && x.IsDeleted != true).FirstOrDefault();

                        if (obj2 != null)
                        {
                            GetFetchByAccount_.Name = obj2.AccountTitle;
                            GetFetchByAccount_.Code = obj2.FieldCode;
                            GetFetchByAccount_.PictureSrc = obj2.ProfilePictureURL;
                            GetFetchByAccount_.Balance = obj2.Balance;
                            GetFetchByAccount_.SignatureSrc = obj2.AccSampleSignature;
                            GetFetchByAccount_.DepartmentId = obj2.DepartmentId;
                        }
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

        public List<Entity.IssuanceReport_Result> GetReportIssuance(string type, string SearchClause)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.IssuanceReport_Result>();
                    List = context.IssuanceReport(type, SearchClause).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected List<Entity.ShopName> GetShopName()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.ShopNames.Where(x => x.IsActive == true).ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected List<Entity.GeneralLedgerAccount> GetGeneralLedger()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.GeneralLedgerAccounts.Where(x => x.IsActive == true).ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<Entity.SMS_GetAllPOSPaymentDetail_Result> GetAllPOSPaymentByMasterId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var POSPayment = context.SMS_GetAllPOSPaymentDetail().Where(x => x.POSPaymentID == id).ToList();

                    return POSPayment;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeletePOSPayment(int Id , string CardNumber, string GLAccNo ,int UserId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.POSPaymentDetails.Where(x => x.POSPaymentDetailID == Id).FirstOrDefault();
                    if (objitem != null)
                    {
                        objitem.POSIsDeleted = true;
                        context.SaveChanges();

                        var obj = context.POSCardIssuances.Where(x => x.CardNumber == CardNumber && x.Status == "Active").FirstOrDefault();
                        if (obj != null)
                        {
                            var obj2 = context.Accounts.Where(x => x.AccountNumber == obj.BankAccNo && x.IsDeleted != true).FirstOrDefault();
                            var _PosPayment = context.POSPayments.Where(x => x.POSPaymentID == objitem.POSPaymentID).FirstOrDefault();
                            var GeneralLedgerAccounts = context.GeneralLedgerAccounts.Where(x => x.LedgerAccount == GLAccNo && x.IsDeleted != true).FirstOrDefault();
                            var GeneralLedgerTransation = context.GeneralLedgerTransations.Where(x => x.LedgerAccount == GLAccNo && x.Gen_Led_Trans_Code ==  _PosPayment.POSPaymentCode && x.IsDeleted != true).OrderByDescending(x=> x.Gen_Led_Trans_ID).FirstOrDefault();
                            var AccountTransactions = context.AccountTransactions.Where(x => x.AccountNumber == obj.BankAccNo && x.Acc_Trans_Code == _PosPayment.POSPaymentCode && x.IsDeleted != true).FirstOrDefault();
                            decimal? AccFinalBalance = obj2.Balance +  objitem.POSTotalAmount;
                            decimal? GLFinalBalance = GeneralLedgerAccounts.Balance - objitem.POSTotalAmount;

                            if (_PosPayment != null)
                            {
                                _PosPayment.PaymentAmount = (_PosPayment.PaymentAmount) - (objitem.POSTotalAmount);
                                _PosPayment.ModifiedAt = DateTime.Now;
                                _PosPayment.ModifiedBy = UserId;
                                context.SaveChanges();
                            }
                            if (obj2 != null)
                            {
                                obj2.Balance = AccFinalBalance;
                                obj2.ModifiedAt = DateTime.Now;
                                //obj2.ModifiedBy = UserId;
                                context.SaveChanges();
                            }
                            if (GeneralLedgerAccounts != null)
                            {
                                GeneralLedgerAccounts.Balance = GLFinalBalance;
                                GeneralLedgerAccounts.ModifiedAt = DateTime.Now;
                                GeneralLedgerAccounts.ModifiedBy = UserId;
                                context.SaveChanges();
                            }
                            if (AccountTransactions != null)
                            {
                                AccountTransactions.Balance = AccFinalBalance;
                                AccountTransactions.Amount = GLFinalBalance;
                                AccountTransactions.ModifiedAt = DateTime.Now;
                                obj2.ModifiedBy = UserId;
                                context.SaveChanges();
                            }
                            if (GeneralLedgerTransation != null)
                            {
                                GeneralLedgerTransation.Balance = GLFinalBalance;
                                GeneralLedgerTransation.Amount = GLFinalBalance;
                                GeneralLedgerTransation.ModifiedAt = DateTime.Now;
                                GeneralLedgerAccounts.ModifiedBy = UserId;
                                context.SaveChanges();
                            }
                        }

                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion POSPayment

        #region POS Card Activation

        protected int POSCardActivationAddEdit(BusinessObject.Module.POS.POSCardActivation Obj_, int UserId, out int Id)
        {
            try
            {
                if (Obj_.isChecked)
                {
                    Obj_.POSCardActivations.POSCardStatus = "Active";
                }
                else
                {
                    Obj_.POSCardActivations.POSCardStatus = "InActive";
                }
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var CardNumber_Status = context.POSCardActivations.Where(x => x.CardNumber == Obj_.POSCardActivations.CardNumber && x.IsActive != true).OrderByDescending(x => x.POSCardActivateID).Select(a => a.POSCardStatus).FirstOrDefault();
                    var BankAccNo_Status = context.POSCardActivations.Where(x => x.BankAccNo == Obj_.POSCardActivations.BankAccNo && x.IsActive != true).OrderByDescending(x => x.POSCardActivateID).Select(a => a.POSCardStatus).FirstOrDefault();
                    var UserCode_Status = context.POSCardActivations.Where(x => x.UserCode == Obj_.POSCardActivations.UserCode && x.IsActive != true).OrderByDescending(x => x.POSCardActivateID).Select(a => a.POSCardStatus).FirstOrDefault();

                    if (CardNumber_Status != null || BankAccNo_Status != null || UserCode_Status != null && Obj_.POSCardActivations.POSCardActivateID == 0)
                    {
                        Id = 5;
                        return Id;
                    }
                    else
                    {
                        context.SMS_Save_POSCardActivation(
                    Obj_.POSCardActivations.POSCardActivateID,
                    Obj_.POSCardActivations.POSCardActivateCode,
                    Obj_.POSCardActivations.CardNumber,
                    Obj_.POSCardActivations.UserCode,
                    Obj_.POSCardActivations.UserName,
                    Obj_.POSCardActivations.UserType,
                    Obj_.POSCardActivations.BankAccNo,
                    Obj_.POSCardActivations.POSCardStatus,
                    Obj_.POSCardActivations.POSCardEndDate,
                    Obj_.POSCardActivations.Reason,
                    Obj_.POSCardActivations.FindType,
                    Obj_.POSCardActivations.POSCardRelevantNumber,
                    Obj_.POSCardActivations.POSCardActivateNIC,
                    true,
                    DateTime.Now,
                    DateTime.Now,
                    UserId,
                    UserId,
                    OutputId);

                        if ((int)OutputId.Value != 0) { Id = 1; } else { Id = 0; }

                        return Id;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public Entity.POSCardActivation GetPOSCardActivationbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new Entity.POSCardActivation();
                    List = context.POSCardActivations.Where(x => x.POSCardActivateID == ID).FirstOrDefault();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetPOSCardActivationCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetPOSCardActivationCount().FirstOrDefault();
                    var Code = "ACTV-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        #endregion POS Card Activation

        #region Amount To Word

        public String changeToWords(String numb, bool isCurrency)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            String val = "", wholeNo = numb, points = "", andStr = "", pointStr = "";
            String endStr = (isCurrency) ? ("Only") : ("");
            try
            {
                int decimalPlace = numb.IndexOf(".");
                if (decimalPlace > 0)
                {
                    wholeNo = numb.Substring(0, decimalPlace);
                    points = numb.Substring(decimalPlace + 1);
                    if (Convert.ToInt32(points) > 0)
                    {
                        andStr = (isCurrency) ? ("and") : (".");// just to separate whole numbers from points/cents
                        endStr = (isCurrency) ? ("Cents " + endStr) : ("");
                        pointStr = translateCents(points, Culture);
                    }
                }
                if (Culture == "en-US")
                    val = String.Format("{0} {1}{2} {3}", translateWholeNumberInEng(wholeNo).Trim(), andStr, pointStr, endStr);
                else
                {
                    val = String.Format("{0} {1}{2} {3}", translateWholeNumberInUrdu(wholeNo).Trim(), andStr, pointStr, endStr);
                }
            }
            catch {; }
            return val;
        }

        private String translateWholeNumberInEng(String number)
        {
            string word = "";
            try
            {
                bool beginsZero = false;//tests for 0XX
                bool isDone = false;//test if already translated
                double dblAmt = (Convert.ToDouble(number));
                if (dblAmt > 0)
                {//test for zero or digit zero in a nuemric
                    beginsZero = number.StartsWith("0");
                    int numDigits = number.Length;
                    int pos = 0;//store digit grouping
                    String place = "";//digit grouping name:hundres,thousand,etc...
                    switch (numDigits)
                    {
                        case 1://ones' range
                            word = onesInEng(number);
                            isDone = true;
                            break;

                        case 2://tens' range
                            word = tensInEng(number);
                            isDone = true;
                            break;

                        case 3://hundreds' range
                            if (beginsZero == false)
                            {
                                pos = (numDigits % 3) + 1;
                                place = " Hundred ";
                            }
                            else
                            {
                                pos = (numDigits % 3) + 1;
                                place = "";
                            }
                            break;

                        case 4://thousands' range
                        case 5:
                        case 6:
                            pos = (numDigits % 4) + 1;
                            place = " Thousand ";
                            break;

                        case 7://millions' range
                        case 8:
                        case 9:
                            pos = (numDigits % 7) + 1;
                            place = " Million ";
                            break;

                        case 10://Billions's range
                            pos = (numDigits % 10) + 1;
                            place = " Billion ";
                            break;
                        //add extra case options for anything above Billion...
                        default:
                            isDone = true;
                            break;
                    }
                    if (!isDone)
                    {//if transalation is not done, continue...(Recursion comes in now!!)
                        word = translateWholeNumberInEng(number.Substring(0, pos)) + place + translateWholeNumberInEng(number.Substring(pos));
                        //check for trailing zeros
                        if (beginsZero) word = " and " + word.Trim();
                    }
                    //ignore digit grouping names
                    if (word.Trim().Equals(place.Trim())) word = "";
                }
            }
            catch {; }
            return word.Trim();
        }

        private String translateWholeNumberInUrdu(String number)
        {
            string word = "";
            try
            {
                bool beginsZero = false;//tests for 0XX
                bool isDone = false;//test if already translated
                double dblAmt = (Convert.ToDouble(number));
                if (dblAmt > 0)
                {//test for zero or digit zero in a nuemric
                    beginsZero = number.StartsWith("0");
                    int numDigits = number.Length;
                    int pos = 0;//store digit grouping
                    String place = "";//digit grouping name:hundres,thousand,etc...
                    switch (numDigits)
                    {
                        case 1://ones' range
                            word = onesInUrdu(number);
                            isDone = true;
                            break;

                        case 2://tens' range
                            word = tensInUrdu(number);
                            isDone = true;
                            break;

                        case 3://hundreds' range
                            if (beginsZero == false)
                            {
                                pos = (numDigits % 3) + 1;
                                place = " سو ";
                            }
                            else
                            {
                                pos = (numDigits % 3) + 1;
                                place = "";
                            }
                            break;

                        case 4://thousands' range
                        case 5:
                        case 6:
                            pos = (numDigits % 4) + 1;
                            place = " ہزار ";
                            break;

                        case 7://millions' range
                        case 8:
                        case 9:
                            pos = (numDigits % 7) + 1;
                            place = " دس لاکھ ";
                            break;

                        case 10://Billions's range
                            pos = (numDigits % 10) + 1;
                            place = " ارب ";
                            break;
                        //add extra case options for anything above Billion...
                        default:
                            isDone = true;
                            break;
                    }
                    if (!isDone)
                    {//if transalation is not done, continue...(Recursion comes in now!!)
                        word = translateWholeNumberInUrdu(number.Substring(0, pos)) + place + translateWholeNumberInUrdu(number.Substring(pos));
                        //check for trailing zeros
                        if (beginsZero) word = " اور " + word.Trim();
                    }
                    //ignore digit grouping names
                    if (word.Trim().Equals(place.Trim())) word = "";
                }
            }
            catch {; }
            return word.Trim();
        }

        private String tensInEng(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = null;
            switch (digt)
            {
                case 10:
                    name = "Ten";
                    break;

                case 11:
                    name = "Eleven";
                    break;

                case 12:
                    name = "Twelve";
                    break;

                case 13:
                    name = "Thirteen";
                    break;

                case 14:
                    name = "Fourteen";
                    break;

                case 15:
                    name = "Fifteen";
                    break;

                case 16:
                    name = "Sixteen";
                    break;

                case 17:
                    name = "Seventeen";
                    break;

                case 18:
                    name = "Eighteen";
                    break;

                case 19:
                    name = "Nineteen";
                    break;

                case 20:
                    name = "Twenty";
                    break;

                case 30:
                    name = "Thirty";
                    break;

                case 40:
                    name = "Fourty";
                    break;

                case 50:
                    name = "Fifty";
                    break;

                case 60:
                    name = "Sixty";
                    break;

                case 70:
                    name = "Seventy";
                    break;

                case 80:
                    name = "Eighty";
                    break;

                case 90:
                    name = "Ninety";
                    break;

                default:
                    if (digt > 0)
                    {
                        name = tensInEng(digit.Substring(0, 1) + "0") + " " + onesInEng(digit.Substring(1));
                    }
                    break;
            }
            //
            return name;
        }

        private String tensInUrdu(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = null;
            switch (digt)
            {
                case 10:
                    name = "دس";
                    break;

                case 11:
                    name = "گیارہ";
                    break;

                case 12:
                    name = "بارہ";
                    break;

                case 13:
                    name = "تیرہ";
                    break;

                case 14:
                    name = "چودہ";
                    break;

                case 15:
                    name = "پندرہ";
                    break;

                case 16:
                    name = "سولہ";
                    break;

                case 17:
                    name = "سترہ";
                    break;

                case 18:
                    name = "اٹھارہ";
                    break;

                case 19:
                    name = "انیس";
                    break;

                case 20:
                    name = "بیس";
                    break;

                case 21:
                    name = "اکیس";
                    break;

                case 22:
                    name = "بائیس";
                    break;

                case 23:
                    name = "تائیس";
                    break;

                case 24:
                    name = "چوبیس";
                    break;

                case 25:
                    name = "پچیس";
                    break;

                case 26:
                    name = "چھببیس";
                    break;

                case 27:
                    name = "ستائیس";
                    break;

                case 28:
                    name = "اٹھائیس";
                    break;

                case 29:
                    name = "انتیس";
                    break;

                case 30:
                    name = "تیس";
                    break;

                case 31:
                    name = "اکتیس";
                    break;

                case 32:
                    name = "بتیس";
                    break;

                case 33:
                    name = "تینتیس";
                    break;

                case 34:
                    name = "چونتیس";
                    break;

                case 35:
                    name = "پینتیس";
                    break;

                case 36:
                    name = "چھتیس";
                    break;

                case 37:
                    name = "سینتیس";
                    break;

                case 38:
                    name = "اٹھتیس";
                    break;

                case 39:
                    name = "انتالیس";
                    break;

                case 40:
                    name = "چالیس";
                    break;

                case 41:
                    name = "اکتالیس";
                    break;

                case 42:
                    name = "بیالیس";
                    break;

                case 43:
                    name = "تینتالیس";
                    break;

                case 44:
                    name = "چوالیس";
                    break;

                case 45:
                    name = "پینتالس";
                    break;

                case 46:
                    name = "چھیالیس";
                    break;

                case 47:
                    name = "سینتالیس";
                    break;

                case 48:
                    name = "اڑتالیس";
                    break;

                case 49:
                    name = "انچاس";
                    break;

                case 50:
                    name = "پچاس";
                    break;

                case 51:
                    name = "اکیاون";
                    break;

                case 52:
                    name = "باون";
                    break;

                case 53:
                    name = "تریپن";
                    break;

                case 54:
                    name = "چون";
                    break;

                case 55:
                    name = "پچپن";
                    break;

                case 56:
                    name = "چھپن";
                    break;

                case 57:
                    name = "ستاون";
                    break;

                case 58:
                    name = "اٹھاون";
                    break;

                case 59:
                    name = "انسٹھ";
                    break;

                case 60:
                    name = "ساٹھ";
                    break;

                case 61:
                    name = "اکسٹھ";
                    break;

                case 62:
                    name = "باسٹھ";
                    break;

                case 63:
                    name = "تریسٹھ";
                    break;

                case 64:
                    name = "چوسٹھ";
                    break;

                case 65:
                    name = "پینسٹھ";
                    break;

                case 66:
                    name = "چھیاسٹھ";
                    break;

                case 67:
                    name = "سڑساٹھ";
                    break;

                case 68:
                    name = "اڑسٹھ";
                    break;

                case 69:
                    name = "انہتر";
                    break;

                case 70:
                    name = "ستر";
                    break;

                case 71:
                    name = "اکھتر";
                    break;

                case 72:
                    name = "بھتر";
                    break;

                case 73:
                    name = "تہتر";
                    break;

                case 74:
                    name = "چوہتر";
                    break;

                case 75:
                    name = "پچھتر";
                    break;

                case 76:
                    name = "چھہتر";
                    break;

                case 77:
                    name = "ستتر";
                    break;

                case 78:
                    name = "اٹھہتر";
                    break;

                case 79:
                    name = "اناسی";
                    break;

                case 80:
                    name = "اسی";
                    break;

                case 81:
                    name = "اکیاسی";
                    break;

                case 82:
                    name = "بیاسی";
                    break;

                case 83:
                    name = "تراسی";
                    break;

                case 84:
                    name = "چوراسی";
                    break;

                case 85:
                    name = "پچھاسي";
                    break;

                case 86:
                    name = "چھیاسی";
                    break;

                case 87:
                    name = "ستاسی";
                    break;

                case 88:
                    name = "اٹھاسی";
                    break;

                case 89:
                    name = "نواسی";
                    break;

                case 90:
                    name = "نوے";
                    break;

                case 91:
                    name = "اکانوے";
                    break;

                case 92:
                    name = "بانوے";
                    break;

                case 93:
                    name = "ترانوے";
                    break;

                case 94:
                    name = "چورانوے";
                    break;

                case 95:
                    name = "پچانوے";
                    break;

                case 96:
                    name = "چھیانوے";
                    break;

                case 97:
                    name = "ستانوے";
                    break;

                case 98:
                    name = "اٹھانوے";
                    break;

                case 99:
                    name = "ننانوے";
                    break;

                default:
                    if (digt > 0)
                    {
                        name = tensInUrdu(digit.Substring(0, 1) + "0") + " " + onesInUrdu(digit.Substring(1));
                    }
                    break;
            }//
            return name;
        }

        private String onesInEng(String digit)
        {//
            int digt = Convert.ToInt32(digit);
            String name = "";
            switch (digt)
            {
                case 1:
                    name = "One";
                    break;

                case 2:
                    name = "Two";
                    break;

                case 3:
                    name = "Three";
                    break;

                case 4:
                    name = "Four";
                    break;

                case 5:
                    name = "Five";
                    break;

                case 6:
                    name = "Six";
                    break;

                case 7:
                    name = "Seven";
                    break;

                case 8:
                    name = "Eight";
                    break;

                case 9:
                    name = "Nine";
                    break;
            }
            return name;
        }

        private String onesInUrdu(String digit)
        {//
            int digt = Convert.ToInt32(digit);
            String name = "";
            switch (digt)
            {
                case 1:
                    name = "ایک";
                    break;

                case 2:
                    name = "دو";
                    break;

                case 3:
                    name = "تین";
                    break;

                case 4:
                    name = "چار";
                    break;

                case 5:
                    name = "پانچ";
                    break;

                case 6:
                    name = "چھ";
                    break;

                case 7:
                    name = "سات";
                    break;

                case 8:
                    name = "آٹھ";
                    break;

                case 9:
                    name = "نو";
                    break;
            }
            return name;
        }

        private String translateCents(String cents, String Culture)
        {
            String cts = "", digit = "", engOne = "";
            for (int i = 0; i < cents.Length; i++)
            {
                digit = cents[i].ToString();
                if (digit.Equals("0"))
                    if (Culture == "en-US")
                    {
                        engOne = "Zero";
                    }
                    else
                    {
                        engOne = "صفر";
                    }
                else
                {
                    if (Culture == "en-US")
                    {
                        engOne = onesInEng(digit);
                    }
                    else
                    {
                        engOne = onesInUrdu(digit);
                    }
                }
                cts += " " + engOne;
            }
            return cts;
        }

        #endregion Amount To Word
    }
}
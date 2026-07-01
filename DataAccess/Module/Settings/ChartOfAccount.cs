using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
    public class ChartOfAccount : Base
    {
        #region Chart Of Account
        protected int UpdateChartOfAccount(Entity.ChartOfAccountMaster ChartOfAccountMaster_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ChartOfAccountMaster_.ChartOfAccountID == 0)
                    {

                        ChartOfAccountMaster_.CreatedDate = DateTime.Now;
                        ChartOfAccountMaster_.CreatedBy = UserId;
                        ChartOfAccountMaster_.IsDeleted = false;
                        context.ChartOfAccountMasters.Add(ChartOfAccountMaster_);
                        context.SaveChanges();
                        id = ChartOfAccountMaster_.ChartOfAccountID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.ChartOfAccountMasters.Where(x => x.ChartOfAccountID == ChartOfAccountMaster_.ChartOfAccountID).FirstOrDefault();
                        obj.ChartOfAccountCode = ChartOfAccountMaster_.ChartOfAccountCode;
                        obj.ChartOfAccountName = ChartOfAccountMaster_.ChartOfAccountName;
                        obj.ChartOfAccountGroup = ChartOfAccountMaster_.ChartOfAccountGroup;
                        obj.ChartOfAccountLevel = ChartOfAccountMaster_.ChartOfAccountLevel;
                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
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

        protected bool DeleteChartOfAccount(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.ChartOfAccountMasters.Where(x => x.ChartOfAccountID == Id).FirstOrDefault();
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
        public new List<Entity.GetAllChartOFAccount_Result> GetAllChartOFAccount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllChartOFAccount_Result>();
                    List = context.GetAllChartOFAccount().ToList();

                    return List.ToList();
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.ChartOfAccountMaster GetChartOfAccountId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.ChartOfAccountMasters.Where(x => x.ChartOfAccountID == id).FirstOrDefault();

                    return List;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public string GetChartOfAccountCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetChartOfAccountCount().FirstOrDefault();
                    var Code = "ChACC-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }
        #endregion

        #region Account Type
        protected int UpdateAccountType(Entity.AccountTypeMaster AccountTypeMaster_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (AccountTypeMaster_.AccountTypeID == 0)
                    {

                        AccountTypeMaster_.CreatedDate = DateTime.Now;
                        AccountTypeMaster_.CreatedBy = UserId;
                        AccountTypeMaster_.IsDeleted = false;
                        context.AccountTypeMasters.Add(AccountTypeMaster_);
                        context.SaveChanges();
                        id = AccountTypeMaster_.AccountTypeID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.AccountTypeMasters.Where(x => x.AccountTypeID == AccountTypeMaster_.AccountTypeID).FirstOrDefault();
                        obj.AccountTypeCode = AccountTypeMaster_.AccountTypeCode;
                        obj.AccountTypeDescription = AccountTypeMaster_.AccountTypeDescription;                        
                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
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

        protected bool DeleteAccountType(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.AccountTypeMasters.Where(x => x.AccountTypeID == Id).FirstOrDefault();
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
        public new List<Entity.SMS_GetAllAccountType_Result> GetAllAccountType()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllAccountType_Result>();
                    List = context.SMS_GetAllAccountType().ToList();

                    return List.ToList();
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.AccountTypeMaster GetAccountTypeId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.AccountTypeMasters.Where(x => x.AccountTypeID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public string GetAccountTypeCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetAccountTypeCount().FirstOrDefault();
                    var Code = "ACCT-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }
        #endregion

        #region Account Group
        protected int UpdateAccountGroup(Entity.AccountGroupMaster AccountGroupMaster_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (AccountGroupMaster_.AccountGroupID == 0)
                    {

                        AccountGroupMaster_.CreatedDate = DateTime.Now;
                        AccountGroupMaster_.CreatedBy = UserId;
                        AccountGroupMaster_.IsDeleted = false;
                        context.AccountGroupMasters.Add(AccountGroupMaster_);
                        context.SaveChanges();
                        id = AccountGroupMaster_.AccountGroupID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.AccountGroupMasters.Where(x => x.AccountGroupID == AccountGroupMaster_.AccountGroupID).FirstOrDefault();
                        obj.AccountTypeCode = AccountGroupMaster_.AccountTypeCode;
                        obj.AccountGroupCode = AccountGroupMaster_.AccountGroupCode;
                        obj.AccountGroupDescription = AccountGroupMaster_.AccountGroupDescription;
                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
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

        protected bool DeleteAccountGroup(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.AccountGroupMasters.Where(x => x.AccountGroupID == Id).FirstOrDefault();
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
        public new List<Entity.SMS_GetAllAccountGroup_Result> GetAllAccountGroup()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllAccountGroup_Result>();
                    List = context.SMS_GetAllAccountGroup().ToList();

                    return List.ToList();
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.AccountGroupMaster GetAccountGroupId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.AccountGroupMasters.Where(x => x.AccountGroupID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public string GetAccountGroupCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetAccountGroupCount().FirstOrDefault();
                    var Code = "ACCG-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }
        #endregion

        #region Account Sub Group
        protected int UpdateAccountSubGroup(Entity.AccountSubGroupMaster AccountSubGroupMaster_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (AccountSubGroupMaster_.AccountSubGroupID == 0)
                    {

                        AccountSubGroupMaster_.CreatedDate = DateTime.Now;
                        AccountSubGroupMaster_.CreatedBy = UserId;
                        AccountSubGroupMaster_.IsDeleted = false;
                        context.AccountSubGroupMasters.Add(AccountSubGroupMaster_);
                        context.SaveChanges();
                        id = AccountSubGroupMaster_.AccountSubGroupID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.AccountSubGroupMasters.Where(x => x.AccountSubGroupID == AccountSubGroupMaster_.AccountSubGroupID).FirstOrDefault();
                        obj.AccountTypeCode = AccountSubGroupMaster_.AccountTypeCode;
                        obj.AccountGroupCode = AccountSubGroupMaster_.AccountGroupCode;
                        obj.AccountSubGroupCode = AccountSubGroupMaster_.AccountSubGroupCode;
                        obj.AccountSubGroupDescription = AccountSubGroupMaster_.AccountSubGroupDescription;
                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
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

        protected bool DeleteAccountSubGroup(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.AccountSubGroupMasters.Where(x => x.AccountSubGroupID == Id).FirstOrDefault();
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
        public new List<Entity.SMS_GetAllAccountSubGroup_Result> GetAllAccountSubGroup()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllAccountSubGroup_Result>();
                    List = context.SMS_GetAllAccountSubGroup().ToList();

                    return List.ToList();
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.AccountSubGroupMaster GetAccountSubGroupId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.AccountSubGroupMasters.Where(x => x.AccountSubGroupID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public string GetAccountSubGroupCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetAccountSubGroupCount().FirstOrDefault();
                    var Code = "ACCSG-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }
        #endregion

        #region Individual Account
        protected int UpdateIndividualAccount(Entity.IndividualAccountMaster IndividualAccountMaster_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (IndividualAccountMaster_.IndividualAccountID == 0)
                    {

                        IndividualAccountMaster_.CreatedDate = DateTime.Now;
                        IndividualAccountMaster_.CreatedBy = UserId;
                        IndividualAccountMaster_.IsDeleted = false;
                        context.IndividualAccountMasters.Add(IndividualAccountMaster_);
                        context.SaveChanges();
                        id = IndividualAccountMaster_.IndividualAccountID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.IndividualAccountMasters.Where(x => x.IndividualAccountID == IndividualAccountMaster_.IndividualAccountID).FirstOrDefault();
                        obj.AccountTypeCode = IndividualAccountMaster_.AccountTypeCode;
                        obj.AccountGroupCode = IndividualAccountMaster_.AccountGroupCode;
                        obj.AccountSubGroupCode = IndividualAccountMaster_.AccountSubGroupCode;
                        obj.IndividualAccountCode = IndividualAccountMaster_.IndividualAccountCode;
                        obj.IndividualAccountDescription = IndividualAccountMaster_.IndividualAccountDescription;
                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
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

        protected bool DeleteIndividualAccount(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.IndividualAccountMasters.Where(x => x.IndividualAccountID == Id).FirstOrDefault();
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
        public new List<Entity.SMS_GetAllIndividualAccount_Result> GetAllIndividualAccount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllIndividualAccount_Result>();
                    List = context.SMS_GetAllIndividualAccount().ToList();

                    return List.ToList();
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.IndividualAccountMaster GetIndividualAccountId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.IndividualAccountMasters.Where(x => x.IndividualAccountID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public string GetIndividualAccountCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetIndividualAccountCount().FirstOrDefault();
                    var Code = "IACC-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }
        #endregion

    }
}

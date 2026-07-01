using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
    public sealed class ChartOfAccount : DataAccess.Module.Settings.ChartOfAccount
    {
        #region Chart Of Account

        public new int UpdateChartOfAccount(Entity.ChartOfAccountMaster ChartOfAccountMaster_, int UserId, out int id)
        {
            try
            {
                return base.UpdateChartOfAccount(ChartOfAccountMaster_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteChartOfAccount(int Id)
        {
            try
            {
                return base.DeleteChartOfAccount(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllChartOFAccount_Result> GetAllChartOFAccount()
        {
            try
            {
                return base.GetAllChartOFAccount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.ChartOfAccountMaster GetChartOfAccountId(int? id)
        {
            try
            {
                return base.GetChartOfAccountId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetChartOfAccountCount()
        {
            try
            {
                return base.GetChartOfAccountCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public byte[] ChartAccImportTemplateDownload(string Culture)
        {
            try
            {
                string TemplateFile = "";
                if (Culture == "en-US")
                {
                    TemplateFile = "Templates\\SampleChartOfAccountTemplate.xlsx";
                }
                else
                {
                    TemplateFile = "Templates\\SampleChartOfAccountTemplate.xlsx";
                }
                Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile, "bin");
                Aspose.Cells.Worksheet sheet = wb.Worksheets[0];
                //sheet = FillSheet(CurrentUser, Search, sheet, plist, type_, Filter, IsArchived);
                //sheet.AutoFitColumns();
                sheet.Name = "Import Template";
                return wb.SaveToStream().ToArray();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Account Type

        public new int UpdateAccountType(Entity.AccountTypeMaster AccountTypeMaster_, int UserId, out int id)
        {
            try
            {
                return base.UpdateAccountType(AccountTypeMaster_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteAccountType(int Id)
        {
            try
            {
                return base.DeleteAccountType(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.SMS_GetAllAccountType_Result> GetAllAccountType()
        {
            try
            {
                return base.GetAllAccountType();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.AccountTypeMaster GetAccountTypeId(int? id)
        {
            try
            {
                return base.GetAccountTypeId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetAccountTypeCount()
        {
            try
            {
                return base.GetAccountTypeCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Account Group

        public new int UpdateAccountGroup(Entity.AccountGroupMaster AccountGroupMaster_, int UserId, out int id)
        {
            try
            {
                return base.UpdateAccountGroup(AccountGroupMaster_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteAccountGroup(int Id)
        {
            try
            {
                return base.DeleteAccountGroup(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.SMS_GetAllAccountGroup_Result> GetAllAccountGroup()
        {
            try
            {
                return base.GetAllAccountGroup();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.AccountGroupMaster GetAccountGroupId(int? id)
        {
            try
            {
                return base.GetAccountGroupId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetAccountGroupCount()
        {
            try
            {
                return base.GetAccountGroupCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Account Sub Group

        public new int UpdateAccountSubGroup(Entity.AccountSubGroupMaster AccountSubGroupMaster_, int UserId, out int id)
        {
            try
            {
                return base.UpdateAccountSubGroup(AccountSubGroupMaster_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteAccountSubGroup(int Id)
        {
            try
            {
                return base.DeleteAccountSubGroup(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.SMS_GetAllAccountSubGroup_Result> GetAllAccountSubGroup()
        {
            try
            {
                return base.GetAllAccountSubGroup();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.AccountSubGroupMaster GetAccountSubGroupId(int? id)
        {
            try
            {
                return base.GetAccountSubGroupId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetAccountSubGroupCount()
        {
            try
            {
                return base.GetAccountSubGroupCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Individual Account

        public new int UpdateIndividualAccount(Entity.IndividualAccountMaster AccountSubGroupMaster_, int UserId, out int id)
        {
            try
            {
                return base.UpdateIndividualAccount(AccountSubGroupMaster_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteIndividualAccount(int Id)
        {
            try
            {
                return base.DeleteIndividualAccount(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllIndividualAccount_Result> GetAllIndividualAccount()
        {
            try
            {
                return base.GetAllIndividualAccount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.IndividualAccountMaster GetIndividualAccountId(int? id)
        {
            try
            {
                return base.GetIndividualAccountId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetIndividualAccountCount()
        {
            try
            {
                return base.GetIndividualAccountCount();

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

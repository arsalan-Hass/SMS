using BusinessObject.Module.Account;
using Entity;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace BusinessLogic.Module.Account
{
    public sealed class Account : DataAccess.Module.Account.Account
    {
        #region Account

        public int AddUpdateAccount(BusinessObject.Module.Account.Account Account_, int UserId, out int Id)
        {
            try
            {
                return base.AddUpdateAccount(Account_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteAccount(int Id)
        {
            try
            {
                return base.DeleteAccount(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllAccount_Result> GetAllAccounts()
        {
            try
            {
                return base.GetAllAccounts();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.AccountType> GetAccountType()
        {
            return base.GetAccountType();
        }

        public new List<Entity.Currency> GetCurrency()
        {
            return base.GetCurrency();
        }

        public new List<Entity.Department> GetDepartment()
        {
            return base.GetDepartment();
        }

        public new string GetAccountCount()
        {
            try
            {
                return base.GetAccountCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetAccountNumberCount()
        {
            try
            {
                return base.GetAccountNumberCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new BusinessObject.Module.Account.Account GetAccountbyID(int? id)
        {
            try
            {
                var dt = base.GetAccountbyID(id);               
                dt.BankSpecimenSignatures = new List<BankSpecimenSignatureViewModel>();
                dt.BankSpecimenSignatures = dt.BankSpecimenSignature.AsEnumerable().Select(x=> new BankSpecimenSignatureViewModel
                { 
                    SpecimenSignatureID = x.SpecimenSignatureID,
                    AccountID = x.AccountID,
                    AccountTitle = x.AccountTitle,
                    SpecimenSignaturePath = x.SpecimenSignaturePath,
                    ImageBytes = ConvertToImageBytes(x.SpecimenSignaturePath)
                }).ToList();

                return dt;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.OrderReceipt SpecimenSignaturePrintbyAccount(int AccountID, string Culture, string DomainName)
        {
            try
            {
                string path_ = "";
                string ReportNo = " RPTAS03 ";

                var htmlDocument = new HtmlDocument();
                var data = SpecimenSignaturePrintbyAccount(AccountID);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                //  path_ = FolderPath + "OrderPrintTemplete/ReportAccountStatementPrint.html";

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportSpecimenSignature_Eng.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportSpecimenSignature_Urdu.html";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                //  var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                DateTime dateshort = Convert.ToDateTime(data.SpecimenSignatureDate.ToString());

                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("M/dd/yyyy"));
                myString = myString.Replace("{ReportNo}", ReportNo);

                myString = myString.Replace("{AccountNumber}", data.AccountNumber);
                myString = myString.Replace("{AccountTitle}", data.AccountTitle);
                myString = myString.Replace("{CustomerNo}", data.CustomerNo);
                myString = myString.Replace("{SpecimenSignatureDate}", dateshort.ToShortDateString());
                myString = myString.Replace("{ToBeOperated}", data.ToBeOperated);
                myString = myString.Replace("{SpecimenSignatureStamp1}", data.SpecimenSignatureStamp1);
                myString = myString.Replace("{SpecimenSignatureStamp2}", data.SpecimenSignatureStamp2);
                myString = myString.Replace("{SpecimenSignatureStamp3}", data.SpecimenSignatureStamp3);
                myString = myString.Replace("{SpecimenSignatureStamp4}", data.SpecimenSignatureStamp4);
                //myString = myString.Replace("{SignatureApprovedBy}", data.SignatureApprovedBy);
                myString = myString.Replace("{FilePath}", DomainName);
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();
                //Gererate PDF
                string PathFolder = "AccountPrint";
                objPdf.HtmlToPDFSpecimenSignatureReport("RPTAS03", myString, PathFolder);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTAS03";
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool AccountClosing(string AccountNumber, string Reason)
        {
            return base.AccountClosing(AccountNumber, Reason);
        }

        public new bool AccountActivation(string AccountNumber, string Reason, string AccountStatus)
        {
            return base.AccountActivation(AccountNumber, Reason, AccountStatus);
        }

        public string ConvertToImageBytes(string imgPath)
        {
             string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages\\" + imgPath.Replace("/Files/", "");
            if (System.IO.File.Exists(path))
            {
                byte[] imageByteData = System.IO.File.ReadAllBytes(path);
                string imageBase64Data = Convert.ToBase64String(imageByteData);
                string imageDataURL = string.Format("data:image/png;base64,{0}", imageBase64Data);
                return imageDataURL;
            }
            return "";
        }


        #endregion Account

        #region CashDeposit

        public int AddEditCashDeposit(BusinessObject.Module.Account.CashDeposit Obj_, int UserId, out int Id)
        {
            try
            {
                return base.AddEditCashDeposit(Obj_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteCashDeposit(int Id, int CurrentUser)
        {
            try
            {
                return base.DeleteCashDeposit(Id, CurrentUser);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllCashDeposit_Result> GetAllCashDeposit()
        {
            try
            {
                return base.GetAllCashDeposit();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetCashDepositCount()
        {
            try
            {
                return base.GetCashDepositCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new BusinessObject.Module.Account.CashDeposit GetCashDepositbyID(int? id)
        {
            try
            {
                return base.GetCashDepositbyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool UpdateCashDepositAmount(int CDDetailID, int CDMasterID, string CashDepositAccount, string CashDepositCode, string CashDepositType, string CDAmount, int UserId)
        {
            try
            {
                return base.UpdateCashDepositAmount(CDDetailID, CDMasterID, CashDepositAccount, CashDepositCode, CashDepositType, CDAmount, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion CashDeposit

        #region CashWithdrawal

        public int CashWithdrawalAddEdit(BusinessObject.Module.Account.CashWithdrawal Obj_, int UserId, out int Id)
        {
            try
            {
                return base.CashWithdrawalAddEdit(Obj_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteCashWithdrawal(int Id, int CurrentUser)
        {
            try
            {
                return base.DeleteCashWithdrawal(Id, CurrentUser);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllCashWithDrawal_Result> GetAllCashWithdrawal()
        {
            try
            {
                return base.GetAllCashWithdrawal();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetCashWithdrawalCount()
        {
            try
            {
                return base.GetCashWithdrawalCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new BusinessObject.Module.Account.CashWithdrawal GetCashWithdrawalbyID(int? id)
        {
            try
            {
                return base.GetCashWithdrawalbyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool UpdateCashWithdrawalAmount(int CWDDetailID, int CWDMasterID, string CashWithDrawlAccount, string CashWithDrawlCode, string CashWithDrawlType, string CWDAmount, int UserId)
        {
            try
            {
                return base.UpdateCashWithdrawalAmount(CWDDetailID, CWDMasterID, CashWithDrawlAccount, CashWithDrawlCode, CashWithDrawlType, CWDAmount, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


        #endregion CashWithdrawal

        #region CashTransfer

        public int CashTransferAddEdit(BusinessObject.Module.Account.CashTransfer Obj_, int UserId, out int Id)
        {
            try
            {
                return base.CashTransferAddEdit(Obj_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteCashTransfer(int Id, int CurrentUser)
        {
            try
            {
                return base.DeleteCashTransfer(Id, CurrentUser);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllCashTransfer_Result> GetAllCashTransfer()
        {
            try
            {
                return base.GetAllCashTransfer();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetCashTransferCount()
        {
            try
            {
                return base.GetCashTransferCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new BusinessObject.Module.Account.CashTransfer GetCashTransferbyID(int? id)
        {
            try
            {
                return base.GetCashTransferbyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion CashTransfer

        #region FeeCollection

        public int FeeCollectionAddEdit(BusinessObject.Module.Account.FeeCollection Obj_, int UserId,string FeeCollectCode, out int Id)
        {
            FeeCollectCode = "";
            try
            {
                return base.FeeCollectionAddEdit(Obj_, UserId, FeeCollectCode, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new int FeeMasterCollectionUpdateDetail(Entity.FeeMasterCollection objFeeMasterCollection_, int UserId, out int id)
        {
            try
            {
                return base.FeeMasterCollectionUpdateDetail(objFeeMasterCollection_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new int FeeDiscountMasterUpdateDetail(Entity.FeeDiscountMaster objFeeDiscountMaster_, int UserId, out int id)
        {
            try
            {
                return base.FeeDiscountMasterUpdateDetail(objFeeDiscountMaster_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteFeeCollection(int Id, int CurrentUser)
        {
            try
            {
                return base.DeleteFeeCollection(Id, CurrentUser);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllFeeCollect_Result> GetAllFeeCollection()
        {
            try
            {
                return base.GetAllFeeCollection();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllFeeMasterCollectionDetails_Result> GetAllFeeMasterCollectionDetail()
        {
            try
            {
                return base.GetAllFeeMasterCollectionDetail();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllFeeDiscountMasterDetails_Result> GetAllFeeDiscountMasterDetail()
        {
            try
            {
                return base.GetAllFeeDiscountMasterDetail();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetFeeCollectionCount()
        {
            try
            {
                return base.GetFeeCollectionCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetFeeMasterCollectionCount()
        {
            try
            {
                return base.GetFeeMasterCollectionCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetFeeDiscountCount()
        {
            try
            {
                return base.GetFeeDiscountCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new BusinessObject.Module.Account.FeeCollection GetFeeCollectionbyID(int? id)
        {
            try
            {
                return base.GetFeeCollectionbyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.FeeMasterCollection GetFeeMasterCollectionDetailbyId(int? id)
        {
            try
            {
                return base.GetFeeMasterCollectionDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.FeeDiscountMaster GetFeeDiscountMastersDetailbyId(int? id)
        {
            try
            {
                return base.GetFeeDiscountMastersDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteFeeDiscountMasters(int Id)
        {
            try
            {
                return base.DeleteFeeDiscountMasters(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteFeeMasterCollection(int Id)
        {
            try
            {
                return base.DeleteFeeMasterCollection(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion FeeCollection

        #region SpecimenSignature

        public int SpecimenSignature(BusinessObject.Module.Account.SpecimenSignature Obj_, int UserId, out int Id)
        {
            try
            {
                return base.SpecimenSignature(Obj_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteSpecimenSignature(int Id)
        {
            try
            {
                return base.DeleteSpecimenSignature(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt ReportAccountSpecimenSignaturePrint(int SpecimenSignatureID, string Culture, string DomainName)
        {
            try
            {
                string path_ = "";
                string ReportNo = " RPTAS03 ";

                var htmlDocument = new HtmlDocument();
                var data = GetFetchBySpecimenSignature(SpecimenSignatureID);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                //  path_ = FolderPath + "OrderPrintTemplete/ReportAccountStatementPrint.html";

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportSpecimenSignature_Eng.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportSpecimenSignature_Urdu.html";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                //  var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                DateTime dateshort = Convert.ToDateTime(data.SpecimenSignatureDate.ToString());

                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("M/dd/yyyy"));
                myString = myString.Replace("{ReportNo}", ReportNo);

                myString = myString.Replace("{AccountNumber}", data.AccountNumber);
                myString = myString.Replace("{AccountTitle}", data.AccountTitle);
                myString = myString.Replace("{CustomerNo}", data.CustomerNo);
                myString = myString.Replace("{SpecimenSignatureDate}", dateshort.ToShortDateString());
                myString = myString.Replace("{ToBeOperated}", data.ToBeOperated);
                myString = myString.Replace("{SpecimenSignatureStamp1}", data.SpecimenSignatureStamp1);
                myString = myString.Replace("{SpecimenSignatureStamp2}", data.SpecimenSignatureStamp2);
                myString = myString.Replace("{SpecimenSignatureStamp3}", data.SpecimenSignatureStamp3);
                myString = myString.Replace("{SpecimenSignatureStamp4}", data.SpecimenSignatureStamp4);
                myString = myString.Replace("{SignatureApprovedBy}", data.SignatureApprovedBy);
                myString = myString.Replace("{FilePath}", DomainName);
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();
                //Gererate PDF
                string PathFolder = "AccountPrint";
                objPdf.HtmlToPDFSpecimenSignatureReport("RPTAS03", myString, PathFolder);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTAS03";
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.BankSpecimenSignature GetFetchBySpecimenSignature(int SpecimenSignatureID)
        {
            return base.GetFetchBySpecimenSignature(SpecimenSignatureID);
        }

        public new List<Entity.SMS_GetALLSpecimenSignatureList_Result> GetALLSpecimenSignatureList()
        {
            try
            {
                return base.GetALLSpecimenSignatureList();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion SpecimenSignature

        #region Search

        public new BusinessObject.Module.Account.Account GetFetchByAccount(string AccountNumber, int CurrencyID, string CashDepositType)
        {
            return base.GetFetchByAccount(AccountNumber, CurrencyID, CashDepositType);
        }

        public new BusinessObject.Module.Account.Account GetFetchByAccountByJVs(string AccountNumber, int CurrencyID, string CashDepositType)
        {
            return base.GetFetchByAccountByJV(AccountNumber, CurrencyID, CashDepositType);
        }

        public new BusinessObject.Module.Account.ChequeBook FetchChequeNumber(string ChequeNumber, string type)
        {
            return base.FetchChequeNumber(ChequeNumber, type);
        }

        public new Entity.Financial GetFetchByCodeNo(string FormType, string CodeNo)
        {
            return base.GetFetchByCodeNo(FormType, CodeNo);
        }

        public new int FetchByCHEQUE(string AccountNumber, string Number)
        {
            return base.FetchByCHEQUE(AccountNumber, Number);
        }

        public new BusinessObject.Module.Account.FeeCollection FetchByPOS(string Number)
        {
            return base.FetchByPOS(Number);
        }

        public new Entity.Student GetFetchByStudentCode(string Number)
        {
            return base.GetFetchByStudentCode(Number);
        }

        public new Entity.FeeCollection GetFetchData(string Number, string Type)
        {
            return base.GetFetchData(Number, Type);
        }

        public new BusinessObject.Module.Account.Account GetFetchData2(string Number, string Type)
        {
            return base.GetFetchData2(Number, Type);
        }

        public new List<BusinessObject.Module.Account.Account> GetJamiaListbyDepart(int id)
        {
            try
            {
                return base.GetJamiaListbyDepart(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetALLAccountTransactionLogs_Result> GetAllAccountLog()
        {
            try
            {
                return base.GetAllAccountLog();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.Account GetFetchByPhone(string Phone, string AcctType)
        {
            return base.GetFetchByPhone(Phone, AcctType);
        }

        public new Entity.Account GetFetchByNic(string Nic, string AcctType)
        {
            return base.GetFetchByNic(Nic, AcctType);
        }

        public new Entity.BankSpecimenSignature GetSignaturesByAccount(string Number)
        {
            return base.GetSignaturesByAccount(Number);
        }

        #endregion Search

        #region Reports

        public string ReportAccountStatementFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1=1 AND Result.Description != 'JamiaBank'";

                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND  cast(Result.TranDate as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date)";
                }
                if (objSearch.AccountNumber != "0" && objSearch.AccountNumber != null)
                {
                    SearchClause += " AND Result.AccountNumber ='" + objSearch.AccountNumber + "'";
                }
                SearchClause += "  order by Result.TranDate ASC, Result.AccountCode ASC";
                //SearchClause += "  order by Result.RequestNumber desc";
                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public BusinessObject.OrderReceipt ReportAccountStatementPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                string header_1 = "";
                int ItemCount1 = 0;
                string path_ = "";
                string path_Header = "";
                string header_ = "";
                string footer_ = "";
                string IssueDate = "";
                string StartDate = "";
                string EndDate = "";
                decimal runningBalance = 0;
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();

                var List = base.SMS_ReportAccountStatement(type, SearchClause).ToList();
                var myString = "";
                var lastRow = List.OrderByDescending(o => Convert.ToInt32(o.Outref)).FirstOrDefault().Balance;

                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                //  path_ = FolderPath + "OrderPrintTemplete/ReportAccountStatementPrint.html";

                if (Culture == "en-US")
                    path_ = FolderPath + "AccountPrintTemplete/ReportAccountStatementPrint.html";
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportAccountStatementPrint_Urdu.html";
                    path_Header = FolderPath + "AccountPrintTemplete/ReportAccountStatementHeaderPrint_Urdu.html";
                    textAlign = "text-align:right;";
                    System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    header_ = header.ReadToEnd();
                }

                DateTime DateStart = Convert.ToDateTime(objSearch.DateStart);
                DateTime DateEnd = Convert.ToDateTime(objSearch.DateEnd);
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("dd/MM/yyyy"));
                myString = myString.Replace("{Startdate}", DateStart.ToString());

                myString = myString.Replace("{Enddate}", DateEnd.ToString());
                myString = myString.Replace(" {Statement}", objSearch.TypeStatement.ToString());
                myString = myString.Replace("{AccountNumber}", objSearch.AccountNumber.ToString());
                myString = myString.Replace("{AccountTitle}", objSearch.AccountTitle.ToString());
                IssueDate = DateTime.Now.ToString("dd/MM/yyyy");
                StartDate = DateStart.ToString("dd/MM/yyyy");
                EndDate = DateEnd.ToString("dd/MM/yyyy");
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List.ToList())
                    {
                        runningBalance += entry.Withdrawals - entry.Deposits;

                        var FinalBalance = runningBalance < 0
                            ? "(" + Math.Abs(runningBalance).ToString("0.00") + ")"
                            : runningBalance.ToString("0.00");
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.TranDate.Value.ToString("dd/MM/yyyy") + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.AccountCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.DescriptionRefrence + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.Withdrawals + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.Deposits + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + FinalBalance + "</td> ";
                        //innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.Balance.ToString("0.00") + "</td> ";

                        innerHtml += "</tr>";

                        if (count == 10)
                        {
                            innerHtml += "<tr style='page-break-inside: avoid'>";
                            innerHtml += "</tr>";
                            ItemCount1 = 0;
                        }
                        counter++;
                        ItemCount1++;
                        count = ItemCount1;
                    }
                    var finalLastRowBalance = runningBalance < 0 ? "(" + runningBalance.ToString("0.00").Replace("-", "") + ")" : runningBalance.ToString("0.00");
                    myString = myString.Replace("{Balance}", finalLastRowBalance.ToString());
                    //myString = myString.Replace("{Balance}", lastRow.ToString());
                    myString = myString.Replace("{ReportNo}", "RPTAS01");
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = " RPTAS01 ";
                objPdf.HtmlToPDFAccountStatementReport("RPTAS01", myString, PathFolder, ReportNo, IssueDate, StartDate, EndDate, header_, footer_, header_1, objSearch);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTAS01";
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public string ReportAccountTransationFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1=1";

                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND  cast(Result.TranDate as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date)";
                }
                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public BusinessObject.OrderReceipt ReportAccountTransationPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                long CreditTotal = 0;
                long DebitTotal = 0;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string header_1 = "";
                string path_Header = "";
                string header_ = "";
                string footer_ = "";
                var textAlign = "text-align:left;";
                string IssueDate = "";
                string StartDate = "";
                string EndDate = "";

                var htmlDocument = new HtmlDocument();

                var List = base.SMS_ReportAccountTransation(type, SearchClause).ToList();
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                //  path_ = FolderPath + "OrderPrintTemplete/ReportAccountStatementPrint.html";

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportAccountTransationPrint.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportAccountTransationPrint_Urdu.html";
                    path_Header = FolderPath + "AccountPrintTemplete/ReportAccountTransationHeaderPrint_Urdu.html";
                    textAlign = "text-align:right;";
                    System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    header_ = header.ReadToEnd();
                }
                DateTime DateStart = Convert.ToDateTime(objSearch.DateStart);
                DateTime DateEnd = Convert.ToDateTime(objSearch.DateEnd);
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("M/dd/yyyy"));
                myString = myString.Replace("{Startdate}", objSearch.DateStart);
                myString = myString.Replace("{Enddate}", objSearch.DateEnd);
                myString = myString.Replace(" {Statement}", objSearch.TypeStatement.ToString());
                IssueDate = DateTime.Now.ToString("dd/MM/yyyy");
                StartDate = DateStart.ToString("dd/MM/yyyy");
                EndDate = DateEnd.ToString("MM/dd/yyyy");
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List.ToList())
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.TranDate.Value.ToShortDateString() + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.TransCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.AccountNumber + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.ChequeNo + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.Description + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.Debit + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.Credit + "</td> ";
                        innerHtml += "</tr>";

                        if (count == 10)
                        {
                            innerHtml += "<tr style='page-break-inside: avoid'>";
                            innerHtml += "</tr>";
                            ItemCount1 = 0;
                        }
                        counter++;
                        CreditTotal = CreditTotal + Convert.ToInt64(entry.Credit);
                        DebitTotal = DebitTotal + Convert.ToInt64(entry.Debit);
                        ItemCount1++;
                        count = ItemCount1;
                    }
                    myString = myString.Replace("{totDebit}", DebitTotal.ToString());
                    myString = myString.Replace("{totCredit}", CreditTotal.ToString());
                    myString = myString.Replace("{ReportNo}", "RPTAS02");
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = " RPTAS02 ";
                objPdf.HtmlToPDFAccountTransationReport("RPTAS02", myString, PathFolder, ReportNo, IssueDate, StartDate, EndDate, header_, footer_, header_1, objSearch);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTAS02";
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt PrintCashDeposit(int SpecimenSignatureID, string Culture)
        {
            try
            {
                string path_ = "";
                string ReportNo = "RPTCAS04";

                var htmlDocument = new HtmlDocument();
                var data = PrintCashDeposit(SpecimenSignatureID);

                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                //  path_ = FolderPath + "OrderPrintTemplete/ReportAccountStatementPrint.html";

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportAccountCashDeposit_Eng.html";
                    if (data.CashDeposits != null) { data.TransationStatus = "successful"; }
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportAccountCashDeposit_Urd.html";
                    if (data.CashDeposits != null) { data.TransationStatus = "کامیاب"; }
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                //  var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                DateTime dateshort = Convert.ToDateTime(data.CashDeposits.CreatedAt.ToString());
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("dd/MM/yyyy"));
                myString = myString.Replace("{DateTime}", dateshort.ToString("dd/MM/yyyy hh:mm tt"));
                myString = myString.Replace("{ReportNo}", ReportNo);
                myString = myString.Replace("{Amount}", data.CashDeposits.Amount.ToString());
                myString = myString.Replace("{AccountNumber}", data.CashDeposits.AccountNumber);
                myString = myString.Replace("{AccountTitle}", data.CashDeposits.AccountTitle);
                myString = myString.Replace("{DepositorCNIC}", data.DepositorCNIC);
                myString = myString.Replace("{CurrancyName}", data.CurrancyName);

                myString = myString.Replace("{TransationStatus}", data.TransationStatus);

                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();
                //Gererate PDF
                string PathFolder = "AccountPrint";
                objPdf.HtmlToPDFReport(ReportNo, myString, PathFolder);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = ReportNo;
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new BusinessObject.Module.Account.CashDeposit PrintCashDeposit(int? id)
        {
            try
            {
                return base.PrintCashDeposit(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.Account.FeeCollection PrintFeeSlip(string FeeCollectCode)
        {
            try
            {
                return base.PrintFeeSlip(FeeCollectCode);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.OrderReceipt PrintCashWithdrawal(int SpecimenSignatureID, string Culture)
        {
            try
            {
                string path_ = "";
                string ReportNo = "RPTWDS05";

                var htmlDocument = new HtmlDocument();
                var data = PrintCashWithdrawal(SpecimenSignatureID);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                //  path_ = FolderPath + "OrderPrintTemplete/ReportAccountStatementPrint.html";

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportAccountCashWithdrawal_Eng.html";
                    if (data.CashWithdrawals != null) { data.TransationStatus = "successful"; }
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportAccountCashWithdrawal_Urd.html";
                    if (data.CashWithdrawals != null) { data.TransationStatus = "کامیاب"; }
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                //  var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                DateTime dateshort = Convert.ToDateTime(data.CashWithdrawals.CreatedAt.ToString());
                DateTime CheckSlip_Date = Convert.ToDateTime(data.CashWithdrawals.CheckSlip_Date.ToString());

                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("dd/MM/yyyy"));
                myString = myString.Replace("{DateTime}", dateshort.ToString("dd/MM/yyyy hh:mm tt"));
                myString = myString.Replace("{ReportNo}", ReportNo);
                myString = myString.Replace("{Amount}", data.CashWithdrawals.Amount.ToString());
                myString = myString.Replace("{AccountNumber}", data.CashWithdrawals.AccountNumber);
                myString = myString.Replace("{AccountTitle}", data.CashWithdrawals.AccountTitle);
                myString = myString.Replace("{DepositorCNIC}", data.DepositorCNIC);
                myString = myString.Replace("{CurrancyName}", data.CurrancyName);
                myString = myString.Replace("{TransationStatus}", data.TransationStatus);
                myString = myString.Replace("{WithdrawalInstrument_Type}", data.CashWithdrawals.WithdrawalInstrument_Type);
                myString = myString.Replace("{Cheque_SlipNo}", data.CashWithdrawals.Cheque_SlipNo);
                myString = myString.Replace("{CheckSlip_Date}", CheckSlip_Date.ToString("dd/MM/yyyy"));

                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();
                //Gererate PDF
                string PathFolder = "AccountPrint";
                objPdf.HtmlToPDFReport(ReportNo, myString, PathFolder);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = ReportNo;
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new BusinessObject.Module.Account.CashWithdrawal PrintCashWithdrawal(int? id)
        {
            try
            {
                return base.PrintCashWithdrawal(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public string ReportFeeStatementFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1=1";

                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND  cast(Result.FeeFromDate as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date)";
                }
                if (objSearch.JamiaCode != null)
                {
                    SearchClause += " AND Result.StudCode = '" + objSearch.JamiaCode + "'";
                }
                if (objSearch.ChequeNumber != null)
                {
                    SearchClause += " AND Result.CollectionCode = '" + objSearch.ChequeNumber + "'";
                }
                if (objSearch.CardNumber != null)
                {
                    SearchClause += " AND Result.CollectionCode = '" + objSearch.CardNumber + "'";
                }
                if (objSearch.Class != null)
                {
                    SearchClause += " AND Result.StudClass = N'" + objSearch.Class + "'";
                }
                SearchClause += "    order by Result.FeeCollectID desc";
                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public string ReportFeeSummaryStatementFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1=1";

                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND  cast(Result.FeeFromDate as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date)";
                }
                if (objSearch.JamiaCode != null)
                {
                    SearchClause += " AND Result.StudCode = '" + objSearch.JamiaCode + "'";
                }
                if (objSearch.Class != null)
                {
                    SearchClause += " AND Result.StudClass = N'" + objSearch.Class + "'";
                }
                if (objSearch.FeeType != null)
                {
                    SearchClause += " AND Result.FeeType = N'" + objSearch.FeeType + "'";
                }
                //if (objSearch.CardNumber != null)
                //{
                //    SearchClause += " AND Result.CollectionCode = '" + objSearch.CardNumber + "'";
                //}

                SearchClause += "    order by Result.StudCode desc";
                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public string ReportFeeDefaultersStatementFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId,string CurrentUser)
        {
            try
            {
                string SearchClause = "where 1=1 And Result.IsDeleted = 0";

                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND  cast(Result.FeeFromDate as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date)";
                }
                if (objSearch.JamiaCode != null)
                {
                    SearchClause += " AND Result.StudCode = '" + objSearch.JamiaCode + "'";
                }
                if (objSearch.Class != null)
                {
                    SearchClause += " AND Result.StudClass = N'" + objSearch.Class + "'";
                }
                if (CurrentUser == "ashraf" || CurrentUser == "ummulkitab" || CurrentUser == "FAdmUser1")
                {
                    SearchClause += " AND Result.Gender = N'عورت'";
                }
                else
                {
                    SearchClause += " AND Result.Gender = N'مرد'";
                }
                    //if (objSearch.CardNumber != null)
                    //{
                    //    SearchClause += " AND Result.CollectionCode = '" + objSearch.CardNumber + "'";
                    //}

                    SearchClause += "    order by Result.StudCode desc";
                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public string ReportNonPaymentFeeStatementFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1=1 AND Result.CurrentStatus = 'StudyingUniversity' ";

                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND  (cast(Result.FeeFromDate as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date) OR cast(Result.FreeToDate as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date))";
                }
                if (objSearch.JamiaCode != null)
                {
                    SearchClause += " AND Result.StudCode = '" + objSearch.JamiaCode + "'";
                }
                if (objSearch.ChequeNumber != null)
                {
                    SearchClause += " AND Result.CollectionCode = '" + objSearch.ChequeNumber + "'";
                }
                if (objSearch.CardNumber != null)
                {
                    SearchClause += " AND Result.CollectionCode = '" + objSearch.CardNumber + "'";
                }
                if (objSearch.Class != null)
                {
                    SearchClause += " AND Result.StudClass = N'" + objSearch.Class + "'";
                }
                SearchClause += "    order by Result.FeeCollectID desc";
                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public BusinessObject.OrderReceipt ReportFeeStatementPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                long TotalAmount = 0;
                int count = 0;
                string header_1 = "";
                int ItemCount1 = 0;
                string path_ = "";
                string path_Header = "";
                string header_ = "";
                string footer_ = "";
                string IssueDate = "";
                string StartDate = "";
                string EndDate = "";
                var textAlign = "text-align:left;";
                string StudName = "";
                string StudCode = "";
                string FatherName = "";
                string StudClass = "";
                string MobileNo = "";
                string Area = "";
                var htmlDocument = new HtmlDocument();

                var List = base.SMS_ReportFeeStatement(type, SearchClause).ToList();


                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                //  path_ = FolderPath + "OrderPrintTemplete/ReportAccountStatementPrint.html";
                if (Culture == "en-US")
                    path_ = FolderPath + "AccountPrintTemplete/ReportFeeStatementPrint.html";
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportFeeStatementPrint_Urdu.html";
                    path_Header = FolderPath + "AccountPrintTemplete/ReportFeeStatementHeaderPrint_Urdu.html";
                    textAlign = "text-align:right;";
                    System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    header_ = header.ReadToEnd();
                }

                string[] sDate = objSearch.DateStart.Split('/');
                string DateStart = sDate[1] + '/' + sDate[0] + '/' + sDate[2];

                string[] eDate = objSearch.DateEnd.Split('/');
                string DateEnd = eDate[1] + '/' + eDate[0] + '/' + eDate[2];

                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("dd/MM/yyyy"));
                myString = myString.Replace("{Startdate}", DateStart.ToString());

                myString = myString.Replace("{Enddate}", DateEnd.ToString());
                // myString = myString.Replace(" {Statement}", objSearch.TypeStatement.ToString());
                StudName = List[0].StudName.ToString();
                StudCode = List[0].StudCode.ToString();

                FatherName = List[0].FatherName.ToString();
                StudClass = List[0].StudClass.ToString();

                MobileNo = List[0].EmergencyPhone.ToString();
                Area = List[0].CurrentAddress.ToString();

                IssueDate = DateTime.Now.ToString("dd/MM/yyyy");
                StartDate = DateStart.ToString();
                EndDate = DateEnd.ToString();
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List.ToList())
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.CreatedAt.Value.ToString("dd/MM/yyyy") + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.AdmissionDate.ToString("dd/MM/yyyy") + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.FeeFromDate.Value.ToString("dd/MM/yyyy") + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.FreeToDate.Value.ToString("dd/MM/yyyy") + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.CollectType + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Remarks + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.Amount + "</td> ";

                        innerHtml += "</tr>";

                        if (count == 10)
                        {
                            innerHtml += "<tr style='page-break-inside: avoid'>";
                            innerHtml += "</tr>";
                            ItemCount1 = 0;
                        }
                        counter++;
                        TotalAmount = TotalAmount + Convert.ToInt64(entry.Amount);
                        ItemCount1++;
                        count = ItemCount1;
                    }
                    myString = myString.Replace("{TotalAmount}", TotalAmount.ToString());
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = " RPTAS02 ";
                objPdf.HtmlToPDFFeeStatementReport("RPTAS02", myString, PathFolder, ReportNo, IssueDate, StartDate, EndDate, StudName, StudCode, FatherName, StudClass, MobileNo, Area, header_, footer_, header_1, objSearch);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTAS02";
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt ReportFeeSumaryStatementPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, string StartDateMonth, string EndDateMonth)
        {
            try
            {
                int counter = 1;
                long TotalAmount = 0;
                int count = 0;
                string header_1 = "";
                int ItemCount1 = 0;
                string path_ = "";
                string path_Header = "";
                string header_ = "";
                string footer_ = "";
                string IssueDate = "";
                string StartDate = "";
                string EndDate = "";
                var textAlign = "text-align:left;";
                string StudName = "";
                string StudCode = "";
                string FatherName = "";
                string StudClass = "";
                string MobileNo = "";
                string Area = "";
                var htmlDocument = new HtmlDocument();

                var List = base.SMS_ReportFeeSummaryStatement(type, SearchClause).ToList();
                var fList = List.ToList();
                var stcode = "";
                List.ToList().ForEach((c) =>
                {
                    if (string.IsNullOrEmpty(stcode))
                    {
                        stcode = c.StudCode;
                    }

                    if (stcode == c.StudCode)
                    {
                        List.Where(e => e.StudCode == stcode).FirstOrDefault().FeeFromDate = fList.Where(e => e.StudCode == stcode).FirstOrDefault().FeeFromDate;
                        List.Where(e => e.StudCode == stcode).LastOrDefault().FreeToDate = fList.Where(e => e.StudCode == stcode).LastOrDefault().FreeToDate;

                        if (List.Where(e => e.StudCode == stcode).Count() > 1)
                        {
                            List.Where(e => e.StudCode == stcode).LastOrDefault().Amount += c.Amount;
                            
                            List.Remove(c);
                        }
                    }
                    else
                    {
                        stcode = "";
                    }
                });

                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                //  path_ = FolderPath + "OrderPrintTemplete/ReportAccountStatementPrint.html";
                if (Culture == "en-US")
                    path_ = FolderPath + "AccountPrintTemplete/ReportFeeSummaryStatementPrint.html";
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportFeeSummaryStatementPrint_Urdu.html";
                    path_Header = FolderPath + "AccountPrintTemplete/ReportFeeSummaryStatementHeaderPrint_Urdu.html";
                    textAlign = "text-align:right;";
                    System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    header_ = header.ReadToEnd();
                }

                string[] sDate = objSearch.DateStart.Split('/');
                string DateStart = sDate[1] + '/' + sDate[0] + '/' + sDate[2];

                string[] eDate = objSearch.DateEnd.Split('/');
                string DateEnd = eDate[1] + '/' + eDate[0] + '/' + eDate[2];

                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("dd/MM/yyyy"));
                myString = myString.Replace("{Startdate}", StartDateMonth);

                myString = myString.Replace("{Enddate}", EndDateMonth);


                IssueDate = DateTime.Now.ToString("dd/MM/yyyy");
                StartDate = DateStart.ToString();
                EndDate = DateEnd.ToString();
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List.ToList())
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.StudCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.StudName + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.FeeFromDate.Value.ToString("dd/MM/yyyy") + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.FreeToDate.Value.ToString("dd/MM/yyyy") + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.CollectType + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.Amount + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.Remarks + "</td> ";

                        innerHtml += "</tr>";

                        if (count == 10)
                        {
                            innerHtml += "<tr style='page-break-inside: avoid'>";
                            innerHtml += "</tr>";
                            ItemCount1 = 0;
                        }
                        counter++;
                        TotalAmount = TotalAmount + Convert.ToInt64(entry.Amount);
                        ItemCount1++;
                        count = ItemCount1;
                    }
                    myString = myString.Replace("{TotalAmount}", TotalAmount.ToString());
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = " RPTAS03 ";
                objPdf.HtmlToPDFFeeSummaryStatementReport("RPTAS03", myString, PathFolder, ReportNo, IssueDate, StartDateMonth, EndDateMonth, header_, footer_, header_1, objSearch);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTAS03";
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt PrintFeesSlip(string SpecimenSignatureID, string Culture)
        {
            try
            {
                string path_ = "";
                string ReportNo = "RPTFEE01";

                var htmlDocument = new HtmlDocument();
                var data = PrintFeeSlip(SpecimenSignatureID);
                var data1 = GetFetchData2(data.FeeCollections.StudCode , "1");
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                //  path_ = FolderPath + "OrderPrintTemplete/ReportAccountStatementPrint.html";

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportAccountCashDeposit_Eng.html";
                   
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportFeesSlip_Urd.html";
                   
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                //  var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                DateTime dateshort = Convert.ToDateTime(data.FeeCollections.CreatedAt.ToString());
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("dd/MM/yyyy"));
                myString = myString.Replace("{DateTime}", dateshort.ToString("dd/MM/yyyy hh:mm tt"));
                myString = myString.Replace("{ReportNo}", ReportNo);

                myString = myString.Replace("{FeeCollectCode}", data.FeeCollections.FeeCollect_Code.ToString());
                myString = myString.Replace("{StudCode}", data.FeeCollections.StudCode.ToString());
                myString = myString.Replace("{StudName}", data.FeeCollections.StudName.ToString());
                myString = myString.Replace("{FatherName}", data1.Accounts.FieldCodeFatherName.ToString());
                myString = myString.Replace("{AdmissionDate}", data1.AdmissionDate.Value.ToShortDateString());
                myString = myString.Replace("{StudClass}", data.FeeCollections.StudClass.ToString());
                myString = myString.Replace("{FeeFromDate}", data.FeeCollections.FeeFromDate.Value.ToShortDateString());
                myString = myString.Replace("{FreeToDate}", data.FeeCollections.FreeToDate.Value.ToShortDateString());
                myString = myString.Replace("{FeeType}", data.FeeCollections.FeeType.ToString());
                myString = myString.Replace("{FeeHead}", data.FeeCollections.FeeHead.ToString());
                myString = myString.Replace("{CollectType}", data.FeeCollections.CollectType.ToString());
                myString = myString.Replace("{Amount}", data.FeeCollections.Amount.ToString());

                decimal TotalAmount = Math.Round(Convert.ToDecimal(data.FeeCollections.Amount),2);
                string TotalAmountInWords = base.changeToWords(TotalAmount.ToString("0.00"), false);
                if (Culture == "en-US")
                {
                    TotalAmountInWords = TotalAmountInWords + " Only";
                }
                else
                {
                    TotalAmountInWords = " صرف " + TotalAmountInWords;
                }
                myString = myString.Replace("{TotalAmountInWords}", TotalAmountInWords);


                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();
                //Gererate PDF
                string PathFolder = "AccountPrint";
                objPdf.HtmlToPDFFeeReport(ReportNo, myString, PathFolder);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = ReportNo;
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt ReportNonPaymentFeeStatement(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                long TotalAmount = 0;
                int count = 0;
                string header_1 = "";
                int ItemCount1 = 0;
                int monthCount = 0;
                string path_ = "";
                string path_Header = "";
                string header_ = "";
                string footer_ = "";
                string IssueDate = "";
                string StartDate = "";
                string EndDate = "";
                var textAlign = "text-align:left;";                
                var htmlDocument = new HtmlDocument();

                var List = base.SMS_ReportFeeStatement(type, SearchClause).ToList();
                var fStudCode = List.Select(a => a.StudCode).Distinct().ToList();
                
                List<SMS_ReportFeeStatement_Result> rs = new List<SMS_ReportFeeStatement_Result>();
                fStudCode.ForEach((code) =>{
                    var dts = List.Where(a => a.StudCode == code).ToList();
                    var dt = dts.FirstOrDefault(a => a.StudCode == code);

                    //GETTING MISSING MONTHS:
                    //var months = dts.Select(x => x.FeeFromDate).ToList();
                    //months.AddRange(dts.Select(x => x.FreeToDate).ToList());
                    List<DateTime?> months = new List<DateTime?>();
                    foreach (var std in dts) {
                        DateTime? feeFromDate = std.FeeFromDate;
                        while (feeFromDate <= std.FreeToDate) {
                            if (months.Where(x => x.Value.Month == feeFromDate.Value.Month && x.Value.Year == feeFromDate.Value.Year).Count() == 0)
                            {
                                months.Add(feeFromDate);
                            }
                            feeFromDate = feeFromDate.Value.AddMonths(1);
                        }
                    }

                    CultureInfo nonInvariantCulture = new CultureInfo("en-US");

                    List<DateTime> cnt = new List<DateTime>();
                    DateTime dtFrom = DateTime.Parse(objSearch.DateStart, CultureInfo.GetCultureInfo("en-US"));
                    DateTime dtTo = DateTime.Parse(objSearch.DateEnd,CultureInfo.GetCultureInfo("en-US"));
                    
                    while (dtFrom <= dtTo) {
                        if (dt.AdmissionDate.Date <= dtFrom.Date && months.Where(x => x.Value.Month == dtFrom.Month && x.Value.Year == dtFrom.Year).Count() == 0)
                        {
                            cnt.Add(dtFrom);
                        }
                        dtFrom = dtFrom.AddMonths(1);
                    }                   
                    //List<int> cnt = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
                    months = months.Distinct().ToList();
                    var missingMonths = cnt.Where(c =>
                                            !months.Select(x => x).Contains(c))
                                           .ToList();

                    missingMonths.ForEach((mon) =>{
                    rs.Add(new SMS_ReportFeeStatement_Result { 
                    StudCode = dt.StudCode,
                    StudName = dt.StudName,
                    FatherName = dt.FatherName,
                    StudClass = dt.StudClass,
                    AdmissionDate = dt.AdmissionDate,
                    EmergencyPhone = dt.EmergencyPhone,   
                    CurrentAddress = dt.CurrentAddress,
                    FeeFromDate = new DateTime(mon.Year,mon.Month, 1),
                    FreeToDate = new DateTime(mon.Year, mon.Month, DateTime.DaysInMonth(mon.Year, mon.Month))
                    });
                });
                });
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                //  path_ = FolderPath + "OrderPrintTemplete/ReportAccountStatementPrint.html";
                if (Culture == "en-US")
                    path_ = FolderPath + "AccountPrintTemplete/ReportFeeStatementPrint.html";
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportNonPaymentFeeStatement_Urdu.html";
                    //path_Header = FolderPath + "AccountPrintTemplete/ReportFeeStatementHeaderPrint_Urdu.html";
                    textAlign = "text-align:right;";
                   // System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    //header_ = header.ReadToEnd();
                }

                string[] sDate = objSearch.DateStart.Split('/');
                string DateStart = sDate[1] + '/' + sDate[0] + '/' + sDate[2];

                string[] eDate = objSearch.DateEnd.Split('/');
                string DateEnd = eDate[1] + '/' + eDate[0] + '/' + eDate[2];

                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("dd/MM/yyyy"));
                myString = myString.Replace("{Startdate}", DateStart.ToString());

                myString = myString.Replace("{Enddate}", DateEnd.ToString());
                // myString = myString.Replace(" {Statement}", objSearch.TypeStatement.ToString());
               

                IssueDate = DateTime.Now.ToString("dd/MM/yyyy");
                StartDate = DateStart.ToString();
                EndDate = DateEnd.ToString();
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in rs.ToList())
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.StudCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.StudName + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.FatherName + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.AdmissionDate.ToString("dd/MM/yyyy") + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.StudClass + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.FeeFromDate.Value.ToString("dd/MM/yyyy") + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.FreeToDate.Value.ToString("dd/MM/yyyy") + "</td> ";
                       
                        //innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + 0.00 + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.EmergencyPhone + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.CurrentAddress + "</td> ";

                        innerHtml += "</tr>";

                        if (count == 10)
                        {
                            innerHtml += "<tr style='page-break-inside: avoid'>";
                            innerHtml += "</tr>";
                            ItemCount1 = 0;
                        }
                        counter++;
                        TotalAmount = TotalAmount + Convert.ToInt64(entry.Amount);
                        ItemCount1++;
                        count = ItemCount1;
                    }
                    myString = myString.Replace("{TotalAmount}", TotalAmount.ToString());
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = " RPTAS03 ";
                objPdf.HtmlToPDFNonPaymentFeeStatementReport("RPTAS03", myString, PathFolder, ReportNo, IssueDate, StartDate, EndDate, header_, footer_, header_1, objSearch);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTAS03";
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt ReportFeeDefaultersPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, string StartDateMonth, string EndDateMonth ,int months)
        {
            try
            {
                int counter = 1;
                long TotalAmount = 0;
                int count = 0;
                string header_1 = "";
                int ItemCount1 = 0;
                string path_ = "";
                string path_Header = "";
                string header_ = "";
                string footer_ = "";
                string IssueDate = "";
                string StartDate = "";
                string EndDate = "";
                var textAlign = "text-align:left;";
                string StudName = "";
                string StudCode = "";
                string FatherName = "";
                string StudClass = "";
                string MobileNo = "";
                string Area = "";
                var htmlDocument = new HtmlDocument();

                var List = base.SMS_ReportFeeDefaultersStatement(type, SearchClause, months.ToString(),objSearch.DateStart,objSearch.DateEnd).ToList();
                var fList = List.ToList();
                var stcode = "";
                List.ToList().ForEach((c) =>
                {
                    if (string.IsNullOrEmpty(stcode))
                    {
                        stcode = c.StudCode;
                    }

                    if (stcode == c.StudCode)
                    {
                        List.Where(e => e.StudCode == stcode).FirstOrDefault().FeeFromDate = fList.Where(e => e.StudCode == stcode).FirstOrDefault().FeeFromDate;
                        List.Where(e => e.StudCode == stcode).LastOrDefault().FreeToDate = fList.Where(e => e.StudCode == stcode).LastOrDefault().FreeToDate;

                        if (List.Where(e => e.StudCode == stcode).Count() > 1)
                        {
                            List.Where(e => e.StudCode == stcode).LastOrDefault().PayAmount += c.PayAmount;

                            List.Remove(c);
                        }
                    }
                    else
                    {
                        stcode = "";
                    }
                });

                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                //  path_ = FolderPath + "OrderPrintTemplete/ReportAccountStatementPrint.html";
                if (Culture == "en-US")
                    path_ = FolderPath + "AccountPrintTemplete/ReportFeeSummaryStatementPrint.html";
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportFeeDefaultersStatementPrint_Urdu.html";
                    path_Header = FolderPath + "AccountPrintTemplete/ReportFeeDefaultersStatementHeaderPrint_Urdu.html";
                    textAlign = "text-align:right;";
                    System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    header_ = header.ReadToEnd();
                }

                string[] sDate = objSearch.DateStart.Split('/');
                string DateStart = sDate[1] + '/' + sDate[0] + '/' + sDate[2];

                string[] eDate = objSearch.DateEnd.Split('/');
                string DateEnd = eDate[1] + '/' + eDate[0] + '/' + eDate[2];

                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("dd/MM/yyyy"));
                myString = myString.Replace("{Startdate}", StartDateMonth);

                myString = myString.Replace("{Enddate}", EndDateMonth);


                IssueDate = DateTime.Now.ToString("dd/MM/yyyy");
                StartDate = DateStart.ToString();
                EndDate = DateEnd.ToString();
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List.ToList())
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.StudCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.StudName + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.FatherName + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.StudClass + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.AdmissionDate.Value.ToShortDateString()+ "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.TotalAmount + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.PayAmount + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.FeeDiscount + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + (entry.TotalAmount - (entry.PayAmount + entry.FeeDiscount)) + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.Remarks + "</td> ";
                        

                        innerHtml += "</tr>";

                        if (count == 10)
                        {
                            innerHtml += "<tr style='page-break-inside: avoid'>";
                            innerHtml += "</tr>";
                            ItemCount1 = 0;
                        }
                        counter++;
                        TotalAmount = TotalAmount + Convert.ToInt64(entry.PayAmount);
                        ItemCount1++;
                        count = ItemCount1;
                    }
                    myString = myString.Replace("{TotalAmount}", TotalAmount.ToString());
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = " RPTAS04 ";
                objPdf.HtmlToPDFFeeSummaryStatementReport("RPTAS04", myString, PathFolder, ReportNo, IssueDate, StartDateMonth, EndDateMonth, header_, footer_, header_1, objSearch);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTAS04";
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public string ReportSupplierStatementFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1=1 AND Result.Description != 'JamiaBank'";

                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND  cast(Result.TranDate as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date)";
                }
                if (objSearch.AccountNumber != "0" && objSearch.AccountNumber != null)
                {
                    SearchClause += " AND Result.AccountNumber ='" + objSearch.AccountNumber + "'";
                }
                SearchClause += "  order by Result.TranDate ASC, Result.AccountCode ASC";
                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public BusinessObject.OrderReceipt ReportSupplierStatementPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                string header_1 = "";
                int ItemCount1 = 0;
                string path_ = "";
                string path_Header = "";
                string header_ = "";
                string footer_ = "";
                string IssueDate = "";
                string StartDate = "";
                string EndDate = "";
                decimal TotalCredit = 0;
                decimal TotalDebit = 0;
                decimal runningBalance = 0;
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();

                var List = base.SMS_ReportAccountStatementwithOpeningBalance(type, SearchClause, objSearch.DateStart, objSearch.DateEnd, objSearch.AccountNumber).ToList();
                var myString = "";
                var lastRow = List.OrderByDescending(o => Convert.ToInt32(o.Outref)).FirstOrDefault().Balance;

                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                //  path_ = FolderPath + "OrderPrintTemplete/ReportAccountStatementPrint.html";

                if (Culture == "en-US")
                    path_ = FolderPath + "AccountPrintTemplete/ReportAccountStatementPrint.html";
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportSupplierStatementPrint_Urdu.html";
                    path_Header = FolderPath + "AccountPrintTemplete/ReportSupplierStatementHeaderPrint_Urdu.html";
                    textAlign = "text-align:right;";
                    System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    header_ = header.ReadToEnd();
                }

                DateTime DateStart = Convert.ToDateTime(objSearch.DateStart);
                DateTime DateEnd = Convert.ToDateTime(objSearch.DateEnd);
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("dd/MM/yyyy"));
                myString = myString.Replace("{Startdate}", DateStart.ToString());

                myString = myString.Replace("{Enddate}", DateEnd.ToString());
                myString = myString.Replace(" {Statement}", objSearch.TypeStatement.ToString());
                myString = myString.Replace("{AccountNumber}", objSearch.AccountNumber.ToString());
                myString = myString.Replace("{AccountTitle}", objSearch.AccountTitle.ToString());
                IssueDate = DateTime.Now.ToString("dd/MM/yyyy");
                StartDate = DateStart.ToString("dd/MM/yyyy");
                EndDate = DateEnd.ToString("dd/MM/yyyy");
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List.ToList())
                    {
                        if(entry.Withdrawals == 0 && entry.Deposits==0)
                        {
                            runningBalance = entry.Balance;
                        }
                        else
                        {
                            runningBalance += entry.Withdrawals - entry.Deposits;
                        }
                        

                        var FinalBalance = runningBalance < 0
                            ? "(" + Math.Abs(runningBalance).ToString("0.00") + ")"
                            : runningBalance.ToString("0.00");
                        //var FinalBalance = entry.Balance < 0 ? "(" + entry.Balance.ToString("0.00").Replace("-","") + ")" : entry.Balance.ToString("0.00");
                        innerHtml += "<tr>";
                        if(counter == 1)
                        {
                            var openingDate = entry.TranDate.HasValue
                                ? entry.TranDate.Value.AddDays(-1)
                                : DateTime.Now.AddDays(-1);
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + openingDate.ToString("dd/MM/yyyy") + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.DescriptionRefrence + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" +  "</td> ";
                            innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" +  "</td> ";
                            innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" +  "</td> ";
                            innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + FinalBalance + "</td> ";

                            innerHtml += "</tr>";

                        }
                        else { 
                        innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.TranDate.Value.ToString("dd/MM/yyyy") + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.AccountCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.RequestNumber + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.InvoiceNumber + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.DescriptionRefrence + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.ItemDetail + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.Withdrawals + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.Deposits + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + FinalBalance + "</td> ";

                        innerHtml += "</tr>";
                        }
                        if (count == 10)
                        {
                            innerHtml += "<tr style='page-break-inside: avoid'>";
                            innerHtml += "</tr>";
                            ItemCount1 = 0;
                        }
                        counter++;
                        ItemCount1++;
                        count = ItemCount1;
                        TotalCredit += entry.Withdrawals;
                        TotalDebit += entry.Deposits;
                    }
                    var finalLastRowBalance = runningBalance < 0 ? "(" + runningBalance.ToString("0.00").Replace("-", "") + ")" : runningBalance.ToString("0.00");
                    myString = myString.Replace("{Balance}", finalLastRowBalance.ToString());
                    myString = myString.Replace("{TotalCredit}", TotalCredit.ToString());
                    myString = myString.Replace("{TotalDebit}", TotalDebit.ToString());
                    myString = myString.Replace("{ReportNo}", "RPTAS01");
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = " RPTAS01 ";
                objPdf.HtmlToPDFAccountStatementReport("RPTAS01", myString, PathFolder, ReportNo, IssueDate, StartDate, EndDate, header_, footer_, header_1, objSearch);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTAS01";
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


        #endregion Reports

        #region Financial

        public int FinancialAddEdit(BusinessObject.Module.Account.Financial Obj_, int UserId, out int Id)
        {
            try
            {
                return base.FinancialAddEdit(Obj_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteFinancial(int Id)
        {
            try
            {
                return base.DeleteFinancial(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllFinancial_Result> GetAllFinancial()
        {
            try
            {
                return base.GetAllFinancial();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetFinancialCount()
        {
            try
            {
                return base.GetFinancialCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.Financial GetFinancialbyID(int? id)
        {
            try
            {
                return base.GetFinancialbyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.Account.Financial GetFinancialbyAccountID(int? id)
        {
            try
            {
                return base.GetFinancialbyAccountID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion Financial

        #region Cheque Book Issue

        public new string GetChequeBookIssueCount()
        {
            try
            {
                return base.GetChequeBookIssueCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public int ChequeBookIssueAddEdit(BusinessObject.Module.Account.ChequeBook Obj_, int UserId, out int id)
        {
            try
            {
                return base.ChequeBookIssueAddEdit(Obj_, UserId, out id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetALLChequeBookIssue_Result> GetALLChequeBookIssue()
        {
            try
            {
                return base.GetALLChequeBookIssue();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.Account.ChequeBook GetChequeBookIssuebyID(int? id)
        {
            try
            {
                return base.GetChequeBookIssuebyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteChequeBookIssue(int Id, int CurrentUser)
        {
            try
            {
                return base.DeleteChequeBookIssue(Id, CurrentUser);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion Cheque Book Issue

        #region Document

        public byte[] AccountImportTemplateDownload(string Culture)
        {
            try
            {
                string TemplateFile = "";
                if (Culture == "en-US")
                {
                    TemplateFile = "Templates\\AccountImportTemplate_Eng.xls";
                }
                else
                {
                    TemplateFile = "Templates\\AccountImportTemplate_Urdu.xls";
                }
                Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile, "bin");
                Aspose.Cells.Worksheet sheet = wb.Worksheets[0];
                //sheet = FillSheet(CurrentUser, Search, sheet, plist, type_, Filter, IsArchived);
                sheet.AutoFitColumns();
                sheet.Name = "Import Template";
                return wb.SaveToStream().ToArray();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string InportDataSetAccount(DataSet ds, int UserId, string Culture)
        {
            try
            {
                return base.InportDataSetAccount(ds, UserId, Culture);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

       

        #endregion Document
    }
}
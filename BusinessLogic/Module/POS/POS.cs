using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogic.Module.POS
{
    public sealed class POS : DataAccess.Module.POS.POS
    {
        #region POS

        public int POSAddEdit(Entity.POSIssuance Obj_, int UserId, out int id)
        {
            try
            {
                return base.POSAddEdit(Obj_, UserId, out id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeletePOS(int Id)
        {
            try
            {
                return base.DeletePOS(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetALLPOS_Result> GetAllPOS()
        {
            try
            {
                return base.GetAllPOS();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetPOSCount()
        {
            try
            {
                return base.GetPOSCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.POSIssuance GetPOSbyID(int? id)
        {
            try
            {
                return base.GetPOSbyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion POS

        #region POSCardIssuance

        public int POSCardIssuanceAddEdit(BusinessObject.Module.POS.POSCardIssuance Obj_, int UserId, out int Id)
        {
            try
            {
                return base.POSCardIssuanceAddEdit(Obj_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeletePOSCardIssuance(int Id)
        {
            try
            {
                return base.DeletePOSCardIssuance(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetALLPOSCardIssuance_Result> GetAllPOSCardIssuance()
        {
            try
            {
                return base.GetAllPOSCardIssuance();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetPOSCardIssuanceCount()
        {
            try
            {
                return base.GetPOSCardIssuanceCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.POSCardIssuance GetPOSCardIssuancebyID(int? id)
        {
            try
            {
                return base.GetPOSCardIssuancebyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.POS.POSCardIssuance GetFetchData(string Number, string Type)
        {
            return base.GetFetchData(Number, Type);
        }

        public new string POSCardIssuanceStatusChange(List<BusinessObject.CommonID> myDeserializedObjList, string type_, int id)
        {
            string message = type_ == "Change Status" ? "You can not change status of your own user" : "You can not delete your own user";
            //  Entity.User user__ = (Entity.User)System.Web.HttpContext.Current.Session[Resources.AdminSessionUsers];
            foreach (var item in myDeserializedObjList)
            {
                if (Convert.ToInt32(item.Id) == id)
                {
                    return message;
                    break;
                }
            }
            base.POSCardIssuanceStatusChange(myDeserializedObjList, type_, id);
            return "true";
        }

        public new List<BusinessObject.Module.POS.POSCardIssuance> GetJamiaListbyDepart(int id)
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

        public new List<Entity.AccountType> GetAccountType()
        {
            return base.GetAccountType();
        }

        public new BusinessObject.Module.POS.POSCardIssuance FetchCardNumber(string CardNumber)
        {
            return base.FetchCardNumber(CardNumber);
        }


        #endregion POSCardIssuance

        #region POS Payments

        public int POSPaymentAddEdit(BusinessObject.Module.POS.POSPayment Obj_ , string POSDetailList, int UserId, out int id)
        {
            try
            {
                List<BusinessObject.POSPaymentDetailItem> myDeserializedObjList = (List<BusinessObject.POSPaymentDetailItem>)Newtonsoft.Json.JsonConvert.DeserializeObject(POSDetailList, typeof(List<BusinessObject.POSPaymentDetailItem>));
                string POSPaymentDetail = CommonFunctions.POSPaymentDetailToXml(myDeserializedObjList);
                return base.POSPaymentAddEdit(Obj_, POSPaymentDetail, UserId, out id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetALLPOSPayment_Result> GetAllPOSPayment()
        {
            try
            {
                return base.GetAllPOSPayment();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetPOSPaymentCount()
        {
            try
            {
                return base.GetPOSPaymentCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new BusinessObject.Module.POS.POSPayment GetPOSPaymentbyID(int? id)
        {
            try
            {
                return base.GetPOSPaymentbyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.POS.POSPayment GetFetchByCardNumber(string CardNumber)
        {
            return base.GetFetchByCardNumber(CardNumber);
        }

        public BusinessObject.OrderReceipt POSPaymentPrint(int SpecimenSignatureID, string Culture)
        {
            try
            {
                int counter = 1;
                string path_ = "";
                string OrderNo = "";
                string OrderDate = "";
                string ReceiptNo = "";
                string DepartmentName = "";
                string Explanation = "";
                string Requestby = "";
                string CompanyName = "";
                string path_Header = "";
                string path_Footer = "";
                string header_ = "";
                string footer_ = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();
                string ReportNo = " RPTPOS01 ";

                var List = base.GetPOSPaymentOrderDetailPrint(SpecimenSignatureID);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                //  path_ = FolderPath + "OrderPrintTemplete/ReportAccountStatementPrint.html";

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportPOSPsyment_Eng.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportPOSPsyment_Urd.html";
                    path_Header = FolderPath + "AccountPrintTemplete/ReportPOSPayment_HeaderUrdu.html";
                    path_Footer = FolderPath + "AccountPrintTemplete/ReportPOSPayment_FooterUrdu.html";
                    textAlign = "text-align:right;";


                    System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    header_ = header.ReadToEnd();

                    System.IO.StreamReader footer = new System.IO.StreamReader(path_Footer);
                    footer_ = footer.ReadToEnd();
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;


                OrderNo = List.Count > 0 ? List[0].CardNumber == null ? " " : List[0].CardNumber.ToString() : " ";
                OrderDate = List.Count > 0 ? List[0].POSIssueDate.Value.ToShortDateString(): DateTime.Now.ToShortDateString() ;
                CompanyName = List.Count > 0 ? List[0].AccountNumber == null ? " " : List[0].AccountNumber.ToString() : " ";
                DepartmentName = List.Count > 0 ? List[0].AccountTitle == null ? " " : List[0].AccountTitle.ToString() : " ";
                ReceiptNo = List.Count > 0 ? List[0].POSPaymentCode.ToString() : " ";
                decimal TotalAmount = Math.Round(Convert.ToDecimal(List[0].PaymentAmount));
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

                if (recordsContainerNode != null)
                {
                    var innerHtml = "";

                    foreach (var entry in List)
                    {

                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"7%\">" + counter + "</td> ";
                        if (Culture == "en-US")
                        {
                            innerHtml += "<td  width=\"18.6%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemsEn + "</td> ";
                        }
                        else
                        {
                            innerHtml += "<td  width=\"18.6%\"  style=\"direction: rtl; " + textAlign + "\">" + entry.ItemsUr + "</td> ";
                        }
                        innerHtml += "<td  width=\"10.6%\" style=\"text-align:center;\">" + entry.POSUnitMeasures + "</td> ";
                        innerHtml += "<td width=\"10.6%\" style=\"text-align:center;\">" + entry.POSQuantity + "</td> ";                        
                        innerHtml += "<td width=\"10.6%\" style=\"text-align:center;\">" + entry.POSRate + "</td> ";
                        innerHtml += "</tr>";
                        counter++;
                    }

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();
                //Gererate PDF
                string PathFolder = "AccountPrint";
                objPdf.HtmlToPDFPOSPaymentReport("RPTPOS01", myString, PathFolder, ReportNo, OrderDate, ReceiptNo, OrderNo, CompanyName, Explanation, DepartmentName, TotalAmountInWords, TotalAmount.ToString("0.00"), header_, footer_);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTPOS01";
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

        public string ReportPOSPaymentTransationFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1=1";

                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND  cast(p.CreatedAt as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date) ";
                }
                if (objSearch.AccountNumber != string.Empty)
                {
                    SearchClause += " AND LedgerAccount = '"+ objSearch.AccountNumber +"'";
                }
                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public BusinessObject.OrderReceipt ReportPOSPaymentTransationPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                long TotalAmount = 0;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string AccountNumber = "";
                string IssueDate = "";
                var AccountTittle1 = "";
                var htmlDocument = new HtmlDocument();
                var List = base.SMS_ReportPOSPaymentTransation(type, SearchClause).ToList();
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportPOSPsymentTransation_Eng.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportPOSPsymentTransation_Urd.html";
                }
                AccountNumber = objSearch.AccountNumber;
                if (AccountNumber != null)
                {
                    AccountTittle1 = GetGeneralLedger().Where(p => p.LedgerAccount == AccountNumber).Select(p => p.Gen_Led_Tiltle).FirstOrDefault();
                }
                else
                {
                    AccountTittle1 = "ALL";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("M/dd/yyyy"));
                myString = myString.Replace("{Startdate}", objSearch.DateStart);
                myString = myString.Replace("{Enddate}", objSearch.DateEnd);
                myString = myString.Replace("{DepartmentTittle1}", AccountTittle1);
                IssueDate = DateTime.Now.ToShortDateString();

                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.CreatedAt.Value.ToShortDateString() + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.POSPaymentCode + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.CardNumber + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.UserName + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.PaymentAmount + "</td> ";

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
                        TotalAmount = TotalAmount + Convert.ToInt64(entry.PaymentAmount);
                    }
                    myString = myString.Replace("{ReportNo}", "RPTPOS02");
                    myString = myString.Replace("{TotalAmount}", TotalAmount.ToString());
                    string TotalAmountInWords = base.changeToWords((Math.Floor(Convert.ToDecimal(TotalAmount * 100)) / 100).ToString(), false);
                    if (Culture == "en-US")
                    {
                        TotalAmountInWords = TotalAmountInWords + " Only";
                    }
                    else
                    {
                        TotalAmountInWords = " صرف " + TotalAmountInWords;
                    }
                    myString = myString.Replace("{TotalAmountInWords}", TotalAmountInWords);

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTPOS02";
                objPdf.HtmlToPDFReportAccTrans(ReportNo, myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTPOS02";
                reader.Close();
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.ShopName> GetShopName()
        {
            return base.GetShopName();
        }

        public new List<Entity.GeneralLedgerAccount> GetGeneralLedger()
        {
            return base.GetGeneralLedger();
        }

        public new List<Entity.SMS_GetAllPOSPaymentDetail_Result> GetAllPOSPaymentByMasterId(int? id)
        {
            try
            {
                return base.GetAllPOSPaymentByMasterId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeletePOSPayment(int Id ,string CardNumber ,string GLAccNo ,int UserID)
        {
            try
            {
                return base.DeletePOSPayment(Id , CardNumber, GLAccNo, UserID);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion POS Payments

        #region POSCardActivation

        public int POSCardActivationAddEdit(BusinessObject.Module.POS.POSCardActivation Obj_, int UserId, out int Id)
        {
            try
            {
                return base.POSCardActivationAddEdit(Obj_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        //public new bool DeletePOSCardIssuance(int Id)
        //{
        //    try
        //    {
        //        return base.DeletePOSCardIssuance(Id);
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}

        //public new List<Entity.SMS_GetALLPOSCardIssuance_Result> GetAllPOSCardIssuance()
        //{
        //    try
        //    {
        //        return base.GetAllPOSCardIssuance();
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        return null;
        //    }
        //}

        public new string GetPOSCardActivationCount()
        {
            try
            {
                return base.GetPOSCardActivationCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.POSCardActivation GetPOSCardActivationbyID(int? id)
        {
            try
            {
                return base.GetPOSCardActivationbyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        //public new BusinessObject.Module.POS.POSCardIssuance GetFetchData(string Number, string Type)
        //{
        //    return base.GetFetchData(Number, Type);
        //}

        //public new string POSCardIssuanceStatusChange(List<BusinessObject.CommonID> myDeserializedObjList, string type_, int id)
        //{
        //    string message = type_ == "Change Status" ? "You can not change status of your own user" : "You can not delete your own user";
        //    //  Entity.User user__ = (Entity.User)System.Web.HttpContext.Current.Session[Resources.AdminSessionUsers];
        //    foreach (var item in myDeserializedObjList)
        //    {
        //        if (Convert.ToInt32(item.Id) == id)
        //        {
        //            return message;
        //            break;
        //        }
        //    }
        //    base.POSCardIssuanceStatusChange(myDeserializedObjList, type_, id);
        //    return "true";
        //}

        //public new List<BusinessObject.Module.POS.POSCardIssuance> GetJamiaListbyDepart(int id)
        //{
        //    try
        //    {
        //        return base.GetJamiaListbyDepart(id);
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        return null;
        //    }
        //}

        //public new List<Entity.AccountType> GetAccountType()
        //{
        //    return base.GetAccountType();
        //}

        #endregion POSCardActivation
    }
}
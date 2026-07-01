using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
    public sealed class PaymentLoan : DataAccess.Module.Settings.PaymentLoan
    {
        public new string GetPaymentLoanCount()
        {
            try
            {
                return base.GetPaymentLoanCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetIssuanceProcess_ReceivedAmount_Result> GetIssuanceProcessDetailAmount(string IssuanceNumber)
        {
            try
            {
                return base.GetIssuanceProcessDetailAmount(IssuanceNumber);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new int UpdatePaymentLoans(Entity.PaymentLoan Payment_, int UserId , string IssuanceNumber)
        {
            try
            {
                return base.UpdatePaymentLoans(Payment_, UserId, IssuanceNumber);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllIssuancePaymentMaster_Result> GetAllIssuancePayment()
        {
            try
            {
                return base.GetAllIssuancePaymentMaster();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.OrderReceipt PaymentLoanTransactionReportPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string path_Header = "";
                string header_ = "";
                string footer_ = "";
                string path_Footer = "";
                string IssueDate = "";
                string DepartmentTittle = "";
                int DepartmentId = 0;
                var textAlign = "text-align:left;";
                var DepartmentTittle1 = "";
                var htmlDocument = new HtmlDocument();

                var List = base.GetAllLoanPaymentTransaction(type, SearchClause);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                DepartmentId = objSearch.Department;
                if (DepartmentId > 0)
                {
                    DepartmentTittle1 = GetAllDepartments().Where(p => p.DepartmentId == DepartmentId).Select(p => p.Title).FirstOrDefault();
                }
                else
                {
                    DepartmentTittle1 = "ALL";
                }
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/LoanPaymentTransactionReport.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/LoanPaymentTransactionReport_Urdu.html";
                    path_Header = FolderPath + "OrderPrintTemplete/LoanPaymentTransactionReportHeader_Urdu.html";
                    path_Footer = FolderPath + "OrderPrintTemplete/LoanPaymentTransactionReportFooterUrdu.html";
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
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToShortDateString());               
                IssueDate = DateTime.Now.ToShortDateString();
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {

                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4%\">" + counter + "</td> ";                        
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.PaymentIssuanceNo + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.PaymentReceivedDate.Value.ToShortDateString() + "</td> ";

                      

                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.PaymentIssuanceProcess + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.PaymentTotalIssuance + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.PaymentPaidAmount.Value.ToString("0.00") + "</td> ";


                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.PaymentCurrentAmount + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.PaymentTotalReceivedAmount + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.PaymentBalanceAmount + "</td> ";

                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.PaymentPayerName + "</td> ";
                        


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


                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();
                //Gererate PDF
                string PathFolder = "IssuanceItemPrint";
                string ReportNo = "RPTLPT01";
                objPdf.HtmlToPDFLoanPaymentTransactionReport("RPTLPT01", myString, PathFolder, ReportNo, IssueDate, header_, footer_, objSearch);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTLPT01";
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

        public string PaymentLoanTransactionFilterClause(BusinessObject.Module.ReportFilters.SearchFilter objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1 = 1 ";

                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND cast(PaymentReceivedDate as Date) Between cast('" + objSearch.DateStart + "' as Date) and cast('" + objSearch.DateEnd + "' as Date)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateStart)))
                {
                    SearchClause += " AND cast(PaymentReceivedDate as Date) = cast('" + objSearch.DateStart + "' as Date)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND cast(PaymentReceivedDate as Date) = cast('" + objSearch.DateEnd + "' as Date)";
                }

                if (objSearch.Department != 0)
                {
                    SearchClause += " AND Dpt.DepartmentId =" + objSearch.Department;
                }
                if (!(string.IsNullOrEmpty(objSearch.RequestNumber)))
                {
                    SearchClause += " AND PaymentIssuanceNo = '" + objSearch.RequestNumber + "'";
                }
                return SearchClause;
            }
            catch (Exception)
            {

                return null;
            }
        }

    }
}

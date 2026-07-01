using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BusinessLogic.Module.JournalVoucher
{
    public sealed class MonthlySalaryTransfer : DataAccess.Module.JournalVoucher.MonthlySalaryTransfer
    {
        #region MonthlySalaryTransfer

        public int AddEditMonthlySalaryTrans(BusinessObject.Module.JournalVoucher.MonthlySalaryTransfer ObjMST_, int UserId, out int Id)
        {
            try
            {
                return base.AddEditMonthlySalaryTrans(ObjMST_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteMonthlySalarayTrans(int Id ,string Accountnum, int CurrentUser)
        {
            try
            {
                return base.DeleteMonthlySalarayTrans(Id , Accountnum, CurrentUser);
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

        public new string GetMonthlySalaryTransCount()
        {
            try
            {
                return base.GetMonthlySalaryTransCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new BusinessObject.Module.JournalVoucher.MonthlySalaryTransfer GetMonthlySalaryTransbyID(int? id)
        {
            try
            {
                return base.GetMonthlySalaryTransbyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllMonthlySalaryTransferDetail_Result> GetAllMonthlyTransferDetailList(int id)
        {
            try
            {
                return base.GetAllMonthlyTransferDetailList(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllMonthlySalaryTransferMaster_Result> GetAllMonthlySalaryTransferMaster()
        {
            try
            {
                return base.GetAllMonthlySalaryTransferMaster();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.OrderReceipt JournalVoucherPrint(int SpecimenSignatureID, string Culture)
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

                var List = base.GetMonthlySalaryTransferDetailPrint(SpecimenSignatureID);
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
                    path_ = FolderPath + "AccountPrintTemplete/ReportJournalVoucher_Urdu.html";
                    path_Header = FolderPath + "AccountPrintTemplete/ReportJournalVoucher_HeaderUrdu.html";
                    path_Footer = FolderPath + "AccountPrintTemplete/ReportJournalVoucher_FooterUrdu.html";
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


                OrderNo = List.Count > 0 ? List[0].MonthlySalaryTransferCode == null ? " " : List[0].MonthlySalaryTransferCode.ToString() : " ";
                OrderDate = List.Count > 0 ? List[0].MonthlySalaryTransferDateTime.Value.ToShortDateString() : DateTime.Now.ToShortDateString();
                Explanation = List.Count > 0 ? List[0].MonthlySalaryTransferNarration == null ? " " : List[0].MonthlySalaryTransferNarration.ToString() : " ";
                
                

                if (recordsContainerNode != null)
                {
                    var innerHtml = "";

                    foreach (var entry in List)
                    {

                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"7%\"style=\"text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"18.6%\" style=\"text-align:center;\">" + entry.MonthlySalaryAccountNo + "</td> ";                 
                        innerHtml += "<td  width=\"10.6%\" style=\"text-align:center;\">" + entry.MonthlySalaryAccountTitle + "</td> ";
                        innerHtml += "<td width=\"10.6%\"  style=\"text-align:center;\">" + entry.MonthlySalaryTransferAmount + "</td> ";
                        innerHtml += "<td width=\"10.6%\"  style=\"text-align:center;\">" + entry.MonthlySalaryTransferType + "</td> ";
                        innerHtml += "</tr>";
                        counter++;
                    }

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();
                //Gererate PDF
                string PathFolder = "AccountPrint";
                objPdf.HtmlToPDFJournalVoucherReport("RPTJVS01", myString, PathFolder, ReportNo, OrderDate, ReceiptNo, OrderNo, CompanyName, Explanation, DepartmentName,  header_, footer_);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTJVS01";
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

        #endregion MonthlySalaryTransfer      
    }
}

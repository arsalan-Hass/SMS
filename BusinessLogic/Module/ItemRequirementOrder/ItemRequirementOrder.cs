using HtmlAgilityPack;
using NReco.PdfGenerator;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BusinessLogic.Module.ItemRequirementOrder
{
    public sealed class ItemRequirementOrder : DataAccess.Module.ItemRequirementOrder.ItemRequirementOrder
    {
        public new string GetItemRequirementOrderCount()
        {
            try
            {
                return base.GetItemRequirementOrderCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new int IssuanceRequirementItem(BusinessObject.Module.ItemRequirementOrder.ItemItemRequirementOrder IssuanceReceiptItem_, string List, int UserId, string MergeOrderId)
        {

            try
            {
                List<BusinessObject.IssuanceRequirementItem> myDeserializedObjList = (List<BusinessObject.IssuanceRequirementItem>)Newtonsoft.Json.JsonConvert.DeserializeObject(List, typeof(List<BusinessObject.IssuanceRequirementItem>));
                string IsssuanceRequirement = CommonFunctions.IssuanceRequirementListToXml(myDeserializedObjList);
                return base.IssuanceRequirementItem(IssuanceReceiptItem_, IsssuanceRequirement, UserId, MergeOrderId);
                // return "true";

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }


        }

        public new List<Entity.GetLastItemRQOrderNumDetail_Result> GetLastItemRQOrderNumDetail(int? Id , int? RqDepartmentId)
        {
            try
            {
                return base.GetLastItemRQOrderNumDetail(Id, RqDepartmentId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new int UpdateItemRequirementOrder(BusinessObject.Module.ItemRequirementOrder.ItemItemRequirementOrder obj, string List, int UserId)
        {
            try
            {
                List<BusinessObject.ItemRequirementOrder> myDeserializedObjList = (List<BusinessObject.ItemRequirementOrder>)Newtonsoft.Json.JsonConvert.DeserializeObject(List, typeof(List<BusinessObject.ItemRequirementOrder>));
                string ItemRequirement = CommonFunctions.ItemRequirementToXml(myDeserializedObjList);
                return base.UpdateItemRequirementOrder(obj, ItemRequirement, UserId);
                // return "true";

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }          
        }

        public new bool DeleteItemRequirementOrder(int Id)
        {
            try
            {
                return base.DeleteItemRequirementOrder(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllRequirementItemOrderMaster_Result> GetAllRequirementOrderMaster()
        {
            try
            {
                return base.GetAllRequirementOrderMaster();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool UpdateReqApproveQty(int Id, string Quantity, string OrderId)
        {
            try
            {
                return base.UpdateReqApproveQty(Id, Quantity, OrderId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteIssuanceReqDetailItem(int Id, int POMId)
        {
            try
            {
                return base.DeleteIssuanceReqDetailItem(Id, POMId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt ItemsRequirementOrder(string ID, Entity.User User, string Culture)
        {
            try
            {
                int counter = 1;
                string path_ = "";
                string OrderNo = "";
                string OrderDate = "";
                string ReceiptNo = "";
                string DepartmentName = "";
                string Requestby = "";
                string CompanyName = "";
                string path_Header = "";
                string path_Footer = "";
                string header_ = "";
                string footer_ = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();

                var List = base.GetOrderRequirementForPrint(ID);
                var myString = "";
                Int32 RequirementsitemMasterID = Convert.ToInt32(ID);
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/ItemRequirementOrder.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/ItemRequirementOrder_Urdu.html";
                    path_Header = FolderPath + "OrderPrintTemplete/ItemRequirementOrder_HeaderUrdu.html";
                    path_Footer = FolderPath + "OrderPrintTemplete/ItemRequirementOrder_FooterUrdu.html";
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


                OrderNo = List[0].RQRequestNumber.ToString();
                OrderDate = List[0].RequestDate.Value.ToShortDateString();
                ReceiptNo = List[0].RQItemReceiptNo.ToString();
                DepartmentName = List[0].Department.ToString();
                Requestby = List[0].Requestby.ToString();
                CompanyName = List[0].ResponseName;
                decimal TotalAmount = Math.Round(Convert.ToDecimal(List.Where(x => x.RequirementsitemMasterID == RequirementsitemMasterID && x.RQIsDeleted == false).Select(x => x.OrderTotal).Sum()),2);              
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
                        innerHtml += "<td  width=\"18.6%\" style=\"text-align:center;\">" + entry.RQRequestQuantity + "</td> ";
                        innerHtml += "<td width=\"18.6%\" style=\"text-align:center;\">" + entry.UnitMeasures + "</td> ";
                        innerHtml += "<td width=\"18.6%\" style=\"text-align:center;\">" + entry.Price + "</td> ";
                        innerHtml += "</tr>";
                        counter++;
                    }

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "OrderPrint";
                string ReportNo = " RPTRQ01 ";
                objPdf.HtmlToPDFItemReqOrderReport("RPTRQ01", myString, PathFolder, ReportNo, OrderDate ,ReceiptNo, OrderNo ,CompanyName, DepartmentName ,TotalAmountInWords ,TotalAmount.ToString("0.00"), header_, footer_);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTRQ01";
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

        public BusinessObject.OrderReceipt ItemsRequirementOrderList(string ID, Entity.User User, string Culture)
        {
            try
            {
                int counter = 1;
                string path_ = "";
                string OrderNo = "";
                string OrderDate = "";
                string ReceiptNo = "";
                string DepartmentName = "";
                string Requestby = "";
                string CompanyName = "";
                string path_Header = "";
                string path_Footer = "";
                string header_ = "";
                string footer_ = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();

                var List = base.GetOrderRequirementForPrint(ID);
                var myString = "";
                Int32 RequirementsitemMasterID = Convert.ToInt32(ID);
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/ItemRequirementOrder.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/ItemRequirementOrder_Urdu.html";
                    path_Header = FolderPath + "OrderPrintTemplete/ItemRequirementOrder_HeaderUrdu.html";
                    path_Footer = FolderPath + "OrderPrintTemplete/ItemRequirementOrder_FooterUrdu.html";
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


                OrderNo = List[0].RQRequestNumber.ToString();
                OrderDate = List[0].RequestDate.Value.ToShortDateString();
                ReceiptNo = List[0].RQItemReceiptNo.ToString();
                DepartmentName = List[0].Department.ToString();
                Requestby = List[0].Requestby.ToString();
                CompanyName = List[0].ResponseName;
                decimal TotalAmount = Math.Round(Convert.ToDecimal(List.Where(x => x.RequirementsitemMasterID == RequirementsitemMasterID && x.RQIsDeleted == false).Select(x => x.OrderTotal).Sum()), 2);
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
                        innerHtml += "<td  width=\"10.6%\" style=\"text-align:center;\">" + entry.RQRequestQuantity + "</td> ";
                        innerHtml += "<td width=\"10.6%\" style=\"text-align:center;\">" + entry.UnitMeasures + "</td> ";
                        innerHtml += "<td width=\"10.6%\" style=\"text-align:center;\">" + entry.Price + "</td> ";
                        innerHtml += "</tr>";
                        counter++;
                    }

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "OrderPrint";
                string ReportNo = "RPTRQ0123";
                objPdf.HtmlToPDFItemReqOrderReport("RPTRQ0123", myString, PathFolder, ReportNo, OrderDate, ReceiptNo, OrderNo, CompanyName, DepartmentName, TotalAmountInWords, TotalAmount.ToString("0.00"), header_, footer_);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTRQ0123";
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

        public List<Entity.GetAllItemRequirementMaster_Result> GetAllItemRequirementMaster(string StartDate, string EndDate)
        {
            try
            {
                string Search = "";
                if (StartDate == "" && EndDate == "")
                    Search = "where 1=1 And RIOD.RQIsDeleted = 0";
                if (StartDate != "" && EndDate == "")
                    Search = "where cast(RIOM.RqCreatedDate as date) ='" + StartDate + "'";
                if (StartDate == "" && EndDate != "")
                    Search = "where cast(RIOM.RqCreatedDate as date) ='" + EndDate + "'";
                if (StartDate != "" && EndDate != "")
                    Search = "where cast(RIOM.RqCreatedDate as date) between'" + StartDate + "'and'" + EndDate + "'";


                return base.GetAllItemRequirementMaster(Search);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.GetAllItemRequirementDetail_Result> GetAllItemRequirementMasterById(int? id)
        {
            try
            {
                return base.GetAllItemRequirementMasterById(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

    }
  
}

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

namespace BusinessLogic.Module.PurchaseOrder
{
    public sealed class PurchaseOrder : DataAccess.Module.PurchaseOrder.PurchaseOrder
    {
        #region Add/Update/Delete

        public new int UpdatePurchaseOrder(BusinessObject.Module.PurchaseOrder.PurchaseOrder obj, int UserId , out string RequestNumber)
        {
            RequestNumber = "";
            try
            {
                return base.UpdatePurchaseOrder(obj, UserId,out RequestNumber);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new int UpdatePurchaseAdjOrder(BusinessObject.Module.PurchaseOrder.PurchaseOrder obj, int UserId)
        {
            try
            {
                return base.UpdatePurchaseAdjOrder(obj, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new int ItemReceiveOrder(List<BusinessObject.ItemReceivedOrder> myDeserializedObjList, string type_, int UserId)
        {

            try
            {
                return base.ItemReceiveOrder(myDeserializedObjList, type_, UserId);
                // return "true";

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }

          
            }

        

        public new bool DeletePurchaseItem(int Id)
        {
            try
            {
                return base.DeletePurchaseItem(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeletePurchaseDetailIssuanceItem(int Id, int POMId , string SupplierTypes)
        {
            try
            {
                return base.DeletePurchaseDetailIssuanceItem(Id, POMId, SupplierTypes);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


        public new bool UpdateOrder(int Id, string Quantity, string type , string UnitPrice , int UnitId,string OrderId)
        {
            try
            {
                return base.UpdateOrder(Id, Quantity, type, UnitPrice, UnitId,OrderId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool UpdateServiceOrder(int Id, string Quantity, string type, string UnitPrice, int UnitId, string OrderId)
        {
            try
            {
                return base.UpdateServiceOrder(Id, Quantity, type, UnitPrice, UnitId, OrderId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool UpdateAssetOrder(int Id, string Quantity, string type, string UnitPrice, int UnitId, string OrderId)
        {
            try
            {
                return base.UpdateAssetOrder(Id, Quantity, type, UnitPrice, UnitId, OrderId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool UpdateAdjustmentOrder(int Id, string Quantity, string type, string UnitPrice, int UnitId, string OrderId , string OldQuantity)
        {
            try
            {
                return base.UpdateAdjustmentOrder(Id, Quantity, type, UnitPrice, UnitId, OrderId , OldQuantity);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool UpdateSupplier(string Id, string Supplier,string AdvanceAmount , string Remarks)
        {
            try
            {
                return base.UpdateSupplier(Id, Supplier, AdvanceAmount , Remarks);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool UpdateAmoutCharges(string OrderNum,string OrderType ,string FarePrice, string LaborPrice, string CommissionPrice, string MiscellaneousPrice,string DiscountPrice)
        {
            try
            {
                return base.UpdateAmoutCharges(OrderNum, OrderType, FarePrice, LaborPrice, CommissionPrice, MiscellaneousPrice, DiscountPrice);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllItems_Result> GetAllItems()
        {
            try
            {
                return base.GetAllItems();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.Item GetItembyId(int? id)
        {
            try
            {
                return base.GetItembyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion



        #region Update Status
        public new string OrderStatusUpdate(string Status, string Id, int UserId)
        {
            try
            {
                return base.OrderStatusUpdate(Status, Id, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string ItemStatusUpdate(string Status, int Id, int UserId , int ItemId)
        {
            try
            {
                return base.ItemStatusUpdate(Status, Id, UserId, ItemId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string UpdatePendingOrder(string Status, int Id, int UserId)
        {
            try
            {
                return base.UpdatePendingOrder(Status, Id, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        public new string GetPurchaseOrderCount()
        {
            try
            {
                return base.GetPurchaseOrderCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetLastPOOrderNumDetail_Result> GetLastPOOrderNumDetail(int? Id, int? DepartmentId, string ItemOrderType)
        {
            try
            {
                return base.GetLastPOOrderNumDetail(Id, DepartmentId, ItemOrderType);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetTopThreePOAndIssuanceDetail_Result> GetTopThreePOorderDetail(int? Id, string ItemOrderType)
        {
            try
            {
                return base.GetTopThreePOorderDetail(Id, ItemOrderType);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetTopThreeIssuanceOrderDetail_Result> GetTopThreeIssuanceOrderDetails(int? Id, string ItemOrderType)
        {
            try
            {
                return base.GetTopThreeIssuanceOrderDetails(Id, ItemOrderType);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new string GetPurchaseOrderAdjustmentCount()
        {
            try
            {
                return base.GetPurchaseOrderAdjustmentCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllPurchaseMasterOrder_Result> GetAllPurchaseMasterList()
        {
            try
            {
                return base.GetAllPurchaseMasterList();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllGenerateDetailOrder_Result> GetAllGenerateDetailList(string MergeId)
        {
            try
            {

                return base.GetAllGenerateDetailList(MergeId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllApprovedForFinanceDetailOrder_Result> GetAllApprovedForFinanceDetailOrderList(string MergeId)
        {
            try
            {

                return base.GetAllApprovedForFinanceDetailOrderList(MergeId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllPurchaseOrderMaster_Result> GetAllPurchaseOrderMaster()
        {
            try
            {
                return base.GetAllPurchaseOrderMaster();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string PaymentProcessUpdate(string Id)
        {
            try
            {
                return base.PaymentProcessupdates(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #region Appove Order

        public new List<Entity.GetAllApproveOrder_Result> GetAllApproveOrderList()
        {
            try
            {
                return base.GetAllApproveOrderList();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllGenerateMasterOrder_Result> GetAllGenerateOrderList()
        {
            try
            {
                return base.GetAllGenerateOrderList();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllApprovedForFinanceOrder_Result> GetAllApprovedForFinanceOrderList()
        {
            try
            {
                return base.GetAllApprovedForFinanceOrderList();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetTopPendingOrders_Result> GetTop5PendingOrderList()
        {
            try
            {
                return base.GetTop5PendingOrderList();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllApproveDetailOrder_Result> GetAllApproveDetailList(string id)
        {
            try
            {

                return base.GetAllApproveDetailList(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
      

        #endregion

        #region Received Order

        public new List<Entity.GetAllReceivedOrder_Result> GetAllReceivedOrderList()
        {
            try
            {
                return base.GetAllReceivedOrderList();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllReceivedDetailOrder_Result> GetAllReceivedDetailList(string id)
        {
            try
            {

                return base.GetAllReceivedDetailList(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllReceivedDetailOrderByInvNumber_Result> GetAllReceivedDetailOrderByInvNumber(string id)
        {
            try
            {

                return base.GetAllReceivedDetailOrderByInvNumber(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Payment Order

        public new List<Entity.GetAllPaymentOrder_Result> GetAllPaymentOrderList(string InvNum)
        {
            try
            {
                return base.GetAllPaymentOrderList(InvNum);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllPaymentDetailOrder_Result> GetAllPaymentDetailList(string id)
        {
            try
            {

                return base.GetAllPaymentDetailList(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllPaymentOrderByInvNum_Result> GetAllPaymentOrdersByInvNum()
        {
            try
            {
                return base.GetAllPaymentOrdersByInvNum();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Pending Order
        public new List<Entity.GetAllPendingOrders_Result> GetAllPendingOrder(string SearchID)
        {
            try
            {
                return base.GetAllPendingOrder(SearchID);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllPendingOrderDetail_Result> GetAllPendingOrderDetail(int id , string _SessionId)
        {
            try
            {

                return base.GetAllPendingOrderDetail(id, _SessionId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        public new List<Entity.GetTopReceipt_Result> GetToReceiptList()
        {
            try
            {
                return base.GetToReceiptList();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new Entity.PurchaseOrderMaster GetMasterOrder(int? id)
        {
            return base.GetMasterOrder(id);
            
        }
        public new string UpdateComments(int ItemId, int PurchasedetailId, string Remarks ,string SupplierTypes)
        {
            try
            {
                return base.UpdateComments(ItemId, PurchasedetailId, Remarks , SupplierTypes);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #region Order PDF Generate

        public BusinessObject.OrderReceipt GetOrderDatailForPrint(string ID, string Type, Entity.User User,string Culture)
        {
            try
            {
                BusinessObject.OrderReceipt objPdf = new BusinessObject.OrderReceipt();
                if (Type == "PendingApproval")
                    objPdf = PendingApproval(ID, Type, User, Culture);
                else if (Type == "ApprovePurchase")
                    objPdf = ApprovalPurchase(ID, Type, User, Culture);
                else if (Type == "Received")
                    objPdf = ReceivedPurchase(ID, Type, User, Culture);
                else if (Type == "Payment")
                    objPdf = PaymentApproved(ID, Type, User, Culture);
                else if (Type == "PendingOrders")
                    objPdf = PendingOrder(ID, Type, User, Culture);
                else if (Type == "Generate")
                    objPdf = GenerateOrder(ID, Type, User, Culture);
                else if (Type == "ApprovedForFinanace")
                    objPdf = ApprovedForFinanaceReport(ID, Type, User, Culture);

                return objPdf;
            }
            catch (Exception e)
             {
                ExceptionHandlerEmail(User.Email, e.Message.ToString());
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        //For Pending approval Receipt
        public BusinessObject.OrderReceipt PendingApproval(string ID, string Type, Entity.User User,string Culture)
        {
            try
            {
                int counter = 1;
                string path_ = "";
                string OrderDatePA = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();

                var List = base.GetPendingApprovalPrintDetail(ID);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/PendingApproval.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/PendingApproval_Urdu.html";
                    textAlign = "text-align:right;";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                if (List[0].SupplierTypes == "Goods")
                {
                    myString = myString.Replace("{PendingApprovalHeaderTitile}", "ضم شدہ خریداریاں");
                }
                else if (List[0].SupplierTypes == "Services")
                {
                    myString = myString.Replace("{PendingApprovalHeaderTitile}", "ضم شدہ سروسز");
                }
                else
                {
                    myString = myString.Replace("{PendingApprovalHeaderTitile}", "ضم شدہ مرمت");
                }
                myString = myString.Replace("{MergeOrderID}", List[0].MergeOrderID);
                myString = myString.Replace("{Requestby}", List[0].Requestby);
                //if (Culture == "en-US")
               // {
                    OrderDatePA = List[0].OrderDate.Value.ToShortDateString();
                //}
                //else { OrderDatePA = ConvertToEasternArabicNumerals(List[0].OrderDate.Value.ToString("MM/dd/yyyy")); }
                myString = myString.Replace("{Orderdate}", OrderDatePA);
                myString = myString.Replace("{TotalAmount}", (Math.Floor(Convert.ToDecimal(List[0].OrderTotal * 100)) / 100).ToString());
                string TotalAmountInWords = base.changeToWords((Math.Floor(Convert.ToDecimal(List[0].OrderTotal * 100)) / 100).ToString(), false);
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
                        innerHtml += "<td  width=\"10.0%\" style =\"text-align:center;\">" + entry.RequestNumber + "</td> ";
                        if (Culture == "en-US")
                        {
                            innerHtml += "<td  width=\"18.6%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemsEn + "</td> ";
                        }
                        else
                        {
                            innerHtml += "<td  width=\"18.6%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemsUr + "</td> ";
                        }
                        innerHtml += "<td  width=\"15.0%\" style=\"text-align:center;\">" + entry.RequestQuantity + "</td> ";
                        innerHtml += "<td  width=\"15.0%\" style=\"text-align:center;\">" + entry.ApprovedQuantity + "</td> ";
                        innerHtml += "<td  width=\"15.0%\" style=\"text-align:ltr;\">" + entry.UnitMeasures + "</td> ";
                        innerHtml += "<td  width=\"11.6%\" style=\"text-align:center;\">" + Math.Floor(entry.Rate * 100) / 100 + "</td> ";
                        innerHtml += "<td  width=\"18.6%\" style=\"text-align:center;\">" + (Math.Floor(Convert.ToDecimal(entry.TotalAmountItems * 100)) / 100).ToString() + "</td> ";
                        innerHtml += "</tr>";
                        counter++;
                    }
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "OrderPrint";
                string ReportNo = " RPTPUR02 ";
                objPdf.HtmlToPDF("RPTPUR02", myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTPUR02";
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

        //For Approval Purchase Receipt
        public BusinessObject.OrderReceipt ApprovalPurchase(string ID, string Type, Entity.User User, string Culture)
        {
            try
            {
                int counter = 1;
                string path_ = "";
                string OrderDateAP = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();

                var List = base.GetApprovedPrintDetail(ID);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/ApprovePurchase.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/ApprovePurchase_Urdu.html";
                    textAlign = "text-align:right;";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{OrderNo}", List[0].RequestNumber);
                myString = myString.Replace("{Fare}", List[0].Fare.ToString());
                myString = myString.Replace("{Labor}", List[0].Labor.ToString());
                myString = myString.Replace("{Commission}", List[0].Commission.ToString());
                myString = myString.Replace("{Miscellaneous}", List[0].Miscellaneous.ToString());
                myString = myString.Replace("{Requestby}", List[0].RequestBy);
                myString = myString.Replace("{Approvedby}", List[0].ApprovedBy);
                myString = myString.Replace("{CreatedBy}", User.FirstName + " " + User.LastName);
                myString = myString.Replace("{FinalApprovedby}", User.FirstName + " " + User.LastName);
               // if (Culture == "en-US")
               // {
                    OrderDateAP = List[0].OrderDate.Value.ToShortDateString();
               // }
               // else { OrderDateAP = ConvertToEasternArabicNumerals(List[0].OrderDate.Value.ToString("MM/dd/yyyy")); }
                myString = myString.Replace("{Orderdate}", OrderDateAP);
                myString = myString.Replace("{TotalAmount}", (Math.Floor(Convert.ToDecimal(List[0].GrandTotal * 100)) / 100).ToString());
                string TotalAmountInWords = base.changeToWords((Math.Floor(Convert.ToDecimal(List[0].GrandTotal * 100)) / 100).ToString(), false);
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
                            innerHtml += "<td  width=\"18.6%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemsUr + "</td> ";
                        }
                        innerHtml += "<td  width=\"12.6%\" style=\"text-align:center;\">" + entry.RequestQuantity + "</td> ";
                        innerHtml += "<td  width=\"15.6%\" style=\"text-align:ltr;\">" + entry.UnitMeasures + "</td> ";
                        innerHtml += "<td width=\"11.6%\" style=\"text-align:center;\">" + entry.OldRate  + "</td> ";
                        innerHtml += "<td  width=\"13.6%\" style=\"text-align:center;\">" + entry.RecievedQuantity + "</td> ";
                        innerHtml += "<td width=\"11.6%\" style=\"text-align:center;\">" + entry.Rate  + "</td> ";
                        innerHtml += "<td width=\"15.6%\" style=\"text-align:center;\">" + (Math.Floor(Convert.ToDecimal(entry.TotalAmountItems * 100)) / 100).ToString() + "</td> ";
                        innerHtml += "</tr>";
                        counter++;
                    }

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "OrderPrint";
                string ReportNo = " RPTPUR04 ";
                objPdf.HtmlToPDF("RPTPUR04", myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTPUR04" ;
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

        //For Received Purchase Receipt
        public BusinessObject.OrderReceipt ReceivedPurchase(string ID, string Type, Entity.User User, string Culture)
        {
            try
            {
                int counter1 = 1;
                string path_ = "";
                string OrderDateRO = "";
                string path_Footer = "";
                string footer_ = "";
                string path_Header = "";
                string path_ChildHeader = "";
                string header_ = "";
                string Childheader_ = "";
                string DepartmentName = "";
                string SupplierName = "";
                string OrderNo = "";
                string InvoiceNumber = "";
                string CompanyName = "";
                var textAlign = "text-align:left;";
                var myString1 = "";
                var FinalmyString = "";
                var innerHtml1 = "";
                var innerHtml = "";
                decimal TotalAmount = 0;
                decimal OrderTotalAmount = 0;
                decimal OrderTotalAmountCharges = 0;
                string TotalAmountInWords = "";
                string HeaderReportType = "منظوری  برائے ادائیگی";
                var htmlDocument = new HtmlDocument();
                               
                var List = base.GetPendingPaymentPrintDetail(ID);
               
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/ReceivedOrder.html";
                else
                {

                    path_ = FolderPath + "OrderPrintTemplete/ReceivedOrder_Urdu.html";
                    path_ChildHeader = FolderPath + "OrderPrintTemplete/ReceivedOrder_HeaderChildUrdu.html";
                    path_Header = FolderPath + "OrderPrintTemplete/ReceivedOrder_HeaderUrdu.html";
                    path_Footer = FolderPath + "OrderPrintTemplete/ReceivedOrder_FooterUrdu.html";

                    textAlign = "text-align:right;";

                    System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    header_ = header.ReadToEnd();

                    System.IO.StreamReader footer = new System.IO.StreamReader(path_Footer);
                    footer_ = footer.ReadToEnd();

                }
                foreach (var entry in List)
                {
                    if (OrderNo != entry.RequestNumber.ToString())
                    {
                        System.IO.StreamReader Childheader = new System.IO.StreamReader(path_ChildHeader);
                        Childheader_ = Childheader.ReadToEnd();

                        //System.IO.StreamReader reader = new System.IO.StreamReader(path_ChildHeader);
                        //string readFile = reader.ReadToEnd();

                        htmlDocument.LoadHtml(Childheader_);
                        var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                        myString = Childheader_;
                        OrderDateRO = List[0].OrderDate.Value.ToShortDateString();

                        //OrderNo = List[0].RequestNumber.ToString();
                        OrderNo = entry.RequestNumber.ToString();
                        InvoiceNumber = List[0].InvoiceNumber.ToString();
                        DepartmentName = List[0].Department.ToString();
                        CompanyName = List[0].ResponseName;
                        SupplierName = List[0].Supplier.ToString();

                        //TotalAmount = Math.Round(Convert.ToDecimal(List.Select(x => x.TotalAmountItems).Sum()), 2);
                        //TotalAmount = Math.Round(Convert.ToDecimal(List[0].GrandTotal),2);
                        OrderTotalAmount = Math.Round(Convert.ToDecimal(List.Where(x => x.RequestNumber == entry.RequestNumber).Select(x => x.TotalAmountItems).Sum()), 2);
                        OrderTotalAmountCharges = Math.Round(Convert.ToDecimal(List.Where(x => x.RequestNumber == entry.RequestNumber).Select(x => x.Fare + x.Labor + x.Commission + x.Miscellaneous - x.TotalDiscount).FirstOrDefault()), 2) + OrderTotalAmount;
                        TotalAmount += Math.Round(Convert.ToDecimal(OrderTotalAmountCharges), 2);
                        TotalAmountInWords = base.changeToWords(TotalAmount.ToString("0.00"), false);
                        if (Culture == "en-US")
                        {
                            TotalAmountInWords = TotalAmountInWords + " Only";
                        }
                        else
                        {
                            TotalAmountInWords = " صرف " + TotalAmountInWords;
                        }
                        if (recordsContainerNode != null)
                        {

                            innerHtml += "<tr>";
                            innerHtml += "<td  width=\"5%\">" + counter1 + "</td> ";
                            innerHtml += "<td width=\"11%\" style=\"text-align:center; font-weight:bold\">" + entry.RequestNumber + "</td> ";
                            innerHtml += "<td width=\"10%\" style=\"text-align:center;\">" + OrderDateRO + "</td> ";
                            innerHtml += "<td width=\"11%\" style=\"text-align:center;\">" + entry.Department + "</td> ";
                            innerHtml += "<td width=\"10%\" style=\"text-align:center;\">" + entry.SectionName + "</td> ";
                            innerHtml += "<td width=\"11%\" style=\"text-align:center;\">" + OrderTotalAmount + "</td> ";
                            innerHtml += "<td width=\"6%\" style=\"text-align:center;\">" + entry.Fare + "</td> ";
                            innerHtml += "<td width=\"7%\" style=\"text-align:center;\">" + entry.Labor + "</td> ";
                            innerHtml += "<td width=\"6%\" style=\"text-align:center;\">" + entry.Commission + "</td> ";
                            innerHtml += "<td width=\"6%\" style=\"text-align:center;\">" + entry.Miscellaneous + "</td> ";
                            innerHtml += "<td width=\"7%\" style=\"text-align:center;\">" + entry.TotalDiscount + "</td> ";
                            innerHtml += "<td width=\"13%\" style=\"text-align:center;\">" + OrderTotalAmountCharges + "</td> ";

                            innerHtml += "</tr>";
                            if (counter1 == 1)
                            {
                                //innerHtml += "<td colspan = 6 </td>";
                            }
                        }
                        recordsContainerNode.InnerHtml += innerHtml;
                        myString = myString.Replace("{td}", innerHtml);
                        innerHtml = "";
                   
                   

                    var RequestNumber = entry.RequestNumber;
                    int counter111 = 1;
                    var List1 = base.GetPendingPaymentPrintDetail(ID).Where(x => x.RequestNumber == RequestNumber).ToList();
                    foreach (var entry1 in List1)
                    {

                        System.IO.StreamReader reader1 = new System.IO.StreamReader(path_);
                        string readFile = reader1.ReadToEnd();
                        htmlDocument.LoadHtml(readFile);
                        var recordsContainerNode1 = htmlDocument.GetElementbyId("itemRow1");
                        myString1 = readFile;
                        myString1 = myString1.Replace("{TotalAmountInWords}", TotalAmountInWords);
                        myString1 = myString1.Replace("{TotalAmount}", TotalAmount.ToString("0.00"));
                        if (recordsContainerNode1 != null)
                        {

                            innerHtml1 += "<tr>";
                            innerHtml1 += "<td  width=\"7%\">" + counter111 + "</td> ";
                            if (Culture == "en-US")
                            {
                                innerHtml1 += "<td  width=\"18.6%\"  style=\"direction: ltr; " + textAlign + "\">" + entry1.ItemsEn + "</td> ";
                            }
                            else
                            {
                                innerHtml1 += "<td  width=\"18.6%\"  style=\"direction: rtl; " + textAlign + "\">" + entry1.ItemsUr + "</td> ";
                            }
                            innerHtml1 += "<td width=\"14.6%\" style=\"text-align:center;\">" + entry1.ApprovedQuantity + "</td> ";
                            innerHtml1 += "<td width=\"14.6%\" style=\"text-align:center;\">" + entry1.RecievedQuantity + "</td> ";
                            innerHtml1 += "<td width=\"9.6%\" style=\"text-align:center;\">" + entry1.UnitMeasures + "</td> ";
                            innerHtml1 += "<td width=\"11.6%\" style=\"text-align:center;\">" + entry1.OldRate + "</td> ";
                            innerHtml1 += "<td width=\"11.6%\" style=\"text-align:center;\">" + entry1.Rate + "</td> ";
                            innerHtml1 += "<td width=\"15.6%\" style=\"text-align:center;\">" + (Math.Floor(Convert.ToDecimal(entry1.TotalAmountItems * 100)) / 100).ToString() + "</td> ";
                            innerHtml1 += "</tr>";
                        }
                       
                        if (List1.Count == counter111)
                        {
                                //innerHtml1 += "<td colspan = 8 </td>";
                        }
                        
                        recordsContainerNode1.InnerHtml += innerHtml1;
                        myString1 = myString1.Replace("{td1}", innerHtml1);
                            if (List1.Count== counter111)//(OrderNo != entry1.RequestNumber.ToString())
                            {
                                innerHtml1 = "";
                            }
                            counter111++;
                        }
                    counter1++;
                    FinalmyString += string.Concat(myString, myString1);
                    }
                }
                                                                                                                                      
                //}
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();
                //Gererate PDF
                string PathFolder = "OrderPrint";
                string ReportNo = " RPTPUR05 ";
                objPdf.HtmlToPDFReceivedOrderReport("RPTPUR05", FinalmyString, PathFolder, ReportNo, InvoiceNumber, OrderDateRO,  OrderNo, CompanyName, DepartmentName, SupplierName, TotalAmountInWords, TotalAmount.ToString("0.00"), header_, footer_, HeaderReportType);
                //objPdf.HtmlToPDF("", , PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTPUR05";
               
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        //For Payment Approved Receipt
        public BusinessObject.OrderReceipt PaymentApproved(string ID, string Type, Entity.User User, string Culture)
        {
            try
            {
                int counter1 = 1;
                string path_ = "";
                string OrderDateRO = "";
                string path_Footer = "";
                string footer_ = "";
                string path_Header = "";
                string path_ChildHeader = "";
                string header_ = "";
                string Childheader_ = "";
                string DepartmentName = "";
                string SupplierName = "";
                string OrderNo = "";
                string InvoiceNumber = "";
                string CompanyName = "";
                var textAlign = "text-align:left;";
                var myString1 = "";
                var FinalmyString = "";
                var innerHtml1 = "";
                var innerHtml = "";
                decimal TotalAmount = 0;
                decimal OrderTotalAmount = 0;
                decimal OrderTotalAmountCharges = 0;
                string TotalAmountInWords = "";
                string HeaderReportType = "زیر التواء ادائیگیاں";
                var htmlDocument = new HtmlDocument();

                var List = base.GetPaymentPrintDetail(ID);

                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/ReceivedOrder.html";
                else
                {

                    path_ = FolderPath + "OrderPrintTemplete/ReceivedOrder_Urdu.html";
                    path_ChildHeader = FolderPath + "OrderPrintTemplete/ReceivedOrder_HeaderChildUrdu.html";
                    path_Header = FolderPath + "OrderPrintTemplete/ReceivedOrder_HeaderUrdu.html";
                    path_Footer = FolderPath + "OrderPrintTemplete/ReceivedOrder_FooterUrdu.html";

                    textAlign = "text-align:right;";

                    System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    header_ = header.ReadToEnd();

                    System.IO.StreamReader footer = new System.IO.StreamReader(path_Footer);
                    footer_ = footer.ReadToEnd();

                }
                foreach (var entry in List)
                {
                    if (OrderNo != entry.RequestNumber.ToString())
                    {
                        System.IO.StreamReader Childheader = new System.IO.StreamReader(path_ChildHeader);
                        Childheader_ = Childheader.ReadToEnd();

                        //System.IO.StreamReader reader = new System.IO.StreamReader(path_ChildHeader);
                        //string readFile = reader.ReadToEnd();

                        htmlDocument.LoadHtml(Childheader_);
                        var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                        myString = Childheader_;
                        OrderDateRO = List[0].OrderDate.Value.ToShortDateString();

                        //OrderNo = List[0].RequestNumber.ToString();
                        OrderNo = entry.RequestNumber.ToString();
                        InvoiceNumber = List[0].InvoiceNumber.ToString();
                        DepartmentName = List[0].Department.ToString();
                        CompanyName = List[0].ResponseName;
                        SupplierName = List[0].Supplier.ToString();

                        //TotalAmount = Math.Round(Convert.ToDecimal(List.Select(x => x.TotalAmountItems).Sum()), 2);
                        OrderTotalAmount = Math.Round(Convert.ToDecimal(List.Where(x => x.RequestNumber == entry.RequestNumber).Select(x => x.TotalAmountItems).Sum()), 2); ;
                        OrderTotalAmountCharges = Math.Round(Convert.ToDecimal(List.Where(x => x.RequestNumber == entry.RequestNumber).Select(x => x.Fare + x.Labor + x.Commission + x.Miscellaneous - x.TotalDiscount).FirstOrDefault()), 2) + OrderTotalAmount;
                        TotalAmount += Math.Round(Convert.ToDecimal(OrderTotalAmountCharges), 2);
                        TotalAmountInWords = base.changeToWords(TotalAmount.ToString("0.00"), false);
                        if (Culture == "en-US")
                        {
                            TotalAmountInWords = TotalAmountInWords + " Only";
                        }
                        else
                        {
                            TotalAmountInWords = " صرف " + TotalAmountInWords;
                        }
                        if (recordsContainerNode != null)
                        {

                            innerHtml += "<tr>";
                            innerHtml += "<td  width=\"5%\">" + counter1 + "</td> ";
                            innerHtml += "<td width=\"11%\" style=\"text-align:center; font-weight:bold\">" + entry.RequestNumber + "</td> ";
                            innerHtml += "<td width=\"10%\" style=\"text-align:center;\">" + OrderDateRO + "</td> ";
                            innerHtml += "<td width=\"11%\" style=\"text-align:center;\">" + entry.Department + "</td> ";
                            innerHtml += "<td width=\"10%\" style=\"text-align:center;\">" + entry.SectionName + "</td> ";
                            innerHtml += "<td width=\"11%\" style=\"text-align:center;\">" + OrderTotalAmount + "</td> ";
                            innerHtml += "<td width=\"6%\" style=\"text-align:center;\">" + entry.Fare + "</td> ";
                            innerHtml += "<td width=\"6%\" style=\"text-align:center;\">" + entry.Labor + "</td> ";
                            innerHtml += "<td width=\"7%\" style=\"text-align:center;\">" + entry.Commission + "</td> ";
                            innerHtml += "<td width=\"6%\" style=\"text-align:center;\">" + entry.Miscellaneous + "</td> ";
                            innerHtml += "<td width=\"7%\" style=\"text-align:center;\">" + entry.TotalDiscount + "</td> ";
                            innerHtml += "<td width=\"13%\" style=\"text-align:center;\">" + OrderTotalAmountCharges + "</td> ";
                            innerHtml += "</tr>";
                            if (counter1 == 1)
                            {
                                //innerHtml += "<td colspan = 6 </td>";
                            }
                        }
                        recordsContainerNode.InnerHtml += innerHtml;
                        myString = myString.Replace("{td}", innerHtml);
                        innerHtml = "";



                        var RequestNumber = entry.RequestNumber;
                        int counter111 = 1;
                        var List1 = base.GetPaymentPrintDetail(ID).Where(x => x.RequestNumber == RequestNumber).ToList();
                        foreach (var entry1 in List1)
                        {

                            System.IO.StreamReader reader1 = new System.IO.StreamReader(path_);
                            string readFile = reader1.ReadToEnd();
                            htmlDocument.LoadHtml(readFile);
                            var recordsContainerNode1 = htmlDocument.GetElementbyId("itemRow1");
                            myString1 = readFile;
                            myString1 = myString1.Replace("{TotalAmountInWords}", TotalAmountInWords);
                            myString1 = myString1.Replace("{TotalAmount}", TotalAmount.ToString("0.00"));
                            if (recordsContainerNode1 != null)
                            {

                                innerHtml1 += "<tr>";
                                innerHtml1 += "<td  width=\"7%\">" + counter111 + "</td> ";
                                if (Culture == "en-US")
                                {
                                    innerHtml1 += "<td  width=\"18.6%\"  style=\"direction: ltr; " + textAlign + "\">" + entry1.ItemsEn + "</td> ";
                                }
                                else
                                {
                                    innerHtml1 += "<td  width=\"18.6%\"  style=\"direction: rtl; " + textAlign + "\">" + entry1.ItemsUr + "</td> ";
                                }
                                innerHtml1 += "<td width=\"14.6%\" style=\"text-align:center;\">" + entry1.ApprovedQuantity + "</td> ";
                                innerHtml1 += "<td width=\"14.6%\" style=\"text-align:center;\">" + entry1.RecievedQuantity + "</td> ";
                                innerHtml1 += "<td width=\"9.6%\" style=\"text-align:center;\">" + entry1.UnitMeasures + "</td> ";
                                innerHtml1 += "<td width=\"11.6%\" style=\"text-align:center;\">" + entry1.OldRate + "</td> ";
                                innerHtml1 += "<td width=\"11.6%\" style=\"text-align:center;\">" + entry1.Rate + "</td> ";
                                innerHtml1 += "<td width=\"15.6%\" style=\"text-align:center;\">" + (Math.Floor(Convert.ToDecimal(entry1.TotalAmountItems * 100)) / 100).ToString() + "</td> ";
                                innerHtml1 += "</tr>";
                            }

                            if (List1.Count == counter111)
                            {
                                //innerHtml1 += "<td colspan = 8 </td>";
                            }

                            recordsContainerNode1.InnerHtml += innerHtml1;
                            myString1 = myString1.Replace("{td1}", innerHtml1);
                            if (List1.Count == counter111)//(OrderNo != entry1.RequestNumber.ToString())
                            {
                                innerHtml1 = "";
                            }
                            counter111++;
                        }
                        counter1++;
                        FinalmyString += string.Concat(myString, myString1);
                    }
                }

                //}
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();
                //Gererate PDF
                string PathFolder = "OrderPrint";
                string ReportNo = " RPTPUR06 ";
                objPdf.HtmlToPDFReceivedOrderReport("RPTPUR06", FinalmyString, PathFolder, ReportNo, InvoiceNumber, OrderDateRO, OrderNo, CompanyName, DepartmentName, SupplierName, TotalAmountInWords, TotalAmount.ToString("0.00"), header_, footer_, HeaderReportType);
                //objPdf.HtmlToPDF("", , PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTPUR06";

                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        //For Payment Order Receipt
        public BusinessObject.OrderReceipt PendingOrder(string ID, string Type, Entity.User User, string Culture)
        {
            try
            {
                int counter = 1;
                string path_ = "";
                string OrderDate = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();

                var List = base.GetOrderDatailForPrint(ID, Type);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/PendingOrder.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/PendingOrder_Urdu.html";
                    textAlign = "text-align:right;";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                if (List[0].SupplierTypes == "Goods")
                {
                    myString = myString.Replace("{PendingOrderHeaderTitile}", "منظوری برائے خریداری");
                }
                else if (List[0].SupplierTypes == "Services")
                {
                    myString = myString.Replace("{PendingOrderHeaderTitile}", "منظوری برائے سروسز");
                }
                else
                {
                    myString = myString.Replace("{PendingOrderHeaderTitile}", "منظوری برائے مرمت");
                }
                myString = myString.Replace("{OrderNo}", List[0].RequestNumber);
                myString = myString.Replace("{Requestby}", List[0].Requestby);
                myString = myString.Replace("{ResponseName}", List[0].ResponseName);
                myString = myString.Replace("{CompanyName}", List[0].CompanyName);
                myString = myString.Replace("{Approvedby}", List[0].Approvedby);
                myString = myString.Replace("{Receivedby}", List[0].ReceivedBy);
                myString = myString.Replace("{Observation}", List[0].observation);
                myString = myString.Replace("{ShortDescription}", List[0].ShortDescription);
                myString = myString.Replace("{FinalApprovedby}", User.FirstName + " " + User.LastName);
                //if (Culture == "en-US")
                //{
                    OrderDate = List[0].OrderDate.Value.ToShortDateString();
                //}
               // else { OrderDate = ConvertToEasternArabicNumerals(List[0].OrderDate.Value.ToString("MM/dd/yyyy")); }
                myString = myString.Replace("{Orderdate}", OrderDate);
                myString = myString.Replace("{TotalAmount}", (Math.Floor(Convert.ToDecimal(List[0].OrderTotal * 100)) / 100).ToString());
                myString = myString.Replace("{Department}", List[0].Department);
                myString = myString.Replace("{UnitMeasures}", List[0].UnitMeasures);

                string TotalAmountInWords = base.changeToWords((Math.Floor(Convert.ToDecimal(List[0].OrderTotal * 100)) / 100).ToString(), false);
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
                            innerHtml += "<td  width=\"18.6%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemsEn+ "</td> ";
                        }
                        else
                        {
                            innerHtml += "<td  width=\"18.6%\"  style=\"direction: rtl; " + textAlign + "\">" + entry.ItemsUr + "</td> ";
                        }
                        innerHtml += "<td  width=\"18.6%\" style=\"text-align:center;\">" + entry.ApprovedQuantity + "</td> ";
                        innerHtml += "<td width=\"18.6%\" style=\"text-align:ltr;\">" + entry.UnitMeasures + "</td> ";
                        innerHtml += "<td  width=\"18.6%\" style=\"text-align:center;\">" + Math.Floor(entry.Rate * 100) / 100 + "</td> ";
                        innerHtml += "<td  width=\"18.6%\" style=\"text-align:center;\">" + (Math.Floor(Convert.ToDecimal(entry.TotalAmountItems * 100)) / 100).ToString() + "</td> ";
                        innerHtml += "</tr>";
                        counter++;
                    }

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "OrderPrint";
                string ReportNo = " RPTPUR01 ";
                objPdf.HtmlToPDF("RPTPUR01", myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTPUR01";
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

        public BusinessObject.OrderReceipt GenerateOrder(string ID, string Type, Entity.User User, string Culture)
        {
            try
            {
                int counter = 1;
                string path_ = "";
                string OrderDateGO = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();

                var List = base.GetGeneratePrintDetail(ID);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/GenerateOrder.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/GenerateOrder_Urdu.html";
                    textAlign = "text-align:right;";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                if (List[0].SupplierTypes == "Goods")
                {
                    myString = myString.Replace("{GenerateOrderHeaderTitile}", "آرڈر خریداری");
                }               
                else if (List[0].SupplierTypes == "Services")
                {
                    myString = myString.Replace("{GenerateOrderHeaderTitile}", "آرڈر سروسز");
                }
                else
                {
                    myString = myString.Replace("{GenerateOrderHeaderTitile}", "آرڈر مرمت");
                }
                myString = myString.Replace("{OrderNo}", List[0].RequestNumber);
                myString = myString.Replace("{Supplier}", List[0].Supplier);
                myString = myString.Replace("{contact1}", List[0].Contact1);
                myString = myString.Replace("{contact2}", List[0].Contact2);
                myString = myString.Replace("{Address}", List[0].Addess);
                //if (Culture == "en-US")
                    //{ 
                    OrderDateGO = List[0].OrderDate.Value.ToShortDateString();
            //}
               // else { OrderDateGO = ConvertToEasternArabicNumerals(List[0].OrderDate.Value.ToString("MM/dd/yyyy")); }
                myString = myString.Replace("{Orderdate}", OrderDateGO);
                //myString = myString.Replace("{TotalAmount}", (Math.Floor(Convert.ToDecimal(List[0].OrderTotal * 100)) / 100).ToString());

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
                            innerHtml += "<td  width=\"18.6%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemsUr + "</td> ";
                        }
                        innerHtml += "<td  width=\"18.6%\" style=\"text-align:center;\">" + entry.ApprovedQuantity + "</td> ";
                        innerHtml += "<td  width=\"18.6%\" style=\"text-align:center;\">" + entry.UnitMeasures + "</td> ";
                        innerHtml += "<td width=\"18.6%\" style=\"text-align:center;\"></td> ";
                        innerHtml += "<td width=\"18.6%\" style=\"text-align:center;\"></td> ";
                        innerHtml += "</tr>";
                        counter++;
                    }

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();
                //Gererate PDF
                string PathFolder = "OrderPrint";
                string ReportNo = " RPTPUR03 ";
                objPdf.HtmlToPDF("RPTPUR03", myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTPUR03";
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

        public  BusinessObject.OrderReceipt GetReportIssuanceReceivedItem(string type, string SearchClause, string Culture,string RemainingAmount, string IssuanceAmountReceived, string TotalAmountInUr, string TotalItemQty, string TotalItemQtyPO, string TotalPriceItemWise , string ReportType , BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            try
            {
                var dept = "";
                decimal? TotalAmount = 0;
                int counter = 1;
                string IssueDate = "";
                string HeaderReportType = "";
                string path_ = "";
                string path1 = "";
                string header_ = "";
                string footer_ = "";
                string header_1 = "";
                string path_Header = "";
                string path_Footer = "";
                var textAlign = "text-align:left;";
                var textAlignTotal = "";
                var bordertextalign = "";
                var htmlDocument = new HtmlDocument();
                var List = base.GetReportIssuanceReceivedItem(type, SearchClause);
                var List1 = base.GetReportIssuanceReceivedItem(type, SearchClause);
                var myString = "";
                var myString1 = "";
                var FinalmyString = "";

                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (List.Count > 0)
                {
                    if (Culture == "en-US")
                    {
                        path_ = FolderPath + "OrderPrintTemplete/IssuanceReceivedItem.html";
                        path1 = FolderPath + "OrderPrintTemplete/StockStatusBodyEng.html";                        
                        textAlignTotal = "text-align:right;";
                        bordertextalign = "right";
                    }
                    else
                    {
                        path_ = FolderPath + "OrderPrintTemplete/IssuanceReceivedItem_Urdu.html";
                        path1 = FolderPath + "OrderPrintTemplete/StockStatusBodyUrdu.html";
                        path_Header = FolderPath + "OrderPrintTemplete/HeaderUrdu.html";
                        path_Footer = FolderPath + "OrderPrintTemplete/FooterUrdu.html";

                        textAlign = "text-align:right;";
                        textAlignTotal = "text-align:left;";
                        bordertextalign = "left";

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
                    myString = myString.Replace("{IssuanceNo}", List[0].RequestNumber);
                    myString = myString.Replace("{Issuedby}", List[0].IssuedBy);
                    myString = myString.Replace("{IssuedTo}", List[0].IssuedTo);
                    myString = myString.Replace("{Issuedate}", DateTime.Now.ToShortDateString());
                   // if (Culture == "en-US")
                   // {
                        //IssueDate = List[0].IssueDate.Value.ToShortDateString();
                    IssueDate = DateTime.Now.ToShortDateString();
                    HeaderReportType = ReportType;
                    //}
                    //else { IssueDate = ConvertToEasternArabicNumerals(List[0].IssueDate.ToString("dd/MM/yyyy")); }
                    List.GroupBy(d => d.Department).ToList()
                    .ForEach(g => g.Skip(1).ToList().ForEach(o => o.Department = null));
                    List<int> DepartmentID = new List<int>();
                    DepartmentID = List.Select(o => o.DepartmentId).Distinct().ToList();
                    List<int?> ItemId = new List<int?>();
                    ItemId = List.Select(o => o.ItemId).Distinct().ToList();
                    string ItemIdSplit = string.Join(",", ItemId);
                    List<TotalAmountwithDeptWise> departments = new List<TotalAmountwithDeptWise>();

                    foreach (var entry in List)
                    {
                        TotalAmountwithDeptWise obj = new TotalAmountwithDeptWise();
                        obj.Recdepartments = entry.Department;
                        if (entry.Department != null)
                        {
                            obj.RecCount = List1.Where(x => x.Department == entry.Department).Count();
                            obj.TotalAmountSum = Convert.ToDecimal(List1.Where(x => x.Department == entry.Department && (x.IssuanceProcess == "Currency"  || x.IssuanceProcess == "Credit" || x.IssuanceProcess =="PO")).Select(x => x.Total).Sum());
                            obj.IssuanceAmountReceived = Convert.ToDecimal(List1.Where(x => x.Department == entry.Department && (x.IssuanceProcess == "Currency" || x.IssuanceProcess == "Approval" || x.IssuanceProcess == "Credit" || x.IssuanceProcess == "PO")).Select(x => x.IssuanceAmountReceived).Sum());
                            departments.Add(obj);

                            }


                    }
                    List<TotalItemCount> ItemListCount = new List<TotalItemCount>();
                    foreach (var entry in DepartmentID)
                    {
                        
                        foreach (var entryItemId in ItemId)
                        {
                           
                            int abc = List1.Where(x => x.DepartmentId == entry && x.ItemId == entryItemId).Count();
                            TotalItemCount objItemCount = new TotalItemCount();
                            objItemCount.DepartmentId = entry;
                            objItemCount.ItemId = entryItemId;
                            decimal IRQuantity = Convert.ToDecimal(List1.Where(x => x.DepartmentId == entry && x.ItemId == entryItemId && x.IssuranceReceivedReport == "IIR").Select(x => x.Quantity).Sum());
                            decimal IISQuantity = Convert.ToDecimal(List1.Where(x => x.DepartmentId == entry && x.ItemId == entryItemId && x.IssuranceReceivedReport == "IIS").Select(x => x.Quantity).Sum());
                            decimal? UnitPrice = List1.Where(x => x.DepartmentId == entry && x.ItemId == entryItemId).Select(o =>  o.Price).Distinct().FirstOrDefault();
                            objItemCount.TotalItemSum = IISQuantity - IRQuantity;
                            objItemCount.TotalPriceItemAgainstPO = Convert.ToDecimal(List1.Where(x => x.DepartmentId == entry && x.ItemId == entryItemId && x.IssuranceReceivedReport == "PO").Select(x => x.Quantity).Sum());
                            objItemCount.TotalPriceItemWise = List1.Where(x => x.DepartmentId == entry && x.ItemId == entryItemId).Select(o => o.Total).Distinct().FirstOrDefault();
                            //objItemCount.TotalPriceItemWise = (objItemCount.TotalItemSum * UnitPrice);
                            objItemCount.ItemCount = abc;
                            ItemListCount.Add(objItemCount);

                        }

                    }
                    if (recordsContainerNode != null)
                    {
                       
                        int? itemId = 0;
                        decimal? ItemQtySum = 0;
                        var ItemName = "";
                        var innerHtml = "";
                        int count = 0;
                        int ItemCount1 = 0;
                        foreach (var entry in List1)
                        {
                            //int ItemCount = List1.Where(x => x.Department == entry.Department && x.ItemId == entry.ItemId).Count();
                            count++;
                           
                            innerHtml += "<tr style='direction:rtl; page-break-inside: avoid '> ";
                            if (count == 1)
                            {
                                innerHtml += "<td  width=\"8%\" style=\"text-align:center;\">" + entry.Department + "</td> ";
                            }
                            else
                            {
                                innerHtml += "<td  width=\"8%\"></td> ";
                            }

                            innerHtml += "<td  width=\"10%\"  style=\" " + textAlign + "\">" + entry.RequestNumber + "</td> ";
                            if (Culture == "en-US")
                            {
                                innerHtml += "<td  width=\"15%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemName_en + "</td> ";
                            }
                            else
                            {
                                innerHtml += "<td  width=\"15%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemName_ur + "</td> ";
                            }
                            innerHtml += "<td  width=\"4.0%\"  style=\"text-align:center;\">" + entry.Quantity + "</td> ";
                            innerHtml += "<td  width=\"9.0%\" style=\" " + textAlign + "\">" + entry.UnitMeasures + "</td> ";
                            innerHtml += "<td  width=\"7.0%\"  style=\"text-align:center;\">" + entry.Price + "</td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\">" + entry.IssueDate + "</td> ";
                            innerHtml += "<td  width=\"11.0%\" style=\" " + textAlign + "\">" + entry.IssuedTo + "</td> ";
                            innerHtml += "<td  width=\"11.0%\" style=\" " + textAlign + "\">" + entry.ProvidedBy + "</td> ";
                            innerHtml += "<td  width=\"9.0%\" style=\" " + textAlign + "\">" + entry.IssuanceReceiptNo + "</td> ";
                            innerHtml += "<td  width=\"15.0%\" style=\" " + textAlign + "\">" + entry.IssuedBy + "</td> ";
                            innerHtml += "</tr>";

                            ItemCount1++;

                            ////if (ItemCount1  == ItemCount && ItemCount > 1)
                            ////{
                            ////    ItemQtySum += Convert.ToDecimal(entry.Quantity);
                            ////    innerHtml += "<td colspan = 4 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + TotalItemQty + "" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "" + ItemQtySum + "</td> ";
                            ////    ItemQtySum = 0;
                            ////    ItemCount1 =0;
                            ////}
                            //else
                            //{
                            //    itemId = entry.ItemId;
                            //    ItemQtySum += Convert.ToDecimal(entry.Quantity);                                
                            //}
                            foreach (var item in ItemListCount.Where(x => x.DepartmentId == entry.DepartmentId && x.ItemId == entry.ItemId))
                            {
                                if (item.ItemCount == ItemCount1)
                                {
                                    if (item.ItemCount >= 1)

                                    {
                                        innerHtml += "<tr style='page-break-inside: avoid '>";
                                        innerHtml += "<td colspan = 3 width=\"15.0%\" style=\" border-" + bordertextalign + ":1px solid #FFF;" + textAlignTotal + "\"> " + TotalItemQty + "" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "" + item.TotalItemSum + "</td> ";
                                        innerHtml += "<td colspan = 4 width=\"15.0%\" style=\" border-" + bordertextalign + ":1px solid #FFF;" + textAlignTotal + "\"> " + TotalItemQtyPO + "" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "" + item.TotalPriceItemAgainstPO + "</td> ";
                                        innerHtml += "<td colspan = 11 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + TotalPriceItemWise + "" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "" + item.TotalPriceItemWise + "</td> ";
                                        innerHtml += "</tr>";
                                        TotalAmount += item.TotalPriceItemWise;

                                    }
                                    else
                                    {
                                        //innerHtml += "<td colspan = 4 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "</td> "; ;
                                        TotalAmount += item.TotalPriceItemWise;
                                    }
                                        ItemCount1 = 0;

                            }
                            }


                            foreach (var item in departments.Where(x => x.Recdepartments == entry.Department))
                            {
                                if (item.RecCount == count)
                                {
                                    // item.TotalAmountSum item.TotalAmountSum
                                    innerHtml += "<tr style='page-break-inside: avoid '>";
                                    count = 0;
                                    innerHtml += "<td colspan = 11 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + TotalAmountInUr + "" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "" + TotalAmount  + "</td> ";
                                    innerHtml += "</tr>";
                                    TotalAmount = 0;
                                    //if (entry.IssuranceReceivedReport == "IIS")
                                    //{
                                    //    innerHtml += "<tr style='page-break-inside: avoid '>";
                                    //    innerHtml += "<td colspan = 11 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + IssuanceAmountReceived + "" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "" + entry.IssuanceAmountReceived + "</td> ";
                                    //    innerHtml += "</tr>";
                                    //    innerHtml += "<tr style='page-break-inside: avoid '>";
                                    //    innerHtml += "<td colspan = 11 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + RemainingAmount + "" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "" + (item.TotalAmountSum - entry.IssuanceAmountReceived) + "</td> ";
                                    //    innerHtml += "</tr>";
                                    //}
                                }
                            }
                            counter++;
                        }                      

                        var innerHtml1 = "";
                        int counter1 = 1;
                        System.IO.StreamReader reader1 = new System.IO.StreamReader(path1);
                        string readFile1 = reader1.ReadToEnd();
                        htmlDocument.LoadHtml(readFile1);
                        var recordsContainerNode1 = htmlDocument.GetElementbyId("itemRow1");
                        myString1 = readFile1;

                        string sDateTime; string EDateTime;
                        string[] sDate = objSearch.DateStart.Split('/');
                        sDateTime = sDate[1] + '/' + sDate[0] + '/' + sDate[2];

                        string[] EDate = objSearch.DateEnd.Split('/');
                        EDateTime = EDate[1] + '/' + EDate[0] + '/' + EDate[2];
                        var List3 = base.GetReporStockStatusSummary(sDateTime, EDateTime, ItemIdSplit);
                        
                        if (recordsContainerNode1 != null)
                        {                          
                            int count123 = 0;
                            int ItemCount123 = 0;
                            foreach (var entry in List3)
                            {
                                innerHtml1 += "<tr>";
                                innerHtml1 += "<td  width=\"6%\">" + counter1 + "</td> ";
                                if (Culture == "en-US")
                                {
                                    innerHtml1 += "<td  width=\"15%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemName_en + "</td> ";
                                }
                                else
                                {
                                    innerHtml1 += "<td  width=\"15%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemName_ur + "</td> ";
                                }                               
                                innerHtml1 += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.TotalReceipts + "</td> ";
                                innerHtml1 += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.TotalIssuance + "</td> ";
                                innerHtml1 += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.ItemInStock + "</td> ";
                                innerHtml += "</tr>";

                                if (count123 == 10)
                                {
                                    innerHtml1 += "<tr style='page-break-inside: avoid'>";
                                    innerHtml1 += "</tr>";
                                    ItemCount123 = 0;

                                }
                                counter1++;
                                ItemCount123++;
                                count = ItemCount123;
                            }
                        }

                        recordsContainerNode.InnerHtml = innerHtml;                        
                        myString = myString.Replace("{td}", innerHtml);
                        myString1 = myString1.Replace("{td1}", innerHtml1);
                        FinalmyString = string.Concat(myString , myString1);
                    }                  
                    BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                    //Gererate PDF
                    string PathFolder = "IssuanceItemPrint";
                    string ReportNo = "RPTIIS02";
                    objPdf.HtmlToPDFIssuanceReceipt("RPTIIS02", FinalmyString, PathFolder, ReportNo, IssueDate , HeaderReportType, header_,footer_,header_1,objSearch);
                    BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                    Ord.OrderNo = "RPTIIS02" ;
                    reader.Close();
                    //Ord.Pdf = objfile;
                    return Ord;
                }
                else
                {
                   
                    BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                    Ord.OrderNo = "Record Not Found";
                    return Ord;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }

        }

        public BusinessObject.OrderReceipt StockStatusReportPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string OrderDateII = "";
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

                var List = base.GetReporStockStatusItem(objSearch.DateStart,objSearch.DateEnd,objSearch.Items,objSearch.Department ,objSearch.IsFastMovingItem);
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
                    path_ = FolderPath + "OrderPrintTemplete/StockStatusItem.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/StockStatusItem_Urdu.html";
                    //path_Header = FolderPath + "OrderPrintTemplete/StockStatusHeaderUrdu.html";
                    path_Footer = FolderPath + "OrderPrintTemplete/StockStatusFooterUrdu.html";
                    textAlign = "text-align:right;";


                    //System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    //header_ = header.ReadToEnd();

                    System.IO.StreamReader footer = new System.IO.StreamReader(path_Footer);
                    footer_ = footer.ReadToEnd();
                }
                
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToShortDateString());
                myString = myString.Replace("{Startdate}", objSearch.DateStart.ToString());
                //String.Format("{0:MM/dd/yyyy}", dt);
                myString = myString.Replace("{Enddate}", objSearch.DateEnd.ToString());
                myString = myString.Replace("{DepartmentTittle}", DepartmentTittle1.ToString());
                IssueDate = DateTime.Now.ToShortDateString();
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    if (objSearch.isCheckedStockOutItem == true)
                    { 
                        foreach (var entry in List)
                        {
                            decimal PointOfPurchase = Convert.ToDecimal(entry.PointOfPurchase);
                            innerHtml += "<tr>";
                            innerHtml += "<td  width=\"6%\">" + counter + "</td> ";
                            if (entry.ItemInStock < PointOfPurchase)
                            {
                                if (Culture == "en-US")
                                {
                                    innerHtml += "<td  width=\"15%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemName_en + "</td> ";
                                }
                                else
                                {
                                    innerHtml += "<td  width=\"15%\"  style=\"background-color: #ff0000; direction: ltr; " + textAlign + "\">" + entry.ItemName_ur + "</td> ";
                                }

                            }
                            else
                            {
                                if (Culture == "en-US")
                                {
                                    innerHtml += "<td  width=\"15%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemName_en + "</td> ";
                                }
                                else
                                {
                                    innerHtml += "<td  width=\"15%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemName_ur + "</td> ";
                                }
                            }
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.UnitMeasures + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Price + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.OpeningStock + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.TotalReceipts + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.TotalIssuance + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.ClosingStock + "</td> ";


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
                }
                    else
                    {
                        foreach (var entry in List)
                        {

                            innerHtml += "<tr>";
                            innerHtml += "<td  width=\"6%\">" + counter + "</td> ";
                            if (Culture == "en-US")
                            {
                                innerHtml += "<td  width=\"15%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemName_en + "</td> ";
                            }
                            else
                            {
                                innerHtml += "<td  width=\"15%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemName_ur + "</td> ";
                            }
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.UnitMeasures + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Price + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.OpeningStock + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.TotalReceipts + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.TotalIssuance + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.ClosingStock + "</td> ";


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

                    }            
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "IssuanceItemPrint";
                string ReportNo = " RPTIIS03 ";
                objPdf.HtmlToPDFStockStatusItem("RPTIIS03", myString, PathFolder, ReportNo, IssueDate, header_, footer_);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTIIS03";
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

        public BusinessObject.OrderReceipt HistoricReceiptsReport(string type, string SearchClause, string Culture)
        {
            try
            {
                int counter = 1;
                string path_ = "";
                string OrderDatePA = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();

                var List = base.GetReportHistoricReceipts(type,SearchClause);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/HistoricReceipts.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/HistoricReceipts_Urdu.html";
                    textAlign = "text-align:right;";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;                                                        
                myString = myString.Replace("{Orderdate}", DateTime.Now.ToShortDateString());
                
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";

                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"7%\">" + counter + "</td> ";
                        if (Culture == "en-US")
                        {
                            innerHtml += "<td  width=\"18.6%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemName_en + "</td> ";
                        }
                        else
                        {
                            innerHtml += "<td  width=\"18.6%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemName_ur + "</td> ";
                        }
                        innerHtml += "<td  width=\"15.0%\" style=\"text-align:center;\">" + entry.MergeOrderNoNo + "</td> ";
                        innerHtml += "<td  width=\"15.0%\" style=\"text-align:center;\">" + entry.RequestQuantity + "</td> ";
                        innerHtml += "<td  width=\"15.0%\" style=\"text-align:center;\">" + entry.Price + "</td> ";
                        innerHtml += "<td  width=\"11.6%\" style=\"text-align:center;\">" + entry.ItemReceiptNo + "</td> ";
                        innerHtml += "<td  width=\"18.6%\" style=\"text-align:center;\">" + entry.OrderDate.Value.ToShortDateString() + "</td> ";
                        innerHtml += "</tr>";
                        counter++;
                    }
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "OrderPrint";
                string ReportNo = " RPTPUR07 ";
                objPdf.HtmlToPDF("RPTPUR07", myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTPUR07";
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

        public BusinessObject.OrderReceipt ApprovedForFinanaceReport(string ID, string Type, Entity.User User, string Culture)
        {
            try
            {
                int counter = 1;
                string path_ = "";
                string OrderDateGO = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();

                var List = base.GetApprovedFinanacePrintDetails(ID);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/RequestApprovedForFinance.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/RequestApprovedForFinance_Urdu.html";
                    textAlign = "text-align:right;";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                if (List[0].SupplierTypes == "Goods")
                {
                    myString = myString.Replace("{GenerateOrderHeaderTitile}", " پیشگی ادائیگیاں برائے خریداری ");
                }
                else if (List[0].SupplierTypes == "Services")
                {
                    myString = myString.Replace("{GenerateOrderHeaderTitile}", " پیشگی ادائیگیاں برائے سروسز");
                }
                else
                {
                    myString = myString.Replace("{GenerateOrderHeaderTitile}", " پیشگی ادائیگیاں برائے مرمت");
                }
                myString = myString.Replace("{OrderNo}", List[0].RequestNumber);
                myString = myString.Replace("{Supplier}", List[0].Supplier);
                myString = myString.Replace("{contact1}", List[0].Contact1);
                myString = myString.Replace("{contact2}", List[0].Contact2);
                myString = myString.Replace("{Address}", List[0].Addess);
                myString = myString.Replace("{AdvPaymentAmount}", List[0].AdvPaymentAmount.ToString());
                myString = myString.Replace("{Explanation}", List[0].Explanation.ToString());
                //if (Culture == "en-US")
                //{ 
                OrderDateGO = List[0].OrderDate.Value.ToShortDateString();
                //}
                // else { OrderDateGO = ConvertToEasternArabicNumerals(List[0].OrderDate.Value.ToString("MM/dd/yyyy")); }
                myString = myString.Replace("{Orderdate}", OrderDateGO);
                //myString = myString.Replace("{TotalAmount}", (Math.Floor(Convert.ToDecimal(List[0].OrderTotal * 100)) / 100).ToString());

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
                            innerHtml += "<td  width=\"18.6%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ItemsUr + "</td> ";
                        }
                        innerHtml += "<td  width=\"18.6%\" style=\"text-align:center;\">" + entry.ApprovedQuantity + "</td> ";
                        innerHtml += "<td  width=\"18.6%\" style=\"text-align:center;\">" + entry.UnitMeasures + "</td> ";
                        innerHtml += "<td width=\"18.6%\" style=\"text-align:center;\"></td> ";
                        innerHtml += "<td width=\"18.6%\" style=\"text-align:center;\"></td> ";
                        innerHtml += "</tr>";
                        counter++;
                    }

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();
                //Gererate PDF
                string PathFolder = "OrderPrint";
                string ReportNo = " RPTPUR08 ";
                objPdf.HtmlToPDF("RPTPUR08", myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTPUR08";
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

        public BusinessObject.OrderReceipt RepairOrderPrint(string ReqNum, Entity.User User, string Culture)
        {
            try
            {
                int counter = 1;
                string path_ = "";
                string OrderDateAP = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();

                var List = base.GetRepairOutsidePrintOrderDetail(ReqNum);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/RepairOutsideOrderPrint_Eng.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/RepairOutsideOrderPrint_Urdu.html";
                    textAlign = "text-align:right;";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{OrderNo}", List[0].RequestNumber);
                myString = myString.Replace("{Requestby}", List[0].Requestby);
                // if (Culture == "en-US")
                // {
                OrderDateAP = DateTime.Now.ToLongDateString();
                // }
                // else { OrderDateAP = ConvertToEasternArabicNumerals(List[0].OrderDate.Value.ToString("MM/dd/yyyy")); }
                myString = myString.Replace("{Orderdate}", OrderDateAP);              
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";

                    foreach (var entry in List)
                    {

                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"6%\">" + counter + "</td> ";                  
                        innerHtml += "<td  width=\"15.6%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.Name + "</td> ";
                        innerHtml += "<td  width=\"7%\" style=\"text-align:center;\">" + entry.ApprovedQuantity + "</td> ";
                        innerHtml += "<td width=\"15%\" style=\"text-align:center;\">" + entry.Detail + "</td> ";
                        innerHtml += "<td  width=\"9%\" style=\"text-align:center;\">" + entry.OrderDate.Value.ToShortDateString() + "</td> ";
                        innerHtml += "<td width=\"9%\" style=\"text-align:center;\">" + entry.RepairReturnDate.Value.ToShortDateString() + "</td> ";
                        innerHtml += "<td width=\"10%\" style=\"text-align:center;\">"+""+"</td> ";
                        innerHtml += "<td width=\"10%\" style=\"text-align:center;\">" + "" + "</td> ";
                        innerHtml += "</tr>";
                        counter++;
                    }

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "OrderPrint";
                string ReportNo = " RPTPUR09 ";
                objPdf.HtmlToPDF("RPTPUR09", myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTPUR09";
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
        #endregion

        public new bool MergeOrder(string OrderId, int UserId)
        {
            try
            {
                bool IsCheck = false;
                var OrderItem = GetAllPurchaseOrderMaster().Where(s => OrderId.Contains(s.PurchaseOrderMasterID.ToString())).ToList();
                foreach (var item in OrderItem)
                {
                    if(OrderItem[0].SupplierId == item.SupplierId)
                    {
                        IsCheck = true;
                    }
                    else
                    {
                        IsCheck = false;
                        break;
                    }
                }
                if (IsCheck == true)
                {
                    return base.MergeOrder(OrderId, UserId);
                }
                else
                {
                    return false;
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return false;
            }
        }

        public string IssuanceReceivedItemFilterClause(BusinessObject.Module.ReportFilters.SearchFilter objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1 = 1 AND (Isnull(Result.IsPaymentLoan,0) = 0 OR Isnull(Result.IsPaymentLoan,0) = 1) AND Result.RequestNumber is not null ";
               
                if (objSearch.Items != 0)
                {
                    SearchClause += " AND Result.ItemId =" + objSearch.Items;
                }
                if (objSearch.Department != 0)
                {
                    SearchClause += " AND Result.DepartmentId =" + objSearch.Department;
                }
                if (objSearch.IssuedTo != 0)
                {
                    SearchClause += " AND Result.IssuedId =" + objSearch.IssuedTo;
                }
                if (objSearch.ApprovedBy != 0 && objSearch.ApprovedBy.ToString() != null)
                {
                    SearchClause += " AND Result.ProvidedByID =" + objSearch.ApprovedBy;
                }
                if (objSearch.IssuanceReceiptNo != null)
                {
                    SearchClause += " AND Result.IssuanceReceiptNo ='"+objSearch.IssuanceReceiptNo+"'";
                }
                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND cast(Result.IssueDate as Date) Between cast('" + objSearch.DateStart + "' as Date) and cast('" + objSearch.DateEnd + "' as Date)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateStart)))
                {
                    SearchClause += " AND cast(Result.IssueDate as Date) = cast('" + objSearch.DateStart + "' as Date)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND cast(Result.IssueDate as Date) = cast('" + objSearch.DateEnd + "' as Date)";
                }
                if(objSearch.IssuranceReceivedReport == 1)
                {
                    SearchClause += " AND Result.IssuranceReceivedReport ='IIS'";
                }
                else if(objSearch.IssuranceReceivedReport == 2)
                {
                    SearchClause += " AND Result.IssuranceReceivedReport ='IIR'";
                }
                else if (objSearch.IssuranceReceivedReport == 3)
                {
                    SearchClause += " AND Result.IssuranceReceivedReport ='PO'";
                }
                else if (objSearch.IssuranceReceivedReport == 4)
                {
                    SearchClause += " AND (Result.IssuranceReceivedReport ='IIS'";
                    SearchClause += " OR Result.IssuranceReceivedReport ='IIR')";
                }
                if (UserDepartmentId != 0)
                {
                    SearchClause += " AND result.UserDepartmentId =" + UserDepartmentId;
                }
                if (objSearch.IssuanceProcess != null)
                {
                    string IssuanceProcessUrPk = "";
                    if (objSearch.IssuanceProcess == "کرنسی" || objSearch.IssuanceProcess == "Currency")
                    {
                        IssuanceProcessUrPk = "Currency";
                    }
                    else if (objSearch.IssuanceProcess == "منظوری" || objSearch.IssuanceProcess == "Approval")
                    {
                        IssuanceProcessUrPk = "Approval";
                    }
                    else if (objSearch.IssuanceProcess == "ادھار" || objSearch.IssuanceProcess == "Credit")
                    {
                        IssuanceProcessUrPk = "Credit";
                    }
                    SearchClause += " AND Result.IssuanceProcess ='" + IssuanceProcessUrPk + "'";
                }
                if(objSearch.Discount == "Discount")
                {
                    SearchClause += " AND Result.IsDiscount ='" + 1 + "'";
                }
                else if(objSearch.Discount == "Non Discount")
                {
                    SearchClause += " AND Result.IsDiscount ='" + 0 + "'";
                }
                SearchClause += " Order by Result.Department,Result.IssueDate DESC";
                return SearchClause;
            }
            catch (Exception)
            {

                return null;
            }
        }

        public string StockStatusReportItemFilterClause(BusinessObject.Module.ReportFilters.SearchFilter objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1 = 1 ";

                if (objSearch.Items != 0)
                {
                    SearchClause += " AND SL.ItemId =" + objSearch.Items;
                }                                                             
                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND  convert(varchar(10),SL.OpeningDate,103) Between convert(varchar,'" + objSearch.DateStart + "' ,103) and convert(varchar,'" + objSearch.DateEnd + "' ,103)";
                }                                                                                                    
                //SearchClause += "order by Result.ItemName_ur";
                return SearchClause;
            }
            catch (Exception)
            {

                return null;
            }
        }

        public string HistoricReceiptsFilterClause(BusinessObject.Module.ReportFilters.SearchFilter objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1 = 1 AND pm.MergeOrderID is not null ";

                if (objSearch.Items != 0)
                {
                    SearchClause += " AND i.ID =" + objSearch.Items;
                }
                if (objSearch.Department != 0)
                {
                    SearchClause += " AND pm.DepartmentId =" + objSearch.Department;
                }
                              
                if (objSearch.OrderNumber != null)
                {
                    SearchClause += " AND pm.MergeOrderID ='" + objSearch.OrderNumber + "'";
                }
                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND CAST(CONVERT(CHAR(10), CONVERT(DATETIME, pm.CreatedDate, 105), 101) AS DATE) Between CAST(CONVERT(CHAR(10), CONVERT(DATETIME, '" + objSearch.DateStart + "', 105), 101) AS DATE)  AND CAST(CONVERT(CHAR(10), CONVERT(DATETIME, '" + objSearch.DateEnd + "', 105), 101) AS DATE)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateStart)))
                {
                    SearchClause += " AND CAST(CONVERT(CHAR(10), CONVERT(DATETIME, pm.CreatedDate, 105), 101) AS DATE) = CAST(CONVERT(CHAR(10), CONVERT(DATETIME, '" + objSearch.DateStart + "', 105), 101) AS DATE)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND CAST(CONVERT(CHAR(10), CONVERT(DATETIME, pm.CreatedDate, 105), 101) AS DATE) = CAST(CONVERT(CHAR(10), CONVERT(DATETIME, '" + objSearch.DateEnd + "', 105), 101) AS DATE)";
                }                                                      
                SearchClause += " Order by pm.MergeOrderID";
                return SearchClause;
            }
            catch (Exception)
            {

                return null;
            }
        }


        public class TotalAmountwithDeptWise
        {
            public string Recdepartments { get; set; }
            public int RecCount { get; set; }
            public decimal TotalAmountSum { get; set; }
            public decimal IssuanceAmountReceived { get; set; }

        }

        public class TotalItemCount
        {
            public int DepartmentId { get; set; }
            public int? ItemId { get; set; }
            public int ItemCount { get; set; }
            public decimal? TotalItemSum { get; set; }
            public decimal? TotalPriceItemWise { get; set; }
            public decimal? TotalPriceItemAgainstPO { get; set; }

        }

        public void ExceptionHandlerEmail(string Email ,string Exception)
        {            
                try
                {
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                    var myString = "";
                    BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                    //object EmailObject = GetEmailPath.EmailTemplatePath("User Credentials Email");
                    //string path_ = FolderPath + EmailObject.GetType().GetProperty("Template").GetValue(EmailObject, null);
                    string path_ = FolderPath + "Email/ExceptionTemplete/ExceptionsHadler.htm";

                    System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                    string readFile = reader.ReadToEnd();
                    readFile = readFile.Replace("$$$Exception$$$", Exception.ToString());
                    myString = readFile;

                    BusinessLogic.Utility.SendMail(ConfigurationManager.AppSettings["From"].ToString(),
                                                   ConfigurationManager.AppSettings["FromBCC"].ToString(),
                                                   "",
                                                   "",
                                                   "Report Not Found",
                                                   myString);

                    reader.Close();
                }
                catch (Exception e)
                {

                   
                }               
            }
           

    }
  
}

using Entity;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
   public sealed class ExpenseHeadTypes : DataAccess.Module.Settings.ExpenseHeadTypes
    {
        #region Add/Update/Delete

        public new int UpdateRequestExpensePayment(BusinessObject.Module.ExpensePaymentType.ExpensePaymentType obj, int UserId)
        {
            try
            {
                return base.UpdateRequestExpensePayment(obj, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new int UpdateExpenseHeadType(Entity.ExpenseHeadsType EH_, int UserId)
        {
            try
            {
                return base.UpdateExpenseHeadType(EH_, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteExpenseHeadsType(int Id)
        {
            try
            {
                return base.DeleteExpenseHeadsType(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllExpenseHeadType_Result> GetAllExpenseHeadType()
        {
            try
            {
                return base.GetAllExpenseHeadType();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.ExpenseHeadsType GetExpenseHeadsTypebyId(int? id)
        {
            try
            {
                return base.GetExpenseHeadsTypebyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteExpensePayment(int Id)
        {
            try
            {
                return base.DeleteExpensePayment(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteRequestExpensePaymentOrder(string OrderID, string OrderType)
        {
            try
            {
                return base.DeleteRequestExpensePaymentOrder(OrderID , OrderType);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetLastPymentExpense_Result> GetLastPymentExpense(int? Id)
        {
            try
            {
                return base.GetLastPymentExpense(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


        #endregion

        #region GetList
        public new Entity.RequestExpensePaymentMaster GetExpensePaymentMaster(int? id)
        {
            return base.GetExpensePaymentMaster(id);

        }
        public new List<Entity.RequestExpensePaymentMaster> GetExpensePaymentMasterList()
        {
            return base.GetExpensePaymentMasterList();

        }
        public new string GetExpenseHeadTypeCount()
        {
            try
            {
                return base.GetExpenseHeadTypeCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new string GetExpensePaymentCount()
        {
            try
            {
                return base.GetExpensePaymentCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllReceivedAndPaymentOrder_Result> GetAllMergeReceivedAndPaymentOrder()
        {
            try
            {
                return base.GetAllMergeReceivedAndPaymentOrder();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllReceivedAndPaymentDetail_Result> GetAllReceivedAndPaymentDetailList(string Id, string OrderTypes)
        {
            try
            {
                return base.GetAllReceivedAndPaymentDetailList(Id, OrderTypes);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllOrdersDetailsByPaymentTypes_Result> GetAllOrdersDetailsByPaymentTypes(string Id, int SupplierId)
        {
            try
            {
                return base.GetAllOrdersDetailsByPaymentTypes(Id, SupplierId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool MergeInvoiceOrder(string OrderId, string OrderType , int UserId)
        {
            try
            {
                var filter1 = new List<Entity.RequestExpensePaymentMaster>();
                var filter = new List<GetAllPurchaseOrderMaster_Result>(); 
                string[] abc = OrderId.Split(',') ;
                bool IsCheck = false;
                var OrderItem1 = new List<Entity.RequestExpensePaymentMaster>();
                var OrderItem = GetAllPurchaseOrderMaster().ToList();
                using (var context = new Entity.InventoryManagementEntities())
                {                   
                    OrderItem1 = context.RequestExpensePaymentMasters.ToList();                   
                }
                if (OrderType == "PO")
                {
                    foreach (var item in abc)
                    {
                        filter.Add(OrderItem.Where(s => s.MergeOrderID == item).FirstOrDefault());
                    }
                    OrderItem = filter;
                    foreach (var item in OrderItem)
                    {
                        if (OrderItem[0].SupplierId == item.SupplierId)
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
                        return base.MergeInvoiceOrder(OrderId, OrderType, UserId);
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    foreach (var item in abc)
                    {
                        filter1.Add(OrderItem1.Where(s => s.EPRequestNumber == item).FirstOrDefault());
                    }
                    OrderItem1 = filter1;
                    foreach (var item in OrderItem1)
                    {
                        if (OrderItem1[0].EPProviderBy == item.EPProviderBy)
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
                        return base.MergeInvoiceOrder(OrderId, OrderType, UserId);
                    }
                    else
                    {
                        return false;
                    }
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return false;
            }
        }
        #endregion

        public BusinessObject.OrderReceipt PaymentMergingListPrint(string ID, string OrderType, string Type, Entity.User User, string Culture)
        {
            try
            {
                int counter = 1;
                string path_ = "";
                string OrderDateAP = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();

                var List = base.GetAllMergedPaymentPrintList(ID , OrderType);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/PaymentMergingList.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/PaymentMergingList_Urdu.html";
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
                string TotalAmountInWords = base.changeToWords((Math.Floor(Convert.ToDecimal(List[0].GrandTotal * 100)) / 100).ToString(), false, Culture);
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
                        innerHtml += "<td width=\"11.6%\" style=\"text-align:center;\">" + entry.OldRate + "</td> ";
                        innerHtml += "<td  width=\"13.6%\" style=\"text-align:center;\">" + entry.RecievedQuantity + "</td> ";
                        innerHtml += "<td width=\"11.6%\" style=\"text-align:center;\">" + entry.Rate + "</td> ";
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

        public BusinessObject.OrderReceipt ComprehensiveExpenseReportPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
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

                var List = base.GetComprehensiveReportForExpenses(type, SearchClause);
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
                    path_ = FolderPath + "OrderPrintTemplete/ComprehensiveReportExpenses.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/ComprehensiveReportExpenses_Urdu.html";              
                    path_Footer = FolderPath + "OrderPrintTemplete/ComprehensiveReportExpensesFooterUrdu.html";
                    textAlign = "text-align:right;";


                    //System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    //header_ = header.ReadToEnd();

                    System.IO.StreamReader footer = new System.IO.StreamReader(path_Footer);
                    footer_ = footer.ReadToEnd();
                }

                string sDateTime; string EDateTime;
                string[] sDate = objSearch.DateStart.Split('/');
                sDateTime = sDate[1] + '/' + sDate[0] + '/' + sDate[2];

                string[] EDate = objSearch.DateEnd.Split('/');
                EDateTime = EDate[1] + '/' + EDate[0] + '/' + EDate[2];
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToShortDateString());
                myString = myString.Replace("{Startdate}", sDateTime);
                //String.Format("{0:MM/dd/yyyy}", dt);
                myString = myString.Replace("{Enddate}", EDateTime);
                myString = myString.Replace("{DepartmentTittle}", DepartmentTittle1.ToString());
                IssueDate = DateTime.Now.ToShortDateString();
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";                    
                    foreach (var entry in List)
                    {

                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4%\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.RequestNumber + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.POrderNumber + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.OrderDate.Value.ToShortDateString() + "</td> ";

                        if (Culture == "en-US")
                        {
                            if (entry.ItemId > 0 || entry.ExpenseId > 0)
                            {
                                innerHtml += "<td  width=\"9.0%\" style=\"text-align:center;\">" + entry.ItemsEn + "</td> ";
                            }
                            else if (entry.ServicesId > 0)
                            {
                                innerHtml += "<td  width=\"9.0%\" style=\"text-align:center;\">" + entry.ServicesName + "</td> ";
                            }
                            else if (entry.AssetID > 0)
                            {
                                innerHtml += "<td  width=\"9.0%\" style=\"text-align:center;\">" + entry.AssetName + "</td> ";
                            }

                        }
                        else
                        {
                            if (entry.ItemId > 0 || entry.ExpenseId > 0)
                            {
                                innerHtml += "<td  width=\"9.0%\" style=\"text-align:center;\">" + entry.ItemsUr + "</td> ";
                            }
                            else if (entry.ServicesId > 0)
                            {
                                innerHtml += "<td  width=\"9.0%\" style=\"text-align:center;\">" + entry.ServicesName + "</td> ";
                            }
                            else if (entry.AssetID > 0)
                            {
                                innerHtml += "<td  width=\"9.0%\" style=\"text-align:center;\">" + entry.AssetName + "</td> ";
                            }


                        }

                        innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.RecievedQuantity + "</td> ";
                        innerHtml += "<td  width=\"5.0%\" style=\"text-align:center;\">" + entry.Rate + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.TotalAmountItems.Value.ToString("0.00") + "</td> ";


                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Department + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.SectionName + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Supplier + "</td> ";

                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.OrderObservation + "</td> ";
                        innerHtml += "<td  width=\"9.0%\" style=\"text-align:center;\">" + entry.ShortDescription + "</td> ";
                        innerHtml += "<td  width=\"12.0%\" style=\"text-align:center;\">" + entry.ItemWiseComment + "</td> ";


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
                string ReportNo = " RPTEXP01 ";
                objPdf.HtmlToPDFComprehensiveExpenseReport("RPTEXP01", myString, PathFolder, ReportNo, IssueDate, header_, footer_);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTEXP01";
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

        public string ComprehensiveReportFilterClause(BusinessObject.Module.ReportFilters.SearchFilter objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1 = 1 ";
                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND  cast(Result.OrderDate as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date)";
                }
                if (objSearch.Items != 0)
                {
                    SearchClause += " AND Result.ItemId =" + objSearch.Items;
                }
                if (objSearch.ServicesId != 0 && objSearch.ServicesId != null)
                {
                    SearchClause += " AND Result.ServicesId =" + objSearch.ServicesId;
                }
                if (objSearch.AssetId != 0 && objSearch.AssetId != null)
                {
                    SearchClause += " AND Result.AssetID =" + objSearch.AssetId;
                }
                if (objSearch.ExpensePaymentTitleID != 0 && objSearch.ExpensePaymentTitleID != null)
                {
                    SearchClause += " AND Result.ExpenseId =" + objSearch.ExpensePaymentTitleID;
                    //SearchClause += " And((Result.Status = 8) And(Result.ItemStatus = 5))";
                }
                if (objSearch.Department != 0)
                {
                    SearchClause += " AND Result.DepartmentId =" + objSearch.Department;
                }
                if (objSearch.SectionID != 0 && objSearch.SectionID != null)
                {
                    SearchClause += " AND Result.SectionID =" + objSearch.SectionID;
                }
                if (objSearch.IssuedTo != 0)
                {
                    SearchClause += " AND Result.SupplierId =" + objSearch.IssuedTo;
                }
                if (objSearch.SupplierTypes == "1")
                {
                    SearchClause += " AND Result.ServicesId > 0 ";
                }
                if (objSearch.SupplierTypes == "2")
                {
                    SearchClause += " AND Result.ItemId > 0 ";
                }
                if (objSearch.SupplierTypes == "3")
                {
                    SearchClause += " AND Result.AssetID > 0 ";
                }
                if (objSearch.SupplierTypes == "4")
                {
                    SearchClause += " AND Result.ExpenseId > 0 ";
                }
                if (objSearch.IssuranceReceivedReport == 1)
                {
                    SearchClause += " And ((Result.Status  IN (6,8)) And (Result.ItemStatus IN (1,5)))";
                    SearchClause += " And NULLIF(Result.POrderNumber, ' ') IS NULL";
                }
                else if (objSearch.IssuranceReceivedReport == 2)
                {
                   SearchClause += " And ((Result.Status = 1) And (Result.ItemStatus = 1))";                  
                }
                else if (objSearch.IssuranceReceivedReport == 3)
                {
                    SearchClause += "And ((Result.Status = 8) And (Result.ItemStatus =5))";
                }
                else if (objSearch.IssuranceReceivedReport == 4)
                {
                    if (objSearch.IssuranceReceivedReport == 4 && objSearch.SupplierTypes == "4")
                    {
                        SearchClause += " And ((Result.Status  = (4)) And (Result.ItemStatus = (4)))";
                        SearchClause += " And NULLIF(Result.POrderNumber, ' ') IS NULL";
                    }
                    else
                    {
                        SearchClause += " And ((Result.Status  = (4)) And (Result.ItemStatus = (5)))";
                    }                  
                }
                
                SearchClause += "  order by Result.RequestNumber desc";
                return SearchClause;
            }
            catch (Exception)
            {

                return null;
            }
        }

        public BusinessObject.OrderReceipt ExpenseOrderPrint(string ExpenseReqNo, Entity.User User, string Culture)
        {
            try
            {
                int counter = 1;
                string path_ = "";
                string OrderDateAP = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();
                Culture = "en-US";
                var List = base.GetExpenseOrderDetailPrintList(ExpenseReqNo);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                //if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/ExpenseOrderPrintList.html";
                //else
                //{
                //    path_ = FolderPath + "OrderPrintTemplete/PaymentMergingList_Urdu.html";
                //    textAlign = "text-align:right;";
                //}
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{RequestNumber}", List[0].RequestNumber);                              
                OrderDateAP = List[0].OrderDate.Value.ToShortDateString();             
                myString = myString.Replace("{Orderdate}", OrderDateAP);
                myString = myString.Replace("{ExpenseName}", List[0].ExpenseName);
                myString = myString.Replace("{TotalAmount}", (Math.Floor(Convert.ToDecimal(List[0].TotalAmountItems * 100)) / 100).ToString());
                string TotalAmountInWords = base.changeToWords((Math.Floor(Convert.ToDecimal(List[0].TotalAmountItems * 100)) / 100).ToString(), false,Culture);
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
                        innerHtml += "<td  width=\"10%\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"18.6%\"  style=\"direction: ltr; " + textAlign + "\">" + entry.ExpenseDescription + "</td> ";
                        innerHtml += "<td width=\"10%\" style=\"text-align:center;\">" + 0.00 + "</td> ";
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
                string ReportNo = " RPTPUR09 ";
                objPdf.HtmlToPDFFillingStation("RPTPUR09", myString, PathFolder, ReportNo,Culture);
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

    }
}

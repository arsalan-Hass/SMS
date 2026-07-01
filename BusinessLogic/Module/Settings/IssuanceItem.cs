using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
  public sealed class IssuanceItem : DataAccess.Module.Settings.IssuanceItem
    {
        #region Add/Update/Delete

        public new int UpdateIssuanceItem(BusinessObject.Module.Settings.IssuanceItem IssuanceItem_, int UserId)
        {
            try
            {
                return base.UpdateIssuanceItem(IssuanceItem_, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool IssuanceReturnItem(BusinessObject.Module.Settings.IssuanceReturn IssuanceReturn_, int UserId)
        {
            try
            {
                return base.IssuanceReturnItem(IssuanceReturn_, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteDepartment(int Id)
        {
            try
            {
                return base.DeleteDepartment(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllIssuanceItem_Result> GetAllIssuanceItems()
        {
            try
            {
                return base.GetAllIssuanceItems();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new List<Entity.GetAllIssuanceRequestNum_Result> GetAllIssuanceRequestNum()
        {
            try
            {
                return base.GetAllIssuanceRequestNum();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public List<Entity.GetAllItemIssuanceMaster_Result> GetAllIssuanceItemMaster(string StartDate, string EndDate)
        {
            try
            {
                string Search = "";
                if (StartDate == "" && EndDate == "")
                    Search = "where 1=1";
                if (StartDate != "" && EndDate == "")
                    Search = "where cast(IM.CreatedDate as date) ='"+StartDate+"'";
                if (StartDate == "" && EndDate != "")
                    Search = "where cast(IM.CreatedDate as date) ='" + EndDate+"'";
                if (StartDate != "" && EndDate != "")
                    Search = "where cast(IM.CreatedDate as date) between'" + StartDate +"'and'"+ EndDate + "'" ;


                return base.GetAllIssuanceItemMaster(Search);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllItemIssuanceMasterDetail_Result> GetAllIssuanceItemMasterDetails(string StartDate, string EndDate)
        {
            try
            {
                string Search = "";
                if (StartDate == "" && EndDate == "")
                    Search = "where 1=1";
                if (StartDate != "" && EndDate == "")
                    Search = "where cast(IM.CreatedDate as date) ='" + StartDate + "'";
                if (StartDate == "" && EndDate != "")
                    Search = "where cast(IM.CreatedDate as date) ='" + EndDate + "'";
                if (StartDate != "" && EndDate != "")
                    Search = "where cast(IM.CreatedDate as date) between'" + StartDate + "'and'" + EndDate + "'";


                return base.GetAllIssuanceItemMasterDetails(Search);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new Entity.GetAllIssuanceItem_Result GetIssuanceItembyId(int? id)
        {
            try
            {
                return base.GetIssuanceItembyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new List<Entity.GetAllIssuanceItem_Result> GetIssuanceItemByMasterId(int? id)
        {
            try
            {
                return base.GetIssuanceItemByMasterId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.GetAllIssuanceDetailAgainstPayment_Result> GetIssuancePaymentByRequestNO(string RequestNo)
        {
            try
            {
                return base.GetAllIssuancePaymentByRequestNo(RequestNo);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }


        public new string DepartmentStatusChange(List<BusinessObject.CommonID> myDeserializedObjList, string type_, int id)
        {
            string message = type_ == "Change Status" ? "You can not change status of your own user" : "You can not delete your own user";
            if (type_ == "send credentials")
            {
                foreach (var item in myDeserializedObjList)
                {
                    // var check = EmailCredentials(item.Id);
                    return "true";
                }
                return "true";
            }
            else
            {

                //  Entity.User user__ = (Entity.User)System.Web.HttpContext.Current.Session[Resources.AdminSessionUsers];
                foreach (var item in myDeserializedObjList)
                {
                    if (Convert.ToInt32(item.Id) == id)
                    {
                        return message;
                        break;
                    }

                }
                base.DepartmentStatusChange(myDeserializedObjList, type_, id);
                return "true";
            }

        }
        #endregion

        #region GetList
        public new List<Entity.Item> GetItemBySubType(int ID)
        {
            return base.GetItemBySubType(ID);
        }

        public new List<Entity.Item> GetItemByItemType(int ID)
        {
            return base.GetItemByItemType(ID);
        }
        public new List<Entity.Employee> GetEmployeeById(int ID, string By)
        {
            return base.GetEmployeeById(ID, By);
        }
        public new List<Entity.Department> GetDepartmentbyDivision(int id)
        {
            return base.GetDepartmentbyDivision(id);
        }

        public new string GetIssuanceItemCount()
        {
            try
            {
                return base.GetIssuanceItemCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetIssuanceCollectiveOrderCount()
        {
            try
            {
                return base.GetIssuanceCollectiveOrderCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetIssuanceReturnItemCount()
        {
            try
            {
                return base.GetIssuanceReturnItemCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetCompleteIssuanceReturnCount()
        {
            try
            {
                return base.GetCompleteIssuanceReturnCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }



        public new Entity.Item GetItemQuantity(int Id)
        {
            try
            {
                return base.GetItemQuantity(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.Item GetAllItemDetail(string ItemBarCode)
        {
            try
            {
                return base.GetAllItemDetail(ItemBarCode);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new decimal? GetItemQuantityRate(int Id)
        {
            try
            {
                return base.GetItemQuantityRate(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public Entity.GetRefrenceByEmployee_Result GetRefrenceByEmployees(int Id)
        {
            try
            {
                return base.GetRefrenceByEmployee(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        public BusinessObject.OrderReceipt IssuanceItemPrint(int IssuanceID, string Culture)
        {
            try
            {
                int counter = 1;
                string path_ = "";
                string OrderDateII = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();

                var List = base.GetIssuancePrint(IssuanceID);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/IssuanceItem.html";
                else {
                    path_ = FolderPath + "OrderPrintTemplete/IssuanceItem_Urdu.html";
                    textAlign = "text-align:right;";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{IssuanceNo}", List[0].RequestNumber);
                myString = myString.Replace("{Issuedby}", List[0].IssuedBy);
                myString = myString.Replace("{IssuedTo}", List[0].IssuedTo);
                //if (Culture == "en-US")
                //{
                    OrderDateII = DateTime.Now.ToShortDateString();
                //}
                //else { OrderDateII = ConvertToEasternArabicNumerals(DateTime.Now.ToString("MM/dd/yyyy")); }
                myString = myString.Replace("{IssuedCurrentdate}", OrderDateII);
                myString = myString.Replace("{TotalAmount}", (Math.Floor(Convert.ToDecimal(List[0].IssuanceTotal * 100)) / 100).ToString());

                string TotalAmountInWords = base.changeToWords((Math.Floor(Convert.ToDecimal(List[0].IssuanceTotal * 100)) / 100).ToString(), false);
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
                        innerHtml += "<td  width=\"6%\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"10%\">" + entry.RequestNumber + "</td> ";
                        innerHtml += "<td  width=\"10%\">" + entry.IssueDate.ToShortDateString() + "</td> ";
                        innerHtml += "<td  width=\"15.0%\"style=\"direction: ltr; " + textAlign + "\">" + entry.ItemEng +' '+'('+ entry.ItemUrdu +')'+"</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Quantity + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:ltr;\">" + entry.UnitMeasures + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.Price + "</td> ";
                        innerHtml += "<td  width=\"9.0%\" style=\"text-align:center;\">" + entry.Item_Total + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:ltr;\">" + entry.IssuanceReceiptNo + "</td> ";
                        innerHtml += "<td  width=\"10.0%\" style=\"text-align:ltr;\">" + entry.IssuedTo + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\" " + textAlign +"\">" + entry.Department + "</td> ";
                        innerHtml += "<td  width=\"10.0%\" style=\" " + textAlign + "\">" + entry.IssuedBy + "</td> ";
                        innerHtml += "<td  width=\"11.0%\" style=\"text-align:left;\">" + entry.IssuedBy + "</td> ";
                        
                        innerHtml += "</tr>";
                        counter++;
                    }

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "IssuanceItemPrint";
                string ReportNo = " RPTIIS01 ";
                objPdf.HtmlToPDF("RPTIIS01", myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTIIS01";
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

        public new List<Entity.GetTopIssuance_Result> GetTopIssuance()
        {
            try
            {
                return base.GetTopIssuance();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllIssuanceReturnByItem_Result> GetDepartmentReturnPerson(int Id)
        {
            try
            {
                return base.GetDepartmentReturnPerson(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.GetItemAndDepartmentAgainstIssuance_Result> GetItemAndDepartmentIssuanceWise(string IssuanceNumber)
        {
            try
            {
                return base.GetItemAndDepartmentIssuanceWise(IssuanceNumber);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }


        public new int IssuanceReceiptItem(BusinessObject.Module.Settings.IssuanceItem IssuanceReceiptItem_, string List, int UserId ,string MergeOrderId)
        {

            try
            {
                List<BusinessObject.IssuanceReceiptItem> myDeserializedObjList = (List<BusinessObject.IssuanceReceiptItem>)Newtonsoft.Json.JsonConvert.DeserializeObject(List, typeof(List<BusinessObject.IssuanceReceiptItem>));
                string IsssuanceReceipt = CommonFunctions.IssuanceListToXml(myDeserializedObjList);
                return base.IssuanceReceiptItem(IssuanceReceiptItem_, IsssuanceReceipt, UserId , MergeOrderId);
                // return "true";

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }


        }

        public new bool UpdateApproveQty(int Id, string Quantity, string OrderId)
        {
            try
            {
                return base.UpdateApproveQty(Id, Quantity, OrderId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool UpdateIssuanceReturnQty(int Id, string Quantity, string OrderId)
        {
            try
            {
                return base.UpdateIssuanceReturnQty(Id, Quantity, OrderId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool IssuanceCompleteReturnItem(BusinessObject.Module.Settings.IssuanceItem IssuanceReceiptItem_, string List, int UserId, string MergeOrderId)
        {

            try
            {
                List<BusinessObject.IssuanceCompleteReturn> myDeserializedObjList = (List<BusinessObject.IssuanceCompleteReturn>)Newtonsoft.Json.JsonConvert.DeserializeObject(List, typeof(List<BusinessObject.IssuanceCompleteReturn>));
                string IsssuanceReceipt = CommonFunctions.IssuanceCompeteReturnListToXml(myDeserializedObjList);
                return base.IssuanceCompletedReturnItem(IssuanceReceiptItem_, IsssuanceReceipt, UserId, MergeOrderId);
                // return "true";

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }


        }

        public new bool DeleteIssuanceDetailItem(int Id, int? POMId)
        {
            try
            {
                return base.DeleteIssuanceDetailItem(Id, POMId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt IssuanceLoanReportPrint(string type, string SearchClause , string SearchClauseSumm, string Culture, string TotalAmountInUr, string TotalIssuanceAmount, string RemainingAmount, string GrandTotalReportEnd, string ReportType, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            try
            {
                int counter = 1;
                decimal? TotalAmount = 0;
                decimal? TotalAmountIssunaceDeptWise = 0;
                string HeaderReportType = "";
                string path_ = "";
                string path1 = "";
                string path_Header = "";
                string header_ = "";
                string footer_ = "";
                string path_Footer = "";
                string IssueDate = "";
                string DepartmentTittle = "";
                int DepartmentId = 0;
                string header_1 = "";
                var textAlignTotal = "";
                var textAlign = "text-align:left;";
                var DepartmentTittle1 = "";
                var myString = "";
                var myString1 = "";
                var FinalmyString = "";
                var htmlDocument = new HtmlDocument();

                var List = base.GetIssuanceLoanStatusPrint(type, SearchClause);
                var List1 = base.GetIssuanceLoanStatusPrint(type, SearchClause);
               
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
                { 
                    path_ = FolderPath + "OrderPrintTemplete/IssuanceLoanStatus.html";
                    path1 = FolderPath + "OrderPrintTemplete/LoanStatusBodyEng.html"; 
                    textAlignTotal = "text-align:right;";
                }
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/IssuanceLoanStatus_Urdu.html";
                    path1 = FolderPath + "OrderPrintTemplete/LoanStatusBodyUrdu.html";
                    path_Header = FolderPath + "OrderPrintTemplete/IssuanceLoanHeader_Urdu.html";
                    textAlignTotal = "text-align:left;";

                    System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    header_ = header.ReadToEnd();
                }

                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToShortDateString());
                //myString = myString.Replace("{Startdate}", objSearch.DateStart.ToString());
                //String.Format("{0:MM/dd/yyyy}", dt);
                //myString = myString.Replace("{Enddate}", objSearch.DateEnd.ToString());
                myString = myString.Replace("{DepartmentTittle}", DepartmentTittle1.ToString());
                IssueDate = DateTime.Now.ToShortDateString();
                HeaderReportType = ReportType;

                decimal GrandTotal = Math.Round(Convert.ToDecimal(List1.Select(x => x.TotalAmount).Sum()),2);
                decimal GrandTotalAmountRcvd = Math.Round(Convert.ToDecimal(List1.Select(x => x.PaymentTotalReceivedAmount).Distinct().Sum()),2);
                decimal GrandRemainingAmount =Math.Round(Convert.ToDecimal(List1.Select(x => x.PaymentBalanceAmount).Distinct().Sum()),2);
                decimal TotalRemainingAmount = Math.Round((GrandTotal - GrandTotalAmountRcvd),2);
                List.GroupBy(d => d.Department).ToList()
                   .ForEach(g => g.Skip(1).ToList().ForEach(o => o.Department = null));

                List<int> DepartmentID = new List<int>();
                DepartmentID = List.Select(o => o.DepartmentId).Distinct().ToList();

                List<string> IssunceCode = new List<string>();
                IssunceCode = List.Select(o => o.RequestNumber).Distinct().ToList();

                List<TotalLoanAmountwithDeptWise> departments = new List<TotalLoanAmountwithDeptWise>();
                foreach (var entry in List)
                {
                    TotalLoanAmountwithDeptWise obj = new TotalLoanAmountwithDeptWise();
                    obj.Recdepartments = entry.Department;
                    if (entry.Department != null)
                    {
                        obj.RecCount = List1.Where(x => x.Department == entry.Department).Count();
                        obj.IssunceRecCount = List1.Where(x => x.Department == entry.Department).Select(x => x.RequestNumber).Distinct().Count();
                        obj.TotalLoanAmountSum = Convert.ToDecimal(List1.Where(x => x.Department == entry.Department).Select(x => x.TotalAmount).Sum());
                        if (obj.IssunceRecCount > 1)
                        {                           
                            obj.TotalAmountReceived = Convert.ToDecimal(List1.Where(x => x.Department == entry.Department).Select(x => x.PaymentTotalReceivedAmount).Distinct().Sum());
                        }
                        else
                        {
                            obj.TotalAmountReceived = Convert.ToDecimal(List1.Where(x => x.Department == entry.Department).Select(x => x.PaymentTotalReceivedAmount).FirstOrDefault());
                        }
                        
                       // obj.TotalAmountReceived = Convert.ToDecimal(List1.Where(x => x.DepartmentId == entry.DepartmentId && x.PaymentIssuanceNo == entryIssuanceCode).Select(x => x.PaymentTotalReceivedAmount).Distinct().Sum());
                        departments.Add(obj);
                    }


                }

                List<TotalIssuanceCount> IssuanceListCount = new List<TotalIssuanceCount>();
                foreach (var entry in DepartmentID)
                {

                    foreach (var entryIssuanceCode in IssunceCode)
                    {
                        TotalIssuanceCount objItemCount = new TotalIssuanceCount();
                        int abc = List1.Where(x => x.DepartmentId == entry && x.RequestNumber == entryIssuanceCode).Count();
                        objItemCount.DepartmentId = entry;
                        objItemCount.IssuanceCode = entryIssuanceCode;
                        objItemCount.TotalIssuanceDeptwise = Convert.ToDecimal(List1.Where(x => x.DepartmentId == entry && x.RequestNumber == entryIssuanceCode).Select(x => x.PaymentTotalReceivedAmount).Distinct().Sum());
                        //TotalAmountIssunaceDeptWise = objItemCount.TotalIssuanceDeptwise;
                        objItemCount.IssuanceCount = abc;
                        IssuanceListCount.Add(objItemCount);
                    }

                }


                if (recordsContainerNode != null)
                {

                    var innerHtml = "";
                    int count = 0;
                    int ItemCount1 = 0;
                    int IssunceCount = 0;
                    foreach (var entry in List1)
                    {
                        count++;
                        innerHtml += "<tr style='direction:rtl; page-break-inside: avoid '> ";
                        if (count == 1)
                        {
                            innerHtml += "<td  width=\"11.0%\" style=\"text-align:center;\">" + entry.Department + "</td> ";
                        }
                        else
                        {
                            innerHtml += "<td  width=\"11.0%\"></td> ";
                        }
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.IssueDate.ToShortDateString() + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.RequestNumber + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.IssuanceReceiptNo + "</td> ";
                        if (Culture == "en-US")
                        {
                            innerHtml += "<td  width=\"15.0%\" style=\"text-align:center;\">" + entry.ItemName_en + "</td> ";
                        }
                        else
                        {
                            innerHtml += "<td  width=\"15.0%\" style=\"text-align:center;\">" + entry.ItemName_ur + "</td> ";
                        }
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.IssuancePrice + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.DiscountPrRate + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.Quantity + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + Math.Round(decimal.Parse(entry.TotalAmount.ToString()),2).ToString() + "</td> ";
                        innerHtml += "<td  width=\"11.0%\" style=\"text-align:center;\">" + entry.IssuedTo + "</td> ";
                        //innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.PaymentBalanceAmount + "</td> ";
                        innerHtml += "</tr>";
                        ItemCount1++;
                        foreach (var item in departments.Where(x => x.Recdepartments == entry.Department))
                        {
                            if (item.RecCount == count)
                            {
                                // item.TotalAmountSum
                                innerHtml += "<tr style='page-break-inside: avoid '>";
                                count = 0;
                                innerHtml += "<td colspan = 11 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + TotalAmountInUr + "" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "" + Math.Round(decimal.Parse(item.TotalLoanAmountSum.ToString()),2) + "</td> ";
                                innerHtml += "</tr>";

                                innerHtml += "<tr style='page-break-inside: avoid '>";
                                innerHtml += "<td colspan = 11 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + TotalIssuanceAmount + "" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "" + Math.Round(decimal.Parse(item.TotalAmountReceived.ToString()),2) + "</td> ";
                                innerHtml += "</tr>";

                                innerHtml += "<tr style='page-break-inside: avoid '>";
                                innerHtml += "<td colspan = 11 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + RemainingAmount + "" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "" + Math.Round(decimal.Parse((item.TotalLoanAmountSum - item.TotalAmountReceived).ToString()),2) + "</td> ";
                                innerHtml += "</tr>";

                            }
                        }
                        counter++;
                    }
                    innerHtml += "<tr style='page-break-inside: avoid '>";
                    innerHtml += "<td colspan = 11 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + "&nbsp;" + "</td> ";
                    innerHtml += "</tr>";
                    innerHtml += "<tr style='page-break-inside: avoid ;background-color: #8e8e8e;color: #fff;font - weight: bold; '>";
                    innerHtml += "<td colspan = 11 width=\"15.0%\" style=\"background-color: #8e8e8e;color: #fff;font-weight: bold; " + textAlignTotal + "\"> " + GrandTotalReportEnd + "" + "&nbsp;" + "</td> ";
                    innerHtml += "</tr>";


                    innerHtml += "<tr style='page-break-inside: avoid '>";
                    innerHtml += "<td colspan = 11 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + TotalAmountInUr + "" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "" + GrandTotal + "</td> ";
                    innerHtml += "</tr>";

                    innerHtml += "<tr style='page-break-inside: avoid '>";
                    innerHtml += "<td colspan = 11 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + TotalIssuanceAmount + "" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "" + GrandTotalAmountRcvd + "</td> ";
                    innerHtml += "</tr>";

                    innerHtml += "<tr style='page-break-inside: avoid '>";
                    innerHtml += "<td colspan = 11 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + RemainingAmount + "" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "" +  (GrandTotal - GrandTotalAmountRcvd) + "</td> "; //GrandRemainingAmount
                    innerHtml += "</tr>";
                   

                    var innerHtml1 = "";
                    int counter1 = 1;
                    System.IO.StreamReader reader1 = new System.IO.StreamReader(path1);
                    string readFile1 = reader1.ReadToEnd();
                    htmlDocument.LoadHtml(readFile1);
                    var recordsContainerNode1 = htmlDocument.GetElementbyId("itemRow1");
                    myString1 = readFile1;
                    myString1 = myString1.Replace("{GrandTotalSumm}", GrandTotal.ToString());
                    myString1 = myString1.Replace("{GrandTotalAmountRcvdSumm}", GrandTotalAmountRcvd.ToString());
                    myString1 = myString1.Replace("{TotalRemainingAmountSumm}", TotalRemainingAmount.ToString());
                    
                    string sDateTime; string EDateTime;
                    string[] sDate = objSearch.DateStart.Split('/');
                    sDateTime = sDate[1] + '/' + sDate[0] + '/' + sDate[2];

                    string[] EDate = objSearch.DateEnd.Split('/');
                    EDateTime = EDate[1] + '/' + EDate[0] + '/' + EDate[2];
                    var List3 = base.GetIssuanceLoanStatusSummaryPrint(type, SearchClauseSumm);                                      
                    if (recordsContainerNode1 != null)
                    {
                        int count123 = 0;
                        int ItemCount123 = 0;
                        foreach (var entry in List3)
                        {
                            innerHtml1 += "<tr>";
                            innerHtml1 += "<td  width=\"6%\">" + counter1 + "</td> ";                           
                            innerHtml1 += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Department + "</td> ";
                            innerHtml1 += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.IssuedName + "</td> ";
                            innerHtml1 += "<td  width=\"7.0%\" style=\"text-align:center;\">" + Math.Round(decimal.Parse(entry.TotalAmount.ToString()),2).ToString() + "</td> ";
                            innerHtml1 += "<td  width=\"7.0%\" style=\"text-align:center;\">" + Math.Round(decimal.Parse(entry.PaymentTotalReceivedAmount.ToString()),2).ToString() + "</td> ";
                            innerHtml1 += "<td  width=\"7.0%\" style=\"text-align:center;\">" + Math.Round(decimal.Parse(entry.PaymentBalanceAmount.ToString()),2).ToString() + "</td> ";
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
                        //innerHtml += "<tr style='page-break-inside: avoid'>";
                        //innerHtml += "<td colspan = 11 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + "&nbsp;" + "</td> ";
                        //innerHtml += "</tr>";
                        //innerHtml += "<tr style='page-break-inside: avoid ;background-color: #8e8e8e;color: #fff;font - weight: bold; '>";
                        //innerHtml += "<td colspan = 11 width=\"15.0%\" style=\"background-color: #8e8e8e;color: #fff;font-weight: bold; " + textAlignTotal + "\"> " + GrandTotalReportEnd + "" + "&nbsp;" + "</td> ";
                        //innerHtml += "</tr>";


                        //innerHtml += "<tr style='page-break-inside: avoid '>";
                        //innerHtml += "<td colspan = 11 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + TotalAmountInUr + "" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "" + GrandTotal + "</td> ";
                        //innerHtml += "</tr>";

                        //innerHtml += "<tr style='page-break-inside: avoid '>";
                        //innerHtml += "<td colspan = 11 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + TotalIssuanceAmount + "" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "" + GrandTotalAmountRcvd + "</td> ";
                        //innerHtml += "</tr>";

                        //innerHtml += "<tr style='page-break-inside: avoid '>";
                        //innerHtml += "<td colspan = 11 width=\"15.0%\" style=\" " + textAlignTotal + "\"> " + RemainingAmount + "" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + "" + (GrandTotal - GrandTotalAmountRcvd) + "</td> "; //GrandRemainingAmount
                        //innerHtml += "</tr>";
                    }
                   


                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                    myString1 = myString1.Replace("{td1}", innerHtml1);
                    FinalmyString = string.Concat(myString, myString1);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "IssuanceItemPrint";
                string ReportNo = " RPTILS ";
                objPdf.HtmlToPDFIssuanceLoanReport("RPTILS", FinalmyString, PathFolder, ReportNo, IssueDate, HeaderReportType, header_, footer_, header_1, objSearch);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTILS";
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

        public BusinessObject.OrderReceipt IssuanceDetailReport(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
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
                string header_1 = "";
                string footer_ = "";
                string path_Footer = "";
                string IssueDate = "";
                string DepartmentTittle = "";
                int DepartmentId = 0;
                var textAlignTotal = "";
                var DepartmentTittle1 = "";
                var htmlDocument = new HtmlDocument();

                var List = base.GetReportIssuance(type, SearchClause);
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
                {
                    path_ = FolderPath + "OrderPrintTemplete/IssuanceDetailList.html";
                    textAlignTotal = "text-align:right;";
                }


                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/IssuanceDetailList_Urdu.html";
                    path_Header = FolderPath + "OrderPrintTemplete/IssuanceDetailListHeader_Urdu.html";
                    textAlignTotal = "text-align:left;";

                    System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    header_ = header.ReadToEnd();

                }

                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{IssuedCurrentdate}", DateTime.Now.ToShortDateString());              
                IssueDate = DateTime.Now.ToShortDateString();
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";

                    foreach (var entry in List)
                    {

                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"6%\">" + counter + "</td> ";
                        if (Culture == "en-US")
                        {
                            innerHtml += "<td  width=\"12%\" style=\"text-align:center;\">" + entry.ItemName_en + "</td> ";
                        }
                        else
                        {
                            innerHtml += "<td  width=\"12%\" style=\"text-align:center;\">" + entry.ItemName_ur + "</td> ";
                        }

                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Quantity + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.IssuedDate.Value.ToShortDateString() + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.IssuedTo + "</td> ";
                        innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\">" + entry.IssuedBy + "</td> ";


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
                string ReportNo = " RPTIIS ";
                objPdf.HtmlToPDFIssuanceDetailReport("RPTIIS", myString, PathFolder, ReportNo, IssueDate, header_, footer_,header_1, objSearch);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTIIS";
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

        public string IssuanceLoanStatusFilterClause(BusinessObject.Module.ReportFilters.SearchFilter objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1 = 1 And II.IssuanceProcess = 'Credit' And (II.Quantity-ISNULL(IR.ReturnQuantity,0)) > 0 ";
            
                if (objSearch.Department != 0)
                {
                    SearchClause += " AND Dpt.DepartmentId =" + objSearch.Department;
                }
                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND cast(II.IssueDate as Date) Between cast('" + objSearch.DateStart + "' as Date) and cast('" + objSearch.DateEnd + "' as Date)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateStart)))
                {
                    SearchClause += " AND cast(II.IssueDate as Date) = cast('" + objSearch.DateStart + "' as Date)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND cast(II.IssueDate as Date) = cast('" + objSearch.DateEnd + "' as Date)";
                }
                if (objSearch.IssuedTo != 0)
                {
                    SearchClause += " AND IIM.IssueTo =" + objSearch.IssuedTo;
                }
                if (objSearch.IssuanceProcess == "1")
                {
                    SearchClause += " AND ISnull(pl.IsPaymentLoan,0) = 0";
                }
                else if (objSearch.IssuanceProcess == "2")
                {
                    SearchClause += " And ISnull(pl.IsPaymentLoan,0) = 1";
                }
                if (!(string.IsNullOrEmpty(objSearch.RequestNumber)))
                {
                    SearchClause += " AND IIM.RequestNumber = '"+ objSearch.RequestNumber +"'";
                }

                SearchClause += " Order by Dpt.DepartmentId , cast(II.IssueDate as Date) asc";
                return SearchClause;
            }
            catch (Exception)
            {

                return null;
            }
        }

        public string IssuanceLoanStatusSummaryFilterClause(BusinessObject.Module.ReportFilters.SearchFilter objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClauseSumm = "where 1 = 1 And II.IssuanceProcess = 'Credit' ";

                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClauseSumm += " AND cast(II.IssueDate as Date) Between cast('" + objSearch.DateStart + "' as Date) and cast('" + objSearch.DateEnd + "' as Date)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateStart)))
                {
                    SearchClauseSumm += " AND cast(II.IssueDate as Date) = cast('" + objSearch.DateStart + "' as Date)";
                }
                else if (!(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClauseSumm += " AND cast(II.IssueDate as Date) = cast('" + objSearch.DateEnd + "' as Date)";
                }

                if (objSearch.Department != 0)
                {
                    SearchClauseSumm += " AND Dpt.DepartmentId =" + objSearch.Department;
                }              
                if (objSearch.IssuedTo != 0)
                {
                    SearchClauseSumm += " AND IIM.IssueTo =" + objSearch.IssuedTo;
                }
                if (objSearch.IssuanceProcess == "1")
                {
                    SearchClauseSumm += " AND ISnull(pl.IsPaymentLoan,0) = 0";
                }
                else if (objSearch.IssuanceProcess == "2")
                {
                    SearchClauseSumm += " And ISnull(pl.IsPaymentLoan,0) = 1";
                }
                if (!(string.IsNullOrEmpty(objSearch.RequestNumber)))
                {
                    SearchClauseSumm += " AND IIM.RequestNumber = '" + objSearch.RequestNumber + "'";
                }
                return SearchClauseSumm;
            }
            catch (Exception)
            {

                return null;
            }
        }


        public class TotalLoanAmountwithDeptWise
        {
            public string Recdepartments { get; set; }
            public int RecCount { get; set; }
            public int IssunceRecCount { get; set; }
            public decimal TotalLoanAmountSum { get; set; }
            public decimal TotalAmountReceived { get; set; }
        }

        public class TotalIssuanceCount
        {
            public int IssuanceCount { get; set; }
            public decimal? TotalIssuanceDeptwise { get; set; }
            public int DepartmentId { get; set; }
            public string IssuanceCode { get; set; }
        }



    }
}

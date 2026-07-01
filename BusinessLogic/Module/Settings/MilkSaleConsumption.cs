using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
    public sealed class MilkSaleConsumption : DataAccess.Module.Settings.MilkSaleConsumption
    {
        #region Add/Update/Delete

        public new int UpdateMilkSaleConsumption(Entity.MilkSaleConsumption MilkSaleConsumption_, int UserId, out int id)
        {
            try
            {
                return base.UpdateMilkSaleConsumption(MilkSaleConsumption_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteMilkSaleConsumption(int Id)
        {
            try
            {
                return base.DeleteMilkSaleConsumption(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllMilkSaleConsumption_Result> GetAllMilkSaleConsumption()
        {
            try
            {
                return base.GetAllMilkSaleConsumption();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.MilkSaleConsumption GetMilkSaleConsumptionbyId(int? id)
        {
            try
            {
                return base.GetMilkSaleConsumptionbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        #endregion

        public new string GetMilkSaleConsumptionCount()
        {
            try
            {
                return base.GetMilkSaleConsumptionCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt MilkSaleConsumptionMonthlyReport(string Culture, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";             
                string header_ = "";
                string footer_ = "";
                string path_Footer = "";
                string IssueDate = "";               
                int DepartmentId = 0;
                var textAlign = "text-align:left;";
                var DepartmentTittle1 = "";
                var htmlDocument = new HtmlDocument();

                var List = base.GetMilkSaleConsumptionMonthlyReport(objSearch.DateStart, objSearch.DateEnd, objSearch.Items, objSearch.Department, objSearch.IsFastMovingItem);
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
                    path_ = FolderPath + "OrderPrintTemplete/MilkSaleConsumptionMonthlyReport.html";
                else
                {                    
                    path_ = FolderPath + "OrderPrintTemplete/MilkSaleConsumptionMonthlyReport_Urdu.html";
                    textAlign = "text-align:right;";
                 
                }

                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Startdate}", objSearch.DateStart.ToString());
                myString = myString.Replace("{Enddate}", objSearch.DateEnd.ToString());              
                IssueDate = DateTime.Now.ToShortDateString();
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    
                        foreach (var entry in List)
                        {                          
                            innerHtml += "<tr>";
                            innerHtml += "<td  width=\"6%\">" + counter + "</td> ";
                            
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.MilkSaleConsumptionDateTime.Value.ToShortDateString() + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Mourning + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Evening + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Total + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Admin + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Book + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Staff + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.TeaYogurt + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + 0.0 + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.TotalAmount + "</td> ";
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
                string ReportNo = " RPTMSC001 ";
                objPdf.HtmlToPDFMilkSaleConsumption("RPTMSC001", myString, PathFolder, ReportNo, IssueDate, header_, footer_);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTMSC001";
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

        public BusinessObject.OrderReceipt MilkSaleConsumptionStaffMonthlyReport(string Culture, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string header_ = "";
                string footer_ = "";
                string path_Footer = "";
                string IssueDate = "";
                int DepartmentId = 0;
                var textAlign = "text-align:left;";
                var innerHtml = "";
                decimal Total = 0;
                
                var htmlDocument = new HtmlDocument();
                
                var List = from r in MilkSaleConsumptions where r.MilkSaleConsumptionStaffName != null select new {r.MilkSaleConsumptionStaffName,r.MilkSaleConsumptionQty,r.MilkSaleConsumptionDateTime };                            
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                DepartmentId = objSearch.Department;
                
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/MilkSaleConsumptionStaffMonthlyReport.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/MilkSaleConsumptionStaffMonthlyReport_Urdu.html";
                    textAlign = "text-align:right;";

                }


                string sDateTime;
                string[] sDate = objSearch.DateStart.Split('/');
                sDateTime = sDate[1] + '/' + sDate[0] + '/' + sDate[2];

                var context = new Entity.InventoryManagementEntities();
                
                foreach (var item in List)
                {
                    innerHtml += "<tr>";
                    innerHtml += "<td  width=\"6%\">" + counter + "</td> ";
                    innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + item.MilkSaleConsumptionStaffName + "</td> ";
                    for (int i = 0; i < 31; i++)
                    {

                        DateTime StartDate = DateTime.Parse(sDateTime);
                        DateTime startDate = new DateTime(StartDate.Year, StartDate.Month, StartDate.Day).AddDays(i);
                        var Daywise = context.MilkSaleConsumptions.Where(x => x.MilkSaleConsumptionStaffName == item.MilkSaleConsumptionStaffName && x.MilkSaleConsumptionDateTime == startDate).Select(x => x.MilkSaleConsumptionQty).FirstOrDefault();
                     
                        if (Daywise != null)
                        {
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + Daywise + "</td> ";
                            Total += Convert.ToDecimal(Daywise);
                        }
                        else
                        {
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">0</td> ";
                        }
                    }
                    innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + Total + "</td> ";
                    innerHtml += "</tr>";
                    counter++;
                    Total = 0;
                }
                
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Startdate}", objSearch.DateStart.ToString());
                myString = myString.Replace("{Enddate}", objSearch.DateEnd.ToString());
                IssueDate = DateTime.Now.ToShortDateString();
               
                  
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
              
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "IssuanceItemPrint";
                string ReportNo = " RPTMSC002 ";
                objPdf.HtmlToPDFMilkSaleConsumption("RPTMSC002", myString, PathFolder, ReportNo, IssueDate, header_, footer_);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTMSC002";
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

using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.DisciplineInfo
{
    public sealed class DisciplineInfo : DataAccess.Module.DisciplineInfo.DisciplineInfo
    {
        #region Student Discipline Info
        public int UpdateStudentDisciplineInfoDetail(BusinessObject.Module.DisciplineInfo.DisciplineInfo DisciplineInfoDetail_, int UserId, out long Id)
        {
            try
            {
                return base.UpdateStudentDisciplineInfoDetail(DisciplineInfoDetail_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new string GetStudentDisciplineInfoCounts()
        {
            try
            {
                return base.GetStudentDisciplineInfoCounts();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.SMS_GetAllStudentDisciplineInfoDetail_Result> GetAllStudentDisciplineInfoDetails()
        {
            try
            {
                return base.GetAllStudentDisciplineInfoDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public BusinessObject.Module.DisciplineInfo.DisciplineInfo GetStudentDisciplineDetailbyId(int? id)
        {
            try
            {
                return base.GetStudentDisciplineDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new bool DeleteStudentDisciplineInfoDetail(int Id)
        {
            try
            {
                return base.DeleteStudentDisciplineInfoDetail(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Report
        public string ReportStudentDisciplineInfoDetailFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId,string NatureOfViolence)
        {
            try
            {
                string SearchClause = "where 1=1 And SDI.IsDeleted = 0 ";
                if (!(string.IsNullOrEmpty(objSearch.DateStart)))
                {
                    SearchClause += " AND  cast(SDI.StudentDisciplineDate as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date) ";
                    
                }
                if (objSearch.JamiaCode != null)
                {
                    SearchClause += " AND SDI.StudentCode = '" + objSearch.JamiaCode + "'";
                }
                if (NatureOfViolence != null)
                {
                    SearchClause += " AND Lesson= N'" + NatureOfViolence + "'";
                }

                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public string ReportStudentDisciplineInfoSummaryDetailFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1=1 And SDI.IsDeleted = 0 ";
                if (!(string.IsNullOrEmpty(objSearch.DateStart)))
                {
                    SearchClause += " AND  cast(SDI.StudentDisciplineDate as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date) ";

                }
                if (objSearch.Class != null)
                {
                    SearchClause += " AND SDI.StudentClass = N'" + objSearch.Class + "'";
                }
                if (objSearch.JamiaCode != null)
                {
                    SearchClause += " AND StudentCode = '" + objSearch.JamiaCode + "'";
                }

                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public BusinessObject.OrderReceipt ReportStudentDisciplineInfoDetailPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                int DepartmentId = 0;
                string IssueDate = "";
                var htmlDocument = new HtmlDocument();
                var List = base.GetReportStudentDisciplineInfoDetail(type, SearchClause);
                var myString = "";
                var innerHtml = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (objSearch.TypeStatement == "1")
                {
                    if (Culture == "en-US")
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportStudentInfo_Eng.html";
                    }
                    else
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportStudentDisciplineInfoDetailPrayers_Urdu.html";
                    }
                }
                else if (objSearch.TypeStatement == "2")
                {
                    if (Culture == "en-US")
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportStudentInfo_Eng.html";
                    }
                    else
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportStudentDisciplineInfoDetailExercise_Urdu.html";
                    }
                }
                else if (objSearch.TypeStatement == "3")
                {
                    if (Culture == "en-US")
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportStudentInfo_Eng.html";
                    }
                    else
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportStudentDisciplineInfoDetailAssembly_Urdu.html";
                    }
                }
                else if (objSearch.TypeStatement == "4")
                {
                    if (Culture == "en-US")
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportStudentInfo_Eng.html";
                    }
                    else
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportStudentDisciplineInfoDetailLessons_Urdu.html";
                    }
                }
                else if (objSearch.TypeStatement == "5")
                {
                    if (Culture == "en-US")
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportStudentInfo_Eng.html";
                    }
                    else
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportStudentDisciplineInfoDetailStudyAndDiscussion_Urdu.html";
                    }
                }
                else if (objSearch.TypeStatement == "6")
                {
                    if (Culture == "en-US")
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportStudentInfo_Eng.html";
                    }
                    else
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportStudentDisciplineInfoDetailOtherOffenses_Urdu.html";
                    }
                }
                DepartmentId = objSearch.ShopID;

                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("MM/dd/yyyy"));
                IssueDate = DateTime.Now.ToShortDateString();

                if (recordsContainerNode != null)
                {
                    if (objSearch.TypeStatement == "1")
                    {
                        foreach (var entry in List)
                        {
                            innerHtml += "<tr>";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.StudentName + "</td> ";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.StudentCode + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.StudentClass + "</td> ";
                            //innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Violation + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Nature + "</td> ";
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
                        myString = myString.Replace("{ReportNo}", "RPTSTDD01");
                        recordsContainerNode.InnerHtml = innerHtml;
                        myString = myString.Replace("{td}", innerHtml);
                    }
                    else if (objSearch.TypeStatement == "2")
                    {
                        foreach (var entry in List)
                        {
                            innerHtml += "<tr>";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.StudentName + "</td> ";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.StudentCode + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.StudentClass + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Nature + "</td> ";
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
                        myString = myString.Replace("{ReportNo}", "RPTSTDD01");
                        recordsContainerNode.InnerHtml = innerHtml;
                        myString = myString.Replace("{td}", innerHtml);
                    }
                    else if (objSearch.TypeStatement == "3")
                    {
                        foreach (var entry in List)
                        {
                            innerHtml += "<tr>";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.StudentName + "</td> ";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.StudentCode + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.StudentClass + "</td> ";
                            //innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Violation + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Nature + "</td> ";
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
                        myString = myString.Replace("{ReportNo}", "RPTSTDD01");
                        recordsContainerNode.InnerHtml = innerHtml;
                        myString = myString.Replace("{td}", innerHtml);
                    }
                    else if (objSearch.TypeStatement == "4")
                    {
                        foreach (var entry in List)
                        {
                            innerHtml += "<tr>";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.StudentName + "</td> ";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.StudentCode + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.StudentClass + "</td> ";
                            //innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Violation + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Nature + "</td> ";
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
                        myString = myString.Replace("{ReportNo}", "RPTSTDD01");
                        recordsContainerNode.InnerHtml = innerHtml;
                        myString = myString.Replace("{td}", innerHtml);
                    }
                    else if (objSearch.TypeStatement == "5")
                    {
                        foreach (var entry in List)
                        {
                            innerHtml += "<tr>";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.StudentName + "</td> ";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.StudentCode + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.StudentClass + "</td> ";
                            //innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Violation + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Nature + "</td> ";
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
                        myString = myString.Replace("{ReportNo}", "RPTSTDD01");
                        recordsContainerNode.InnerHtml = innerHtml;
                        myString = myString.Replace("{td}", innerHtml);
                    }
                    else if (objSearch.TypeStatement == "6")
                    {
                        foreach (var entry in List)
                        {
                            innerHtml += "<tr>";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.StudentName + "</td> ";
                            innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.StudentCode + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.StudentClass + "</td> ";
                            //innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Violation + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Nature + "</td> ";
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
                        myString = myString.Replace("{ReportNo}", "RPTSTDD01");
                        recordsContainerNode.InnerHtml = innerHtml;
                        myString = myString.Replace("{td}", innerHtml);
                    }
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTSTDD01";
                objPdf.HtmlToPDFReportAccTrans(ReportNo, myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTSTDD01";
                reader.Close();
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt ReportStudentDisciplineInfoSummaryDetailPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                int DepartmentId = 0;
                string IssueDate = "";
                var htmlDocument = new HtmlDocument();
                var List = base.GetReportStudentDisciplineInfoDetail(type, SearchClause);
                var myString = "";
                var innerHtml = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                
                    if (Culture == "en-US")
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportStudentInfo_Eng.html";
                    }
                    else
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportStudentDisciplineInfoSummaryDetail_Urdu.html";
                    }
                
               
                DepartmentId = objSearch.ShopID;

                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("MM/dd/yyyy"));
                myString = myString.Replace("{Class}", objSearch.Class);
                IssueDate = DateTime.Now.ToShortDateString();

                if (recordsContainerNode != null)
                {                    
                        foreach (var entry in List)
                        {
                            innerHtml += "<tr>";
                            innerHtml += "<td  width=\"7%\" style=\"text-align:center;\">" + counter + "</td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\">" + entry.StudentName + "</td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\">" + entry.StudentCode + "</td> ";
                        if (entry.Lesson == "نماز و مناجات")
                        {
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\">" + entry.Lesson + "</td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";

                        }
                         else if (entry.Lesson == "ورزش")
                        {
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\">" + entry.Lesson + "</td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";

                        }
                        else if(entry.Lesson == "اسمبلی")
                        {
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\">" + entry.Lesson + "</td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                        }
                        else if (entry.Lesson == "دروس")
                        {
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\">" + entry.Lesson + "</td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                        }
                        else if (entry.Lesson == "مطالعہ و مباحثہ")
                        {
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\">" + entry.Lesson + "</td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                        }
                        else if (entry.Lesson == "دیگر تخلفات")
                        {
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\">" + entry.Lesson + "</td> ";
                        }
                        else 
                        {
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\"></td> ";
                        }

                        innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\">" + entry.Nature + "</td> ";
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
                        myString = myString.Replace("{ReportNo}", "RPTSTDD02");
                        recordsContainerNode.InnerHtml = innerHtml;
                        myString = myString.Replace("{td}", innerHtml);                                    
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTSTDD02";
                objPdf.HtmlToPDFReportAccTrans(ReportNo, myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTSTDD02";
                reader.Close();
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt ReportStudentDisciplineInfoWeeklyWiseDetailPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                int DepartmentId = 0;
                string IssueDate = "";
                var htmlDocument = new HtmlDocument();
                var List = base.GetReportStudentDisciplineInfoDetail(type, SearchClause);
                var myString = "";
                var innerHtml = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportStudentInfo_Eng.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportStudentDisciplineInfoWeeklyWiseDetail_Urdu.html";
                }

                DateTimeFormatInfo usCinfo = new CultureInfo("en-US", false).DateTimeFormat;
                DepartmentId = objSearch.ShopID;

                DateTimeFormatInfo dfi = DateTimeFormatInfo.CurrentInfo;
                Calendar cal = dfi.Calendar;
                dfi.CalendarWeekRule = CalendarWeekRule.FirstDay;
                DateTime obtDate = Convert.ToDateTime(objSearch.DateStart, usCinfo);
                
                int weekNumber = GetWeekNumberInMonth(obtDate);               

                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("MM/dd/yyyy"));
                myString = myString.Replace("{Monthly}", obtDate.ToString("MMMM"));
                myString = myString.Replace("{Weekly}", weekNumber.ToString());
                myString = myString.Replace("{Class}", objSearch.Class);
                IssueDate = DateTime.Now.ToShortDateString();

                if (recordsContainerNode != null)
                {
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"5%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + entry.StudentName + "</td> ";
                        innerHtml += "<td  width=\"5%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + entry.StudentCode + "</td> ";
                        if (entry.StudentDisciplineDate.Value.DayOfWeek == DayOfWeek.Saturday)
                        {
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Delay" ? entry.Nature : "") + "</td> ";
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Absence" ? entry.Nature : "") + "</td> ";
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Disorder" ? entry.Nature : "") + "</td> ";
                        }
                        else
                        {
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                        }
                        if (entry.StudentDisciplineDate.Value.DayOfWeek == DayOfWeek.Sunday)
                        {
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Delay" ? entry.Nature : "") + "</td> ";
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Absence" ? entry.Nature : "") + "</td> ";
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Disorder" ? entry.Nature : "") + "</td> ";

                        }
                        else
                        {
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                        }
                        if (entry.StudentDisciplineDate.Value.DayOfWeek == DayOfWeek.Monday)
                        {
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Delay" ? entry.Nature : "") + "</td> ";
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Absence" ? entry.Nature : "") + "</td> ";
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Disorder" ? entry.Nature : "") + "</td> ";

                        }
                        else
                        {
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                        }
                        if (entry.StudentDisciplineDate.Value.DayOfWeek == DayOfWeek.Tuesday)
                        {
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Delay" ? entry.Nature : "") + "</td> ";
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Absence" ? entry.Nature : "") + "</td> ";
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Disorder" ? entry.Nature : "") + "</td> ";

                        }
                        else
                        {
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                        }
                        if (entry.StudentDisciplineDate.Value.DayOfWeek == DayOfWeek.Wednesday)
                        {
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Delay" ? entry.Nature : "") + "</td> ";
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Absence" ? entry.Nature : "") + "</td> ";
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Disorder" ? entry.Nature : "") + "</td> ";

                        }
                        else
                        {
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                        }
                        if (entry.StudentDisciplineDate.Value.DayOfWeek == DayOfWeek.Thursday)
                        {
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Delay" ? entry.Nature : "" )+ "</td> ";
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Absence" ? entry.Nature : "" )+ "</td> ";
                            innerHtml += "<td  width=\"3%\" style=\"font-size:20px;text-align:center; font-weight:bold\">" + (entry.Violation == "Disorder" ? entry.Nature : "" )+ "</td> ";


                        }
                        else
                        {
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                            innerHtml += "<td  width=\"3%\" style=\"text-align:center;\"></td> ";
                        }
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
                    myString = myString.Replace("{ReportNo}", "RPTSTDD03");
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTSTDD03";
                objPdf.HtmlToPDFReportStudentDisiciplineInfo(ReportNo, myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTSTDD03";
                reader.Close();
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        static int GetWeekNumberInMonth(DateTime date)
        {
            // Get the first day of the month
            DateTime firstOfMonth = new DateTime(date.Year, date.Month, 1);

            // Get the ISO 8601 week of year for the first day of the month
            Calendar calendar = CultureInfo.CurrentCulture.Calendar;
            DayOfWeek dayOfWeek = CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;

            // Get the week number of the first day of the month
            int firstWeekOfMonth = calendar.GetWeekOfYear(firstOfMonth, CalendarWeekRule.FirstDay, dayOfWeek);

            // Get the week number of the current date
            int currentWeek = calendar.GetWeekOfYear(date, CalendarWeekRule.FirstDay, dayOfWeek);

            // Calculate the week number within the month
            int weekNumberInMonth = currentWeek - firstWeekOfMonth + 1;

            return weekNumberInMonth;
        }
        #endregion
    }
}

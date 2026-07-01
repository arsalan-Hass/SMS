using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BusinessLogic.Module.AttendanceRecord
{
    public sealed class AttendanceRecord : DataAccess.Module.AttendanceRecord.AttendanceRecord
    {
        public int UpdateAttendanceRecordInfoDetail(BusinessObject.Module.AttendanceRecord.AttendanceRecord AttendanceRecord_, int UserId, out int Id)
        {
            try
            {
                return base.UpdateAttendanceRecordInfoDetail(AttendanceRecord_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.Module.AttendanceRecord.AttendanceRecord GetAttendanceRecordDetailbyId(int? id)
        {
            try
            {
                return base.GetAttendanceRecordDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.AttendanceRecord.AttendanceRecord GetAttendanceRecordPreAbsDetailbyId(string id)
        {
            try
            {
                return base.GetAttendanceRecordPreAbsDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllAttendanceMasterRecordInfo_Result> GetAllAttendanceMasterRecordInfo()
        {
            try
            {
                    return base.GetAllAttendanceMasterRecordInfo();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string ImportAttendanceInfoDataSet(DataSet ds, int UserId, string Culture)
        {
            try
            {
                return base.ImportAttendanceInfoDataSet(ds, UserId, Culture);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
                //
            }
        }

        public new List<Entity.SMS_GetAllCheckInAttendanceRecordInfo_Result> GetAllCheckInAttendanceRecordInfo(int? month)
        {
            try
            {
                var list = base.GetAllCheckInAttendanceRecordInfo(month);

                List<Entity.SMS_GetAllCheckInAttendanceRecordInfo_Result> fList = new List<Entity.SMS_GetAllCheckInAttendanceRecordInfo_Result>();

                if (list != null && list.Count > 0)
                {
                    fList = list;

                    list
                        .Select(row => row.JamiaCode)
                        .Distinct()
                        .ToList()
                        .ForEach((j) =>
                        {
                            var actualDAys = GetDates(DateTime.Now.Year, (int)month);
                            var missingDays = actualDAys.Where(x => !list.Where(a => a.JamiaCode == j).Select(a => a.AttendanceDate).Contains(x)).ToList();

                            var row = list.FirstOrDefault(x => x.JamiaCode == j);

                            fList.AddRange(missingDays
                                    .Select(x => new Entity.SMS_GetAllCheckInAttendanceRecordInfo_Result
                                    {
                                        AttendanceDate = x,
                                        AttendanceDateTime = x,
                                        CardNo = row.CardNo,
                                        LocationID = row.LocationID,
                                        Name = row.Name,
                                        IDNumber = row.IDNumber,
                                        AttendanceStatus = x.ToString("dddd") == "Friday" || x.ToString("dddd") == "جمعه" ? "Friday" : "Absent",
                                        JamiaCode = row.JamiaCode,
                                        DepartmentName = row.DepartmentName,
                                        AttendanceID = 0,
                                        Status = "N/A",
                                        VerifyCode = row.VerifyCode,
                                        WorkCode = row.WorkCode,
                                    }).ToList());
                        });

                    fList = fList.OrderBy(x => x.JamiaCode).ToList();
                }
                return fList;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public int UpdateAttendanceRecordPresAbsDetail(BusinessObject.Module.AttendanceRecord.AttendanceRecord AttendanceRecord_, int UserId, out int Id)
        {
            try
            {
                return base.UpdateAttendanceRecordPresAbsDetail(AttendanceRecord_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetStaffLeaveRecordDetailCounts()
        {
            try
            {
                return base.GetStaffLeaveRecordDetailCounts();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public int UpdateStaffLeaveRecordDetail(BusinessObject.Module.AttendanceRecord.AttendanceRecord StaffLeaveRecordDetail_, int UserId, out int Id)
        {
            try
            {
                return base.UpdateStaffLeaveRecordDetail(StaffLeaveRecordDetail_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllStaffLeaveRecordDetail_Result> GetAllStaffLeaveRecordDetail()
        {
            try
            {
                return base.GetAllStaffLeaveRecordDetail();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.AttendanceRecord.AttendanceRecord GetLeaveRecordDetailbyId(int? id)
        {
            try
            {
                return base.GetLeaveRecordDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteLeaveRecordDetail(int Id)
        {
            try
            {
                return base.DeleteLeaveRecordDetail(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public static List<DateTime> GetDates(int year, int month)
        {
            return Enumerable.Range(1, DateTime.DaysInMonth(year, month))  // Days: 1, 2 ... 31 etc.
                             .Select(day => new DateTime(year, month, day)) // Map each day to a date
                             .ToList(); // Load dates into a list
        }

        public string ReportIndividualEmployeeAttendanceFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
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

                //SearchClause += "  order by Result.RequestNumber desc";
                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public BusinessObject.OrderReceipt ReportIndividualEmployeeAttendancePrint(string fromDate, string toDate, string jamiaCode ,int Currentmonthdays , string fullMonthName, string Culture)
        {
            try
            {
                int counter = 1;
                int count = 0;
                string header_1 = "";
                int ItemCount1 = 0;
                int? AbsentDays = 1;
                int? TotalAbsentDays = 1;
                int? TotalPresentDays = 0;
                string path_ = "";
                string path_Header = "";
                string header_ = "";
                string footer_ = "";
                string IssueDate = "";
                string StartDate = "";
                string EndDate = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();

                var List = base.SMS_ReportIndividualEmployeeAttendance(fromDate, toDate, jamiaCode, Currentmonthdays).ToList();
                var myString = "";
                //var lastRow = List.OrderByDescending(o => Convert.ToInt32(o.Outref)).FirstOrDefault().Balance;

                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                //  path_ = FolderPath + "OrderPrintTemplete/ReportAccountStatementPrint.html";

                if (Culture == "en-US")
                    path_ = FolderPath + "AccountPrintTemplete/ReportAccountStatementPrint.html";
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportIndividualEmployeeAttendance_Urd.html";
                    //path_Header = FolderPath + "AccountPrintTemplete/ReportAccountStatementHeaderPrint_Urdu.html";
                    textAlign = "text-align:right;";
                    //System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    //header_ = header.ReadToEnd();
                }

                DateTime DateStart = Convert.ToDateTime(fromDate);
                DateTime DateEnd = Convert.ToDateTime(toDate);

                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("dd/MM/yyyy"));
                myString = myString.Replace("{Startdate}", DateStart.ToShortDateString());

                myString = myString.Replace("{Enddate}", DateEnd.ToShortDateString());

                myString = myString.Replace(" {Name}", List[0].Name);
                myString = myString.Replace("{DepartmentName}", List[0].DepartmentName);
                myString = myString.Replace("{fullMonthName}", fullMonthName);
                //myString = myString.Replace("{AccountTitle}", objSearch.AccountTitle.ToString());
                IssueDate = DateTime.Now.ToString("dd/MM/yyyy");
                StartDate = DateStart.ToString("dd/MM/yyyy");
                EndDate = DateEnd.ToString("dd/MM/yyyy");
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List.ToList())
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.JamiaCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.CountCurrentMonth + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Name + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.DepartmentName + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.AttendanceDate.Value.ToShortDateString() + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.NoOfLeaveDays + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.TotalWorkingHours + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.WorkHoursFromDetail + "</td> ";
                        if (entry.TotalWorkingHours == 0)
                        {
                            TotalPresentDays = entry.TotalPresentDays - AbsentDays;
                            TotalAbsentDays = AbsentDays;
                            AbsentDays++;
                        }
                        //innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.TotalPresentDays + "</td> ";
                        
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
                    myString = myString.Replace("{TotalPresentMonth}", List[0].TotalPresentDays.ToString());
                    myString = myString.Replace("{TotalPresentDays}", TotalPresentDays.ToString());
                    myString = myString.Replace("{TotalAbsentDays}", TotalAbsentDays.ToString());
                    //myString = myString.Replace("{totCredit}", CreditTotal.ToString());
                    myString = myString.Replace("{ReportNo}", "RPTAS01");
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTAR01";
                objPdf.HtmlToPDFReportIndividualEmployeeAttendance("RPTAR01", myString, PathFolder, ReportNo, IssueDate, StartDate, EndDate, header_, footer_, header_1);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTAR01";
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


        //private string GetAttendaceStatus(DateTime x)
        //{
        //    try
        //    {
        //        string statusText = "";
        //        var AttendaceStatus = x.ToString("dddd") == "Friday" || x.ToString("dddd") == "جمعه" ? "Friday" : "Absent";
        //        if(x.s)
        //        return AttendaceStatus;

        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        return "N/A";
        //    }
        //}


    }
}

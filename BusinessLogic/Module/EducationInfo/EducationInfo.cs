using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.EducationInfo
{
    public sealed class EducationInfo : DataAccess.Module.EducationInfo.EducationInfo
    {
        #region Education Student Info

        public int UpdateEducationStudentInfoDetail(BusinessObject.Module.EducationInfo.EducationInfo EducationInfo_, int UserId, out int Id)
        {
            try
            {
                return base.UpdateEducationStudentInfoDetail(EducationInfo_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new string GetEducationStuentInfoCount()
        {
            try
            {
                return base.GetEducationStuentInfoCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.SMS_GetAllEducationStudentInfo_Result> GetAllEducationStudentInfo()
        {
            try
            {
                return base.GetAllEducationStudentInfo();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new BusinessObject.Module.EducationInfo.EducationInfo GetEducationStudentbyId(int? id)
        {
            try
            {
                return base.GetEducationStudentbyId(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new bool DeleteEducationStuentInfoDetail(int Id, int CUserId)
        {
            try
            {
                return base.DeleteEducationStuentInfoDetail(Id, CUserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Leave Record Details
        public int UpdateStudentVacationInfoDetail(BusinessObject.Module.EducationInfo.EducationInfo EducationInfoDetail_, int UserId, out long Id)
        {
            try
            {
                return base.UpdateStudentVacationInfoDetail(EducationInfoDetail_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new string GetStudentVacationInfoCounts()
        {
            try
            {
                return base.GetStudentVacationInfoCounts();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.SMS_GetAllSStudentVacationInfoDetail_Result> GetAllStudentVacationInfoDetail()
        {
            try
            {
                return base.GetAllStudentVacationInfoDetail();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public BusinessObject.Module.EducationInfo.EducationInfo GetStudentVacationDetailbyId(int? id)
        {
            try
            {
                return base.GetStudentVacationDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new bool DeleteStudentVacationInfoDetail(int Id)
        {
            try
            {
                return base.DeleteStudentVacationInfoDetail(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Student Daily Attendance

        public new int UpdateStudentDailyAttendance(BusinessObject.Module.EducationInfo.EducationInfo obj, string List, int UserId, string Mode, string SystemCode)
        {
            try
            {
                List<BusinessObject.StudentDailyAttendances> myDeserializedObjList = (List<BusinessObject.StudentDailyAttendances>)Newtonsoft.Json.JsonConvert.DeserializeObject(List, typeof(List<BusinessObject.StudentDailyAttendances>));
                string ItemRequirement = CommonFunctions.StdDailyAttendanceToXml(myDeserializedObjList);
                return base.UpdateStudentDailyAttendance(obj, ItemRequirement, UserId, Mode, SystemCode);
                // return "true";

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetStudentDailyAttendanceCounts()
        {
            try
            {
                return base.GetStudentDailyAttendanceCounts();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllStudentDailyAttendanceMaster_Result> GetAllStudentDailyAttendanceMaster()
        {
            try
            {
                return base.GetAllStudentDailyAttendanceMaster();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllStudentDailyAttendanceDetail_Result> GetAllStudentDailyAttendanceByMasterId(int? id)
        {
            try
            {
                return base.GetAllStudentDailyAttendanceByMasterId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }


        #endregion

        #region Exam Get Marks Monthly Wise

        public new int UpdateStudentObtainedMarksMonthlyWise(BusinessObject.Module.EducationInfo.EducationInfo obj, string List, int UserId, string Mode, string SystemCode)
        {
            try
            {
                List<BusinessObject.StudentExamObtainedMarksMonthly> myDeserializedObjList = (List<BusinessObject.StudentExamObtainedMarksMonthly>)Newtonsoft.Json.JsonConvert.DeserializeObject(List, typeof(List<BusinessObject.StudentExamObtainedMarksMonthly>));
                string ItemRequirement = CommonFunctions.StdExamObtMarksMonthlyToXml(myDeserializedObjList);
                return base.UpdateStudentObtainedMarksMonthlyWise(obj, ItemRequirement, UserId, Mode, SystemCode);
                // return "true";

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetStudentObtainedMarksMonthlyWiseCounts()
        {
            try
            {
                return base.GetStudentObtainedMarksMonthlyWiseCounts();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllStudentObtainedMarksMonthlyWiseMaster_Result> GetAllStudentObtainedMarksMonthlyWiseMaster()
        {
            try
            {
                return base.GetAllStudentObtainedMarksMonthlyWiseMaster();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllStudentObtainedMarksMonthlyWiseDetail_Result> GetAllStudentObtainedMarksMonthlyWiseByMasterId(int? id)
        {
            try
            {
                return base.GetAllStudentObtainedMarksMonthlyWiseByMasterId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion

        #region Reports
        public string ReportStudentDailyAttendnaceFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1=1 And SDAM.IsDeleted = 0";

                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND  cast(SDAM.StudentDailyAttendanceCurrentDate as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date)";
                }
                if (objSearch.ExamLevelSubjectsLevel != null)
                {
                    SearchClause += " AND SDAM.StudentDailyAttendanceSubjectsLevel = N'" + objSearch.ExamLevelSubjectsLevel + "'";
                }
                if (objSearch.EducationSystem != null)
                {
                    SearchClause += " AND SDAM.StudentDailyAttendanceEducationSystem = N'" + objSearch.EducationSystem + "'";
                }
                if (objSearch.Section != null)
                {
                    SearchClause += " AND SDAM.StudentDailyAttendanceCurrentSection = N'" + objSearch.Section + "'";
                }
                if (objSearch.JamiaCode != null)
                {
                    SearchClause += " AND SDAD.StudentDailyAttendanceStdCode = '" + objSearch.JamiaCode + "'";
                }
                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public BusinessObject.OrderReceipt ReportStudentDailyAttendnacePrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string IssueDate = "";
                DateTime StartDate = DateTime.Now;
                DateTime EndDate = DateTime.Now;
                var htmlDocument = new HtmlDocument();
                var List = base.SMS_ReportStudentDailyAttendanceInfo(type, SearchClause).ToList();
                var myString = "";
                string StudentDailyAttendanceStatus = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportStudentDailyAttendance_Eng.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportStudentDailyAttendance_Urdu.html";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                //StartDate = DateTime.Parse(objSearch.DateStart);
                //EndDate = DateTime.Parse(objSearch.DateEnd);

                string[] sDate = objSearch.DateStart.Split('/');
                string sDateTime = sDate[1] + '/' + sDate[0] + '/' + sDate[2];

                string[] eDate = objSearch.DateEnd.Split('/');
                string eDateTime = eDate[1] + '/' + eDate[0] + '/' + eDate[2];
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("dd/MM/yyyy"));
                myString = myString.Replace("{Startdate}", sDateTime);
                myString = myString.Replace("{Enddate}", eDateTime);
                myString = myString.Replace("{SubjectsLevel}", List[0].StudentDailyAttendanceSubjectsLevel);
                myString = myString.Replace("{EducationSystem}", List[0].StudentDailyAttendanceEducationSystem);
                myString = myString.Replace("{Section}", List[0].StudentDailyAttendanceCurrentSection);
                IssueDate = DateTime.Now.ToShortDateString();

                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                       if (entry.StudentDailyAttendanceStatus == " ")
                        {
                            StudentDailyAttendanceStatus = " ";
                        }
                        else if (entry.StudentDailyAttendanceStatus == "Present")
                        {
                            StudentDailyAttendanceStatus = "حاضری ";
                        }
                        else if (entry.StudentDailyAttendanceStatus == "Illness")
                        {
                            StudentDailyAttendanceStatus = "بیمار ";
                        }
                        else if (entry.StudentDailyAttendanceStatus == "HasTakenLeave")
                        {
                            StudentDailyAttendanceStatus = "چھٹی لیکر گیا ہے ";
                        }
                        else
                        {
                            StudentDailyAttendanceStatus = "غیر حاضری";
                        }
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"2.8%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"3.7%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + entry.StudentDailyAttendanceStdCode + "</td> ";
                        innerHtml += "<td  width=\"2.7%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + entry.StudentDailyAttendanceStdName + "</td> ";
                        innerHtml += "<td  width=\"2.7%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + entry.StudentDailyAttendanceFatherName + "</td> ";
                        innerHtml += "<td  width=\"2.7%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + entry.StudentDailyAttendanceCurrentDate.Value.ToShortDateString() + "</td> ";
                        innerHtml += "<td  width=\"2.8%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + StudentDailyAttendanceStatus + "</td> ";
                        
                        //innerHtml += "<td  width=\"5.7%\" style=\"text-align:center;border: 1px solid gray;\">" + EmpWorkDailyBasisApproval + "</td> ";

                        //innerHtml += "<td  width=\"5.7%\" style=\"text-align:center;border: 1px solid gray;\">" + entry.EmpWorkDailyBasisPriority + "</td> ";
                        //innerHtml += "<td  width=\"5.7%\" style=\"text-align:center;border: 1px solid gray;\">" + entry.EmpWorkDailyBasisStartDate + "</td> ";
                        //innerHtml += "<td  width=\"5.7%\" style=\"text-align:center;border: 1px solid gray;\">" + entry.EmpWorkDailyBasisEndDate + "</td> ";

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
                    myString = myString.Replace("{ReportNo}", "RPTSDA01");

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTSDA01";
                objPdf.HtmlToPDFReportStudentDisiciplineInfo(ReportNo, myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTSDA01";
                reader.Close();
                reader.Dispose();
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e.StackTrace, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public string ReportExamMonthlyAnuallyTestFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1=1 And SOMMW.IsDeleted = 0";

                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND  cast(SOMMW.CreatedDate as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date)";
                }
                if (objSearch.ExamLevelSubjectsLevel != null)
                {
                    SearchClause += " AND SOMMW.StudentObtainedMarksMonthlyWiseLevel = N'" + objSearch.ExamLevelSubjectsLevel + "'";
                }
                if (objSearch.EducationSystem != null)
                {
                    SearchClause += " AND SOMMW.StudentObtainedMarksMonthlyWiseClassType = N'" + objSearch.EducationSystem + "'";
                }
                if (objSearch.Section != null)
                {
                    SearchClause += " AND SOMMW.StudentObtainedMarksMonthlyWiseCurrentSection = N'" + objSearch.Section + "'";
                }
                if (objSearch.TypeStatement != null)
                {
                    SearchClause += " AND SOMMW.StudentObtainedMarksMonthlyWiseType = '" + objSearch.TypeStatement + "'";
                }
                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public BusinessObject.OrderReceipt ReportExamMonthlyAnuallyTestPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string IssueDate = "";
                DateTime StartDate = DateTime.Now;
                DateTime EndDate = DateTime.Now;
                var htmlDocument = new HtmlDocument();
                var List = base.SMS_ReportExamMonthlyAnuallyTestInfo(type, SearchClause).ToList();
                var myString = "";
                string StudentDailyAttendanceStatus = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportStudentDailyAttendance_Eng.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportStudentDailyAttendance_Urdu.html";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                //StartDate = DateTime.Parse(objSearch.DateStart);
                //EndDate = DateTime.Parse(objSearch.DateEnd);

                string[] sDate = objSearch.DateStart.Split('/');
                string sDateTime = sDate[1] + '/' + sDate[0] + '/' + sDate[2];

                string[] eDate = objSearch.DateEnd.Split('/');
                string eDateTime = eDate[1] + '/' + eDate[0] + '/' + eDate[2];
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("dd/MM/yyyy"));
                myString = myString.Replace("{Startdate}", sDateTime);
                myString = myString.Replace("{Enddate}", eDateTime);
                myString = myString.Replace("{SubjectsLevel}", List[0].StudentObtainedMarksMonthlyWiseLevel);
                myString = myString.Replace("{EducationSystem}", List[0].StudentObtainedMarksMonthlyWiseClassType);
                myString = myString.Replace("{Section}", List[0].StudentObtainedMarksMonthlyWiseCurrentSection);
                IssueDate = DateTime.Now.ToShortDateString();

                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        if (entry.StudentObtainedMarksMonthlyWiseType == " ")
                        {
                            StudentDailyAttendanceStatus = " ";
                        }
                        else if (entry.StudentObtainedMarksMonthlyWiseType == "Monthly")
                        {
                            StudentDailyAttendanceStatus = "ماہانه ";
                        }
                        else if (entry.StudentObtainedMarksMonthlyWiseType == "Quarterly")
                        {
                            StudentDailyAttendanceStatus = "ششماہی ";
                        }
                        else if (entry.StudentObtainedMarksMonthlyWiseType == "Annually")
                        {
                            StudentDailyAttendanceStatus = "سالانہ ";
                        }
                        else
                        {
                            StudentDailyAttendanceStatus = "غیر حاضری";
                        }
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"2.8%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"3.7%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + entry.StudentObtainedMarksMonthlyWiseCode + "</td> ";
                        innerHtml += "<td  width=\"2.7%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + entry.StudentObtainedMarksMonthlyWiseStdName + "</td> ";
                        innerHtml += "<td  width=\"2.7%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + entry.StudentObtainedMarksMonthlyWiseFatherName + "</td> ";
                        //innerHtml += "<td  width=\"2.7%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + entry.StudentDailyAttendanceCurrentDate.Value.ToShortDateString() + "</td> ";
                        innerHtml += "<td  width=\"2.8%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + StudentDailyAttendanceStatus + "</td> ";

                        //innerHtml += "<td  width=\"5.7%\" style=\"text-align:center;border: 1px solid gray;\">" + EmpWorkDailyBasisApproval + "</td> ";

                        //innerHtml += "<td  width=\"5.7%\" style=\"text-align:center;border: 1px solid gray;\">" + entry.EmpWorkDailyBasisPriority + "</td> ";
                        //innerHtml += "<td  width=\"5.7%\" style=\"text-align:center;border: 1px solid gray;\">" + entry.EmpWorkDailyBasisStartDate + "</td> ";
                        //innerHtml += "<td  width=\"5.7%\" style=\"text-align:center;border: 1px solid gray;\">" + entry.EmpWorkDailyBasisEndDate + "</td> ";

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
                    myString = myString.Replace("{ReportNo}", "RPTSDA01");

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTSDA01";
                objPdf.HtmlToPDFReportStudentDisiciplineInfo(ReportNo, myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTSDA01";
                reader.Close();
                reader.Dispose();
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e.StackTrace, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt StudentVacationInfoPrints(string SpecimenSignatureID, string Culture)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string IssueDate = "";
                DateTime StartDate = DateTime.Now;
                DateTime EndDate = DateTime.Now;
                var htmlDocument = new HtmlDocument();
                int EducationInfoID = 0;
                EducationInfoID = Convert.ToInt32(SpecimenSignatureID);
                var List = base.SMS_GetAllSStudentVacationInfoDetail().Where(x => x.StudentVacationID == EducationInfoID).ToList();
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportStudentDailyAttendance_Eng.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportStudentLeaveRecord_Urdu.html";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;

                //StartDate = DateTime.Parse(objSearch.DateStart);
                //EndDate = DateTime.Parse(objSearch.DateEnd);

                //string[] sDate = objSearch.DateStart.Split('/');
                //string sDateTime = sDate[1] + '/' + sDate[0] + '/' + sDate[2];

                //string[] eDate = objSearch.DateEnd.Split('/');
                //string eDateTime = eDate[1] + '/' + eDate[0] + '/' + eDate[2];
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("dd/MM/yyyy"));
                
                IssueDate = DateTime.Now.ToShortDateString();

                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"2.8%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"3.7%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + entry.StudentCode + "</td> ";
                        innerHtml += "<td  width=\"2.7%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + entry.StudentName + "</td> ";
                        innerHtml += "<td  width=\"2.7%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + entry.StudentFatherName + "</td> ";
                        innerHtml += "<td  width=\"2.7%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + entry.StudentClass + "</td> ";
                        innerHtml += "<td  width=\"2.8%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + entry.DateLeaveFrom.Value.ToShortDateString() + "</td> ";
                        innerHtml += "<td  width=\"2.8%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + entry.DateLeaveTo.Value.ToShortDateString() + "</td> ";
                        innerHtml += "<td  width=\"2.8%\" style=\"text-align:center;font-size:22px;border: 1px solid gray;\">" + entry.ReturnDate + "</td> ";

                        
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
                    myString = myString.Replace("{ReportNo}", "RPTSLVA01");

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTSLVA01";
                objPdf.HtmlToPDFReportStudentDisiciplineInfo(ReportNo, myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTSLVA01";
                reader.Close();
                reader.Dispose();
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e.StackTrace, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

    }
}

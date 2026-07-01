using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BusinessLogic.Module.WorkersInfo
{
    public sealed class WorkersInfo : DataAccess.Module.WorkersInfo.WorkersInfo
    {
        #region Add/Update/Delete

        public int UpdateWorkersInfo(BusinessObject.Module.WorkersInfo.WorkersInfo WorkersInfo_, int UserId, out int Id)
        {
            try
            {
                return base.UpdateWorkersInfos(WorkersInfo_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteWorkersInfo(int Id)
        {
            try
            {
                return base.DeleteWorkersInfo(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion Add/Update/Delete

        #region Workers Info

        public new string GetWorkersInfofCount()
        {
            try
            {
                return base.GetWorkersInfofCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllWorkers_Result> GetAllWorkers()
        {
            try
            {
                return base.GetAllWorkers();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.WorkersInfo.WorkersInfo GetWorkersInfosbyId(int? id)
        {
            try
            {
                return base.GetWorkersInfosbyId(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteWorkersEducationalDetail(int Id)
        {
            try
            {
                return base.DeleteWorkersEducationalDetail(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteWorkersExperienceDetailS(int Id)
        {
            try
            {
                return base.DeleteWorkersExperienceDetailS(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public byte[] ImportTemplateDownload(string Culture)
        {
            try
            {
                string TemplateFile = "";
                if (Culture == "en-US")
                {
                    TemplateFile = "Templates\\WorkerInfoImportTemplate_En.xls";
                }
                else
                {
                    TemplateFile = "Templates\\WorkerInfoImportTemplate_Ur.xls";
                }
                Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile, "bin");
                Aspose.Cells.Worksheet sheet = wb.Worksheets[0];
                //sheet = FillSheet(CurrentUser, Search, sheet, plist, type_, Filter, IsArchived);
                sheet.AutoFitColumns();
                sheet.Name = "Import Template";
                return wb.SaveToStream().ToArray();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string InporWorkersInfoInfotDataSet(DataSet ds, int UserId, string Culture)
        {
            try
            {
                return base.InporWorkersInfoInfotDataSet(ds, UserId, Culture);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
                //
            }
        }

        #endregion

        #region  Worker/Teacher Data
        public int UpdateWorkerTeacherDataDetail(BusinessObject.Module.WorkersInfo.WorkerTeacherDataInfo WorkerTeacherDataInfo_, int UserId, out int Id)
        {
            try
            {
                return base.UpdateWorkerTeacherDataDetail(WorkerTeacherDataInfo_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new string GetWorkerTeacherDataInfoCount()
        {
            try
            {
                return base.GetWorkerTeacherDataInfoCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllWorkerTeacherDataInfo_Result> GetAllWorkerTeacherDataInfo()
        {
            try
            {
                return base.GetAllWorkerTeacherDataInfo();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.WorkersInfo.WorkerTeacherDataInfo GetWorkersTeacherDatabyId(int? id)
        {
            try
            {
                return base.GetWorkersTeacherDatabyId(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteWorkerTeacherDataInfo(int Id)
        {
            try
            {
                return base.DeleteWorkerTeacherDataInfo(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Employee Work On Daily Basis

        public int UpdateEmployeeWorkOnDailyBasisDetail(BusinessObject.Module.WorkersInfo.EmployeeWorkOnDailyBasisInfo EmpWorkOnDailyBasisInfo_, int UserId, out string RequestNumber)
        {
            try
            {
                return base.UpdateEmployeeWorkOnDailyBasisDetail(EmpWorkOnDailyBasisInfo_, UserId, out RequestNumber);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetEmployeeWorkOnDailyBasisCount()
        {
            try
            {
                return base.GetEmployeeWorkOnDailyBasisCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllEmployeeWorkOnDailyBasis_Result> GetAllEmployeeWorkOnDailyBasis()
        {
            try
            {
                return base.GetAllEmployeeWorkOnDailyBasis();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.EmployeeWorkOnDailyBasisMaster GetEmployeeWorkOnDailyBasibyId(int? id)
        {
            try
            {
                return base.GetEmployeeWorkOnDailyBasibyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteEmpWorkDailyBasisInfo(int Id)
        {
            try
            {
                return base.DeleteEmpWorkDailyBasisInfo(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteEmployeeWorkOnDailyBasisItem(int Id)
        {
            try
            {
                return base.DeleteEmployeeWorkOnDailyBasisItem(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool UpdateApprovalPriorityWises(int DetailId, string EmpWorkDailyBasisApproval, string Priority, string PerformanceStatus, string NatureWork, string DurationTime, string DateStartDuration, string DateEndDuration ,string JobDescription)
        {
            try
            {
                return base.UpdateApprovalPriorityWises( DetailId,  EmpWorkDailyBasisApproval,  Priority,  PerformanceStatus,  NatureWork,  DurationTime, DateStartDuration, DateEndDuration , JobDescription);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Reports

        public string ReportEmployeeWorkOnDailyBasisFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1=1 And EWDB.IsDeleted = 0";

                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND  cast(EWDB.CreatedAt as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date)";
                }
                if (objSearch.JamiaCode != null)
                {
                    SearchClause += " AND EWDB.Code = '" + objSearch.JamiaCode + "'";
                }
                if (objSearch.DepartmentId > 0)
                {
                    SearchClause += " AND EWDB.DepartmentID = '" + objSearch.DepartmentId + "'";
                }
                if (objSearch.TypeAccount != null)
                {
                    SearchClause += " AND EWDB.EmpWorkDailyBasisType = '" + objSearch.TypeAccount + "'";
                }
              
                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public BusinessObject.OrderReceipt ReportEmployeeWorkOnDailyBasisPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string IssueDate = "";
                string EmpWorkDailyBasisPerformanceStatus = "";
                DateTime StartDate = DateTime.Now;
                DateTime EndDate = DateTime.Now;
                var htmlDocument = new HtmlDocument();
                var List = base.SMS_ReportEmployeeWorkOnDailyBasisInfo(type, SearchClause).ToList();
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportStudentFundDeposit_Eng.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportEmployeeWorkOnDailyBasis_Urdu.html";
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
                IssueDate = DateTime.Now.ToShortDateString();

                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        if (entry.EmpWorkDailyBasisPerformanceStatus == "")
                        {
                            EmpWorkDailyBasisPerformanceStatus = " ";
                        }
                        else if (entry.EmpWorkDailyBasisPerformanceStatus == "Poor")
                        {
                            EmpWorkDailyBasisPerformanceStatus = "ناقص";
                        }
                        else if (entry.EmpWorkDailyBasisPerformanceStatus == "Mediums")
                        {
                            EmpWorkDailyBasisPerformanceStatus = "متوسط";
                        }
                        else if (entry.EmpWorkDailyBasisPerformanceStatus == "Good")
                        {
                            EmpWorkDailyBasisPerformanceStatus = "خوب";
                        }
                        else if (entry.EmpWorkDailyBasisPerformanceStatus == "Excellent")
                        {
                            EmpWorkDailyBasisPerformanceStatus = "عالی";
                        }
                        else if (entry.EmpWorkDailyBasisPerformanceStatus == "Mumtaz")
                        {
                            EmpWorkDailyBasisPerformanceStatus = "ممتاز";
                        }
                        else 
                        {
                            EmpWorkDailyBasisPerformanceStatus = "";
                        }
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4%\" style=\"text-align:center;border: 1px solid gray;\">" + counter + "</td> ";                    
                        innerHtml += "<td  width=\"4%\" style=\"text-align:center;border: 1px solid gray;\">" + entry.Name + "</td> ";
                        innerHtml += "<td  width=\"4%\" style=\"text-align:center;border: 1px solid gray;\">" + entry.EmpWorkHistoryDate + "</td> ";
                        innerHtml += "<td  width=\"4%\" style=\"text-align:center;border: 1px solid gray;\">" + entry.Title + "</td> ";
                        innerHtml += "<td  width=\"4%\" style=\"text-align:center;border: 1px solid gray;\">" + entry.EmpWorkDailyBasisStatus + "</td> ";
                        innerHtml += "<td  width=\"15%\" style=\"text-align:center;border: 1px solid gray;\">" + entry.EmpWorkDailyBasisWork + "</td> ";
                        innerHtml += "<td  width=\"4%\" style=\"text-align:center;border: 1px solid gray;\">" + entry.EmpWorkDailyBasisHours + "</td> ";
                        innerHtml += "<td  width=\"4%\" style=\"text-align:center;border: 1px solid gray;\">" + EmpWorkDailyBasisPerformanceStatus + "</td> ";                        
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
                    myString = myString.Replace("{ReportNo}", "RPTEWDB01");

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTEWDB01";
                objPdf.HtmlToPDFReportStudentFundDeposit(ReportNo, myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTEWDB01";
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

        //public new bool StafCourseExpertiseDetail(int Id)
        //{
        //    try
        //    {
        //        return base.StafCourseExpertiseDetail(Id);
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}

        //public new bool StafLanguageExpertDetail(int Id)
        //{
        //    try
        //    {
        //        return base.StafLanguageExpertDetail(Id);
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}

        //public new bool StafBookReadDetail(int Id)
        //{
        //    try
        //    {
        //        return base.StafBookReadDetail(Id);
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}

        //public new bool StafTeachingExpertiseDetail(int Id)
        //{
        //    try
        //    {
        //        return base.StafTeachingExpertiseDetail(Id);
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}

        //public new bool GetFetchByNic(string Nic)
        //{
        //    return base.GetFetchByNic(Nic);
        //}
    }
}
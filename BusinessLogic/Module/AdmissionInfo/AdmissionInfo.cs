using Entity;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BusinessLogic.Module.AdmissionInfo
{
    public sealed class AdmissionInfo : DataAccess.Module.AdmissionInfo.AdmissionInfo
    {
        #region Add/Update/Delete

        public int UpdateAdmissionInfoDetail(BusinessObject.Module.AdmissionInfo.AdmissionInfo AdmissionInfo_, int UserId, out int Id)
        {
            try
            {
                return base.UpdateAdmissionInfoDetail(AdmissionInfo_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetAdmissionInfoCount()
        {
            try
            {
                return base.GetAdmissionInfoCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.SMS_GetAllAdmissionInfo_Result> GetAllAdmissionInfo()
        {
            try
            {
                return base.GetAllAdmissionInfo();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.AdmissionInfo.AdmissionInfo GetAdmissionInfobyId(int? id)
        {
            try
            {
                return base.GetAdmissionInfobyId(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteAdmissionInfo(int Id)
        {
            try
            {
                return base.DeleteAdmissionInfo(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public string AdmissionInfoFilterClause(string InstitutionNameCenter, string ExamLevelSubjectsLevel, string Subject, string StartRollNumber, string EndRollNumber)
        {
            try
            {
                string SearchClause = "Where 1=1 And ADI.IsActive = 1 And ADI.IsDeleted = 0 ";
                if (InstitutionNameCenter != "")
                {
                    SearchClause += " AND ADI.OfficeUseExaminationCenter = N'" + InstitutionNameCenter + "'";
                }
                if (ExamLevelSubjectsLevel != "")
                {
                    SearchClause += " AND ADI.ExamStatus = N'" + ExamLevelSubjectsLevel + "'";
                }
                if (Subject != "")
                {
                    SearchClause += " AND (ADI.ExamLevelSubjects1 =N'" + Subject + "'";
                    SearchClause += " OR ADI.ExamLevelSubjects2 =N'" + Subject + "'";
                    SearchClause += " OR ADI.ExamLevelSubjects3 =N'" + Subject + "'";
                    SearchClause += " OR ADI.ExamLevelSubjects4 =N'" + Subject + "'";
                    SearchClause += " OR ADI.ExamLevelSubjects5 =N'" + Subject + "'";
                    SearchClause += " OR ADI.ExamLevelSubjects6 =N'" + Subject + "'";
                    SearchClause += " OR ADI.ExamLevelSubjects7 =N'" + Subject + "'";
                    SearchClause += " OR ADI.ExamLevelSubjects8 =N'" + Subject + "'";
                    SearchClause += " OR ADI.ExamLevelSubjects9 =N'" + Subject + "'";
                    SearchClause += " OR ADI.ExamLevelSubjects10 =N'" + Subject + "'";
                    SearchClause += " OR ADI.ExamLevelSubjects11 =N'" + Subject + "'";
                    SearchClause += " OR ADI.ExamLevelSubjects12 =N'" + Subject + "')";

                }
                if (StartRollNumber != "")
                {
                    SearchClause += " AND (Cast(ADI.RollNumber as int) >='" + Convert.ToInt32(StartRollNumber) + "'And (Cast(ADI.RollNumber as int) <='" + Convert.ToInt32(EndRollNumber) + "'))";
                }

                SearchClause += " Order by ADI.RollNumber ASC";
                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }
        public new List<Entity.SMS_GetAllAdmissionInfoSearch_Result> GetAllAdmissionInfoSearch(string type, string SearchClause, string InstitutionNameCenter, string ExamLevelSubjectsLevel, string Subject, string StartRollNumber, string EndRollNumber, out string Mode, out string SystemCode)
        {
            Mode = "Add";
            SystemCode = "";
            try
            {
                return base.GetAllAdmissionInfoSearch(type, SearchClause, InstitutionNameCenter, ExamLevelSubjectsLevel, Subject, StartRollNumber, EndRollNumber, out Mode, out SystemCode);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }



        #endregion Add/Update/Delete

        #region Percentage Type

        public new int UpdatePercentageTypeDetail(Entity.PercentageType ObjPercentageType_, int UserId, out int id)
        {
            try
            {
                return base.UpdatePercentageTypeDetail(ObjPercentageType_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetPercentageTypeCount()
        {
            try
            {
                return base.GetPercentageTypeCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.PercentageType GetPercentageTypeDetailbyId(int? id)
        {
            try
            {
                return base.GetPercentageTypeDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllPercentageTypeDetails_Result> GetAllPercentageTypeDetails()
        {
            try
            {
                return base.GetAllPercentageTypeDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion Add/Update/Delete

        #region Student Leaves
        public new string GetStudentLeavesCount()
        {
            try
            {
                return base.GetStudentLeavesCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        //public int UpdateStudentLeavesInfo(BusinessObject.Module.StudentInfo.StudentLeavesInfo StudentInfo_, int UserId)
        //{
        //    try
        //    {
        //        return base.UpdateStudentLeavesInfo(StudentInfo_, UserId);
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}

        public new List<Entity.SMS_GetAllStudentLeaves_Result> GetAllStudentLeaves(string GenderType)
        {
            try
            {
                return base.GetAllStudentLeaves(GenderType);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.StudentLeaf GetStudentLeavesbyId(int? id)
        {
            try
            {
                return base.GetStudentLeavesbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteStudentLeaves(int Id)
        {
            try
            {
                return base.DeleteStudentLeaves(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt StudentLeavesPrintList(Int32 STDLeavesID, Entity.User User, string Culture)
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

                var List = base.GetAllSSMS_StudentLeavesInfoPrint(STDLeavesID);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                    path_ = FolderPath + "AccountPrintTemplete/StudentLeavesInfo.html";
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/StudentLeavesInfo_Urdu.html";
                    path_Header = FolderPath + "AccountPrintTemplete/StudentLeavesInfo_HeaderUrdu.html";
                    path_Footer = FolderPath + "AccountPrintTemplete/StudentLeavesInfo_FooterUrdu.html";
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


                OrderNo = List[0].StudentCode.ToString();
                OrderDate = List[0].CreatedAt.Value.ToShortDateString();
                ReceiptNo = List[0].CurrentClass.ToString();
                DepartmentName = List[0].CurrentAddress.ToString();
                CompanyName = List[0].PermissionName;
                Explanation = List[0].Remarks;


                if (recordsContainerNode != null)
                {
                    var innerHtml = "";

                    foreach (var entry in List)
                    {

                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"7%\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"18.6%\"  style=\"direction: rtl; " + textAlign + "\">" + entry.Name + "</td> ";
                        innerHtml += "<td  width=\"18.6%\"  style=\"direction: rtl; " + textAlign + "\">" + entry.FatherName + "</td> ";
                        innerHtml += "<td  width=\"10.6%\" style=\"text-align:center;\">" + entry.DepartureDate.Value.ToShortDateString() + "</td> ";
                        innerHtml += "<td width=\"10.6%\" style=\"text-align:center;\">" + entry.ReturnDate.Value.ToShortDateString() + "</td> ";
                        innerHtml += "<td width=\"10.6%\" style=\"text-align:center;\">" + entry.ComeBackDate.Value.ToShortDateString() + "</td> ";

                        innerHtml += "</tr>";
                        counter++;
                    }

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "STDLeaves01";
                objPdf.HtmlToPDFSTDLeavesReport("STDLeaves01", myString, PathFolder, ReportNo, OrderDate, ReceiptNo, OrderNo, CompanyName, Explanation, DepartmentName, header_, footer_);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "STDLeaves01";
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

        public byte[] RegistrationInfoImportTemplateDownload(string Culture)
        {
            try
            {
                string TemplateFile = "";
                if (Culture == "en-US")
                {
                    TemplateFile = "Templates\\RegistrationInfoTemplate_Urdu.xls";
                }
                else
                {
                    TemplateFile = "Templates\\RegistrationInfoTemplate_Urdu.xls";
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

        public new string ImportDataSet(DataSet ds, int UserId, string Culture)
        {
            try
            {
                return base.ImportDataSet(ds, UserId, Culture);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public byte[] Export(string TemplateFile, string Culture, string InstitutionNameCode)
        {
            try
            {
                Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile);
                Aspose.Cells.Worksheet sheet = wb.Worksheets[0];

                #region Building IdObject List



                #endregion

                sheet = FillSheet(sheet, Culture, InstitutionNameCode);

                return wb.SaveToStream().ToArray();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        private Aspose.Cells.Worksheet FillSheet(Aspose.Cells.Worksheet sheet, string Culture, string InstitutionNameCode)
        {
            try
            {

                Entity.InventoryManagementEntities context = new Entity.InventoryManagementEntities();
                List<Entity.SMS_GetAllAdmissionInfo_Result> _list = base.GetAllAdmissionInfoByExport(InstitutionNameCode);

                int _row = 1;
                int _col = 0;
                int headerforarchived = 1;
                foreach (var item in _list)
                {
                    sheet.Cells[_row, _col++].Value = item.SerialNo;
                    sheet.Cells[_row, _col++].Value = item.RegistrationCode;
                    sheet.Cells[_row, _col++].Value = item.AdmissionDate;
                    sheet.Cells[_row, _col++].Value = item.Name;
                    sheet.Cells[_row, _col++].Value = item.FatherName;
                    sheet.Cells[_row, _col++].Value = item.Dob;
                    sheet.Cells[_row, _col++].Value = item.NIC;
                    sheet.Cells[_row, _col++].Value = item.Mobile;
                    sheet.Cells[_row, _col++].Value = item.GuardianPhone;
                    sheet.Cells[_row, _col++].Value = item.CurrentAddress;
                    sheet.Cells[_row, _col++].Value = item.PermanentAddress;
                    sheet.Cells[_row, _col++].Value = item.StudentStatus;
                    sheet.Cells[_row, _col++].Value = item.FatherNIC;
                    sheet.Cells[_row, _col++].Value = item.InstitutionAffiliateNumber;
                    sheet.Cells[_row, _col++].Value = item.ExamStatus;
                    sheet.Cells[_row, _col++].Value = item.FeeAmount;
                    sheet.Cells[_row, _col++].Value = item.FeeType;
                    sheet.Cells[_row, _col++].Value = item.OfficeUseRegistrationCode;
                    sheet.Cells[_row, _col++].Value = item.OfficeUseExaminationCenter;
                    sheet.Cells[_row, _col++].Value = item.ExamLevelSubjects1;
                    sheet.Cells[_row, _col++].Value = item.ExamLevelSubjects2;
                    sheet.Cells[_row, _col++].Value = item.ExamLevelSubjects3;
                    sheet.Cells[_row, _col++].Value = item.ExamLevelSubjects4;
                    sheet.Cells[_row, _col++].Value = item.ExamLevelSubjects5;
                    sheet.Cells[_row, _col++].Value = item.ExamLevelSubjects6;
                    sheet.Cells[_row, _col++].Value = item.ExamLevelSubjects7;
                    sheet.Cells[_row, _col++].Value = item.ExamLevelSubjects8;
                    sheet.Cells[_row, _col++].Value = item.ExamLevelSubjects9;
                    sheet.Cells[_row, _col++].Value = item.ExamLevelSubjects10;
                    sheet.Cells[_row, _col++].Value = item.ExamLevelSubjects11;
                    sheet.Cells[_row, _col++].Value = item.ExamLevelSubjects12;
                    sheet.Cells[_row, _col++].Value = item.InYear;
                    sheet.Cells[_row, _col++].Value = item.NatureOfExam;
                    sheet.Cells[_row, _col++].Value = item.RollNumber;
                    _col = 0;
                    _row++;
                }

                sheet.AutoFitColumns();
                return sheet;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public string ReportAdmissionInfoFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1=1 And ADI.IsActive = 1 And ADI.IsDeleted = 0 ";
                if (objSearch.NatureOfExam != null)
                {
                    SearchClause += " AND ILWS.NatureOfExam = N'" + objSearch.NatureOfExam + "'";
                }
                if (objSearch.StartRollNumber != "" && objSearch.EndRollNumber == null)
                {
                    SearchClause += " AND ADI.RollNumber = '" + objSearch.StartRollNumber + "'";
                }
                if (objSearch.StartRollNumber == null && objSearch.EndRollNumber != "")
                {
                    SearchClause += " AND ADI.RollNumber = '" + objSearch.EndRollNumber + "'";
                }
                if (objSearch.StartRollNumber != null && objSearch.EndRollNumber != null)
                {
                    SearchClause += "AND ADI.RollNumber between'" + objSearch.StartRollNumber + "'and'" + objSearch.EndRollNumber + "'";
                }
                if (objSearch.InstitutionName != null)
                {
                    SearchClause += " AND Ids.InstitutionName = '" + objSearch.InstitutionName + "'";
                }

                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public string ReportAttendanceSheetFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "Where 1=1 And ADI.IsActive = 1 And ADI.IsDeleted = 0 ";
                if (objSearch.StartRollNumber != null && objSearch.EndRollNumber == null)
                {
                    SearchClause += " AND ADI.RollNumber = '" + objSearch.StartRollNumber + "'";
                }
                if (objSearch.StartRollNumber == null && objSearch.EndRollNumber != null)
                {
                    SearchClause += " AND ADI.RollNumber = '" + objSearch.EndRollNumber + "'";
                }
                if (objSearch.StartRollNumber != null && objSearch.EndRollNumber != null)
                {
                    SearchClause += "AND ADI.RollNumber between'" + objSearch.StartRollNumber + "'and'" + objSearch.EndRollNumber + "'";
                }
                if (objSearch.InstitutionName != null)
                {
                    SearchClause += " AND ADI.OfficeUseExaminationCenter = N'" + objSearch.InstitutionName + "'";
                }
                if (objSearch.ExamLevelSubjectsLevel != null)
                {
                    SearchClause += " AND ADI.ExamStatus = N'" + objSearch.ExamLevelSubjectsLevel + "'";
                }
                if (objSearch.NatureOfExam != null)
                {
                    SearchClause += " AND ILWS.NatureOfExam = N'" + objSearch.NatureOfExam + "'";
                }

                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public string ReportStudentPerformanceFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1=1 And ADI.IsActive = 1 And ADI.IsDeleted = 0 ";
                if (objSearch.StartRollNumber != "" && objSearch.EndRollNumber == null)
                {
                    SearchClause += " AND ADI.RollNumber = '" + objSearch.StartRollNumber + "'";
                }
                if (objSearch.StartRollNumber == null && objSearch.EndRollNumber != "")
                {
                    SearchClause += " AND ADI.RollNumber = '" + objSearch.EndRollNumber + "'";
                }
                if (objSearch.StartRollNumber != null && objSearch.EndRollNumber != null)
                {
                    SearchClause += "AND ADI.RollNumber between'" + objSearch.StartRollNumber + "'and'" + objSearch.EndRollNumber + "'";
                }
                if (objSearch.InstitutionName != null)
                {
                    SearchClause += " AND Ids.InstitutionName = N'" + objSearch.InstitutionName + "'";
                }
                if (objSearch.ExamLevelSubjectsLevel != null)
                {
                    SearchClause += " AND ADI.ExamStatus = N'" + objSearch.ExamLevelSubjectsLevel + "'";
                }

                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }


        public BusinessObject.OrderReceipt ReportRollNoSlipPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string IssueDate = "";
                var FinalmyString = "";
                var htmlDocument = new HtmlDocument();
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportRollNoSlipPrint_Eng.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportRollNoSlipPrint_Urd.html";
                }


                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var List = base.SMS_ReportRollNoSlipPrint(type, SearchClause).ToList();
                for (int i = 0; i < List.Count; i++)
                {
                    counter = 1;
                    var validProperties = new List<string> {
                    "ExamLevelSubject",
                    "LevelWiseDateSheetDate",
                    };
                    var FList = List[i].GetType().GetProperties()
                        .Where(x => validProperties.CustomContains(x.Name, StringComparison.OrdinalIgnoreCase)
                        && x.Name != "ExamLevelSubjectsLevel")
                        .Select(x => new { Name = x.Name, Value = x.GetValue(List[i]) })
                        .Where(z => !string.IsNullOrEmpty(Convert.ToString(z.Value))).ToList();
                    var myString = "";

                    var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                    myString = readFile;
                    myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("M/dd/yyyy"));
                    myString = myString.Replace("{Startdate}", objSearch.DateStart);
                    myString = myString.Replace("{Enddate}", objSearch.DateEnd);
                    myString = myString.Replace("{RollNumber}", List[i].RollNumber);
                    myString = myString.Replace("{ExamStatus}", List[i].ExamStatus);
                    myString = myString.Replace("{Name}", List[i].Name);
                    myString = myString.Replace("{NIC}", List[i].NIC);
                    myString = myString.Replace("{FatherName}", List[i].FatherName);
                    myString = myString.Replace("{FatherNIC}", List[i].FatherNIC);
                    myString = myString.Replace("{Dob}", List[i].Dob.Value.ToShortDateString());
                    myString = myString.Replace("{OfficeUseExaminationCenter}", List[i].OfficeUseExaminationCenter);
                    string[] subs = List[i].RegistrationCode.Split('-');
                    myString = myString.Replace("{RegistrationCode}", subs[0].ToString());
                    myString = myString.Replace("{RegistrationCode1}", subs[1].ToString());
                    IssueDate = DateTime.Now.ToShortDateString();

                    if (recordsContainerNode != null)
                    {
                        var innerHtml = "";
                        var innerCount = 1;
                        var subjList = FList.Where(c => c.Name.Contains("ExamLevelSubject")).ToList();
                        var dtpts = new List<DateTime>();
                        var newsubject = FList.Where(c => c.Name.Contains("ExamLevelSubject")).ToList();        
                        if (objSearch.NatureOfExam == "تجدیدی")
                        {
                            foreach (var entry in subjList)
                            {
                                newsubject.Clear();
                                var dates = FList.Where(a => a.Name.Contains("LevelWiseDateSheetDate")).OrderBy(x => x.Value).ToList();
                                foreach (var item in dates)
                                {
                                    var n = item.Name != null ? item.Name.Substring(item.Name.Length - 1) : null;
                                    var subject = FList.Where(a => a.Name.Contains("ExamLevelSubjects" + n)).FirstOrDefault();

                                    if (subject != null)
                                    {
                                        newsubject.Add(subject);
                                    }
                                }
                            }
                            subjList = newsubject;
                        }
                        foreach (var entry in subjList)
                        {
                            //DateTime obtDate = Convert.ToDateTime(FList.FirstOrDefault(a => a.Name == $"LevelWiseDateSheetDate{innerCount}").Value);
                            var dt = FList.Where(a => a.Name.Contains("LevelWiseDateSheetDate") && 
                                                 !dtpts.Contains(Convert.ToDateTime(a.Value)))
                                                 .OrderBy(x => Convert.ToDateTime(x.Value)).FirstOrDefault();
                            
                            DateTime obtDate = Convert.ToDateTime(dt.Value);

                            if (objSearch.NatureOfExam == "تجدیدی")
                            { 
                                var n = entry.Name != null ? entry.Name.Substring(entry.Name.Length - 1) : null;
                                dt = FList.Where(a => a.Name.Contains("LevelWiseDateSheetDate" + n) && !dtpts.Contains(Convert.ToDateTime(a.Value))).OrderBy(x => Convert.ToDateTime(x.Value)).FirstOrDefault();
                                obtDate = Convert.ToDateTime(dt.Value);
                                dtpts.Add(obtDate);
                            }
                            else
                            {                                
                                dtpts.Add(obtDate);
                            }

                            string pattern = @"\D+"; // matches one or more non-digit characters
                            string replacement = "";
                            var ind = Regex.Replace(dt.Name, pattern, replacement);
                            //var subind = Regex.Replace(entry.Name, pattern, replacement);
                            //if (ind == subind) { 
                            var dtSubject = FList.FirstOrDefault(a => a.Name == $"ExamLevelSubjects{ind}").Value;
                            innerHtml += "<tr>";
                            innerHtml += "<td  width=\"4.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + counter + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + dtSubject + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + obtDate.ToString("dd/MMMM/yyyy") + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + obtDate.ToString("dddd") + "</td> ";
                            innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;direction: ltr;\">" + obtDate.ToString("hh:mm tt") + "</td> ";
                            innerHtml += "</tr>";
                            if (count == 7)
                            {
                                innerHtml += "<tr style='page-break-inside: avoid'>";
                                innerHtml += "</tr>";
                                ItemCount1 = 0;
                            }
                            //}
                            counter++;
                            ItemCount1++;
                            count = ItemCount1;
                            innerCount++;
                        }

                        recordsContainerNode.InnerHtml = innerHtml;
                        myString = myString.Replace("{td}", innerHtml);
                    }
                    FinalmyString += myString;
                    //i++;
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTRoll01";
                objPdf.HtmlToPDFReportRollNoSlip(ReportNo, FinalmyString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTRoll01";
                reader.Close();
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt ReportStudentPerformanceResult(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                long TotalAmount = 0;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string AccountNumber = "";
                string IssueDate = "";
                var AccountTittle1 = "";
                decimal TotalObtainedMark = 0;
                decimal TotalMark = 0;
                var FinalmyString = "";
                var htmlDocument = new HtmlDocument();
                var List = base.SMS_ReportStudentPerformance(type, SearchClause).ToList();
                var List1 = base.SMS_ReportStudentPerformance(type, SearchClause).ToList();
                List.GroupBy(d => d.RollNumber).ToList()
                    .ForEach(g => g.Skip(1).ToList().ForEach(o => o.RollNumber = null));
                var myString = "";

                List<string> RoLLNumber = new List<string>();
                RoLLNumber = List.Select(o => o.RollNumber).Distinct().ToList();
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                List<TotalCountRollNumberWise> RollNumbers = new List<TotalCountRollNumberWise>();
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                foreach (var entry in List)
                {
                    TotalCountRollNumberWise obj = new TotalCountRollNumberWise();
                    obj.RecdRollNumber = entry.RollNumber;
                    if (entry.RollNumber != null)
                    {
                        obj.RecCount = List1.Where(x => x.RollNumber == entry.RollNumber).Count();
                        obj.Name = List1.Where(x => x.RollNumber == entry.RollNumber).Select(x=>x.Name).FirstOrDefault();
                        obj.FatherName = List1.Where(x => x.RollNumber == entry.RollNumber).Select(x => x.FatherName).FirstOrDefault();
                        obj.OfficeUseExaminationCenter = List1.Where(x => x.RollNumber == entry.RollNumber).Select(x => x.OfficeUseExaminationCenter).FirstOrDefault();
                        obj.ExamStatus = List1.Where(x => x.RollNumber == entry.RollNumber).Select(x => x.ExamStatus).FirstOrDefault();
                        //obj.StudentObtainedMarksSubjects = List1.Where(x => x.RollNumber == entry.RollNumber).Select(x => x.StudentObtainedMarksSubjects).FirstOrDefault();
                        //obj.StudentObtainedMarksExamObtainedNumber = List1.Where(x => x.RollNumber == entry.RollNumber).Select(x => x.StudentObtainedMarksExamObtainedNumber).FirstOrDefault();
                        
                        RollNumbers.Add(obj);

                    }


                }
                Dictionary<string, string> dictionaryData = new Dictionary<string, string>();

                var validProperties = new List<string> {
                "ExamLevelSubject",
                "TotalNumberSubject",
                };


                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportRollNoSlipPrint_Eng.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportStudentPerformanceResult_Urdu.html";
                }
                AccountNumber = objSearch.AccountNumber;
                AccountTittle1 = "ALL";

                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                //myString = readFile;              
                    for (int y = 0; y < RollNumbers.Count(); y++)
                    {
                        myString = readFile;

                        var FList = List[y].GetType().GetProperties()
                      .Where(x => validProperties.CustomContains(x.Name, StringComparison.OrdinalIgnoreCase)
                      && x.Name != "ExamLevelSubjectsLevel")
                      .Select(x => new { Name = x.Name, Value = x.GetValue(List[0]) })
                      .Where(z => !string.IsNullOrEmpty(Convert.ToString(z.Value)) && Convert.ToString(z.Value) != "0.00").ToList();


                        myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("M/dd/yyyy"));
                        myString = myString.Replace("{Startdate}", objSearch.DateStart);
                        myString = myString.Replace("{Enddate}", objSearch.DateEnd);


                        myString = myString.Replace("{Name}", RollNumbers[y].Name);
                        myString = myString.Replace("{FatherName}", RollNumbers[y].FatherName);
                        myString = myString.Replace("{RollNumber}", RollNumbers[y].RecdRollNumber);

                        myString = myString.Replace("{ExamGetMarkSubjectsInstituionName}", RollNumbers[y].OfficeUseExaminationCenter);
                        myString = myString.Replace("{ExamLevelSubjectsLevel}", RollNumbers[y].ExamStatus);
                        IssueDate = DateTime.Now.ToShortDateString();


                        if (recordsContainerNode != null)
                        {
                            var innerHtml = "";
                            var i = 1;
                            var subjList = FList.Where(c => c.Name.Contains("ExamLevelSubject")).ToList();
                            foreach (var entry in subjList)
                            {
                                //var obtMarks = FList.FirstOrDefault(a => a.Name == $"ObtainedNumberSubject{i}").Value;
                                var totMarks = FList.FirstOrDefault(a => a.Name == $"TotalNumberSubject{i}").Value;

                                innerHtml += "<tr>";
                                innerHtml += "<td  width=\"4.0%\" style=\"text-align:center; font-weight:bold; font-size: x-large;padding:15px; \">" + counter + "</td> ";
                                innerHtml += "<td  width=\"7.0%\" style=\"text-align:center; font-weight:bold; font-size: x-large;padding:15px; \">" + entry.Value + "</td> ";

                                var mm = List1.FirstOrDefault(a => a.StudentObtainedMarksSubjects == Convert.ToString(entry.Value) && a.RollNumber == RollNumbers[y].RecdRollNumber);
                                if (mm != null)
                                {                                  
                                    innerHtml += "<td  width=\"7.0%\" style=\"text-align:center; font-weight:bold; font-size: x-large;padding:15px; \">" + (mm.StudentObtainedMarksExamObtainedNumber + mm.StudentObtainedMarksExamVerbalNumber) + "</td> ";
                                }
                                else
                                {
                                    innerHtml += "<td  width=\"7.0%\" style=\"text-align:center; font-weight:bold; font-size: x-large;padding:15px; \">" + 0.00 + "</td> ";
                                }
                                innerHtml += "<td  width=\"6.0%\" style=\"text-align:center; font-weight:bold; font-size: x-large;padding:15px; \">" + totMarks + " </td> ";

                                TotalObtainedMark += mm != null ? (Convert.ToDecimal(mm.StudentObtainedMarksExamObtainedNumber) + Convert.ToDecimal(mm.StudentObtainedMarksExamVerbalNumber)) :0;
                                TotalMark += Convert.ToDecimal(totMarks);

                                innerHtml += "</tr>";
                                if (count == 14)
                                {
                                    innerHtml += "<tr style='page-break-inside: avoid'>";
                                    innerHtml += "</tr>";
                                    ItemCount1 = 0;
                                }
                                counter++;
                                ItemCount1++;
                                count = ItemCount1;

                                i++;

                            }
                            decimal PerNumber = ((TotalObtainedMark * 100) / TotalMark);
                            myString = myString.Replace("{TotalObtainedMark}", TotalObtainedMark.ToString());
                            myString = myString.Replace("{TotalMark}", TotalMark.ToString());
                            myString = myString.Replace("{PerNumber}", PerNumber.ToString("0.00"));
                            myString = myString.Replace("{ReportNo}", "RPTPOS02");
                            TotalObtainedMark = 0;
                            TotalMark = 0;
                            recordsContainerNode.InnerHtml = innerHtml;
                            myString = myString.Replace("{td}", innerHtml);
                        }
                        FinalmyString += myString;
                        counter = 1;


                    }

              
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTRoll01";
                objPdf.HtmlToPDFReportStudentPerformance(ReportNo, FinalmyString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTRoll01";
                reader.Close();
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt ReportAttendanceSheetPrint(string type, string SearchClause, string ExamLevelSubject, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string IssueDate = "";
                var htmlDocument = new HtmlDocument();
                var List = base.SMS_ReportAttendanceSheetPrint(type, SearchClause, ExamLevelSubject).ToList();
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportPOSPsymentTransation_Eng.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportAttendanceSheet_Urd.html";
                }


                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("M/dd/yyyy"));
                myString = myString.Replace("{Startdate}", objSearch.DateStart);
                myString = myString.Replace("{Enddate}", objSearch.DateEnd);
                myString = myString.Replace("{InstitutionName}", objSearch.InstitutionName);
                myString = myString.Replace("{Subject}", "");
                IssueDate = DateTime.Now.ToShortDateString();

                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RollNumber + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RegistrationCode + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.Name + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.FatherName + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.ExamStatus + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";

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
                    myString = myString.Replace("{ReportNo}", "RPTAS02");


                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTAS02";
                objPdf.HtmlToPDFReportAccTrans(ReportNo, myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTAS02";
                reader.Close();
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt ReportObtainedNumberSheetPrint(string type, string SearchClause, string ExamLevelSubject, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string IssueDate = "";
                var htmlDocument = new HtmlDocument();
                var List = base.SMS_ReportAttendanceSheetPrint(type, SearchClause, ExamLevelSubject).ToList();
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportPOSPsymentTransation_Eng.html";
                }
                else
                {
                    if(objSearch.ExamLevelSubjectsLevel == "متوسطہ اولی")
                    { 
                    path_ = FolderPath + "AccountPrintTemplete/ReportObtainedNumberSheet00001_Urdu.html";
                    }                    
                    else if (objSearch.ExamLevelSubjectsLevel == "عامہ اولیٰ")
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportObtainedNumberSheet00002_Urdu.html";
                    }
                    else if (objSearch.ExamLevelSubjectsLevel == "عامہ ثانیہ")
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportObtainedNumberSheet00003_Urdu.html";
                    }
                    else if (objSearch.ExamLevelSubjectsLevel == "خاصہ اولیٰ")
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportObtainedNumberSheet00004_Urdu.html";
                    }
                    else if (objSearch.ExamLevelSubjectsLevel == "خاصہ ثانیہ")
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportObtainedNumberSheet00005_Urdu.html";
                    }
                    else if (objSearch.ExamLevelSubjectsLevel == "عالیہ اولیٰ")
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportObtainedNumberSheet00006_Urdu.html";
                    }
                    else if (objSearch.ExamLevelSubjectsLevel == "عالیہ ثانیہ")
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportObtainedNumberSheet00007_Urdu.html";
                    }
                    else if (objSearch.ExamLevelSubjectsLevel == "عالمیہ اولیٰ")
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportObtainedNumberSheet00008_Urdu.html";
                    }
                    else if (objSearch.ExamLevelSubjectsLevel == "عالمیہ ثانیہ")
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportObtainedNumberSheet00009_Urdu.html";
                    }
                    else if (objSearch.ExamLevelSubjectsLevel == "متوسطہ ثانیہ")
                    {
                        path_ = FolderPath + "AccountPrintTemplete/ReportObtainedNumberSheet00010_Urdu.html";
                    }
                }               

                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("M/dd/yyyy"));
                myString = myString.Replace("{Startdate}", objSearch.DateStart);
                myString = myString.Replace("{Enddate}", objSearch.DateEnd);
                myString = myString.Replace("{InstitutionName}", objSearch.InstitutionName);
                myString = myString.Replace("{Subject}", objSearch.ExamLevelSubjectsLevel);
                IssueDate = DateTime.Now.ToShortDateString();

                if (recordsContainerNode != null && objSearch.ExamLevelSubjectsLevel == "متوسطہ اولی")
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RollNumber + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RegistrationCode + "</td> ";             
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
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
                    myString = myString.Replace("{ReportNo}", "RPTAS023");


                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                else if (recordsContainerNode != null && objSearch.ExamLevelSubjectsLevel == "عامہ اولیٰ")
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RollNumber + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RegistrationCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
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
                    myString = myString.Replace("{ReportNo}", "RPTAS023");


                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                else if (recordsContainerNode != null && objSearch.ExamLevelSubjectsLevel == "عامہ ثانیہ")
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RollNumber + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RegistrationCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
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
                    myString = myString.Replace("{ReportNo}", "RPTAS023");


                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                else if (recordsContainerNode != null && objSearch.ExamLevelSubjectsLevel == "خاصہ اولیٰ")
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RollNumber + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RegistrationCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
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
                    myString = myString.Replace("{ReportNo}", "RPTAS023");


                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                else if (recordsContainerNode != null && objSearch.ExamLevelSubjectsLevel == "خاصہ ثانیہ")
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RollNumber + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RegistrationCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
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
                    myString = myString.Replace("{ReportNo}", "RPTAS023");


                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                else if (recordsContainerNode != null && objSearch.ExamLevelSubjectsLevel == "عالیہ اولیٰ")
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RollNumber + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RegistrationCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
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
                    myString = myString.Replace("{ReportNo}", "RPTAS023");


                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                else if (recordsContainerNode != null && objSearch.ExamLevelSubjectsLevel == "عالیہ ثانیہ")
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RollNumber + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RegistrationCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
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
                    myString = myString.Replace("{ReportNo}", "RPTAS023");


                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                else if (recordsContainerNode != null && objSearch.ExamLevelSubjectsLevel == "عالمیہ اولیٰ")
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RollNumber + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RegistrationCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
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
                    myString = myString.Replace("{ReportNo}", "RPTAS023");


                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                else if (recordsContainerNode != null && objSearch.ExamLevelSubjectsLevel == "عالمیہ ثانیہ")
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RollNumber + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RegistrationCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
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
                    myString = myString.Replace("{ReportNo}", "RPTAS023");


                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                else if (recordsContainerNode != null && objSearch.ExamLevelSubjectsLevel == "متوسطہ ثانیہ")
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RollNumber + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RegistrationCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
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
                    myString = myString.Replace("{ReportNo}", "RPTAS023");


                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }

                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTAS023";
                objPdf.HtmlToPDFReportReportObtainedNumber(ReportNo, myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTAS023";
                reader.Close();
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public BusinessObject.OrderReceipt ReportObtainedNumberSheetPrint_New(string type, string SearchClause, string ExamLevelSubject, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string IssueDate = "";
                var htmlDocument = new HtmlDocument();
                var List = base.SMS_ReportAttendanceSheetPrint(type, SearchClause, ExamLevelSubject).ToList();
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportPOSPsymentTransation_Eng.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportObtainedMarksSheet_Urdu.html";
                }


                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("M/dd/yyyy"));
                myString = myString.Replace("{Startdate}", objSearch.DateStart);
                myString = myString.Replace("{Enddate}", objSearch.DateEnd);
                myString = myString.Replace("{InstitutionName}", objSearch.InstitutionName);
                //myString = myString.Replace("{Subject}", "");
                IssueDate = DateTime.Now.ToShortDateString();

                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RollNumber + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.RegistrationCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\">" + entry.ExamStatus + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"10.0%\" style=\"font-weight: bold;font-size:20px; text-align:center;\"></td> ";
                       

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
                    myString = myString.Replace("{ReportNo}", "RPTAS023");


                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTAS023";
                objPdf.HtmlToPDFReportAccTrans(ReportNo, myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTAS023";
                reader.Close();
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public class TotalCountRollNumberWise
        {
            public string RecdRollNumber { get; set; }
            public int RecCount { get; set; }
            public string Name { get; set; }
            public string FatherName { get; set; }
            public string OfficeUseExaminationCenter { get; set; }
            public string ExamStatus { get; set; }
          

            
        }
    }

}

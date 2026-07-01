using BusinessObject.Module.StudentInfo;
using Entity;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BusinessLogic.Module.StudentInfo
{
    public sealed class StudentInfo : DataAccess.Module.StudentInfo.StudentInfo
    {
        #region Add/Update/Delete

        public int UpdateStudentInfo(BusinessObject.Module.StudentInfo.StudentInfo StudentInfo_, int UserId, out int Id)
        {
            try
            {
                return base.UpdateStudentInfos(StudentInfo_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetStudentCount()
        {
            try
            {
                return base.GetStudentCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllStudent_Result> GetAllStudent(string GenderType)
        {
            try
            {
                return base.GetAllStudent(GenderType);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.StudentInfo.StudentInfo GetStudentbyId(int? id)
        {
            try
            {
                return base.GetStudentbyId(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteStudentInfo(int Id)
        {
            try
            {
                return base.DeleteStudentInfo(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteStdFamilyDetail(int Id)
        {
            try
            {
                return base.DeleteStdFamilyDetail(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteStdFamilyFamDetail(int Id)
        {
            try
            {
                return base.DeleteStdFamilyFamDetail(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteStdFamilyScholarDetail(int Id)
        {
            try
            {
                return base.DeleteStdFamilyScholarDetail(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteStdReligionInstDetail(int Id)
        {
            try
            {
                return base.DeleteStdReligionInstDetail(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool GetFetchByNic(string Nic)
        {
            return base.GetFetchByNic(Nic);
        }

        public new List<Entity.Province> GetAllProvinces()
        {
            try
            {
                return base.GetAllProvince();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new List<Entity.City> GetAllCities()
        {
            try
            {
                return base.GetAllCity();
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

        public long UpdateStudentLeavesInfo(BusinessObject.Module.StudentInfo.StudentLeavesInfo StudentInfo_, int UserId)
        {
            try
            {
                return base.UpdateStudentLeavesInfo(StudentInfo_, UserId);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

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

        public new bool DeleteStdLeavesInfoItemDeatil(int Id)
        {
            try
            {
                return base.DeleteStdLeavesInfoItemDeatil(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteStdLeavesInfoDetail(int Id)
        {
            try
            {
                return base.DeleteStdLeavesInfoDetail(Id);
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

        public new BusinessObject.Module.StudentInfo.StudentLeavesInfo GetStudentLeavesInfoDetailsbyId(long? id)
        {
            try
            {
                return base.GetStudentLeavesInfoDetailsbyId(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion

        #region  Student Contact / Message Details
        public int UpdateStudentContMsgInfo(BusinessObject.Module.StudentInfo.StudentContactMessageInfo StudentContMsgInfo_, int UserId)
        {
            try
            {
                return base.UpdateStudentContMsgInfo(StudentContMsgInfo_, UserId);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetStudentContactMessageCount()
        {
            try
            {
                return base.GetStudentContactMessageCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllStudentContactMessage_Result> GetAllStudentContactMessage(string GenderType)
        {
            try
            {
                return base.GetAllStudentContactMessage(GenderType);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.StudentContactMessage GetStudentContactMessagebyId(int? id)
        {
            try
            {
                return base.GetStudentContactMessagebyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteStudentContactMessage(int Id)
        {
            try
            {
                return base.DeleteStudentContactMessage(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region  Class Master Info

        public new int ClassMasterCollectionUpdateDetail(Entity.StudentClassMasterCollection objClassMasterCollection_, int UserId, out long id)
        {
            try
            {
                return base.ClassMasterCollectionUpdateDetail(objClassMasterCollection_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetStudentClassMasterCount()
        {
            try
            {
                return base.GetStudentClassMasterCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllStudentClassMasterDetails_Result> GetAllStudentClassMasterDetail()
        {
            try
            {
                return base.GetAllStudentClassMasterDetail();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.StudentClassMasterCollection GetStudentClassMasterDetailbyId(int? id)
        {
            try
            {
                return base.GetStudentClassMasterDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteStudentClassMasterCollection(int Id)
        {
            try
            {
                return base.DeleteStudentClassMasterCollection(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region  Student Fund Deposit
        public int UpdateStudentFundDepositInfo(BusinessObject.Module.StudentInfo.StudentFundDeposit StudentFundDeposit_, int UserId , out string RequestNumber)
        {
            try
            {
                return base.UpdateStudentFundDepositInfo(StudentFundDeposit_, UserId , out RequestNumber);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetStudentFundDepositCount()
        {
            try
            {
                return base.GetStudentFundDepositCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllStudentFundDeposit_Result> GetAllStudentFundDeposit(string GenderType)
        {
            try
            {
                return base.GetAllStudentFundDeposit(GenderType);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.StudentFundDeposit GetStudentFundDepositbyId(int? id)
        {
            try
            {
                return base.GetStudentFundDepositbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.StudentInfo.StudentFundDeposit GetStudentFundDepositDetailsbyId(int? id)
        {
            try
            {
                return base.GetStudentFundDepositDetailsbyId(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteStudentFundDeposit(int Id)
        {
            try
            {
                return base.DeleteStudentFundDeposit(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public string ReportStudentFundDepositFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                var GenderTypesU  = "مرد";
                string SearchClause = "where 1=1 AND  SFD.Gender =N'"+ GenderTypesU + "'";

                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND  cast(SFD.DateOfReceive as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date) ";
                }
                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public BusinessObject.OrderReceipt ReportStudentFundDepositPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string IssueDate = "";
                string GenderType = "1";
                var htmlDocument = new HtmlDocument();
                var List = base.SMS_ReportStudentFundDeposit(type, SearchClause).ToList();
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportStudentFundDeposit_Eng.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportStudentFundDeposit_Urd.html";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("M/dd/yyyy"));
                myString = myString.Replace("{Startdate}", objSearch.DateStart);
                myString = myString.Replace("{Enddate}", objSearch.DateEnd);
                IssueDate = DateTime.Now.ToShortDateString();

                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"3.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.CreatedAt.Value.ToShortDateString() + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Name + "</td> ";
                        innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.StudentCode + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.StudentFundDepositTransID + "</td> ";
                        innerHtml += "<td  width=\"5.0%\" style=\"text-align:center;\">" + entry.StudentFundDepositAmount + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.DateOfRemittance.Value.ToShortDateString() + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\"></td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.EmergencyPhone + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Notes + "</td> ";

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
                    myString = myString.Replace("{ReportNo}", "RPTSFD01");

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTSFD01";
                objPdf.HtmlToPDFReportStudentFundDeposit(ReportNo, myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTSFD01";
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

        public string ReportRecoveryFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                var GenderTypesU = "مرد";
                string SearchClause = "where 1=1 AND  SFD.Gender =N'" + GenderTypesU + "'";

                if (!(string.IsNullOrEmpty(objSearch.DateStart)) && !(string.IsNullOrEmpty(objSearch.DateEnd)))
                {
                    SearchClause += " AND  cast(SFD.DateOfReceive as date) Between cast('" + objSearch.DateStart + "' as date) and cast('" + objSearch.DateEnd + "' as date) ";
                }
                if (objSearch.JamiaCode != null)
                {
                    SearchClause += " AND SFD.StudentCode = '" + objSearch.JamiaCode + "'";
                }
                if (objSearch.StdName != null)
                {
                    SearchClause += " AND STD.Name = '" + objSearch.StdName + "'";
                }
                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public BusinessObject.OrderReceipt ReportRecoveryPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string IssueDate = "";
                string GenderType = "1";
                var htmlDocument = new HtmlDocument();
                var List = base.SMS_ReportStudentFundDeposit(type, SearchClause).ToList();
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportRecovery_Eng.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportRecovery_Urdu.html";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{Issuedate}", DateTime.Now.ToString("M/dd/yyyy"));
                myString = myString.Replace("{Startdate}", objSearch.DateStart);
                myString = myString.Replace("{Enddate}", objSearch.DateEnd);
                IssueDate = DateTime.Now.ToShortDateString();

                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"3.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.StudentCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.Name + "</td> ";
                        innerHtml += "<td  width=\"5.0%\" style=\"text-align:center;\">" + entry.StudentFundDepositAmount + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.DateOfReceive.Value.ToShortDateString() + "</td> ";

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
                    myString = myString.Replace("{ReportNo}", "RPTREC01");

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTREC01";
                objPdf.HtmlToPDFReportStudentFundDeposit(ReportNo, myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTREC01";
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

        public byte[] StudentInfoImportTemplateDownload(string Culture)
        {
            try
            {
                string TemplateFile = "";
                if (Culture == "en-US")
                {
                    TemplateFile = "Templates\\StudentInfoImportTemplate.xls";
                }
                else
                {
                    TemplateFile = "Templates\\StudentInfoImportTemplate_Ur.xls";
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

        public new string InportDataSet(DataSet ds, int UserId, string Culture)
        {
            try
            {
                return base.InportDataSet(ds, UserId, Culture);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public byte[] Export(string TemplateFile, string Culture , string CurrentStatus , int UserID)
        {
            try
            {
                Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile);
                Aspose.Cells.Worksheet sheet = wb.Worksheets[0];

                #region Building IdObject List



                #endregion

                sheet = FillSheet(sheet, Culture , CurrentStatus , UserID);

                return wb.SaveToStream().ToArray();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        private Aspose.Cells.Worksheet FillSheet(Aspose.Cells.Worksheet sheet, string Culture, string CurrentStatus ,int UserID)
        {
            try
            {

                Entity.InventoryManagementEntities context = new Entity.InventoryManagementEntities();
                List<Entity.Student> _list = base.GetAllStudentInfoByExport(CurrentStatus,UserID);

                int _row = 1;
                int _col = 0;
                int headerforarchived = 1;                
                    foreach (var item in _list)
                    {
                        sheet.Cells[_row, _col++].Value = item.SerialNumber;
                        sheet.Cells[_row, _col++].Value = item.StdCode;
                        sheet.Cells[_row, _col++].Value = item.Name;
                        sheet.Cells[_row, _col++].Value = item.FatherName;
                        sheet.Cells[_row, _col++].Value = item.CurrentAddress;
                        sheet.Cells[_row, _col++].Value = item.NIC;                       
                        sheet.Cells[_row, _col++].Value = item.EmergencyPhone;
                        sheet.Cells[_row, _col++].Value = item.HomePhone;
                        sheet.Cells[_row, _col++].Value = item.CurrentClass;
                        sheet.Cells[_row, _col++].Value = item.Bform;
                        sheet.Cells[_row, _col++].Value = item.AdmissionDate;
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

        public string ReportStudentInfoFilterClause(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch, int UserDepartmentId)
        {
            try
            {
                string SearchClause = "where 1=1 And IsActive = 1 And IsDeleted = 0 And Gender = N'مرد'";
                if (!(string.IsNullOrEmpty(objSearch.DateStart)))
                {
                    SearchClause += " AND  cast(AdmissionDate as date) = cast('" + objSearch.DateStart + "' as date)";
                }
                if (objSearch.JamiaCode != null)
                {
                    SearchClause += " AND StdCode = '" + objSearch.JamiaCode + "'";
                }
                if (objSearch.StdName != null)
                {
                    SearchClause += " AND Name =N'"+ objSearch.StdName + "'";
                }
                if (objSearch.City > 0)
                {
                    SearchClause += " AND CityID = '" + objSearch.City + "'";
                }
                if (objSearch.Province > 0)
                {
                    SearchClause += " AND ProvinceID = '" + objSearch.Province + "'";
                }
                if (objSearch.Class != null)
                {
                    SearchClause += " AND CurrentClass =N'"+ objSearch.Class + "'";
                }               
                if (objSearch.StudentStatus != null)
                {
                    SearchClause += " AND CurrentStatus = '" + objSearch.StudentStatus + "'";
                }
                return SearchClause;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public BusinessObject.OrderReceipt ReportStudentInfoPrint(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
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
                var List = base.GetReportStudentInfo(type, SearchClause);
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();

                if (Culture == "en-US")
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportStudentInfo_Eng.html";
                }
                else
                {
                    path_ = FolderPath + "AccountPrintTemplete/ReportStudentInfo_Urd.html";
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
                    var innerHtml = "";
                    foreach (var entry in List)
                    {
                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.StdCode + "</td> ";
                        innerHtml += "<td  width=\"4.0%\" style=\"text-align:center;\">" + entry.Name + "</td> ";                       
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.FatherName + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.AdmissionDate + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" style=\"text-align:center;\">" + entry.CurrentClass + "</td> ";
                        innerHtml += "<td  width=\"6.0%\" direction=\"ltr\" style=\"text-align:center; direction:ltr\" > " + entry.EmergencyPhone + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.CurrentAddress + "</td> ";
                        if(entry.CurrentStatus == "StudyingUniversity")
                        { 
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">"+"جامعہ میں زیرتعلیم ہے"+"</td> ";
                        }
                        if (entry.CurrentStatus == "LeftUniversity")
                        {
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + "جامعہ چھوڑ گیا ہے" + "</td> ";
                        }
                        if (entry.CurrentStatus == "RunAwayUniversity")
                        {
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + "جامعہ سے بھاگ گیا ہے " + "</td> ";
                        }
                        if (entry.CurrentStatus == "LeaveIllness")
                        {
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + "بیماری کی وجہ سے چھٹی پر چلا گیا ہے " + "</td> ";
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
                    myString = myString.Replace("{ReportNo}", "RPTSTD01");                 
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "AccountPrint";
                string ReportNo = "RPTSTD01";
                objPdf.HtmlToPDFReportAccTrans(ReportNo, myString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTSTD01";
                reader.Close();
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
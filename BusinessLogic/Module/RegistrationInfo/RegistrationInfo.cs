using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.RegistrationInfo
{
    public sealed class RegistrationInfo : DataAccess.Module.RegistrationInfo.RegistrationInfo
    {
        #region Add/Update/Delete

        public int UpdateRegistrationInfoDetail(BusinessObject.Module.RegistrationInfo.RegistrationInfo RegistrationInfo_, int UserId, out int Id)
        {
            try
            {
                return base.UpdateRegistrationInfoDetail(RegistrationInfo_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetRegistrationInfoCount()
        {
            try
            {
                return base.GetRegistrationInfoCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetRegistrationNumberCount()
        {
            try
            {
                return base.GetRegistrationNumberCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllRegistrationInfo_Result> GetAllRegistrationInfo()
        {
            try
            {
                return base.GetAllRegistrationInfo();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.RegistrationInfo.RegistrationInfo GetRegistrationbyId(int? id)
        {
            try
            {
                return base.GetRegistrationbyId(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteRegistrationInfo(int Id)
        {
            try
            {
                return base.DeleteRegistrationInfo(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool GetFetchByRegInfoNic(string Nic)
        {
            return base.GetFetchByRegInfoNic(Nic);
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

        #region TrusteeShip info

        public int UpdateTrusteeshipInfoDetail(BusinessObject.Module.RegistrationInfo.TrusteeShipInfo TrusteeShipInfo_, int UserId, out int Id)
        {
            try
            {
                return base.UpdateTrusteeshipInfoDetail(TrusteeShipInfo_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new BusinessObject.Module.RegistrationInfo.TrusteeShipInfo GetTrusteeShipbyId(int? id)
        {
            try
            {
                return base.GetTrusteeShipbyId(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetTrusteeshipInfoCount()
        {
            try
            {
                return base.GetTrusteeshipInfoCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllTrusteeShipInfo_Result> GetAllTrusteeShipInfo()
        {
            try
            {
                return base.GetAllTrusteeShipInfo();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new bool DeleteTrusteeShipInfo(int Id)
        {
            try
            {
                return base.DeleteTrusteeShipInfo(Id);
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
                List<Entity.SMS_GetAllRegistrationInfo_Result> _list = base.GetAllStudentInfoByExport(InstitutionNameCode);

                int _row = 1;
                int _col = 0;
                int headerforarchived = 1;
                foreach (var item in _list)
                {
                    sheet.Cells[_row, _col++].Value = item.SerialNo;
                    sheet.Cells[_row, _col++].Value = item.RegistrationCode;
                    sheet.Cells[_row, _col++].Value = item.RegistrationDate;
                    sheet.Cells[_row, _col++].Value = item.Gender;
                    sheet.Cells[_row, _col++].Value = item.StudentStatus;
                    sheet.Cells[_row, _col++].Value = item.StdCode;
                    sheet.Cells[_row, _col++].Value = item.Name;
                    sheet.Cells[_row, _col++].Value = item.NIC;
                    sheet.Cells[_row, _col++].Value = item.FatherName;

                    sheet.Cells[_row, _col++].Value = item.FatherNIC;
                    sheet.Cells[_row, _col++].Value = item.Mobile;
                    sheet.Cells[_row, _col++].Value = item.GuardianPhone;
                    sheet.Cells[_row, _col++].Value = item.Dob;
                    sheet.Cells[_row, _col++].Value = item.CurrentAddress;
                    sheet.Cells[_row, _col++].Value = item.PermanentAddress;
                    sheet.Cells[_row, _col++].Value = item.Email;
                    sheet.Cells[_row, _col++].Value = item.InstitutionAffiliateNumber;
                    sheet.Cells[_row, _col++].Value = item.InstitutionName;
                    sheet.Cells[_row, _col++].Value = item.ExamStatus;

                    sheet.Cells[_row, _col++].Value = item.FeeAccountNumber;
                    sheet.Cells[_row, _col++].Value = item.FeeAccountTitle;
                    sheet.Cells[_row, _col++].Value = item.BankName;
                    sheet.Cells[_row, _col++].Value = item.FeeAmount;
                    sheet.Cells[_row, _col++].Value = item.FeeType;
                    sheet.Cells[_row, _col++].Value = item.OfficeUseRegistrationCode;
                    sheet.Cells[_row, _col++].Value = item.OfficeUseExamStatus;
                    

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
                string SearchClause = "where 1=1 And IsActive = 1 And IsDeleted = 0 ";
                if (objSearch.JamiaCode != null)
                {
                    SearchClause += " AND StdCode = '" + objSearch.JamiaCode + "'";
                }
                if (objSearch.StdName != null)
                {
                    SearchClause += " AND Name =N'" + objSearch.StdName + "'";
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
                    SearchClause += " AND CurrentClass =N'" + objSearch.Class + "'";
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
                        if (entry.CurrentStatus == "StudyingUniversity")
                        {
                            innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + "جامعہ میں زیرتعلیم ہے" + "</td> ";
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

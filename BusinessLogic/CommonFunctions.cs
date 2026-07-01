using NReco.PdfGenerator;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace BusinessLogic
{
    public static class Extesion
    {
        public static string UppercaseFirst(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }

            return char.ToUpper(s[0]) + s.Substring(1);
        }

        public static int GetInt(this string str)
        {
            int integer = default(int);
            int.TryParse(str, out integer);
            return integer;
        }

        public static bool HasValue(this string str, string value)
        {
            return str.ToLower().Trim().Equals(value.ToLower().Trim());
        }

        public static string GetString(this string str)
        {
            return !String.IsNullOrEmpty(str) ? str : String.Empty;
        }

        public static bool GetBool(this string str)
        {
            bool boolean = default(bool);
            bool.TryParse(str, out boolean);
            return boolean;
        }

        public static decimal GetDecimal(this string str)
        {
            decimal dec = default(decimal);
            decimal.TryParse(str, out dec);
            return dec;
        }
    }

    public class CommonFunctions : DataAccess.Base
    {
        public static string PrivledgesListToXml(List<BusinessObject.Module.User.PrivledgesList> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("DetailID");
            dt.Columns.Add("Permission");
            dt.Columns.Add("PermissionType");

            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.Id))
                {
                    DataRow dr = dt.NewRow();
                    string[] split = row.Id.Split('_');
                    dr[0] = split[1];
                    if (row.Privledge == "Granted" || row.Privledge == "Limited")
                    {
                        dr[1] = 1;
                    }
                    else
                    {
                        dr[1] = 0;
                    }

                    dr[2] = split[0];
                    dt.Rows.Add(dr);
                }
            }
            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public static string IssuanceListToXml(List<BusinessObject.IssuanceReceiptItem> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("UnitMeasures");
            dt.Columns.Add("ApprovedQuantity");
            dt.Columns.Add("TotalRate");

            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.ID))
                {
                    DataRow dr = dt.NewRow();
                    // string[] split = row.ID.Split('_');
                    // dr[0] = split[1];
                    dr["ID"] = row.ID;
                    dr["UnitMeasures"] = row.UnitMeasures;
                    dr["ApprovedQuantity"] = row.ApprovedQuantity;
                    dr["TotalRate"] = row.TotalRate;

                    //dr[2] = split[0];
                    dt.Rows.Add(dr);
                }
            }

            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public static string ItemRequirementToXml(List<BusinessObject.ItemRequirementOrder> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("UnitMeasures");
            dt.Columns.Add("ApprovedQuantity");
            dt.Columns.Add("Rate");
            dt.Columns.Add("TotalRate");

            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.ID))
                {
                    DataRow dr = dt.NewRow();
                    // string[] split = row.ID.Split('_');
                    // dr[0] = split[1];
                    dr["ID"] = row.ID;
                    dr["UnitMeasures"] = row.UnitMeasures;
                    dr["ApprovedQuantity"] = row.ApprovedQuantity;
                    dr["Rate"] = row.Rate;
                    dr["TotalRate"] = row.TotalRate;

                    //dr[2] = split[0];
                    dt.Rows.Add(dr);
                }
            }

            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public static string IssuanceRequirementListToXml(List<BusinessObject.IssuanceRequirementItem> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("UnitMeasures");
            dt.Columns.Add("ApprovedQuantity");
            dt.Columns.Add("Rate");
            dt.Columns.Add("TotalRate");

            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.ID))
                {
                    DataRow dr = dt.NewRow();
                    // string[] split = row.ID.Split('_');
                    // dr[0] = split[1];
                    dr["ID"] = row.ID;
                    dr["UnitMeasures"] = row.UnitMeasures;
                    dr["ApprovedQuantity"] = row.ApprovedQuantity;
                    dr["Rate"] = row.Rate;
                    dr["TotalRate"] = row.TotalRate;

                    //dr[2] = split[0];
                    dt.Rows.Add(dr);
                }
            }

            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public static string IssuanceCompeteReturnListToXml(List<BusinessObject.IssuanceCompleteReturn> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("ApprovedQuantity");
            dt.Columns.Add("IssuanceQuantity");
            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.ID))
                {
                    DataRow dr = dt.NewRow();
                    // string[] split = row.ID.Split('_');
                    // dr[0] = split[1];
                    dr["ID"] = row.ID;
                    dr["ApprovedQuantity"] = row.ApprovedQuantity;
                    dr["IssuanceQuantity"] = row.IssuanceQuantity;
                    //dr[2] = split[0];
                    dt.Rows.Add(dr);
                }
            }

            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public static string POSPaymentDetailToXml(List<BusinessObject.POSPaymentDetailItem> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("UnitMeasures");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Rate");
            dt.Columns.Add("TotalRate");
            dt.Columns.Add("ItemBarCode");

            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.ID))
                {
                    DataRow dr = dt.NewRow();
                    // string[] split = row.ID.Split('_');
                    // dr[0] = split[1];
                    dr["ID"] = row.ID;
                    dr["UnitMeasures"] = row.UnitMeasures;
                    dr["Quantity"] = row.Quantity;
                    dr["Rate"] = row.Rate;
                    dr["TotalRate"] = row.TotalRate;
                    dr["ItemBarCode"] = row.ItemBarCode;

                    //dr[2] = split[0];
                    dt.Rows.Add(dr);
                }
            }

            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public static string StdExamObtMarksToXml(List<BusinessObject.StudentExamObtainedMarks> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("RegistrationNumber");
            dt.Columns.Add("RollNumber");
            dt.Columns.Add("StudentName");
            dt.Columns.Add("FatherName");
            dt.Columns.Add("ObtainedMark");
            dt.Columns.Add("VerbalMark");
           

            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.RegistrationNumber))
                {
                    DataRow dr = dt.NewRow();
                    // string[] split = row.ID.Split('_');
                    // dr[0] = split[1];
                    dr["RegistrationNumber"] = row.RegistrationNumber;
                    dr["RollNumber"] = row.RollNumber;
                    dr["StudentName"] = row.StudentName;
                    dr["FatherName"] = row.FatherName;
                    dr["ObtainedMark"] = row.ObtainedMark;
                    dr["VerbalMark"] = row.VerbalMark;                    
                    //dr[2] = split[0];
                    dt.Rows.Add(dr);
                }
            }

            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public static string StdDailyAttendanceToXml(List<BusinessObject.StudentDailyAttendances> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("StudentCode");
            dt.Columns.Add("StudentName");
            dt.Columns.Add("FatherName");
            dt.Columns.Add("StudentAttendaceStatus");
            dt.Columns.Add("StudentDailyAttendanceDate");


            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.StudentCode))
                {
                    DataRow dr = dt.NewRow();
                    // string[] split = row.ID.Split('_');
                    // dr[0] = split[1];
                    dr["StudentCode"] = row.StudentCode;
                    dr["StudentName"] = row.StudentName;
                    dr["FatherName"] = row.FatherName;
                    dr["StudentAttendaceStatus"] = row.StudentAttendaceStatus;
                    dr["StudentDailyAttendanceDate"] = row.StudentDailyAttendanceDate;
                    //dr[2] = split[0];
                    dt.Rows.Add(dr);
                }
            }

            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public static string StdExamObtMarksMonthlyToXml(List<BusinessObject.StudentExamObtainedMarksMonthly> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();          
            dt.Columns.Add("StudentCode");
            dt.Columns.Add("StudentName");
            dt.Columns.Add("FatherName");
            dt.Columns.Add("VerbalMarkMonthly");
            dt.Columns.Add("TotalMarkMonthly");
            dt.Columns.Add("ObtainedMarkMonthly");
            dt.Columns.Add("PercentageMarkMonthly");



            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.StudentCode))
                {
                    DataRow dr = dt.NewRow();
                    // string[] split = row.ID.Split('_');
                    // dr[0] = split[1];
                    dr["StudentCode"] = row.StudentCode;
                    dr["StudentName"] = row.StudentName;
                    dr["FatherName"] = row.FatherName;
                    dr["VerbalMarkMonthly"] = row.VerbalMarkMonthly;
                    dr["TotalMarkMonthly"] = row.TotalMarkMonthly;
                    dr["ObtainedMarkMonthly"] = row.ObtainedMarkMonthly;
                    dr["PercentageMarkMonthly"] = row.PercentageMarkMonthly;

                    //dr[2] = split[0];
                    dt.Rows.Add(dr);
                }
            }

            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public new int SaveSearch(string entity, string keyWord, string searchBy)
        {
            try
            {
                return base.SaveSearch(entity, keyWord, searchBy);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.Get_SavedSearchByEntityAndUser_Result> GetSavedSearchByEntityAndUser(string entity, string searchBy)
        {
            try
            {
                return base.GetSavedSearchByEntityAndUser(entity, searchBy);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        //public new List<Entity.LookupTypeCheck_Result> LookupTypeCheck()
        //{
        //    try
        //    {
        //        return base.LookupTypeCheck();
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}
        //public object EmailTemplatePath(string EmailTemplate)
        //{
        //    try
        //    {
        //        return base.EmailTemplatePath(EmailTemplate);
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}
        public string UserPrivsGet(List<Entity.GetMenuByPrivilages_Result> List, string Link)
        {
            try
            {
                bool EditCheck = (bool)List.Where(x => x.TargetLink == Link).Select(x => x.WritePermission).First();
                if (EditCheck)
                {
                    return "Allow";
                }
                else
                {
                    return "Deny";
                }
            }
            catch (Exception)
            {
                return "Deny";
            }
        }

        public static Aspose.Cells.Workbook ReadExcel(string TemplateFile, string ReplaceWith = "bin")
        {
            var appDomain = System.AppDomain.CurrentDomain;
            var basePath = appDomain.RelativeSearchPath ?? appDomain.BaseDirectory;

            if (ReplaceWith != "")
                basePath = basePath.Replace("bin", TemplateFile);
            else
                basePath = basePath + "/" + TemplateFile;

            return new Aspose.Cells.Workbook(basePath);
        }
    }

    public class PdfGenerator
    {
        public void HtmlToPDF(string reference, string Body, string PathFolder, string ReportNo)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 5;
                margin.Bottom = 5;
                footerhtml = $@"<div style='padding-left:986px'>Report  # " + ReportNo + "</div>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 5;
                margin.Bottom = 6;
                footerhtml = $@"<div style='padding-left:26px'>Report  # " + ReportNo + "</div>";
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = @"<div style='height: 50px; font-size:13px ;color:Black; padding-left:15px'></div>";
            }
            else
            {
                obj.PageFooterHtml = header;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 5;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;

            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFIssuanceReceipt(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string HeaderReportType, string Header_Path, string Footer_Path, string Header_1, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 58;
                margin.Bottom = 35;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                Header_Path = Header_Path.Replace("{HeaderReportType}", HeaderReportType);
                Header_Path = Header_Path.Replace("{PramFromDate}", objSearch.DateStart);
                Header_Path = Header_Path.Replace("{PramTodate}", objSearch.DateEnd);
                if (objSearch.Department > 0)
                {
                    Module.Settings.Department blDepartment = new Module.Settings.Department();
                    string DepartmentName = blDepartment.GetAllDepartments().Where(x => x.DepartmentId == objSearch.Department).Select(x => x.Title).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{DepartMentName}", DepartmentName);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{DepartMentName}", "ALL");
                }
                if (objSearch.Items > 0)
                {
                    Module.Item.Items blItems = new Module.Item.Items();
                    string ItemName = blItems.GetAllItems().Where(x => x.Status == "Active" && x.ID == objSearch.Items).Select(a => a.ItemName).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{ItemName}", ItemName);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{ItemName}", "ALL");
                }
                if (objSearch.IssuanceReceiptNo != null)
                {
                    Header_Path = Header_Path.Replace("{IssuanceReceiptNo}", objSearch.IssuanceReceiptNo);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{IssuanceReceiptNo}", "ALL");
                }
                if (objSearch.IssuedTo > 0)
                {
                    Module.Employee.Employee blEmployee = new Module.Employee.Employee();
                    string IssuedBy = blEmployee.GetEmployeeList().Where(x => x.EmployeeId == objSearch.IssuedTo).Select(a => a.FirstName + " " + a.LastName).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{IssuedBy}", IssuedBy);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{IssuedBy}", "ALL");
                }
                if (objSearch.ApprovedBy > 0)
                {
                    Module.Employee.Employee blEmployee = new Module.Employee.Employee();
                    string ApprovedBy = blEmployee.GetEmployeeList().Where(x => x.EmployeeId == objSearch.ApprovedBy).Select(a => a.FirstName + " " + a.LastName).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{ApprovedBy}", ApprovedBy);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{ApprovedBy}", "ALL");
                }
                if (objSearch.IssuanceProcess != null)
                {
                    Header_Path = Header_Path.Replace("{IssuanceProcess}", objSearch.IssuanceProcess);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{IssuanceProcess}", "ALL");
                }
                if (objSearch.Discount != null)
                {
                    Header_Path = Header_Path.Replace("{Discount}", objSearch.Discount);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{Discount}", "ALL");
                }
                if (objSearch.IssuranceReceivedReport > 0)
                {
                    Header_Path = Header_Path.Replace("{ReportType}", HeaderReportType);
                }
                //else
                //{
                //    Header_Path = Header_Path.Replace("{ReportType}", "ALL");
                //}
                Headerhtml = Header_Path;
                //$@"<table width='100%' border='0' cellspacing='0' cellpadding='0' style ='font-family: 'Tagesschrift';'><td width='24%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><strong style='border-bottom: 1px solid #ccc;text-align: left; padding-bottom: 5px;'> <span style='direction:rtl'> تاریخ : {IssueDate}</span><br /><br /> <span class=""page""></span> / <span class=""topage""></span> : صفحہ نمبر  </strong></td><td width='57%' height='70' align='center'><h1> جامعۃ العروۃ الوثقی</h1></td><td width='19%' rowspan='2' align='right' valign='top' style='padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td></tr><tr><td height='69' align='center'><h1> وصولی و  فراہمی  اشیاء  - شعبہ انبار  </h1></td></tr></table>";
                //myStringHeader = Header_Path;
                //myStringHeader = myStringHeader.Replace("{IssueDate}", IssueDate);
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFStockStatusItem(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string Header_Path, string Footer_Path)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Footer_Path;

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                Headerhtml = Header_Path;
                //footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                //Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 10;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                Headerhtml = Header_Path; //$@"<table width='100%' border='0' cellspacing='0' cellpadding='0' style ='font-family: 'Tagesschrift';'><td width='24%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><strong style='border-bottom: 1px solid #ccc;text-align: left; padding-bottom: 5px;'> <span style='direction:rtl'> تاریخ : {IssueDate}</span><br /><br /> <span class=""page""></span> / <span class=""topage""></span> : صفحہ نمبر  </strong></td><td width='57%' height='70' align='center'><h1> جامعۃ العروۃ الوثقی</h1></td><td width='19%' rowspan='2' align='right' valign='top' style='padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td></tr><tr><td height='69' align='center'><h1> وصولی و  فراہمی  اشیاء  - شعبہ انبار  </h1></td></tr></table>";
                //myStringHeader = Header_Path;
                //myStringHeader = myStringHeader.Replace("{IssueDate}", IssueDate);
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFIssuanceLoanReport(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string HeaderReportType, string Header_Path, string Footer_Path, string Header_1, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 58;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                Header_Path = Header_Path.Replace("{HeaderReportType}", HeaderReportType);
                // Header_Path = Header_Path.Replace("{PramFromDate}", objSearch.DateStart);
                //Header_Path = Header_Path.Replace("{PramTodate}", objSearch.DateEnd);
                if (objSearch.DateStart != null)
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", objSearch.DateStart);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", "All");
                }
                if (objSearch.DateEnd != null)
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", objSearch.DateEnd);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", "All");
                }
                if (objSearch.Department > 0)
                {
                    Module.Settings.Department blDepartment = new Module.Settings.Department();
                    string DepartmentName = blDepartment.GetAllDepartments().Where(x => x.DepartmentId == objSearch.Department).Select(x => x.Title).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{DepartMentName}", DepartmentName);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{DepartMentName}", "ALL");
                }

                if (objSearch.IssuedTo > 0)
                {
                    Module.Employee.Employee blEmployee = new Module.Employee.Employee();
                    string IssuedBy = blEmployee.GetEmployeeList().Where(x => x.EmployeeId == objSearch.IssuedTo).Select(a => a.FirstName + " " + a.LastName).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{IssuedBy}", IssuedBy);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{IssuedBy}", "ALL");
                }

                if (objSearch.IssuanceProcess != null)
                {
                    Header_Path = Header_Path.Replace("{IssuanceProcess}", HeaderReportType);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{IssuanceProcess}", "ALL");
                }
                if (objSearch.RequestNumber != null)
                {
                    Header_Path = Header_Path.Replace("{RequestNumber}", objSearch.RequestNumber);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{RequestNumber}", "ALL");
                }
                Headerhtml = Header_Path;
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFIssuanceDetailReport(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string Header_Path, string Footer_Path, string Header_1, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 58;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                if (objSearch.DateStart != null)
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", objSearch.DateStart);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", "All");
                }
                if (objSearch.DateEnd != null)
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", objSearch.DateEnd);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", "All");
                }
                if (objSearch.Items > 0)
                {
                    Module.Item.Items blItems = new Module.Item.Items();
                    string ItemName = blItems.GetAllItems().Where(x => x.Status == "Active" && x.ID == objSearch.Items).Select(a => a.ItemName).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{ItemName}", ItemName);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{ItemName}", "ALL");
                }

                if (objSearch.IssuedTo > 0)
                {
                    Module.Employee.Employee blEmployee = new Module.Employee.Employee();
                    string IssuedTo = blEmployee.GetEmployeeList().Where(x => x.EmployeeId == objSearch.IssuedTo).Select(a => a.FirstName + " " + a.LastName).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{IssuedTo}", IssuedTo);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{IssuedTo}", "ALL");
                }
                if (objSearch.IssuedBy > 0)
                {
                    Module.Employee.Employee blEmployee = new Module.Employee.Employee();
                    string IssuedBy = blEmployee.GetAllUsers().Where(x => x.UserID == objSearch.IssuedBy).Select(a => a.Fullname).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{IssuedBy}", IssuedBy);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{IssuedBy}", "ALL");
                }

                Headerhtml = Header_Path;
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFItemReqOrderReport(string reference, string Body, string PathFolder, string ReportNo, string Orderdate, string ReceiptNo, string OrderNo, string ResponseName, string DepartmentName, string TotalAmountInWords, string TotalAmount, string Header_Path, string Footer_Path)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Portrait;
            obj.Size = PageSize.A4;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {Orderdate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 15;
                margin.Top = 50;
                margin.Bottom = 41;

                Footer_Path = Footer_Path.Replace("{TotalAmount}", TotalAmount);
                Footer_Path = Footer_Path.Replace("{TotalAmountInWords}", TotalAmountInWords);
                //footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{Orderdate}", Orderdate);
                Header_Path = Header_Path.Replace("{OrderReceiptNo}", ReceiptNo);
                Header_Path = Header_Path.Replace("{OrderNo}", OrderNo);
                Header_Path = Header_Path.Replace("{ResponseName}", ResponseName);
                Header_Path = Header_Path.Replace("{Department}", DepartmentName);

                Headerhtml = Header_Path;
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            //var outPdfBuffer = new byte[10000];
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFReceivedOrderReport(string reference, string Body, string PathFolder, string ReportNo, string InvoiceNumber, string Orderdate, string OrderNo, string ResponseName, string DepartmentName, string SupplierName, string TotalAmountInWords, string TotalAmount, string Header_Path, string Footer_Path, string HeaderReportType)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 5;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {12 / 16 / 2020}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 46;
                margin.Bottom = 43;

                Footer_Path = Footer_Path.Replace("{TotalAmount}", TotalAmount);
                Footer_Path = Footer_Path.Replace("{TotalAmountInWords}", TotalAmountInWords);
                //footerhtml = Header_1;
                footerhtml += Footer_Path;

                Header_Path = Header_Path.Replace("{InvoiceNumbers}", InvoiceNumber);
                Header_Path = Header_Path.Replace("{Orderdate}", Orderdate);
                Header_Path = Header_Path.Replace("{Supplier}", SupplierName);
                Header_Path = Header_Path.Replace("{OrderdateNow}", DateTime.Now.Date.ToShortDateString());
                Header_Path = Header_Path.Replace("{HeaderReportTypes}", HeaderReportType);
                Headerhtml = Header_Path;
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageHeaderHtml.Count();
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 49;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFComprehensiveExpenseReport(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string Header_Path, string Footer_Path)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.A3;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Footer_Path;

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                Headerhtml = Header_Path;
                //footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                //Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 10;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                Headerhtml = Header_Path; //$@"<table width='100%' border='0' cellspacing='0' cellpadding='0' style ='font-family: 'Tagesschrift';'><td width='24%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><strong style='border-bottom: 1px solid #ccc;text-align: left; padding-bottom: 5px;'> <span style='direction:rtl'> تاریخ : {IssueDate}</span><br /><br /> <span class=""page""></span> / <span class=""topage""></span> : صفحہ نمبر  </strong></td><td width='57%' height='70' align='center'><h1> جامعۃ العروۃ الوثقی</h1></td><td width='19%' rowspan='2' align='right' valign='top' style='padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td></tr><tr><td height='69' align='center'><h1> وصولی و  فراہمی  اشیاء  - شعبہ انبار  </h1></td></tr></table>";
                //myStringHeader = Header_Path;
                //myStringHeader = myStringHeader.Replace("{IssueDate}", IssueDate);
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFFillingStation(string reference, string Body, string PathFolder, string ReportNo, string Culture)
        {
            //var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            //obj.Size = PageSize.A4;
            obj.PageHeight = 240;
            obj.PageWidth = 180;
            var margin = new PageMargins();
            string footerhtml = "";
            if (Culture == "en-US")
            {
                margin.Left = 6;
                margin.Right = 5;
                margin.Top = 5;
                margin.Bottom = 1;
                //footerhtml = $@"<div style='padding-left:1130px'>Report  # " + ReportNo + "</div>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 5;
                margin.Bottom = 6;
                footerhtml = $@"<div style='padding-left:26px'>Report  # " + ReportNo + "</div>";
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = @"<div style='height: 50px; font-size:13px ;color:Black; padding-left:15px'></div>";
            }
            else
            {
                obj.PageFooterHtml = header;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 5;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;

            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFLoanPaymentTransactionReport(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string Header_Path, string Footer_Path, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 58;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                if (objSearch.DateStart != null)
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", objSearch.DateStart);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", "All");
                }
                if (objSearch.DateEnd != null)
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", objSearch.DateEnd);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", "All");
                }
                if (objSearch.Department > 0)
                {
                    Module.Settings.Department blDepartment = new Module.Settings.Department();
                    string DepartmentName = blDepartment.GetAllDepartments().Where(x => x.DepartmentId == objSearch.Department).Select(x => x.Title).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{DepartMentName}", DepartmentName);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{DepartMentName}", "ALL");
                }

                if (objSearch.RequestNumber != null)
                {
                    Header_Path = Header_Path.Replace("{RequestNumber}", objSearch.RequestNumber);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{RequestNumber}", "ALL");
                }
                Headerhtml = Header_Path;
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFAccountStatementReport(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string StartDate, string EndDate, string Header_Path, string Footer_Path, string Header_1, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                //footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                //Headerhtml = " $@< table width = '100%' border = '0' cellspacing = '0' cellpadding = '0' style = 'margin-bottom: 5px ;    direction: rtl; border-bottom: 1px solid #ccc; padding-bottom: 5px;' > < tr class='row'> <td width = '10%' rowspan='4' valign='top'> <img src = 'http://54.69.16.204:817/Images/logo.png' style='margin:0px 0px 0px 0px' /><br> <br> <br> </td> <td width = '20%' rowspan='4' valign='top' style='text-align: end;direction: ltr;'>  <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;' > Statement Date :  {Issuedate }</strong> <br> <br> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;' > From Date :  {Startdate }</strong> <br> <br> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;' > To Date  :  {Enddate}</strong> <br> <br> </td> <td width = '30%' height='41' style='text-align:center;padding-right:80px;'> <h1>Jamia Urwa Tul Wusqa</h1> <h1>  { Statement} </h1> <br> <br> </td>  <td width = '30%' rowspan='4' valign='top' style='text-align: left;direction: ltr; align-content:flex-start'> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;padding-left:5px;' > Account Title :  {AccountTitle}</strong> <br> <br> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;padding-left:5px;' > Account Number :  {AccountNumber}</strong> <br> <br> <br> <br> </td> </tr> </table>";
                //  Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Account  Transation Report  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 58;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{Issuedate}", IssueDate);
                Header_Path = Header_Path.Replace("{Statement}", objSearch.TypeStatement);
                if (objSearch.DateStart != null)
                {
                    Header_Path = Header_Path.Replace("{Startdate}",StartDate);
                }

                if (objSearch.DateEnd != null)
                {
                    Header_Path = Header_Path.Replace("{Enddate}", EndDate);
                }
                if (objSearch.DateEnd != null)
                {
                    Header_Path = Header_Path.Replace("{AccountTitle}", objSearch.AccountTitle);
                }
                if (objSearch.DateEnd != null)
                {
                    Header_Path = Header_Path.Replace("{AccountNumber}", objSearch.AccountNumber);
                }

                Headerhtml = Header_Path;
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFAccountTransationReport(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string StartDate, string EndDate, string Header_Path, string Footer_Path, string Header_1, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                //footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Account  Transation Report  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 58;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                if (objSearch.DateStart != null)
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", StartDate);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", "All");
                }
                if (objSearch.DateEnd != null)
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", EndDate);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", "All");
                }

                Headerhtml = Header_Path;
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFSpecimenSignatureReport(string reference, string Body, string PathFolder)
        {
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Portrait;
            obj.Size = PageSize.Letter;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
        }

        public void HtmlToPDFReport(string reference, string Body, string PathFolder)
        {
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Portrait;
            // obj.Size = PageSize.Default;
            obj.PageHeight = 140;
            obj.PageWidth = 105;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
        }
        public void HtmlToPDFReportAccTrans(string reference, string Body, string PathFolder, string ReportNo)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Portrait;
            obj.Size = PageSize.A4;
            var margin = new PageMargins();
            string footerhtml = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 5;
                margin.Bottom = 5;
                footerhtml = $@"<div style='padding-left:986px'>Report  # " + ReportNo + "</div>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 5;
                margin.Bottom = 6;
                footerhtml = $@"<div style='padding-left:26px'>Report  # " + ReportNo + "</div>";
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = @"<div style='height: 50px; font-size:13px ;color:Black; padding-left:15px'></div>";
            }
            else
            {
                obj.PageFooterHtml = header;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 5;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;

            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
          
        }

        public void HtmlToPDFSTDLeavesReport(string reference, string Body, string PathFolder, string ReportNo, string Orderdate, string ReceiptNo, string OrderNo, string ResponseName, string Explanation, string DepartmentName, string Header_Path, string Footer_Path)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Portrait;
            //obj.Size = PageSize.A4;
            obj.PageHeight = 210;
            obj.PageWidth = 170;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {Orderdate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 15;
                margin.Top = 50;
                margin.Bottom = 41;

                //Footer_Path = Footer_Path.Replace("{TotalAmount}", "");
                //Footer_Path = Footer_Path.Replace("{TotalAmountInWords}", "");
                //footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{Orderdate}", Orderdate);
                Header_Path = Header_Path.Replace("{OrderReceiptNo}", ReceiptNo);
                Header_Path = Header_Path.Replace("{OrderNo}", OrderNo);
                Header_Path = Header_Path.Replace("{ResponseName}", ResponseName);
                Header_Path = Header_Path.Replace("{Department}", DepartmentName);
                Header_Path = Header_Path.Replace("{Explanation}", Explanation);

                Headerhtml = Header_Path;

            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            //var outPdfBuffer = new byte[10000];
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }
        public void HtmlToPDFSupplierDetailReport(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string Header_Path, string Footer_Path, string Header_1, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 58;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                if (objSearch.DateStart != null)
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", objSearch.DateStart);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", "All");
                }
                if (objSearch.DateEnd != null)
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", objSearch.DateEnd);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", "All");
                }

                Headerhtml = Header_Path;
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void SpecimenSignatureHtmlToPDF(string reference, string Body, string PathFolder, string ReportNo)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 5;
                margin.Bottom = 5;
                footerhtml = $@"<div style='padding-left:986px'>Report  # " + ReportNo + "</div>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 5;
                margin.Bottom = 6;
                footerhtml = $@"<div style='padding-left:26px'>Report  # " + ReportNo + "</div>";
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = @"<div style='height: 50px; font-size:13px ;color:Black; padding-left:15px'></div>";
            }
            else
            {
                obj.PageFooterHtml = header;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 5;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;

            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFMilkSaleConsumption(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string Header_Path, string Footer_Path)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;

            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 10;
                margin.Bottom = 15;

               
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFFeeStatementReport(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string StartDate, string EndDate,string StudName ,string StudCode ,string FatherName ,string StudClass ,string MobileNo ,string Area, string Header_Path, string Footer_Path, string Header_1, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                //footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                //Headerhtml = " $@< table width = '100%' border = '0' cellspacing = '0' cellpadding = '0' style = 'margin-bottom: 5px ;    direction: rtl; border-bottom: 1px solid #ccc; padding-bottom: 5px;' > < tr class='row'> <td width = '10%' rowspan='4' valign='top'> <img src = 'http://54.69.16.204:817/Images/logo.png' style='margin:0px 0px 0px 0px' /><br> <br> <br> </td> <td width = '20%' rowspan='4' valign='top' style='text-align: end;direction: ltr;'>  <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;' > Statement Date :  {Issuedate }</strong> <br> <br> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;' > From Date :  {Startdate }</strong> <br> <br> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;' > To Date  :  {Enddate}</strong> <br> <br> </td> <td width = '30%' height='41' style='text-align:center;padding-right:80px;'> <h1>Jamia Urwa Tul Wusqa</h1> <h1>  { Statement} </h1> <br> <br> </td>  <td width = '30%' rowspan='4' valign='top' style='text-align: left;direction: ltr; align-content:flex-start'> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;padding-left:5px;' > Account Title :  {AccountTitle}</strong> <br> <br> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;padding-left:5px;' > Account Number :  {AccountNumber}</strong> <br> <br> <br> <br> </td> </tr> </table>";
                //  Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Account  Transation Report  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 58;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{Issuedate}", IssueDate);
                if (objSearch.DateStart != null)
                {
                    Header_Path = Header_Path.Replace("{Startdate}", StartDate);
                }

                if (objSearch.DateEnd != null)
                {
                    Header_Path = Header_Path.Replace("{Enddate}", EndDate);
                }
                if (objSearch.JamiaCode != null)
                {
                    Header_Path = Header_Path.Replace("{StudName}", StudName);
                    Header_Path = Header_Path.Replace("{StudCode}", StudCode);
                    Header_Path = Header_Path.Replace("{FatherName}", FatherName);
                    Header_Path = Header_Path.Replace("{StudClass}", StudClass);
                    Header_Path = Header_Path.Replace("{MobileNo}", MobileNo);
                    Header_Path = Header_Path.Replace("{Area}", Area);
                }

                Headerhtml = Header_Path;
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFFeeSummaryStatementReport(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string StartDate, string EndDate, string Header_Path, string Footer_Path, string Header_1, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                //footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                //Headerhtml = " $@< table width = '100%' border = '0' cellspacing = '0' cellpadding = '0' style = 'margin-bottom: 5px ;    direction: rtl; border-bottom: 1px solid #ccc; padding-bottom: 5px;' > < tr class='row'> <td width = '10%' rowspan='4' valign='top'> <img src = 'http://54.69.16.204:817/Images/logo.png' style='margin:0px 0px 0px 0px' /><br> <br> <br> </td> <td width = '20%' rowspan='4' valign='top' style='text-align: end;direction: ltr;'>  <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;' > Statement Date :  {Issuedate }</strong> <br> <br> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;' > From Date :  {Startdate }</strong> <br> <br> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;' > To Date  :  {Enddate}</strong> <br> <br> </td> <td width = '30%' height='41' style='text-align:center;padding-right:80px;'> <h1>Jamia Urwa Tul Wusqa</h1> <h1>  { Statement} </h1> <br> <br> </td>  <td width = '30%' rowspan='4' valign='top' style='text-align: left;direction: ltr; align-content:flex-start'> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;padding-left:5px;' > Account Title :  {AccountTitle}</strong> <br> <br> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;padding-left:5px;' > Account Number :  {AccountNumber}</strong> <br> <br> <br> <br> </td> </tr> </table>";
                //  Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Account  Transation Report  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 58;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{Issuedate}", IssueDate);
                if (objSearch.DateStart != null)
                {
                    Header_Path = Header_Path.Replace("{Startdate}", StartDate);
                }

                if (objSearch.DateEnd != null)
                {
                    Header_Path = Header_Path.Replace("{Enddate}", EndDate);
                }              

                Headerhtml = Header_Path;
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFReportRollNoSlip(string reference, string Body, string PathFolder, string ReportNo)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            //obj.Size = PageSize.Letter;
            obj.PageWidth = 220;
            obj.PageHeight = 270;
            
            var margin = new PageMargins();
            string footerhtml = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 5;
                margin.Bottom = 5;
                footerhtml = $@"<div style='padding-left:986px'>Report  # " + ReportNo + "</div>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 10;
                margin.Bottom = 20;
                //footerhtml = $@"<div style='padding-left:26px'>Report  # " + ReportNo + "</div>";
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = @"<div style='height: 50px; font-size:13px ;color:Black; padding-left:15px'></div>";
            }
            else
            {
                obj.PageFooterHtml = header;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 5;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;

            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();

        }

        public void HtmlToPDFReportIndividualEmployeeAttendance(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string StartDate, string EndDate, string Header_Path, string Footer_Path, string Header_1)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                //footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                //Headerhtml = " $@< table width = '100%' border = '0' cellspacing = '0' cellpadding = '0' style = 'margin-bottom: 5px ;    direction: rtl; border-bottom: 1px solid #ccc; padding-bottom: 5px;' > < tr class='row'> <td width = '10%' rowspan='4' valign='top'> <img src = 'http://54.69.16.204:817/Images/logo.png' style='margin:0px 0px 0px 0px' /><br> <br> <br> </td> <td width = '20%' rowspan='4' valign='top' style='text-align: end;direction: ltr;'>  <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;' > Statement Date :  {Issuedate }</strong> <br> <br> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;' > From Date :  {Startdate }</strong> <br> <br> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;' > To Date  :  {Enddate}</strong> <br> <br> </td> <td width = '30%' height='41' style='text-align:center;padding-right:80px;'> <h1>Jamia Urwa Tul Wusqa</h1> <h1>  { Statement} </h1> <br> <br> </td>  <td width = '30%' rowspan='4' valign='top' style='text-align: left;direction: ltr; align-content:flex-start'> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;padding-left:5px;' > Account Title :  {AccountTitle}</strong> <br> <br> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;padding-left:5px;' > Account Number :  {AccountNumber}</strong> <br> <br> <br> <br> </td> </tr> </table>";
                //  Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Account  Transation Report  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 5;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{Issuedate}", IssueDate);              

                Headerhtml = Header_Path;
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFFeeReport(string reference, string Body, string PathFolder)
        {
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            var margin = new PageMargins();
            //obj.Size = PageSize.A4;
            obj.PageHeight = 360;
            obj.PageWidth = 240;
            margin.Left = 30;
            margin.Right = 20;
            margin.Top = 0;
            margin.Bottom = 0;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
        }

        public void HtmlToPDFNonPaymentFeeStatementReport(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string StartDate, string EndDate, string Header_Path, string Footer_Path, string Header_1, BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                //footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                //Headerhtml = " $@< table width = '100%' border = '0' cellspacing = '0' cellpadding = '0' style = 'margin-bottom: 5px ;    direction: rtl; border-bottom: 1px solid #ccc; padding-bottom: 5px;' > < tr class='row'> <td width = '10%' rowspan='4' valign='top'> <img src = 'http://54.69.16.204:817/Images/logo.png' style='margin:0px 0px 0px 0px' /><br> <br> <br> </td> <td width = '20%' rowspan='4' valign='top' style='text-align: end;direction: ltr;'>  <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;' > Statement Date :  {Issuedate }</strong> <br> <br> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;' > From Date :  {Startdate }</strong> <br> <br> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;' > To Date  :  {Enddate}</strong> <br> <br> </td> <td width = '30%' height='41' style='text-align:center;padding-right:80px;'> <h1>Jamia Urwa Tul Wusqa</h1> <h1>  { Statement} </h1> <br> <br> </td>  <td width = '30%' rowspan='4' valign='top' style='text-align: left;direction: ltr; align-content:flex-start'> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;padding-left:5px;' > Account Title :  {AccountTitle}</strong> <br> <br> <strong style = 'border-bottom: 1px solid #ccc; padding-bottom: 5px;padding-left:5px;' > Account Number :  {AccountNumber}</strong> <br> <br> <br> <br> </td> </tr> </table>";
                //  Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Account  Transation Report  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 5;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{Issuedate}", IssueDate);
                if (objSearch.DateStart != null)
                {
                    Header_Path = Header_Path.Replace("{Startdate}", StartDate);
                }

                if (objSearch.DateEnd != null)
                {
                    Header_Path = Header_Path.Replace("{Enddate}", EndDate);
                }
               

                Headerhtml = Header_Path;
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFReportStudentPerformance(string reference, string Body, string PathFolder, string ReportNo)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Portrait;
            obj.Size = PageSize.A4;
            //obj.PageWidth = 195;
            //obj.PageHeight = 290;

            var margin = new PageMargins();
            string footerhtml = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 5;
                margin.Bottom = 5;
                footerhtml = $@"<div style='padding-left:986px'>Report  # " + ReportNo + "</div>";
            }
            else
            {
                margin.Left = 20;
                margin.Right = 20;
                margin.Top = 10;
                margin.Bottom = 20;
                //footerhtml = $@"<div style='padding-left:26px'>Report  # " + ReportNo + "</div>";
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = @"<div style='height: 50px; font-size:13px ;color:Black; padding-left:15px'></div>";
            }
            else
            {
                obj.PageFooterHtml = header;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 5;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;

            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
        }

        public void HtmlToPDFPOSPaymentReport(string reference, string Body, string PathFolder, string ReportNo, string Orderdate, string ReceiptNo, string OrderNo, string ResponseName, string Explanation, string DepartmentName, string TotalAmountInWords, string TotalAmount, string Header_Path, string Footer_Path)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Portrait;
            //obj.Size = PageSize.A4;
            obj.PageHeight = 210;
            obj.PageWidth = 170;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {Orderdate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 15;
                margin.Top = 40;
                margin.Bottom = 41;

                Footer_Path = Footer_Path.Replace("{TotalAmount}", TotalAmount);
                Footer_Path = Footer_Path.Replace("{TotalAmountInWords}", TotalAmountInWords);
                //footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{Orderdate}", Orderdate);
                Header_Path = Header_Path.Replace("{OrderReceiptNo}", ReceiptNo);
                Header_Path = Header_Path.Replace("{OrderNo}", OrderNo);
                Header_Path = Header_Path.Replace("{ResponseName}", ResponseName);
                Header_Path = Header_Path.Replace("{Department}", DepartmentName);
                Header_Path = Header_Path.Replace("{Explanation}", Explanation);

                Headerhtml = Header_Path;

            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            //var outPdfBuffer = new byte[10000];
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFReportStudentFundDeposit(string reference, string Body, string PathFolder, string ReportNo)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string EXoutputFile = FolderPath + (PathFolder + "/" + reference) + @".txt";
            try
            {
                
               
                string header = "";
                string footer = "";
                HtmlToPdfConverter obj = new HtmlToPdfConverter();
                obj.Orientation = PageOrientation.Landscape;
                obj.Size = PageSize.A4;
                //obj.PageHeight = 240;
                //obj.PageWidth = 180;
                var margin = new PageMargins();
                string footerhtml = "";
                if (Culture == "en-US")
                {
                    margin.Left = 20;
                    margin.Right = 5;
                    margin.Top = 5;
                    margin.Bottom = 5;
                    footerhtml = $@"<div style='padding-left:986px'>Report  # " + ReportNo + "</div>";
                }
                else
                {
                    margin.Left = 5;
                    margin.Right = 5;
                    margin.Top = 5;
                    margin.Bottom = 6;
                    footerhtml = $@"<div style='padding-left:26px'>Report  # " + ReportNo + "</div>";
                }

                if (header == string.Empty)
                {
                    obj.PageHeaderHtml = @"<div style='height: 50px; font-size:13px ;color:Black; padding-left:15px'></div>";
                }
                else
                {
                    obj.PageFooterHtml = header;
                }

                if (footer == string.Empty)
                {
                    obj.PageFooterHtml = footerhtml;
                }
                else
                {
                    margin.Bottom = 5;
                    obj.PageFooterHtml = footer;
                }

                obj.Margins = margin;
                string outPDFFile = outputFile;

                byte[] outPdfBuffer = obj.GeneratePdf(Body);
                if (System.IO.File.Exists(outPDFFile))
                {
                    System.IO.File.Delete(outPDFFile);
                }
                System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
                GC.Collect();
            }
            catch (Exception ex)
            {

                System.IO.File.WriteAllText(EXoutputFile, ex.Message + ex.InnerException);
            }
           


        }

        public void HtmlToPDFReportReportObtainedNumber(string reference, string Body, string PathFolder, string ReportNo)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.A4;
            var margin = new PageMargins();
            string footerhtml = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 5;
                margin.Bottom = 5;
                footerhtml = $@"<div style='padding-left:986px'>Report  # " + ReportNo + "</div>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 5;
                margin.Bottom = 6;
                footerhtml = $@"<div style='padding-left:26px'>Report  # " + ReportNo + "</div>";
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = @"<div style='height: 50px; font-size:13px ;color:Black; padding-left:15px'></div>";
            }
            else
            {
                obj.PageFooterHtml = header;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 5;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;

            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();

        }

        public void HtmlToPDFReportStudentDisiciplineInfo(string reference, string Body, string PathFolder, string ReportNo)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 5;
                margin.Bottom = 5;
                footerhtml = $@"<div style='padding-left:986px'>Report  # " + ReportNo + "</div>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 5;
                margin.Bottom = 6;
                footerhtml = $@"<div style='padding-left:26px'>Report  # " + ReportNo + "</div>";
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = @"<div style='height: 50px; font-size:13px ;color:Black; padding-left:15px'></div>";
            }
            else
            {
                obj.PageFooterHtml = header;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 5;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;

            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();

        }

        public void HtmlToPDFJournalVoucherReport(string reference, string Body, string PathFolder, string ReportNo, string Orderdate, string ReceiptNo, string OrderNo, string ResponseName, string Explanation, string DepartmentName,  string Header_Path, string Footer_Path)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            //obj.Size = PageSize.A4;
            //obj.PageHeight = 190;
            //obj.PageWidth = 170;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {Orderdate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 15;
                margin.Top = 40;
                margin.Bottom = 41;

                //footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{Orderdate}", Orderdate);
                Header_Path = Header_Path.Replace("{OrderNo}", OrderNo);
                Header_Path = Header_Path.Replace("{Explanation}", Explanation);

                Headerhtml = Header_Path;

            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            //var outPdfBuffer = new byte[10000];
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }
    }
}
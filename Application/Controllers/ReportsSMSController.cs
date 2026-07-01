using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class ReportsSMSController : Controller
    {
        // GET: ReportsSMS
        public ActionResult ReportAccountStatement()
        {
            return View();
        }

        public JsonResult ExportReportAccountStatement(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                string Type = "";
                if (objSearch.TypeStatement == "Monthly")
                {
                    objSearch.TypeStatement = RHome.Monthly + " " + RHome.Statement;
                    DateTime oDate = Convert.ToDateTime(objSearch.Monthly);
                    var startDate = new DateTime(oDate.Year, oDate.Month, 1);
                    var endDate = startDate.AddMonths(1).AddDays(-1);
                    objSearch.DateStart = startDate.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = endDate.ToString("yyyy/MM/dd");
                }
                else if (objSearch.TypeStatement == "Quarterly")
                {
                    objSearch.TypeStatement = RHome.Quarterly + " " + RHome.Statement;
                    DateTime oDate = Convert.ToDateTime(objSearch.Quarterly);
                    int quarterNumber = (oDate.Month - 1) / 3 + 1;
                    DateTime firstDayOfQuarter = new DateTime(oDate.Year, (quarterNumber - 1) * 3 + 1, 1);
                    DateTime lastDayOfQuarter = firstDayOfQuarter.AddMonths(3).AddDays(-1);
                    objSearch.DateStart = firstDayOfQuarter.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = lastDayOfQuarter.ToString("yyyy/MM/dd");
                }
                else if (objSearch.TypeStatement == "Annually")
                {
                    objSearch.TypeStatement = RHome.Annually + " " + RHome.Statement;
                    var startDate = new DateTime(Convert.ToInt32(objSearch.Annually), 1, 1);
                    var endDate = startDate.AddYears(1).AddSeconds(-1);

                    objSearch.DateStart = startDate.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = endDate.ToString("yyyy/MM/dd");
                }
                else if (objSearch.TypeStatement == "Duration")
                {
                    objSearch.TypeStatement = RHome.Duration1 + " " + RHome.Statement;

                    string[] sDate = objSearch.DateStart.Split('/');
                    string sDateTime = sDate[2] + '/' + sDate[0] + '/' + sDate[1];

                    string[] eDate = objSearch.DateEnd.Split('/');
                    string eDateTime = eDate[2] + '/' + eDate[0] + '/' + eDate[1];

                    //var startDate = objSearch.DateStart;
                    //var endDate = objSearch.DateEnd;

                    objSearch.DateStart = sDateTime;
                    objSearch.DateEnd = eDateTime;
                }
                if (objSearch.TypeAccount == "CUAccount") { Type = "CUAccount"; } else { Type = "GLAccount"; }
                int UserDepartmentId = 0;
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                string SearchClause = blAccount.ReportAccountStatementFilterClause(objSearch, UserDepartmentId);
                obj = blAccount.ReportAccountStatementPrint(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReportAccountTransation()
        {
            return View();
        }

        public JsonResult ExportReportAccountTransation(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                if (objSearch.TypeStatement == "Today")
                {
                    objSearch.TypeStatement = RHome.AccountTransation;
                    DateTime oDateS = DateTime.Now;
                    objSearch.DateStart = oDateS.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = oDateS.ToString("yyyy/MM/dd");
                }
                if (objSearch.TypeStatement == "Custom")
                {
                    DateTime oDateE = DateTime.Now;
                    objSearch.TypeStatement = RHome.AccountTransation;
                    string[] sDate = objSearch.DateStart.Split('/');
                    string sDateTime = sDate[2] + '/' + sDate[0] + '/' + sDate[1];

                    string[] eDate = objSearch.DateEnd.Split('/');
                    string eDateTime = eDate[2] + '/' + eDate[0] + '/' + eDate[1];

                    //var startDate = objSearch.DateStart;
                    //var endDate = objSearch.DateEnd;

                    objSearch.DateStart = sDateTime;
                    objSearch.DateEnd = eDateTime;
                }

                string Type = "Search";
                int UserDepartmentId = 0;
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                string SearchClause = blAccount.ReportAccountTransationFilterClause(objSearch, UserDepartmentId);
                obj = blAccount.ReportAccountTransationPrint(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult ExportReportSpecimenSignature(int SpecimenSignatureID)
        {
            try
            {
                string DomainName = Request.Url.Scheme + @"://" + Request.Url.Host + ":" + Request.Url.Port.ToString();

                string Type = "Search";
                int UserDepartmentId = 0;
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                // string SearchClause = blAccount.ReportAccountTransationFilterClause(objSearch, UserDepartmentId);
                obj = blAccount.ReportAccountSpecimenSignaturePrint(SpecimenSignatureID, Culture, DomainName);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReportPOSPaymentTransation()
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            BusinessLogic.Module.POS.POS blPOS = new BusinessLogic.Module.POS.POS();
            if (Culture == "en-US")
            {
                ViewBag.ListShopName = blPOS.GetGeneralLedger().Select(a => new { Value = a.LedgerAccount, Text = a.Gen_Led_Tiltle }).ToList();
            }
            else
            {
                ViewBag.ListShopName = blPOS.GetGeneralLedger().Select(a => new { Value = a.LedgerAccount, Text = a.Gen_Led_Tiltle }).ToList();
            }
            return View();
        }

        public JsonResult ExportReportPOSPaymentTransation(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                if (objSearch.TypeStatement == "Today")
                {
                    objSearch.TypeStatement = RHome.AccountTransation;
                    DateTime oDateS = DateTime.Now;
                    objSearch.DateStart = oDateS.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = oDateS.ToString("yyyy/MM/dd");
                }
                if (objSearch.TypeStatement == "Custom")
                {
                    DateTime oDateE = DateTime.Now;
                    objSearch.TypeStatement = RHome.AccountTransation;
                }

                string Type = "Search";
                int UserDepartmentId = 0;
                BusinessLogic.Module.POS.POS blAccount = new BusinessLogic.Module.POS.POS();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                string SearchClause = blAccount.ReportPOSPaymentTransationFilterClause(objSearch, UserDepartmentId);
                obj = blAccount.ReportPOSPaymentTransationPrint(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReportStudentInfo()
        {
            string GenderType = "1";
            BusinessObject.Module.ReportFilters.SearchFilterSMS obj = new BusinessObject.Module.ReportFilters.SearchFilterSMS();
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
            ViewBag.ListStudentName = blStdInfo.GetAllStudent(GenderType).Where(x => x.Name != null && x.Name != "").Select(a => new { Value = a.Name, Text = a.Name }).ToList();
            ViewBag.ListStdCity = blStdInfo.GetAllCities().Select(a => new { Value = a.CityID, Text = a.CityName_Ur });
            ViewBag.ListStudentProvince = blStdInfo.GetAllProvinces().Select(a => new { Value = a.ProvinceID, Text = a.ProvinceName_Ur });
            ViewBag.ListStudentClass = blStdInfo.GetAllStudent(GenderType).Where(x => x.Class != null && x.Class != "").Select(a => new { Value = a.Class, Text = a.Class }).Distinct().ToList();
            //ViewBag.ListStudentPhoneNo = blStdInfo.GetAllStudent(GenderType).Where(x => x.EmergencyPhone != null && x.EmergencyPhone != "").Select(a => new { Value = a.EmergencyPhone, Text = a.EmergencyPhone });

            return View(obj);
        }

        public JsonResult ExportReportStudentInfo(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                string Type = "Search";
                int UserDepartmentId = 0;
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentinfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                string SearchClause = blStudentinfo.ReportStudentInfoFilterClause(objSearch, UserDepartmentId);
                obj = blStudentinfo.ReportStudentInfoPrint(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReportFeeStatement()
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            string GenderType = "";
            if (CurrentUser.UserLoginID == "ashraf" || CurrentUser.UserLoginID == "ummulkitab" || CurrentUser.UserLoginID == "FAdmUser1")
            {
                GenderType = "2";
            }
            else
            {
                GenderType = "1";
            }
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
            return View();
        }

        public JsonResult ExportReportFeeStatement(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                string Type = "Search";
                if (objSearch.TypeStatement == "Monthly")
                {
                    objSearch.TypeStatement = RHome.Monthly + " " + RHome.Statement;
                    DateTime oDate = Convert.ToDateTime(objSearch.Monthly);
                    var startDate = new DateTime(oDate.Year, oDate.Month, 1);
                    var endDate = startDate.AddMonths(1).AddDays(-1);
                    objSearch.DateStart = startDate.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = endDate.ToString("yyyy/MM/dd");
                }
                else if (objSearch.TypeStatement == "Quarterly")
                {
                    objSearch.TypeStatement = RHome.Quarterly + " " + RHome.Statement;
                    DateTime oDate = Convert.ToDateTime(objSearch.Quarterly);
                    int quarterNumber = (oDate.Month - 1) / 3 + 1;
                    DateTime firstDayOfQuarter = new DateTime(oDate.Year, (quarterNumber - 1) * 3 + 1, 1);
                    DateTime lastDayOfQuarter = firstDayOfQuarter.AddMonths(3).AddDays(-1);
                    objSearch.DateStart = firstDayOfQuarter.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = lastDayOfQuarter.ToString("yyyy/MM/dd");
                }
                else if (objSearch.TypeStatement == "Annually")
                {
                    objSearch.TypeStatement = RHome.Annually + " " + RHome.Statement;
                    var startDate = new DateTime(Convert.ToInt32(objSearch.Annually), 1, 1);
                    var endDate = startDate.AddYears(1).AddSeconds(-1);

                    objSearch.DateStart = startDate.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = endDate.ToString("yyyy/MM/dd");
                }
                else if (objSearch.TypeStatement == "Duration")
                {
                    objSearch.TypeStatement = RHome.Duration1 + " " + RHome.Statement;

                    string[] sDate = objSearch.DateStart.Split('/');
                    string sDateTime = sDate[2] + '/' + sDate[0] + '/' + sDate[1];

                    string[] eDate = objSearch.DateEnd.Split('/');
                    string eDateTime = eDate[2] + '/' + eDate[0] + '/' + eDate[1];

                    //var startDate = objSearch.DateStart;
                    //var endDate = objSearch.DateEnd;

                    objSearch.DateStart = sDateTime;
                    objSearch.DateEnd = eDateTime;
                }
               
                int UserDepartmentId = 0;
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                string SearchClause = blAccount.ReportFeeStatementFilterClause(objSearch, UserDepartmentId);
                obj = blAccount.ReportFeeStatementPrint(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReportFeeSummaryStatement()
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            string GenderType = "";
            if (CurrentUser.UserLoginID == "ashraf" || CurrentUser.UserLoginID == "ummulkitab" || CurrentUser.UserLoginID == "FAdmUser1")
            {
                GenderType = "2";
            }
            else
            {
                GenderType = "1";
            }
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
            ViewBag.ListStudentClass = blStdInfo.GetAllStudent(GenderType).Where(x => x.Class != null && x.Class != string.Empty).Select(a => new { Value = a.Class, Text = a.Class }).Distinct();
            return View();
        }

        public JsonResult ExportReportFeeSummaryStatement(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                string Type = "Search";
                string StartDateMonth = objSearch.DateStart;
                string EndDateMonth = objSearch.DateEnd;


                DateTime oDateStart = Convert.ToDateTime(objSearch.DateStart);
                var startDate1 = new DateTime(oDateStart.Year, oDateStart.Month, 1);
               
                DateTime oDateEnd = Convert.ToDateTime(objSearch.DateEnd);
                if (objSearch.DateStart == objSearch.DateEnd)
                {                 
                    var EndDate123 = startDate1.AddMonths(1).AddDays(-1);
                    objSearch.DateEnd = EndDate123.ToString("yyyy/MM/dd");
                }
                else
                {
                    var EndDate1 = new DateTime(oDateEnd.Year, oDateEnd.Month, 1);
                    var EndDate123  = EndDate1.AddDays(-1).AddMonths(1);
                    objSearch.DateEnd = EndDate123.ToString("yyyy/MM/dd");
                }


                objSearch.DateStart = startDate1.ToString("yyyy/MM/dd");
                //objSearch.DateEnd = EndDate123.ToString("yyyy/MM/dd");
                int UserDepartmentId = 0;
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                string SearchClause = blAccount.ReportFeeSummaryStatementFilterClause(objSearch, UserDepartmentId);
                obj = blAccount.ReportFeeSumaryStatementPrint(Type, SearchClause, Culture, objSearch, StartDateMonth, EndDateMonth);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReportIndividualEmployeeAttendance()
        {
            BusinessLogic.Module.AttendanceRecord.AttendanceRecord blAttendanceInfo = new BusinessLogic.Module.AttendanceRecord.AttendanceRecord();
            ViewBag.ListJamiaCode = blAttendanceInfo.GetAllAttendanceMasterRecordInfo().Select(a => new { Value = a.JamiaCode, Text = a.JamiaCode }).Distinct().ToList();
            return View();
        }

        public JsonResult ExportReportIndividualEmployeeAttendance(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                string Type = "";
                int Currentmonthdays = 0;
                string fullMonthName = "";
                if (objSearch.TypeStatement == "Monthly")
                {
                    objSearch.TypeStatement = RHome.Monthly + " " + RHome.Statement;
                    DateTime oDate = Convert.ToDateTime(objSearch.Monthly);
                    var startDate = new DateTime(oDate.Year, oDate.Month, 1);
                    var endDate = startDate.AddMonths(1).AddDays(-1);
                    objSearch.DateStart = startDate.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = endDate.ToString("yyyy/MM/dd");
                    Currentmonthdays = endDate.Day;
                    fullMonthName = new DateTime(startDate.Year, startDate.Month, 1).ToString("MMMM yyyy", CultureInfo.CreateSpecificCulture("ur"));
                }             
                else if (objSearch.TypeStatement == "Duration")
                {
                    objSearch.TypeStatement = RHome.Duration1 + " " + RHome.Statement;

                    string[] sDate = objSearch.DateStart.Split('/');
                    string sDateTime = sDate[2] + '/' + sDate[0] + '/' + sDate[1];

                    string[] eDate = objSearch.DateEnd.Split('/');
                    string eDateTime = eDate[2] + '/' + eDate[0] + '/' + eDate[1];

                    //var startDate = objSearch.DateStart;
                    //var endDate = objSearch.DateEnd;

                    objSearch.DateStart = sDateTime;
                    objSearch.DateEnd = eDateTime;
                    Currentmonthdays = Convert.ToInt32(eDate[1]);
                    fullMonthName = new DateTime(Convert.ToInt32(sDate[2]), Convert.ToInt32(sDate[0]), 1).ToString("MMMM yyyy", CultureInfo.CreateSpecificCulture("ur"));
                }
                if (objSearch.TypeAccount == "CUAccount") { Type = "CUAccount"; } else { Type = "GLAccount"; }
                int UserDepartmentId = 0;
                BusinessLogic.Module.AttendanceRecord.AttendanceRecord blAccount = new BusinessLogic.Module.AttendanceRecord.AttendanceRecord();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                //string SearchClause = blAccount.ReportIndividualEmployeeAttendanceFilterClause(objSearch, UserDepartmentId);
                obj = blAccount.ReportIndividualEmployeeAttendancePrint(objSearch.DateStart, objSearch.DateEnd,objSearch.JamiaCode, Currentmonthdays, fullMonthName, Culture);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReportNonPaymentFeeStatement()
        {
            string GenderType = "1";
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
            ViewBag.ListStudentClass = blStdInfo.GetAllStudent(GenderType).Where(x => x.Class != null && x.Class != string.Empty).Select(a => new { Value = a.Class, Text = a.Class }).Distinct();
            return View();
        }

        public JsonResult ExportReportNonPaymentFeeStatement(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                string Type = "Search";
                if (objSearch.TypeStatement == "Monthly")
                {
                    objSearch.TypeStatement = RHome.Monthly + " " + RHome.Statement;
                    DateTime oDate = Convert.ToDateTime(objSearch.Monthly);
                    var startDate = new DateTime(oDate.Year, oDate.Month, 1);
                    var endDate = startDate.AddMonths(1).AddDays(-1);
                    objSearch.DateStart = startDate.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = endDate.ToString("yyyy/MM/dd");
                }
                else if (objSearch.TypeStatement == "Quarterly")
                {
                    objSearch.TypeStatement = RHome.Quarterly + " " + RHome.Statement;
                    DateTime oDate = Convert.ToDateTime(objSearch.Quarterly);
                    int quarterNumber = (oDate.Month - 1) / 3 + 1;
                    DateTime firstDayOfQuarter = new DateTime(oDate.Year, (quarterNumber - 1) * 3 + 1, 1);
                    DateTime lastDayOfQuarter = firstDayOfQuarter.AddMonths(3).AddDays(-1);
                    objSearch.DateStart = firstDayOfQuarter.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = lastDayOfQuarter.ToString("yyyy/MM/dd");
                }
                else if (objSearch.TypeStatement == "Annually")
                {
                    objSearch.TypeStatement = RHome.Annually + " " + RHome.Statement;
                    var startDate = new DateTime(Convert.ToInt32(objSearch.Annually), 1, 1);
                    var endDate = startDate.AddYears(1).AddSeconds(-1);

                    objSearch.DateStart = startDate.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = endDate.ToString("yyyy/MM/dd");
                }
                else if (objSearch.TypeStatement == "Duration")
                {
                    objSearch.TypeStatement = RHome.Duration1 + " " + RHome.Statement;

                    string[] sDate = objSearch.DateStart.Split('/');
                    string sDateTime = sDate[2] + '/' + sDate[0] + '/' + sDate[1];

                    string[] eDate = objSearch.DateEnd.Split('/');
                    string eDateTime = eDate[2] + '/' + eDate[0] + '/' + eDate[1];

                    //var startDate = objSearch.DateStart;
                    //var endDate = objSearch.DateEnd;

                    objSearch.DateStart = sDateTime;
                    objSearch.DateEnd = eDateTime;
                }

                int UserDepartmentId = 0;
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                string SearchClause = blAccount.ReportNonPaymentFeeStatementFilterClause(objSearch, UserDepartmentId);
                obj = blAccount.ReportNonPaymentFeeStatement(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message,"false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReportFeeDefaultersStatement()
        {
            string GenderType = "1";
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
            ViewBag.ListStudentClass = blStdInfo.GetAllStudent(GenderType).Where(x => x.Class != null && x.Class != string.Empty).Select(a => new { Value = a.Class, Text = a.Class }).Distinct();
            return View();
        }

        public JsonResult ExportReportFeeDefaultersStatement(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                string Type = "Search";
                string StartDateMonth = objSearch.DateStart;
                string EndDateMonth = objSearch.DateEnd;


                DateTime oDateStart = Convert.ToDateTime(objSearch.DateStart);
                var startDate1 = new DateTime(oDateStart.Year, oDateStart.Month, 1);

                DateTime oDateEnd = Convert.ToDateTime(objSearch.DateEnd);
                int months = (oDateEnd.Year - oDateStart.Year) * 12 + oDateEnd.Month - oDateStart.Month;
                
                
                if (objSearch.DateStart == objSearch.DateEnd)
                {
                    var EndDate123 = startDate1.AddMonths(1).AddDays(-1);
                    objSearch.DateEnd = EndDate123.ToString("yyyy/MM/dd");
                }
                else
                {
                    var EndDate1 = new DateTime(oDateEnd.Year, oDateEnd.Month, 1);
                    var EndDate123 = EndDate1.AddMonths(1).AddDays(-1);
                    objSearch.DateEnd = EndDate123.ToString("yyyy/MM/dd");
                }


                objSearch.DateStart = startDate1.ToString("yyyy/MM/dd");
                //objSearch.DateEnd = EndDate123.ToString("yyyy/MM/dd");
                int UserDepartmentId = 0;
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
               
                string SearchClause = blAccount.ReportFeeDefaultersStatementFilterClause(objSearch, UserDepartmentId, CurrentUser.UserLoginID);
                obj = blAccount.ReportFeeDefaultersPrint(Type, SearchClause, Culture, objSearch, StartDateMonth, EndDateMonth , months);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReportSupplierStatement()
        {
            return View();
        }

        public JsonResult ExportReportSupplierStatement(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                string Type = "";
                if (objSearch.TypeStatement == "Monthly")
                {
                    objSearch.TypeStatement = RHome.Monthly + " " + RHome.Statement;
                    DateTime oDate = Convert.ToDateTime(objSearch.Monthly);
                    var startDate = new DateTime(oDate.Year, oDate.Month, 1);
                    var endDate = startDate.AddMonths(1).AddDays(-1);
                    objSearch.DateStart = startDate.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = endDate.ToString("yyyy/MM/dd");
                }
                else if (objSearch.TypeStatement == "Quarterly")
                {
                    objSearch.TypeStatement = RHome.Quarterly + " " + RHome.Statement;
                    DateTime oDate = Convert.ToDateTime(objSearch.Quarterly);
                    int quarterNumber = (oDate.Month - 1) / 3 + 1;
                    DateTime firstDayOfQuarter = new DateTime(oDate.Year, (quarterNumber - 1) * 3 + 1, 1);
                    DateTime lastDayOfQuarter = firstDayOfQuarter.AddMonths(3).AddDays(-1);
                    objSearch.DateStart = firstDayOfQuarter.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = lastDayOfQuarter.ToString("yyyy/MM/dd");
                }
                else if (objSearch.TypeStatement == "Annually")
                {
                    objSearch.TypeStatement = RHome.Annually + " " + RHome.Statement;
                    var startDate = new DateTime(Convert.ToInt32(objSearch.Annually), 1, 1);
                    var endDate = startDate.AddYears(1).AddSeconds(-1);

                    objSearch.DateStart = startDate.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = endDate.ToString("yyyy/MM/dd");
                }
                else if (objSearch.TypeStatement == "Duration")
                {
                    objSearch.TypeStatement = RHome.Duration1 + " " + RHome.Statement;

                    string[] sDate = objSearch.DateStart.Split('/');
                    string sDateTime = sDate[2] + '/' + sDate[0] + '/' + sDate[1];

                    string[] eDate = objSearch.DateEnd.Split('/');
                    string eDateTime = eDate[2] + '/' + eDate[0] + '/' + eDate[1];

                    //var startDate = objSearch.DateStart;
                    //var endDate = objSearch.DateEnd;

                    objSearch.DateStart = sDateTime;
                    objSearch.DateEnd = eDateTime;
                }
                if (objSearch.TypeAccount == "CUAccount") { Type = "CUAccount"; } else { Type = "GLAccount"; }
                int UserDepartmentId = 0;
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                string SearchClause = blAccount.ReportSupplierStatementFilterClause(objSearch, UserDepartmentId);
                obj = blAccount.ReportSupplierStatementPrint(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReportStudentFundDeposit()
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            return View();
        }

        public JsonResult ExportReportStudentFundDeposit(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                if (objSearch.TypeStatement == "Today")
                {
                    objSearch.TypeStatement = RHome.AccountTransation;
                    DateTime oDateS = DateTime.Now;
                    objSearch.DateStart = oDateS.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = oDateS.ToString("yyyy/MM/dd");
                }
                if (objSearch.TypeStatement == "Custom")
                {
                    DateTime oDateE = DateTime.Now;
                    objSearch.TypeStatement = RHome.AccountTransation;
                }

                string Type = "Search";
                int UserDepartmentId = 0;
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                string SearchClause = blStudentInfo.ReportStudentFundDepositFilterClause(objSearch, UserDepartmentId);
                obj = blStudentInfo.ReportStudentFundDepositPrint(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.StackTrace, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReportEmployeeWorkOnDailyBasis()
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            if (Culture == "en-US")
            {
                ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true && x.AccountTypID == 3 && x.AccountTypID == 4).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_en }).ToList();
            }
            else
            {
                ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true && (x.AccountTypID == 3 || x.AccountTypID == 4)).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_ur }).ToList();
            }
            ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
            ViewBag.ListDepartment.Insert(0, new { Value = 0, Text = "All" });
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();            
            return View();
        }

        public JsonResult ExportReportEmployeeWorkOnDailyBasis(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                string Type = "Search";
               

                int UserDepartmentId = 0;
                BusinessLogic.Module.WorkersInfo.WorkersInfo blWorkersInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                string SearchClause = blWorkersInfo.ReportEmployeeWorkOnDailyBasisFilterClause(objSearch, UserDepartmentId);
                obj = blWorkersInfo.ReportEmployeeWorkOnDailyBasisPrint(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReportStudentDailyAttendnace()
        {
            string GenderType = "1";
            var Culture = CultureInfo.CurrentCulture.ToString();
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            if (Culture == "en-US")
            {
                ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true && x.AccountTypID == 3 && x.AccountTypID == 4).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_en }).ToList();
            }
            else
            {
                ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true && (x.AccountTypID == 3 || x.AccountTypID == 4)).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_ur }).ToList();
            }
            ViewBag.ListExamLevelSubjectsLevel = blInstitutionName.GetAllInstitutionExamLevelSubject().Where(x => x.ExamLevelSubjectsLevel != null).Select(a => new { Value = a.ExamLevelSubjectsLevel, Text = a.ExamLevelSubjectsLevel });
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();            
            ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });

            return View();
        }

        public JsonResult ExportReportStudentDailyAttendnace(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                string Type = "Search";


                int UserDepartmentId = 0;
                BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                string SearchClause = blEducationInfo.ReportStudentDailyAttendnaceFilterClause(objSearch, UserDepartmentId);
                obj = blEducationInfo.ReportStudentDailyAttendnacePrint(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult RecoveryReport()
        {
            string GenderType = "1";
            var Culture = CultureInfo.CurrentCulture.ToString();
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
            ViewBag.ListStudentName = blStdInfo.GetAllStudent(GenderType).Where(x => x.Name != null && x.Name != "").Select(a => new { Value = a.Name, Text = a.Name }).ToList();
            return View();
        }

        public JsonResult GetAllStudents(string StudentCode, string StudentName, string GenderType)
        {
            try
            {
                var studentList = new List<Entity.SMS_GetAllStudent_Result>();
                BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
                studentList = blStudent.GetAllStudent(GenderType);

                if (!string.IsNullOrEmpty(StudentCode))
                {
                    studentList = studentList.Where(x => x.StdCode == StudentCode).ToList();
                }
                else if (!string.IsNullOrEmpty(StudentName))
                {
                    studentList = studentList.Where(x => x.Name == StudentName).ToList(); 
                }

                return Json(studentList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult ExportRecoveryReport(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                if (objSearch.TypeStatement == "Today")
                {
                    objSearch.TypeStatement = RHome.AccountTransation;
                    DateTime oDateS = DateTime.Now;
                    objSearch.DateStart = oDateS.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = oDateS.ToString("yyyy/MM/dd");
                }
                if (objSearch.TypeStatement == "Custom")
                {
                    DateTime oDateE = DateTime.Now;
                    objSearch.TypeStatement = RHome.AccountTransation;
                }

                string Type = "Search";
                int UserDepartmentId = 0;
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                string SearchClause = blStudentInfo.ReportRecoveryFilterClause(objSearch, UserDepartmentId);
                obj = blStudentInfo.ReportRecoveryPrint(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.StackTrace, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReportExamMonthlyAnuallyTest()
        {
            string GenderType = "1";
            var Culture = CultureInfo.CurrentCulture.ToString();
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            if (Culture == "en-US")
            {
                ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true && x.AccountTypID == 3 && x.AccountTypID == 4).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_en }).ToList();
            }
            else
            {
                ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true && (x.AccountTypID == 3 || x.AccountTypID == 4)).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_ur }).ToList();
            }
            ViewBag.ClassLevelWiseExam = blInstitutionName.GetAllClassLevelWise().Where(x => x.ClassName != null).Select(a => new { Value = a.ClassName, Text = a.ClassName });
            ViewBag.ListExamLevelSubjectsLevel = blInstitutionName.GetAllInstitutionExamLevelSubject().Where(x => x.ExamLevelSubjectsLevel != null).Select(a => new { Value = a.ExamLevelSubjectsLevel, Text = a.ExamLevelSubjectsLevel });
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });

            return View();
        }

        public JsonResult ExportReportExamMonthlyAnuallyTest(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                string Type = "";
                if (objSearch.TypeStatement == "Monthly")
                {
                    objSearch.TypeStatement = RHome.Monthly + " " + RHome.Statement;
                    DateTime oDate = Convert.ToDateTime(objSearch.Monthly);
                    var startDate = new DateTime(oDate.Year, oDate.Month, 1);
                    var endDate = startDate.AddMonths(1).AddDays(-1);
                    objSearch.DateStart = startDate.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = endDate.ToString("yyyy/MM/dd");
                }
                else if (objSearch.TypeStatement == "Quarterly")
                {
                    objSearch.TypeStatement = RHome.Quarterly + " " + RHome.Statement;
                    DateTime oDate = Convert.ToDateTime(objSearch.Quarterly);
                    int quarterNumber = (oDate.Month - 1) / 3 + 1;
                    DateTime firstDayOfQuarter = new DateTime(oDate.Year, (quarterNumber - 1) * 3 + 1, 1);
                    DateTime lastDayOfQuarter = firstDayOfQuarter.AddMonths(3).AddDays(-1);
                    objSearch.DateStart = firstDayOfQuarter.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = lastDayOfQuarter.ToString("yyyy/MM/dd");
                }
                else if (objSearch.TypeStatement == "Annually")
                {
                    objSearch.TypeStatement = RHome.Annually + " " + RHome.Statement;
                    var startDate = new DateTime(Convert.ToInt32(objSearch.Annually), 1, 1);
                    var endDate = startDate.AddYears(1).AddSeconds(-1);

                    objSearch.DateStart = startDate.ToString("yyyy/MM/dd");
                    objSearch.DateEnd = endDate.ToString("yyyy/MM/dd");
                }
                else if (objSearch.TypeStatement == "Duration")
                {
                    objSearch.TypeStatement = RHome.Duration1 + " " + RHome.Statement;

                    string[] sDate = objSearch.DateStart.Split('/');
                    string sDateTime = sDate[2] + '/' + sDate[0] + '/' + sDate[1];

                    string[] eDate = objSearch.DateEnd.Split('/');
                    string eDateTime = eDate[2] + '/' + eDate[0] + '/' + eDate[1];

                    //var startDate = objSearch.DateStart;
                    //var endDate = objSearch.DateEnd;

                    objSearch.DateStart = sDateTime;
                    objSearch.DateEnd = eDateTime;
                }
                if (objSearch.TypeAccount == "CUAccount") { Type = "CUAccount"; } else { Type = "GLAccount"; }
                int UserDepartmentId = 0;
                BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                string SearchClause = blEducationInfo.ReportExamMonthlyAnuallyTestFilterClause(objSearch, UserDepartmentId);
                obj = blEducationInfo.ReportExamMonthlyAnuallyTestPrint(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #region Search

        public JsonResult GetJamiaListbyDepart(int Id)
        {
            try
            {
                BusinessLogic.Module.Account.Account blEmployee = new BusinessLogic.Module.Account.Account();

                //var List = blEmployee.GetEmployeeListbyDepart(Id).Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName }).ToList();
                var List = blEmployee.GetJamiaListbyDepart(Id).Select(a => new { Value = a.DropVal, Text = a.DropVal }).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
    }
}
using REPPortal.Content.Texts;
using REPPortal.Helpers;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class DisciplineInfoController : BaseController
    {
        #region Student Discipline Info

        public ActionResult StudentDisciplineInfoList()
        {
            return View();
        }

        public ActionResult StudentDisciplineInfoAddEdit(int? id)
        {
            string GenderType = "1";
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            BusinessObject.Module.DisciplineInfo.DisciplineInfo Item = new BusinessObject.Module.DisciplineInfo.DisciplineInfo();
            BusinessLogic.Module.DisciplineInfo.DisciplineInfo blDisciplineInfo = new BusinessLogic.Module.DisciplineInfo.DisciplineInfo();
            BusinessLogic.Module.TeacherInfo.TeacherInfo blTeacherInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
            if (id == null)
            {
                ViewBag.Heading = RHome.AddDisciplineDepartment;
                Item.StudentDisciplineInfos = new Entity.StudentDisciplineInfo();
                ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                ViewBag.ListStaffName = blTeacherInfo.GetAllStaff().Where(x => x.StaffJamiaCode != null).Select(a => new { Value = a.StaffJamiaCode, Text = a.StaffJamiaCode+" "+ a.FirstName });
                return View(Item);
            }
            else
            {
                BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
                ViewBag.Heading = RHome.UpdateDisciplineDepartment;
                ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                ViewBag.ListStaffName = blTeacherInfo.GetAllStaff().Where(x => x.StaffJamiaCode != null).Select(a => new { Value = a.StaffJamiaCode, Text = a.StaffJamiaCode + " " + a.FirstName });
                // var Item = blProject.GetProjectbyId(id);

                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Item = blDisciplineInfo.GetStudentDisciplineDetailbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Item.StudentDisciplineInfos.StudentDisciplineID;
                return View(Item);
            }

        }

        [HttpPost]
        public JsonResult StudentDisciplineInfoSaveAddEdit(BusinessObject.Module.DisciplineInfo.DisciplineInfo DisciplineInfo_)
        {
            long id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.DisciplineInfo.DisciplineInfo blDisciplineInfo = new BusinessLogic.Module.DisciplineInfo.DisciplineInfo();

            var result = blDisciplineInfo.UpdateStudentDisciplineInfoDetail(DisciplineInfo_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.FormAddMsg;
            }
            else
            {
                Msg = RHome.FormUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllStudentDisciplineInfoDetails()
        {
            BusinessLogic.Module.DisciplineInfo.DisciplineInfo blDisciplineInfo = new BusinessLogic.Module.DisciplineInfo.DisciplineInfo();
            var check = blDisciplineInfo.GetAllStudentDisciplineInfoDetails();
            foreach (var item in check)
            {
                if (item.Violation == "Delay")
                {
                    item.Violation = RHome.Delay;
                }
                else if(item.Violation == "Absence")
                {
                    item.Violation = RHome.Absence;
                }
                else if (item.Violation == "Disorder")
                {
                    item.Violation = RHome.Disorder;
                }

            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetStudentDisciplineInfoCounts()
        {
            BusinessLogic.Module.DisciplineInfo.DisciplineInfo blEducationInfo = new BusinessLogic.Module.DisciplineInfo.DisciplineInfo();
            var Count = blEducationInfo.GetStudentDisciplineInfoCounts();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteStudentDisciplineInfoDetails(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.DisciplineInfo.DisciplineInfo blDisciplineInfo = new BusinessLogic.Module.DisciplineInfo.DisciplineInfo();
            var result = blDisciplineInfo.DeleteStudentDisciplineInfoDetail(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllStudentsByCode(string StudentCode, string GenderType)
        {
            try
            {
                //var List = new List<Entity.SMS_GetAllStudent_Result>();
                //BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
                //List = blStudent.GetAllStudent(GenderType).Where(x => x.StdCode == StudentCode).ToList();
                var List = new List<Entity.SMS_GetAllEducationStudentInfo_Result>();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
                List = blEducationInfo.GetAllEducationStudentInfo().Where(x=> x.StdCode == StudentCode).ToList();

                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }


        #endregion

        #region Report
        public ActionResult DisciplineInfoReportType()
        {
            string GenderType = "1";
            BusinessObject.Module.ReportFilters.SearchFilterSMS obj = new BusinessObject.Module.ReportFilters.SearchFilterSMS();
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });           
            return View(obj);

        }

        public ActionResult DisciplineInfoReportSummaryType()
        {
            string GenderType = "1";
            BusinessObject.Module.ReportFilters.SearchFilterSMS obj = new BusinessObject.Module.ReportFilters.SearchFilterSMS();
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            ViewBag.ListStudentClass = blStdInfo.GetAllStudent(GenderType).Where(x => x.Class != null && x.Class !=string.Empty).Select(a => new { Value = a.Class, Text = a.Class }).Distinct();
            ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
            ViewBag.ListRollNumber = blInstitutionName.GetAllInstitutionExamLevelSubject().Where(x => x.ExamLevelSubjectsLevel != null).Select(a => new { Value = a.ExamLevelSubjectsLevel, Text = a.ExamLevelSubjectsLevel });
            ViewBag.ClassLevelWise = blInstitutionName.GetAllClassLevelWise().Where(x => x.ClassName != null).Select(a => new { Value = a.ClassName, Text = a.ClassName });
            return View(obj);

        }

        public ActionResult DisciplineInfoReportWeeklyWiseType()
        {
            string GenderType = "1";
            BusinessObject.Module.ReportFilters.SearchFilterSMS obj = new BusinessObject.Module.ReportFilters.SearchFilterSMS();
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            ViewBag.ListStudentClass = blStdInfo.GetAllStudent(GenderType).Where(x => x.Class != null && x.Class != string.Empty).Select(a => new { Value = a.Class, Text = a.Class }).Distinct();
            return View(obj);

        }

        public JsonResult ExportReportDisciplineInfoDetail(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                string Type = "Search";
                string NatureOfViolence = "";
                int UserDepartmentId = 0;
                BusinessLogic.Module.DisciplineInfo.DisciplineInfo blStudentinfo = new BusinessLogic.Module.DisciplineInfo.DisciplineInfo();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                if (objSearch.TypeStatement == "1")
                {
                    NatureOfViolence = RHome.Prayers;
                }
                else if (objSearch.TypeStatement == "2")
                {
                    NatureOfViolence = RHome.Exercise;
                }
                else if (objSearch.TypeStatement == "3")
                {
                    NatureOfViolence = RHome.Assembly;
                }
                else if (objSearch.TypeStatement == "4")
                {
                    NatureOfViolence = RHome.Lessons;
                }
                else if (objSearch.TypeStatement == "5")
                {
                    NatureOfViolence = RHome.StudyAndDiscussion;
                }
                else if (objSearch.TypeStatement == "6")
                {
                    NatureOfViolence = RHome.OtherOffenses;
                }

                string SearchClause = blStudentinfo.ReportStudentDisciplineInfoDetailFilterClause(objSearch, UserDepartmentId, NatureOfViolence);
                obj = blStudentinfo.ReportStudentDisciplineInfoDetailPrint(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult ExportReportDisciplineInfoSummaryDetail(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                string Type = "Search";
                int UserDepartmentId = 0;
                BusinessLogic.Module.DisciplineInfo.DisciplineInfo blStudentinfo = new BusinessLogic.Module.DisciplineInfo.DisciplineInfo();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                string SearchClause = blStudentinfo.ReportStudentDisciplineInfoSummaryDetailFilterClause(objSearch, UserDepartmentId);
                obj = blStudentinfo.ReportStudentDisciplineInfoSummaryDetailPrint(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult ExportReportDisciplineInfoWeeklyWiseDetail(BusinessObject.Module.ReportFilters.SearchFilterSMS objSearch)
        {
            try
            {
                string Type = "Search";
                int UserDepartmentId = 0;
                BusinessLogic.Module.DisciplineInfo.DisciplineInfo blStudentinfo = new BusinessLogic.Module.DisciplineInfo.DisciplineInfo();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                string SearchClause = blStudentinfo.ReportStudentDisciplineInfoSummaryDetailFilterClause(objSearch, UserDepartmentId);
                obj = blStudentinfo.ReportStudentDisciplineInfoWeeklyWiseDetailPrint(Type, SearchClause, Culture, objSearch);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

    }
}


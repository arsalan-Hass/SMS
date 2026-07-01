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
    public class EducationInfoController : BaseController
    {

        #region AddEditListSearch

        [HttpGet]
        public ActionResult EducationStudentAddEditforMale(int? id)
        {
            try
            {

                Session["ControllerName"] = "EducationInfo";
                string GenderType = "1";
                BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
                BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                BusinessObject.Module.EducationInfo.EducationInfo Item = new BusinessObject.Module.EducationInfo.EducationInfo();
                BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
                if (id == null)
                {
                    ViewBag.Heading = RHome.EmpAdd;
                    
                    ViewData["ddlProvince"] = blStdInfo.GetAllProvinces();
                    ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                    ViewBag.ListCity = blStdInfo.GetAllCities().Select(a => new { Value = a.CityID, Text = a.CityName_Ur }).ToList();
                    ViewBag.ListRollNumber = blInstitutionName.GetAllInstitutionExamLevelSubject().Where(x => x.ExamLevelSubjectsLevel != null).Select(a => new { Value = a.ExamLevelSubjectsLevel, Text = a.ExamLevelSubjectsLevel });
                    ViewBag.ClassLevelWise = blInstitutionName.GetAllClassLevelWise().Where(x => x.ClassName != null).Select(a => new { Value = a.ClassName, Text = a.ClassName });
                    return View(Item);
                }
                else
                {
                    ViewBag.Heading = RHome.Empupdate;
                    ViewBag.ClassLevelWise = blInstitutionName.GetAllClassLevelWise().Where(x => x.ClassName != null).Select(a => new { Value = a.ClassName, Text = a.ClassName });
                    ViewBag.ListRollNumber = blInstitutionName.GetAllInstitutionExamLevelSubject().Where(x => x.ExamLevelSubjectsLevel != null).Select(a => new { Value = a.ExamLevelSubjectsLevel, Text = a.ExamLevelSubjectsLevel });
                    ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                    ViewData["ddlProvince"] = blStdInfo.GetAllProvinces();
                    ViewBag.ListCity = blStdInfo.GetAllCities().Select(a => new { Value = a.CityID, Text = a.CityName_Ur }).ToList();
                    Item = blEducationInfo.GetEducationStudentbyId(id);
                    Item.EducationStuentInfos.EducationStdID = Item.EducationStuentInfos.EducationStdID;
                    //if (!string.IsNullOrEmpty(Item.EducationStuentInfos.StdProfilePictureURL))
                    //{
                    //    string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + Item.Student.StdProfilePictureURL.Replace("/Files/", "");
                    //    if (System.IO.File.Exists(path))
                    //    {
                    //        byte[] imageByteData = System.IO.File.ReadAllBytes(path);
                    //        string imageBase64Data = Convert.ToBase64String(imageByteData);
                    //        string imageDataURL = string.Format("data:image/jpeg;base64,{0}", imageBase64Data);
                    //        ViewBag.ImageData = imageDataURL;
                    //    }
                    //    else
                    //    {
                    //        ViewBag.ImageData = "";
                    //    }

                    //    Item.PictureSrc = "";
                    //}
                    ViewBag.Page = "Edit";
                    Session["DocumentUploadID"] = id;
                    ViewBag.DocumentModel = new Entity.SMSDocument();
                    return View(Item);
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult EducationStudentInfoSaveAddEdit(BusinessObject.Module.EducationInfo.EducationInfo EducationInfo_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();

            var result = blEducationInfo.UpdateEducationStudentInfoDetail(EducationInfo_, CurrentUser.UserID, out id);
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
        public JsonResult GetEducationStuentInfoCounts()
        {
            BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
            var Count = blEducationInfo.GetEducationStuentInfoCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [AjaxAuthorize]
        public ActionResult EducationStudentListMale()
        {
            try
            {
                return View();
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllEducationStudentInfos(string GenderType)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllEducationStudentInfo_Result>();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();                
                List = blEducationInfo.GetAllEducationStudentInfo().ToList();
                foreach (var CStstus in List)
                {
                  
                    if (CStstus.StdCurrentStatus.ToString() == "StudyingUniversity")
                    {
                        CStstus.StdCurrentStatus = RHome.StudyingUniversity;
                    }
                    else if (CStstus.StdCurrentStatus.ToString() == "LeftUniversity")
                    {
                        CStstus.StdCurrentStatus = RHome.LeftUniversity;
                    }
                    else if (CStstus.StdCurrentStatus.ToString() == "LeaveIllness")
                    {
                        CStstus.StdCurrentStatus = RHome.LeaveIllness;
                    }
                    else if (CStstus.StdCurrentStatus.ToString() == "AbandonEducation")
                    {
                        CStstus.StdCurrentStatus = RHome.Abandon;
                    }
                    else 
                    {
                        CStstus.StdCurrentStatus = RHome.Exclusion;
                    }
                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteEducationStudentInfo(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
                var result = blEducationInfo.DeleteEducationStuentInfoDetail(Id , CurrentUser.UserID);

                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetFetchByNic(string Nic)
        {
            try
            {
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                var result = blStudentInfo.GetFetchByNic(Nic);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetCityByProvince(int Id)
        {
            try
            {
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                var ListCity = blStudentInfo.GetAllCities().Where(x => x.ProvinceID == Id).Select(a => new { Value = a.CityID, Text = a.CityName_Ur });

                return Json(ListCity, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion AddEditListSearch

        #region Leave Record Details

        public ActionResult StudentLeaveRecordList()
        {
            return View();
        }

        public ActionResult StudentLeaveRecordAddEdit(int? id)
        {
            string GenderType = "1";
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            BusinessObject.Module.EducationInfo.EducationInfo Item = new BusinessObject.Module.EducationInfo.EducationInfo();
            BusinessLogic.Module.EducationInfo.EducationInfo blAEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
            if (id == null)
            {
                ViewBag.Heading = RHome.AddStudentVacation;
                Item.StudentVacationInfos = new Entity.StudentVacationInfo();
                ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                return View(Item);
            }
            else
            {
                BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
                ViewBag.Heading = RHome.UpdateStudentVacation;
                ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                // var Item = blProject.GetProjectbyId(id);

                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Item = blAEducationInfo.GetStudentVacationDetailbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = Item.StudentVacationInfos.StudentVacationID;
                return View(Item);
            }

        }

        [HttpPost]
        public JsonResult StudentVacationInfoDetailSaveAddEdit(BusinessObject.Module.EducationInfo.EducationInfo EducationInfo_)
        {
            long id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();

            var result = blEducationInfo.UpdateStudentVacationInfoDetail(EducationInfo_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.LeaveRecordAddMsg;
            }
            else
            {
                Msg = RHome.LeaveRecordUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllStudentVacationInfoDetails()
        {
            BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
            var check = blEducationInfo.GetAllStudentVacationInfoDetail();           
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetStudentVacationInfoCounts()
        {
            BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
            var Count = blEducationInfo.GetStudentVacationInfoCounts();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteStudentVacationInfoDetails(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
            var result = blEducationInfo.DeleteStudentVacationInfoDetail(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllStudentsByCode(string StudentCode, string GenderType)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllStudent_Result>();
                BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
                List = blStudent.GetAllStudent(GenderType).Where(x => x.StdCode == StudentCode).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult StudentVacationInfoPrint(string FeeCode)
        {
            try
            {
                BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                obj = blEducationInfo.StudentVacationInfoPrints(FeeCode, Culture);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region Student Daily Attendnace

        public ActionResult StudentDailyAttendnaceList()
        {
            return View();
        }

        public ActionResult StudentDailyAttendnaceAddEdit(int? id)
        {
            BusinessLogic.Module.RegistrationInfo.RegistrationInfo blRegistrationInfo = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
            BusinessObject.Module.EducationInfo.EducationInfo objStdDailyAttend = new BusinessObject.Module.EducationInfo.EducationInfo();
            if (id == null)
            {
                BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
                BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
                BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
                ViewBag.ListRegistrationNo = blRegistrationInfo.GetAllRegistrationInfo().Where(x => x.RegistrationCode != null).Select(a => new { Value = a.RegistrationCode, Text = a.RegistrationCode });
                ViewBag.Heading = RHome.AddStudentAttendanceRecords;
                ViewBag.ListRollNumber = blAdmissionInfo.GetAllAdmissionInfo().Where(x => x.RollNumber != null).Select(a => new { Value = a.RollNumber, Text = a.RollNumber });
                ViewBag.ListInstitutionName = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null).Select(a => new { Value = a.InstitutionId, Text = a.InstitutionName }).Distinct();
                ViewBag.ListInstitutionNameCenter = blAdmissionInfo.GetAllAdmissionInfo().Where(x => x.OfficeUseExaminationCenter != null).Select(a => new { Value = a.OfficeUseExaminationCenter, Text = a.OfficeUseExaminationCenter }).Distinct();
                ViewBag.ListExamLevelSubjectsLevel = blInstitutionName.GetAllInstitutionExamLevelSubject().Where(x => x.ExamLevelSubjectsLevel != null).Select(a => new { Value = a.ExamLevelSubjectsLevel, Text = a.ExamLevelSubjectsLevel });
                ViewBag.Subject = blInstitutionName.GetSubjectListbyExamLevel(string.Empty).Select(a => new { Value = a.ColumnValue, Text = a.ColumnValue });
                ViewBag.ClassLevelWiseAttendance = blInstitutionName.GetAllClassLevelWise().Where(x => x.ClassName != null).Select(a => new { Value = a.ClassName, Text = a.ClassName });
                ViewBag.Page = "Add";
                Session["StdDailyAttend"] = ViewBag.Page;
                objStdDailyAttend.StudentDailyAttendanceMasters = new Entity.StudentDailyAttendanceMaster();
                objStdDailyAttend.StudentDailyAttendanceDetails = new Entity.StudentDailyAttendanceDetail();
                return View(objStdDailyAttend);
            }
            else
            {
                BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
                ViewBag.Heading = RHome.UpdateExamObtainedMark;
                ViewBag.ListRegistrationNo = blRegistrationInfo.GetAllRegistrationInfo().Where(x => x.RegistrationCode != null).Select(a => new { Value = a.RegistrationCode, Text = a.RegistrationCode });
                ViewBag.Page = "Edit";
                ViewBag.ClassLevelWiseAttendance = blInstitutionName.GetAllClassLevelWise().Where(x => x.ClassName != null).Select(a => new { Value = a.ClassName, Text = a.ClassName });
                ViewBag.DocumentModel = new Entity.Document();
                Entity.InstitutionExamGetMarkSubject obj = blInstitutionName.GetInstitutionExamGetMarkSubjectbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.ExamGetMarkSubjectsID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult StudentDailyAttendanceSaveAddEdit(BusinessObject.Module.EducationInfo.EducationInfo _objStdDailyAttend, string List)
        {
            int id;
            var Msg = "";
            string Mode = "";
            string SystemCode = Session["StdDailyAttend"].ToString();
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
            var result = blEducationInfo.UpdateStudentDailyAttendance(_objStdDailyAttend, List, CurrentUser.UserID, Mode, SystemCode);
            if (result > 0 && Mode == "Add") // 1 for Add Item; 2 for update item
            {
                Msg = RHome.FormAddMsg;
            }
            else
            {
                Msg = RHome.FormUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetStudentDailyAttendanceCounts()
        {
            BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
            var Count = blEducationInfo.GetStudentDailyAttendanceCounts();
            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllStudentDailyAttendanceMasters()
        {
            BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
            var check = blEducationInfo.GetAllStudentDailyAttendanceMaster();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;

            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteInstitutionExamGetMarkSubjects(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            var result = blInstitutionName.DeleteInstitutionExamGetMarkSubject(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllInfosByRegistrationNo(string RegistrationCode)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllRegistrationInfo_Result>();
                BusinessLogic.Module.RegistrationInfo.RegistrationInfo blRegistrationInfo = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                List = blRegistrationInfo.GetAllRegistrationInfo().Where(x => x.RegistrationCode == RegistrationCode).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllInfosByExamLevel(string ExamLevel)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllInstitutionExamLevelSubject_Result>();
                BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
                List = blInstitutionName.GetAllInstitutionExamLevelSubject().Where(x => x.ExamLevelSubjectsLevel == ExamLevel).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllAdmissionInfoes(string InstitutionNameCenter, string ExamLevelSubjectsLevel, string Subject, string StartRollNumber, string EndRollNumber ,string AttendanceDate ,string EducationSystem ,string CurrentSection)
        {

            try
            {
                Int32 count = 1;
                string Mode = "";
                string SystemCode = "";
                var List = new List<Entity.SMS_GetAllEducationStudentInfo_Result>();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
                List = blEducationInfo.GetAllEducationStudentInfo().Where(x => x.StdLevelWiseCurrentClass == ExamLevelSubjectsLevel && x.StdLevelWiseCurrentSection == CurrentSection && x.StdLevelWiseCurrentClassType == EducationSystem && x.StdCurrentStatus == "StudyingUniversity").ToList();
                foreach (var CStstus in List)
                {
                    CStstus.SNo = count;
                    count++;
                    if (CStstus.StdCurrentStatus.ToString() == "StudyingUniversity")
                    {
                        CStstus.StdCurrentStatus = RHome.StudyingUniversity;
                    }
                    else if (CStstus.StdCurrentStatus.ToString() == "LeftUniversity")
                    {
                        CStstus.StdCurrentStatus = RHome.LeftUniversity;
                    }
                    else if (CStstus.StdCurrentStatus.ToString() == "LeaveIllness")
                    {
                        CStstus.StdCurrentStatus = RHome.LeaveIllness;
                    }
                    else if (CStstus.StdCurrentStatus.ToString() == "AbandonEducation")
                    {
                        CStstus.StdCurrentStatus = RHome.Abandon;
                    }
                    else
                    {
                        CStstus.StdCurrentStatus = RHome.Exclusion;
                    }
                    CStstus.CreatedAt = Convert.ToDateTime(AttendanceDate);

                }
                //Session["ExamGetMarkSubjectWiseCode"] = SystemCode;
                //Session["ExamGetMarkSubjectWise"] = Mode;
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
            //Int32 count = 1;
            //string Type = "Search";
            //string Mode = "";
            //string SystemCode = "";
            //if(StartRollNumber == null)
            //{ StartRollNumber = ""; }
            //if (EndRollNumber == null)
            //{ EndRollNumber = ""; }
            //var List = new List<Entity.SMS_GetAllAdmissionInfoSearch_Result>();
            //BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
            //string SearchClause = blAdmissionInfo.AdmissionInfoFilterClause(InstitutionNameCenter, ExamLevelSubjectsLevel, Subject, StartRollNumber, EndRollNumber);
            //List = blAdmissionInfo.GetAllAdmissionInfoSearch(Type, SearchClause, InstitutionNameCenter, ExamLevelSubjectsLevel, Subject, StartRollNumber, EndRollNumber, out Mode, out SystemCode);
            //foreach (var item in List)
            //{
            //    item.SNo = count;
            //    count++;

            //}
            //Session["ExamGetMarkSubjectWiseCode"] = SystemCode;
            //Session["ExamGetMarkSubjectWise"] = Mode;
            //return Json(List, JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetSubjectByExamLevel(string ExamLevelSubject)
        {
            try
            {
                BusinessLogic.Module.Settings.InstitutionName blinstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
                var List = blinstitutionName.GetSubjectListbyExamLevel(ExamLevelSubject).Select(a => new { Value = a.ColumnValue, Text = a.ColumnValue }).ToList();

                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetAllStudentDailyAttendanceByMasterIds(int Id)
        {

            BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
            var check = blEducationInfo.GetAllStudentDailyAttendanceByMasterId(Id);
            Session["IssuanceMaster"] = null;
            foreach (var CAttendStstus in check)
            {
               
                if (CAttendStstus.StudentDailyAttendanceStatus.ToString() == "Present")
                {
                    CAttendStstus.StudentDailyAttendanceStatus = RHome.Present;
                }
                else if (CAttendStstus.StudentDailyAttendanceStatus.ToString() == "Illness")
                {
                    CAttendStstus.StudentDailyAttendanceStatus = RHome.Illness;
                }
                else if (CAttendStstus.StudentDailyAttendanceStatus.ToString() == "HasTakenLeave")
                {
                    CAttendStstus.StudentDailyAttendanceStatus = RHome.HasTakenLeave;
                }
                else
                {
                    CAttendStstus.StudentDailyAttendanceStatus = RHome.Absence;
                }
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdatePriceItemWiseOrder(int Id, string UpdateObtainedMark, string UpdateVerbalNumber)
        {
            var Msg = "";
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            var Item = blInstitutionName.UpdateObtainedVerbalNo(Id, UpdateObtainedMark, UpdateVerbalNumber);
            if (Item == true)
                Msg = RHome.POQuantityMSg;
            else
                Msg = RHome.POItemUpdateMsg;
            return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Exam Get Marks Monthly Wise

        public ActionResult ExamGetMarkMonthlyWiseList()
        {
            return View();
        }

        public ActionResult ExamGetMarkMonthlyWiseAddEdit(int? id)
        {
            BusinessLogic.Module.RegistrationInfo.RegistrationInfo blRegistrationInfo = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
            BusinessObject.Module.EducationInfo.EducationInfo objStdDailyAttend = new BusinessObject.Module.EducationInfo.EducationInfo();
            if (id == null)
            {
                BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
                BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
                BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
                ViewBag.ListRegistrationNo = blRegistrationInfo.GetAllRegistrationInfo().Where(x => x.RegistrationCode != null).Select(a => new { Value = a.RegistrationCode, Text = a.RegistrationCode });
                ViewBag.Heading = RHome.AddExamObtainedMarkMonthlyWise;
                ViewBag.ListRollNumber = blAdmissionInfo.GetAllAdmissionInfo().Where(x => x.RollNumber != null).Select(a => new { Value = a.RollNumber, Text = a.RollNumber });
                ViewBag.ListInstitutionName = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null).Select(a => new { Value = a.InstitutionId, Text = a.InstitutionName }).Distinct();
                ViewBag.ListInstitutionNameCenter = blAdmissionInfo.GetAllAdmissionInfo().Where(x => x.OfficeUseExaminationCenter != null).Select(a => new { Value = a.OfficeUseExaminationCenter, Text = a.OfficeUseExaminationCenter }).Distinct();
                ViewBag.ListExamLevelSubjectsLevel = blInstitutionName.GetAllInstitutionExamLevelSubject().Where(x => x.ExamLevelSubjectsLevel != null).Select(a => new { Value = a.ExamLevelSubjectsLevel, Text = a.ExamLevelSubjectsLevel });
                ViewBag.Subject = blInstitutionName.GetSubjectListbyExamLevel(string.Empty).Select(a => new { Value = a.ColumnValue, Text = a.ColumnValue });
                ViewBag.ClassLevelWiseExam = blInstitutionName.GetAllClassLevelWise().Where(x => x.ClassName != null).Select(a => new { Value = a.ClassName, Text = a.ClassName });
                ViewBag.Page = "Add";
                Session["StdDailyAttend"] = ViewBag.Page;
                objStdDailyAttend.StudentObtainedMarksMonthlyWiseMasters = new Entity.StudentObtainedMarksMonthlyWiseMaster();
                objStdDailyAttend.StudentObtainedMarksMonthlyWiseDetails = new Entity.StudentObtainedMarksMonthlyWiseDetail();
                return View(objStdDailyAttend);
            }
            else
            {
                BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
                ViewBag.Heading = RHome.UpdateExamObtainedMark;
                ViewBag.ClassLevelWiseExam = blInstitutionName.GetAllClassLevelWise().Where(x => x.ClassName != null).Select(a => new { Value = a.ClassName, Text = a.ClassName });
                ViewBag.ListRegistrationNo = blRegistrationInfo.GetAllRegistrationInfo().Where(x => x.RegistrationCode != null).Select(a => new { Value = a.RegistrationCode, Text = a.RegistrationCode });
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.InstitutionExamGetMarkSubject obj = blInstitutionName.GetInstitutionExamGetMarkSubjectbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.ExamGetMarkSubjectsID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult ExamGetMarkMonthlyWiseSaveAddEdit(BusinessObject.Module.EducationInfo.EducationInfo _objStdDailyAttend, string List)
        {
            int id;
            var Msg = "";
            string Mode = "Add";
            string SystemCode ="";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
            var result = blEducationInfo.UpdateStudentObtainedMarksMonthlyWise(_objStdDailyAttend, List, CurrentUser.UserID, Mode, SystemCode);
            if (result > 0 && Mode == "Add") // 1 for Add Item; 2 for update item
            {
                Msg = RHome.FormAddMsg;
            }
            else
            {
                Msg = RHome.FormUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetStudentObtainedMarksMonthlyWiseCounts()
        {
            BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
            var Count = blEducationInfo.GetStudentObtainedMarksMonthlyWiseCounts();
            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllStudentObtainedMarksMonthlyWiseMasters()
        {
            BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
            var check = blEducationInfo.GetAllStudentObtainedMarksMonthlyWiseMaster();
            foreach (var item in check)
            {
                if(item.StudentObtainedMarksMonthlyWiseType == "Monthly")
                {
                    item.StudentObtainedMarksMonthlyWiseType = RHome.Monthly;
                }
                else
                {
                    item.StudentObtainedMarksMonthlyWiseType = RHome.HalfYearly;
                }
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        //[HttpPost]
        //public JsonResult DeleteInstitutionExamGetMarkSubjects(int Id)
        //{

        //    var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
        //    BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
        //    var result = blInstitutionName.DeleteInstitutionExamGetMarkSubject(Id);

        //    return Json(new { result }, JsonRequestBehavior.AllowGet);
        //}

        //public JsonResult GetAllInfosByRegistrationNo(string RegistrationCode)
        //{
        //    try
        //    {
        //        var List = new List<Entity.SMS_GetAllRegistrationInfo_Result>();
        //        BusinessLogic.Module.RegistrationInfo.RegistrationInfo blRegistrationInfo = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
        //        List = blRegistrationInfo.GetAllRegistrationInfo().Where(x => x.RegistrationCode == RegistrationCode).ToList();
        //        return Json(List, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        //}

        //public JsonResult GetAllInfosByExamLevel(string ExamLevel)
        //{
        //    try
        //    {
        //        var List = new List<Entity.SMS_GetAllInstitutionExamLevelSubject_Result>();
        //        BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
        //        List = blInstitutionName.GetAllInstitutionExamLevelSubject().Where(x => x.ExamLevelSubjectsLevel == ExamLevel).ToList();
        //        return Json(List, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        //}

        //public JsonResult GetSubjectByExamLevel(string ExamLevelSubject)
        //{
        //    try
        //    {
        //        BusinessLogic.Module.Settings.InstitutionName blinstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
        //        var List = blinstitutionName.GetSubjectListbyExamLevel(ExamLevelSubject).Select(a => new { Value = a.ColumnValue, Text = a.ColumnValue }).ToList();

        //        return Json(List, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("false", JsonRequestBehavior.AllowGet);
        //    }
        //}

        [HttpGet]
        public JsonResult GetAllStudentObtainedMarksMonthlyWiseByMasterIds(int Id)
        {

            BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
            var check = blEducationInfo.GetAllStudentObtainedMarksMonthlyWiseByMasterId(Id);
            Session["IssuanceMaster"] = null;            
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllStudentNameExamGetMarksInfo(string ExamLevelSubjectsLevel, string ClassType ,string CurrentSectionExam)
        {

            try
            {
                Int32 count = 1;
                string Mode = "";
                string SystemCode = "";
                var List = new List<Entity.SMS_GetAllEducationStudentInfo_Result>();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.EducationInfo.EducationInfo blEducationInfo = new BusinessLogic.Module.EducationInfo.EducationInfo();
                List = blEducationInfo.GetAllEducationStudentInfo().Where(x => x.StdLevelWiseCurrentClass == ExamLevelSubjectsLevel 
                && x.StdLevelWiseCurrentClassType == ClassType && x.StdLevelWiseCurrentSection == CurrentSectionExam && x.StdCurrentStatus == "StudyingUniversity").ToList();
                foreach (var CStstus in List)
                {
                    CStstus.SNo = count;
                    count++;
                    if (CStstus.StdCurrentStatus.ToString() == "StudyingUniversity")
                    {
                        CStstus.StdCurrentStatus = RHome.StudyingUniversity;
                    }
                    else if (CStstus.StdCurrentStatus.ToString() == "LeftUniversity")
                    {
                        CStstus.StdCurrentStatus = RHome.LeftUniversity;
                    }
                    else if (CStstus.StdCurrentStatus.ToString() == "LeaveIllness")
                    {
                        CStstus.StdCurrentStatus = RHome.LeaveIllness;
                    }
                    else if (CStstus.StdCurrentStatus.ToString() == "AbandonEducation")
                    {
                        CStstus.StdCurrentStatus = RHome.Abandon;
                    }
                    else
                    {
                        CStstus.StdCurrentStatus = RHome.Exclusion;
                    }
                    //CStstus.CreatedAt = Convert.ToDateTime(AttendanceDate);

                }
                //Session["ExamGetMarkSubjectWiseCode"] = SystemCode;
                //Session["ExamGetMarkSubjectWise"] = Mode;
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
            
        }



        //public JsonResult UpdatePriceItemWiseOrder(int Id, string UpdateObtainedMark, string UpdateVerbalNumber)
        //{
        //    var Msg = "";
        //    BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
        //    var Item = blInstitutionName.UpdateObtainedVerbalNo(Id, UpdateObtainedMark, UpdateVerbalNumber);
        //    if (Item == true)
        //        Msg = RHome.POQuantityMSg;
        //    else
        //        Msg = RHome.POItemUpdateMsg;
        //    return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        //}

        #endregion

        #region Import

        public JsonResult SaveAttendanceInfoImportDocument(HttpPostedFileBase PathAttendanceInfo)
        {
            var Msg2 = "";
            try
            {
                BusinessLogic.Module.AttendanceRecord.AttendanceRecord blObject = new BusinessLogic.Module.AttendanceRecord.AttendanceRecord();
                Entity.InventoryManagementEntities context = new Entity.InventoryManagementEntities();
                var Culture = CultureInfo.CurrentCulture.ToString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Msg = "";
               

                DataSet ds = new DataSet();
                if (PathAttendanceInfo.ContentLength > 0)
                {
                    var Dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                    string fileExtension = System.IO.Path.GetExtension(PathAttendanceInfo.FileName);
                    if (fileExtension == ".xls" || fileExtension == ".xlsx")
                    {
                        string filename = DateTime.Now.ToString("ddMMyyyHmmss") + PathAttendanceInfo.FileName;
                        string fileLocation = Dir + filename;
                        if (System.IO.File.Exists(fileLocation))
                        {
                            System.IO.File.Delete(fileLocation);
                        }
                        PathAttendanceInfo.SaveAs(fileLocation);
                        string excelConnectionString = string.Empty;
                        excelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
                        fileLocation + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                        //connection String for xls file format.
                        if (fileExtension == ".xls")
                        {
                            excelConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" +
                            fileLocation + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                        }
                        //connection String for xlsx file format.
                        else if (fileExtension == ".xlsx")
                        {
                            excelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
                            fileLocation + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                        }
                        OleDbConnection excelConnection = new OleDbConnection(excelConnectionString);
                        excelConnection.Open();
                        DataTable dt = new DataTable();
                        dt = excelConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                        if (dt == null)
                        {
                            return null;
                        }
                        String[] excelSheets = new String[dt.Rows.Count];
                        int t = 0;
                        //excel data saves in temp file here.
                        foreach (DataRow row in dt.Rows)
                        {
                            excelSheets[t] = row["TABLE_NAME"].ToString();
                            t++;
                        }
                        OleDbConnection excelConnection1 = new OleDbConnection(excelConnectionString);

                        string query = string.Format("Select * from [{0}]", excelSheets[0]);

                        using (OleDbDataAdapter dataAdapter = new OleDbDataAdapter(query, excelConnection1))
                        {
                            dataAdapter.Fill(ds);
                        }
                        string result = blObject.ImportAttendanceInfoDataSet(ds, CurrentUser.UserID, Culture);
                        Msg2 = result.ToString() + " Records Import Successfully";
                    }
                }

                return Json(new { resultID = 1, Msg = Msg2 }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Msg2 = "Date Must be Check In Current Documents";
                //Msg2 = ex.Message.ToString();
                return Json(new { resultID = 2, Msg = Msg2 }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion Import     

    }
}


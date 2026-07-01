using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class InstitutionNameController : BaseController
    {
        #region Institution Name Details
        public ActionResult InstitutionNameList()
        {
            return View();
        }

        public ActionResult AddEdit(int? id)
        {
            try
            {
                Session["ControllerName"] = "StudentInfo";
                if (id == null)
                {
                    ViewBag.Heading = RHome.EmpAdd;
                    BusinessObject.Module.StudentInfo.StudentInfo Item = new BusinessObject.Module.StudentInfo.StudentInfo();
                    BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                    ViewData["ddlProvince"] = blStudentInfo.GetAllProvinces();
                    ViewBag.ListCity = blStudentInfo.GetAllCities().Select(a => new { Value = a.CityID, Text = a.CityName_Ur }).ToList();
                    ViewBag.DocumentModel = new Entity.SMSDocument();
                    Session["DocumentUploadID"] = 0;
                    TempData["StuID"] = 0;
                    return View(Item);
                }
                else
                {
                    ViewBag.Heading = RHome.Empupdate;
                    BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                    BusinessObject.Module.StudentInfo.StudentInfo Item = new BusinessObject.Module.StudentInfo.StudentInfo();
                    ViewData["ddlProvince"] = blStudentInfo.GetAllProvinces();
                    ViewBag.ListCity = blStudentInfo.GetAllCities().Select(a => new { Value = a.CityID, Text = a.CityName_Ur }).ToList();
                    Item = blStudentInfo.GetStudentbyId(id);
                    Item.StdInfoID = Item.Student.StdID;
                    if (!string.IsNullOrEmpty(Item.Student.StdProfilePictureURL))
                    {
                        string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + Item.Student.StdProfilePictureURL.Replace("/Files/", "");
                        if (System.IO.File.Exists(path))
                        {
                            byte[] imageByteData = System.IO.File.ReadAllBytes(path);
                            string imageBase64Data = Convert.ToBase64String(imageByteData);
                            string imageDataURL = string.Format("data:image/jpeg;base64,{0}", imageBase64Data);
                            ViewBag.ImageData = imageDataURL;
                        }
                        else
                        {
                            ViewBag.ImageData = "";
                        }

                        Item.PictureSrc = "";
                    }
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
        public JsonResult SaveAddEdit(Entity.InstitutionDetail objInstitutionDetail)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.InstitutionName blProject = new BusinessLogic.Module.Settings.InstitutionName();

            var result = blProject.UpdateInstitutionDetail(objInstitutionDetail, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.InstitutionNameAddMsg;
            }
            else
            {
                Msg = RHome.InstitutionNameUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetInstitutionNameCount()
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            var Count = blInstitutionName.GetInstitutionNameCounts();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllInstitutionDetails()
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();

            var check = blInstitutionName.GetAllInstitutionDetail();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult InstitutionNameDeletes(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();

            var result = blInstitutionName.DeleteInstitutionDetail(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Institution Fee Details

        public ActionResult InstitutionFeeList()
        {
            return View();
        }

        public ActionResult InstitutionFeeAddEdit(int? id)
        {
            if (id == null)
            {
                ViewBag.Heading = RHome.AddRegistrationFeeList;
                Entity.InstitutionFeeStructure obj = new Entity.InstitutionFeeStructure();
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
                ViewBag.Heading = RHome.UpdateRegistrationFeeList;

                // var Item = blProject.GetProjectbyId(id);

                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.InstitutionFeeStructure obj = blInstitutionName.GetInstitutionFeeStructurebyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.InstitutionFeeStructureID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult InstitutionFeeSaveAddEdit(Entity.InstitutionFeeStructure InstitutionFeeStructure)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.InstitutionName blProject = new BusinessLogic.Module.Settings.InstitutionName();

            var result = blProject.UpdateInstitutionFeeStructure(InstitutionFeeStructure, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.InstitutionFeeAddMsg;
            }
            else
            {
                Msg = RHome.InstitutionFeeupdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetInstitutionFeeCount()
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            var Count = blInstitutionName.GetInstitutionFeeCounts();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllInstitutionFeeStructure()
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();

            var check = blInstitutionName.GetAllInstitutionFeeStructure();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
                if(item.InstitutionFeeStructureType == "Specified")
                {
                    item.InstitutionFeeStructureType = RHome.Specified;
                }
                 else if (item.InstitutionFeeStructureType == "Twice")
                {
                    item.InstitutionFeeStructureType = RHome.Twice;
                }
                else
                {
                    item.InstitutionFeeStructureType = RHome.ThreeTimes;
                }
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteInstitutionFeeStructures(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();

            var result = blInstitutionName.DeleteInstitutionFeeStructure(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Institution Exam Level Subject

        public ActionResult InstitutionExamLevelSubjectList()
        {
            return View();
        }

        public ActionResult InstitutionExamLevelSubjectAddEdit(int? id)
        {
            if (id == null)
            {
                ViewBag.Heading = RHome.AddExamLevelSubjects;
                Entity.InstitutionExamLevelSubject obj = new Entity.InstitutionExamLevelSubject();
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
                ViewBag.Heading = RHome.UpdateExamLevelSubjects;

                // var Item = blProject.GetProjectbyId(id);

                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.InstitutionExamLevelSubject obj = blInstitutionName.GetInstitutionExamLevelSubjectbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.ExamLevelSubjectsID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult InstitutionExamLevelSubjectSaveAddEdit(Entity.InstitutionExamLevelSubject InstitutionExamLevelSubject_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.InstitutionName blProject = new BusinessLogic.Module.Settings.InstitutionName();

            var result = blProject.UpdateInstitutionExamLevelSubject(InstitutionExamLevelSubject_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.ExamLevelAddMsg;
            }
            else
            {
                Msg = RHome.ExamLevelUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetInstitutionExamLevelSubjectCount()
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            var Count = blInstitutionName.GetInstitutionExamLevelSubjectCounts();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllInstitutionExamLevelSubject()
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();

            var check = blInstitutionName.GetAllInstitutionExamLevelSubject();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
              
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteInstitutionExamLevelSubjects(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();

            var result = blInstitutionName.DeleteInstitutionExamLevelSubject(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        

        #endregion

        #region Institution Exam Obtained Marks Subject

        public ActionResult ExamGetMarkSubjectList()
        {
            return View();
        }

        public ActionResult ExamGetMarkSubjectWiseAddEdit(int? id)
        {
            BusinessLogic.Module.RegistrationInfo.RegistrationInfo blRegistrationInfo = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
            if (id == null)
            {
                BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
                BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
                BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
                ViewBag.ListRegistrationNo = blRegistrationInfo.GetAllRegistrationInfo().Where(x => x.RegistrationCode != null).Select(a => new { Value = a.RegistrationCode, Text = a.RegistrationCode });
                ViewBag.Heading = RHome.AddExamObtainedMark;                              
                ViewBag.ListRollNumber = blAdmissionInfo.GetAllAdmissionInfo().Where(x => x.RollNumber != null).Select(a => new { Value = a.RollNumber, Text = a.RollNumber });
                ViewBag.ListInstitutionName = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null).Select(a => new { Value = a.InstitutionId, Text = a.InstitutionName }).Distinct();
                ViewBag.ListInstitutionNameCenter = blAdmissionInfo.GetAllAdmissionInfo().Where(x => x.OfficeUseExaminationCenter != null).Select(a => new { Value = a.OfficeUseExaminationCenter, Text = a.OfficeUseExaminationCenter }).Distinct();
                ViewBag.ListExamLevelSubjectsLevel = blInstitutionName.GetAllInstitutionExamLevelSubject().Where(x => x.ExamLevelSubjectsLevel != null).Select(a => new { Value = a.ExamLevelSubjectsLevel, Text = a.ExamLevelSubjectsLevel });
                ViewBag.Subject = blInstitutionName.GetSubjectListbyExamLevel(string.Empty).Select(a => new { Value = a.ColumnValue, Text = a.ColumnValue });

                BusinessObject.Module.InstitutionName.ExamGetMarkSubject objExamGetMarkSubject = new BusinessObject.Module.InstitutionName.ExamGetMarkSubject();

                objExamGetMarkSubject.StdObtainedMarksExamMaster = new Entity.StudentObtainedMarksExamMaster();
                objExamGetMarkSubject.StdObtainedMarksExamMDetail = new Entity.StudentObtainedMarksExamMDetail();
                return View(objExamGetMarkSubject);
            }
            else
            {
                BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
                ViewBag.Heading = RHome.UpdateExamObtainedMark;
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
        public JsonResult ExamGetMarkSubjectWiseSaveAddEdit(BusinessObject.Module.InstitutionName.ExamGetMarkSubject _objExamGetMarkSubject, string List)
        {
            int id;
            var Msg = "";
            string Mode = Session["ExamGetMarkSubjectWise"].ToString();
            string SystemCode = Session["ExamGetMarkSubjectWiseCode"].ToString();
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.InstitutionName blinstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            var result = blinstitutionName.UpdateInstitutionExamGetMarkSubject(_objExamGetMarkSubject, List, CurrentUser.UserID, Mode, SystemCode);
            if (result > 0 && Mode == "Add") // 1 for Add Item; 2 for update item
            {
                Msg = RHome.ExamGetMarkAddMsg;
            }
            else
            {
                Msg = RHome.ExamGetMarkUpdateMsg;
            }
            return Json(new { result, Msg = Msg}, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetExamGetMarkSubjectCounts()
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            var Count = blInstitutionName.GetExamGetMarkSubjectCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllInstitutionExamGetMarkSubjects()
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            var check = blInstitutionName.GetAllInstitutionExamGetMarkSubject();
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
                var List = new List<Entity.SMS_GetAllInstitutionExamLevelSubject_Result >();
                BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
                List = blInstitutionName.GetAllInstitutionExamLevelSubject().Where(x => x.ExamLevelSubjectsLevel == ExamLevel).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllAdmissionInfoes(string InstitutionNameCenter, string ExamLevelSubjectsLevel, string Subject, string StartRollNumber, string EndRollNumber)
        {
            Int32 count = 1;
            string Type = "Search";
            string Mode = "";
            string SystemCode = "";
            var List = new List<Entity.SMS_GetAllAdmissionInfoSearch_Result>();
            BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
            string SearchClause = blAdmissionInfo.AdmissionInfoFilterClause(InstitutionNameCenter ,ExamLevelSubjectsLevel ,Subject,StartRollNumber,EndRollNumber);
            List= blAdmissionInfo.GetAllAdmissionInfoSearch(Type, SearchClause, InstitutionNameCenter, ExamLevelSubjectsLevel, Subject, StartRollNumber, EndRollNumber ,out Mode,out SystemCode);
            foreach (var item in List)
            {
                item.SNo = count;
                count++;
              
            }
            Session["ExamGetMarkSubjectWiseCode"] = SystemCode;
            Session["ExamGetMarkSubjectWise"] = Mode;
            return Json(List, JsonRequestBehavior.AllowGet);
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
        public JsonResult GetAllExamGetMarkByMasterId(int Id)
        {

            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            var check = blInstitutionName.GetAllExamGetMarkByMasterId(Id);
            Session["IssuanceMaster"] = null;
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdatePriceItemWiseOrder(int Id,string UpdateObtainedMark, string UpdateVerbalNumber)
        {
            var Msg = "";
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            var Item = blInstitutionName.UpdateObtainedVerbalNo( Id,  UpdateObtainedMark,  UpdateVerbalNumber);
            if (Item == true)
                Msg = RHome.POQuantityMSg;
            else
                Msg = RHome.POItemUpdateMsg;
            return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Level Wise Date Sheet

        public ActionResult LevelWiseDateSheetList()
        {
            return View();
        }

        public ActionResult LevelWiseDateSheetAddEdit(int? id)
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            ViewBag.ListRollNumber = blInstitutionName.GetAllInstitutionExamLevelSubject().Where(x => x.ExamLevelSubjectsLevel != null).Select(a => new { Value = a.ExamLevelSubjectsLevel, Text = a.ExamLevelSubjectsLevel });

            if (id == null)
            {
                ViewBag.Heading = RHome.AddLevelWiseDateSheet;
                
                Entity.InstitutionLevelWiseDateSheet obj = new Entity.InstitutionLevelWiseDateSheet();
                return View(obj);
            }
            else
            {
               
                ViewBag.Heading = RHome.UpdateLevelWiseDateSheet;
                // var Item = blProject.GetProjectbyId(id);
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.InstitutionLevelWiseDateSheet obj = blInstitutionName.GetInstitutionLevelWiseDateSheetbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.LevelWiseDateSheetID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult LevelWiseDateSheetSaveAddEdit(Entity.InstitutionLevelWiseDateSheet InstitutionLevelWiseDateSheet_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.InstitutionName blProject = new BusinessLogic.Module.Settings.InstitutionName();
            if (InstitutionLevelWiseDateSheet_.NatureOfExam == "true")
            {
                InstitutionLevelWiseDateSheet_.NatureOfExam = RHome.Annually;
            }
            else
            {
                InstitutionLevelWiseDateSheet_.NatureOfExam = RHome.Renewal;
            }
            var result = blProject.UpdateLevelWiseDateSheet(InstitutionLevelWiseDateSheet_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.LevelWiseDateSheetAddMsg;
            }
            else
            {
                Msg = RHome.LevelWiseDateSheetUpdateMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetLevelWiseDateSheetCount()
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            var Count = blInstitutionName.GetLevelWiseDateSheetCounts();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllInstitutionLevelWiseDateSheets()
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();
            var check = blInstitutionName.GetAllInstitutionLevelWiseDateSheet();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;

            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteInstitutionLevelWiseDateSheets(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.InstitutionName blInstitutionName = new BusinessLogic.Module.Settings.InstitutionName();

            var result = blInstitutionName.DeleteInstitutionLevelWiseDateSheets(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }


        #endregion

    }
}


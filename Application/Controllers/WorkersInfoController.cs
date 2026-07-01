using REPPortal.Content.Texts;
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
    public class WorkersInfoController : BaseController
    {
        //[AjaxAuthorize]
        public ActionResult AddEdit(int? id)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                Session["ControllerName"] = "WorkersInfo";
                if (id == null)
                {
                    ViewBag.Heading = RHome.EmpAdd;
                    BusinessObject.Module.WorkersInfo.WorkersInfo Item = new BusinessObject.Module.WorkersInfo.WorkersInfo();
                   
                    ViewBag.DocumentModel = new Entity.SMSDocument();
                    Session["DocumentUploadID"] = 0;
                    TempData["WorkersInfoID"] = 0;
                    Item.Department = blAccount.GetDepartment();
                    return View(Item);
                }
                else
                {
                    ViewBag.Heading = RHome.Empupdate;
                    BusinessLogic.Module.WorkersInfo.WorkersInfo blWorkersInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                    BusinessObject.Module.WorkersInfo.WorkersInfo Item = new BusinessObject.Module.WorkersInfo.WorkersInfo();
                    Item = blWorkersInfo.GetWorkersInfosbyId(id);
                    Item.WorkersInfoID = Item.WorkersInfos.WorkersID;
                    if (!string.IsNullOrEmpty(Item.WorkersInfos.WorkerProfilePictureURL))
                    {
                        string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + Item.WorkersInfos.WorkerProfilePictureURL.Replace("/Files/", "");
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

                        Item.WorkersInfos.WorkerProfilePictureURL = "";
                    }
                    Item.Department = blAccount.GetDepartment();
                    ViewBag.Page = "Edit";
                    Session["DocumentUploadID"] = id;
                    ViewBag.DocumentModel = new Entity.SMSDocument();
                    return View(Item);
                }
            }
            catch (Exception ex) { return View("Error"); }
        }

        //[AjaxAuthorize]
        [HttpPost]
        public JsonResult SaveAddEdit(BusinessObject.Module.WorkersInfo.WorkersInfo obj)
        {
            try
            {
                int Id = 0;
                var Msg = string.Empty;
                var TabType = obj.TabType.ToString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                // for Dynamic user saving error log
                System.Configuration.ConfigurationManager.AppSettings["User_ID"] = CurrentUser.UserID.ToString();
                BusinessLogic.Module.WorkersInfo.WorkersInfo blWorkersInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                // for Continuty working if condition apply
                if (TabType == "1" || TabType == "2" || TabType == "3" || TabType == "4")
                {
                    if (obj.WorkersInfoID != 0) { TempData["WorkersInfoID"] = obj.WorkersInfoID; }
                    if (TempData["WorkersInfoID"] != null && Convert.ToUInt32(TempData["WorkersInfoID"]) != 0) { obj.WorkersInfoID = Convert.ToInt32(TempData["WorkersInfoID"].ToString()); }
                    var result = blWorkersInfo.UpdateWorkersInfo(obj, CurrentUser.UserID, out Id);
                    if (TabType == "1") { TempData["WorkersInfoID"] = Id; }
                    if (result == 1)
                    {
                        Msg = RHome.FormAddMsg;
                    }
                    else if (result == 2)
                    {
                        Msg = RHome.FormUpdateMsg;
                    }
                    if (Msg == string.Empty) { Msg = RHome.FormAddMsg; }
                    TempData.Keep("WorkersInfoID");

                    return Json(new { result, Msg = Msg, Id, TabType }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var result = string.Empty; return Json(new { result, Msg = Msg, Id, TabType }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        //[AjaxAuthorize]

        public ActionResult WorkersList()
        {
            try
            {
                return View();
            }
            catch (Exception ex) { return View("Error"); }
        }

        //[AjaxAuthorize(actionName: "WorkersList")]

        public JsonResult GetAllWorkers()
        {
            try
            {
                BusinessLogic.Module.WorkersInfo.WorkersInfo blWorkersInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                var check = new List<Entity.SMS_GetAllWorkers_Result>();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                if (CurrentUser.UserID == 3109 || CurrentUser.UserID == 14295 || CurrentUser.UserID == 14296)
                {
                     check = blWorkersInfo.GetAllWorkers();
                }
                else
                {
                     check = blWorkersInfo.GetAllWorkers().Where(x => x.CreatedBy == CurrentUser.UserID).ToList();
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetWorkersCount()
        {
            try
            {
                BusinessLogic.Module.WorkersInfo.WorkersInfo blCount = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                var Count = blCount.GetWorkersInfofCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteWorkersInfo(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.WorkersInfo.WorkersInfo blInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                var result = blInfo.DeleteWorkersInfo(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteWorkersEducationalDetail(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.WorkersInfo.WorkersInfo blInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                var result = blInfo.DeleteWorkersEducationalDetail(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteWorkersExperienceDetailS(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.WorkersInfo.WorkersInfo blInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                var result = blInfo.DeleteWorkersExperienceDetailS(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public void Userid()
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            System.Configuration.ConfigurationManager.AppSettings.Add("User_ID", CurrentUser.UserID.ToString());
        }


        #region Worker/Teacher Data
  
        public ActionResult WorkerTeacherDataAddEdit(int? id)
        {
            try
            {
                BusinessLogic.Module.WorkersInfo.WorkersInfo blWorkersInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                BusinessLogic.Module.TeacherInfo.TeacherInfo blTeacherInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
                BusinessObject.Module.WorkersInfo.WorkerTeacherDataInfo Item = new BusinessObject.Module.WorkersInfo.WorkerTeacherDataInfo();

                if (id == null)
                {
                     ViewBag.Heading = RHome.AddFacultyStaffData;
                    ViewBag.ListWorkerCode = blWorkersInfo.GetAllWorkers().Where(x => x.JamiaCode != null).Select(a => new { Value = a.JamiaCode, Text = a.JamiaCode });
                    ViewBag.ListStaffCode = blTeacherInfo.GetAllStaff().Where(x => x.StaffJamiaCode != null).Select(a => new { Value = a.StaffJamiaCode, Text = a.StaffJamiaCode });
                    ViewBag.ListStudentCode = blStudentInfo.GetAllStudent(string.Empty).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                    ViewBag.ListDepartment = blSupplier.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                    return View(Item);
                }
                else
                {
                    //ViewBag.Heading = RHome.Empupdate;              
                    BusinessLogic.Module.WorkersInfo.WorkersInfo blRegistrationInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();                     
                    ViewBag.ListWorkerCode = blWorkersInfo.GetAllWorkers().Where(x => x.JamiaCode != null).Select(a => new { Value = a.JamiaCode, Text = a.JamiaCode });
                    ViewBag.ListStaffCode = blTeacherInfo.GetAllStaff().Where(x => x.StaffJamiaCode != null).Select(a => new { Value = a.StaffJamiaCode, Text = a.StaffJamiaCode });
                    ViewBag.ListStudentCode = blStudentInfo.GetAllStudent(string.Empty).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                    ViewBag.ListDepartment = blSupplier.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();

                    Item = blRegistrationInfo.GetWorkersTeacherDatabyId(id);
                    Item.WorkerTeacherDataID = Item.WorkerTeacherDataInfos.WorkerTeacherDataID;
                    if (!string.IsNullOrEmpty(Item.WorkerTeacherDataInfos.StdProfilePictureURL))
                    {
                        string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + Item.WorkerTeacherDataInfos.StdProfilePictureURL.Replace("/Files/", "");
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
                    //Session["DocumentUploadID"] = id;
                    //ViewBag.DocumentModel = new Entity.SMSDocument();
                    return View(Item);
                }
            }
            catch (Exception ex)
            {
                //base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public JsonResult WorkerTeacherDataSaveAddEdit(BusinessObject.Module.WorkersInfo.WorkerTeacherDataInfo WorkerTeacherDataInfo_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.WorkersInfo.WorkersInfo blWorkerTeacherData = new BusinessLogic.Module.WorkersInfo.WorkersInfo();

            var result = blWorkerTeacherData.UpdateWorkerTeacherDataDetail(WorkerTeacherDataInfo_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AddSecurityCardMsg;
            }
            else
            {
                Msg = RHome.UpdateSecurityCardMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetRegistrationInfoCounts()
        {
            try
            {
                BusinessLogic.Module.RegistrationInfo.RegistrationInfo blDocument = new BusinessLogic.Module.RegistrationInfo.RegistrationInfo();
                var Count = blDocument.GetRegistrationInfoCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetWorkerTeacherDataInfoCounts()
        {
            try
            {
                BusinessLogic.Module.WorkersInfo.WorkersInfo blDocument = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                var Count = blDocument.GetWorkerTeacherDataInfoCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public ActionResult WorkerTeacherDataList()
        {
            try
            {
                BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
                ViewBag.ListInstitutionName = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null).Select(a => new { Value = a.InstitutionAffiliateNumber, Text = a.InstitutionName });
                return View();
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllWorkerTeacherDataInfos()
        {
            try
            {
                var List = new List<Entity.SMS_GetAllWorkerTeacherDataInfo_Result>();
                BusinessLogic.Module.WorkersInfo.WorkersInfo blRegistrationInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                List = blRegistrationInfo.GetAllWorkerTeacherDataInfo().ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteWorkerTeacherDataInfos(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.WorkersInfo.WorkersInfo blInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                var result = blInfo.DeleteWorkerTeacherDataInfo(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }


        public JsonResult GetSWorkerInfoByCode(string WorkerCode)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllWorkers_Result>();
                BusinessLogic.Module.WorkersInfo.WorkersInfo blWorkersInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                List = blWorkersInfo.GetAllWorkers().Where(x => x.JamiaCode == WorkerCode).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetTeacherInfoByCode(string TeacherCode)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllStaff_Result>();
                BusinessLogic.Module.TeacherInfo.TeacherInfo blteacherInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                List = blteacherInfo.GetAllStaff().Where(x => x.StaffJamiaCode == TeacherCode).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetStudentInfoByCode(string StudentCode)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllStudent_Result>();
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                List = blStudentInfo.GetAllStudent(null).Where(x => x.StdCode == StudentCode).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public ActionResult WorkerTeacherDataView()
        {
            try
            {              
                    BusinessLogic.Module.WorkersInfo.WorkersInfo blWorkersInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                    BusinessLogic.Module.TeacherInfo.TeacherInfo blTeacherInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                    BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
                    BusinessObject.Module.WorkersInfo.WorkerTeacherDataInfo Item = new BusinessObject.Module.WorkersInfo.WorkerTeacherDataInfo();
                    ViewBag.Heading = RHome.AddFacultyStaffData;
                    ViewBag.ListWorkerCode = blWorkersInfo.GetAllWorkers().Where(x => x.JamiaCode != null).Select(a => new { Value = a.JamiaCode, Text = a.JamiaCode });
                    ViewBag.ListStaffCode = blTeacherInfo.GetAllStaff().Where(x => x.StaffJamiaCode != null).Select(a => new { Value = a.StaffJamiaCode, Text = a.StaffJamiaCode });
                    ViewBag.ListDepartment = blSupplier.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                    ViewBag.Page = "View";
                    return View(Item);                                                
                
            }
            catch (Exception ex)
            {
                //base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetFetchByCardNumber(string CardNumber)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllWorkerTeacherDataInfo_Result>();
                BusinessLogic.Module.WorkersInfo.WorkersInfo blRegistrationInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                List = blRegistrationInfo.GetAllWorkerTeacherDataInfo().Where(x=> x.CardNumber == CardNumber).ToList();
                foreach (var CardType in List)
                {
                    if (CardType.WorkerTeacherDataType == "TeacherCard")
                    {
                        CardType.WorkerTeacherDataType = RHome.TeacherCard;
                    }
                    else if (CardType.WorkerTeacherDataType == "WorkerCard")
                    {
                        CardType.WorkerTeacherDataType = RHome.WorkerCard;
                    }
                    else if (CardType.WorkerTeacherDataType == "LabourCard")
                    {
                        CardType.WorkerTeacherDataType = RHome.LabourCard;
                    }
                    else if (CardType.WorkerTeacherDataType == "FamilyCard")
                    {
                        CardType.WorkerTeacherDataType = RHome.FamilyCard;
                    }
                    else if (CardType.WorkerTeacherDataType == "StudentCard")
                    {
                        CardType.WorkerTeacherDataType = RHome.StudentCard;
                    }
                    else
                    {
                        CardType.WorkerTeacherDataType = RHome.VolunteerCard;
                    }

                }
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion

        #region Employee Work On Daily Basis

        public ActionResult EmployeeWorkOnDailyBasisList()
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            ViewBag.UserID = CurrentUser.UserID;
            return View();
        }

        public ActionResult EmployeeWorkOnDailyBasisAddEdit(int? id)
        {
            try
            {
                {
                    var Culture = CultureInfo.CurrentCulture.ToString();
                    BusinessObject.Module.WorkersInfo.EmployeeWorkOnDailyBasisInfo ObjEmpWorkDailyInfo = new BusinessObject.Module.WorkersInfo.EmployeeWorkOnDailyBasisInfo();
                    ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisMaster = new Entity.EmployeeWorkOnDailyBasisMaster();
                    ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisDetail = new Entity.EmployeeWorkOnDailyBasisDetail();
                    BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                    if (id == null)
                    {
                        if (Culture == "en-US")
                        {
                            ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true && x.AccountTypID == 3 && x.AccountTypID == 4).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_en }).ToList();
                        }
                        else
                        {
                            ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true && (x.AccountTypID == 3 || x.AccountTypID == 4)).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_ur }).ToList();
                        }

                         ViewBag.Heading = RHome.AddEmpWorkOnDailyBasisTitle;
                         
                         ObjEmpWorkDailyInfo.Department = blAccount.GetDepartment();
                         ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisMaster = new Entity.EmployeeWorkOnDailyBasisMaster();
                         ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisDetail = new Entity.EmployeeWorkOnDailyBasisDetail();
                         ViewBag.Page = "Add";
                        return View(ObjEmpWorkDailyInfo);
                    }
                    else
                    {
                        BusinessLogic.Module.WorkersInfo.WorkersInfo blStdInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                        BusinessLogic.Module.TeacherInfo.TeacherInfo blTeachInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                        BusinessLogic.Module.Settings.Project blProject = new BusinessLogic.Module.Settings.Project();
                        ViewBag.Heading = RHome.UpdateEmpWorkOnDailyBasisTitle;

                        // var Item = blProject.GetProjectbyId(id);

                        ViewBag.Page = "Edit";
                        ViewBag.DocumentModel = new Entity.Document();
                        Entity.EmployeeWorkOnDailyBasisMaster EmpWDBMsg = blStdInfo.GetEmployeeWorkOnDailyBasibyId(id);

                        ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisMaster.EmpWorkDailyBasisID = EmpWDBMsg.EmpWorkDailyBasisID;
                        ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisMaster.EmpWorkDailyBasisCode = EmpWDBMsg.EmpWorkDailyBasisCode;
                        ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisMaster.EmpWorkDailyBasisType = EmpWDBMsg.EmpWorkDailyBasisType;
                        ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisMaster.Code = EmpWDBMsg.Code;
                        ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisMaster.Name = EmpWDBMsg.Name;
                        ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisMaster.DepartmentID = EmpWDBMsg.DepartmentID;
                        ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisMaster.EmpWorkDailyBasisStatus = EmpWDBMsg.EmpWorkDailyBasisStatus;
                        //ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisDetail.EmpWorkDailyBasisHours = EmpWDBMsg.EmpWorkDailyBasisHours;
                        //ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisDetail.EmpWorkDailyBasisWork = EmpWDBMsg.EmpWorkDailyBasisWork;
                        //ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisDetail.EmpWorkDailyBasisPerformanceStatus = EmpWDBMsg.EmpWorkDailyBasisPerformanceStatus;
                        //ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisDetail.EmpWorkDailyBasisDurationTime = EmpWDBMsg.EmpWorkDailyBasisDurationTime;
                        //ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisDetail.EmpWorkDailyBasisNatureWork = EmpWDBMsg.EmpWorkDailyBasisNatureWork;
                        ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisMaster.IsDeleted = EmpWDBMsg.IsDeleted;
                        ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisMaster.CreatedAt = EmpWDBMsg.CreatedAt;
                        ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisMaster.ModifiedAt = EmpWDBMsg.ModifiedAt;
                        ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisMaster.CreatedBy = EmpWDBMsg.CreatedBy;
                        ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisMaster.ModifiedBy = EmpWDBMsg.ModifiedBy;

                        ObjEmpWorkDailyInfo.Department = blAccount.GetDepartment();
                        if (Culture == "en-US")
                        {
                            ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true && x.AccountTypID == 3 && x.AccountTypID == 4).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_en }).ToList();
                        }
                        else
                        {
                            ViewBag.ListAccountType = blAccount.GetAccountType().Where(x => x.IsActive == true && (x.AccountTypID == 3 || x.AccountTypID == 4)).Select(a => new { Value = a.AccountTypID, Text = a.AccountTypeName_ur }).ToList();
                        }
                        ViewBag.ddl = blAccount.GetJamiaListbyDepart(ObjEmpWorkDailyInfo.EmployeeWorkOnDailyBasisMaster.EmpWorkDailyBasisType).Select(a => new { Value = a.DropVal, Text = a.DropVal }).ToList();
                        //ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                        //ViewBag.ListStaffName = blTeachInfo.SMS_GetAllStaff().Where(x => x.StaffCode != null).Select(a => new { Value = a.StaffID, Text = a.FirstName + " " + a.LastName });
                        Session["EmpWorkDailyBasisID"] = EmpWDBMsg.EmpWorkDailyBasisID;
                        return View(ObjEmpWorkDailyInfo);
                    }
                }
                }
            catch (Exception ex)
            {
                //base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult EmployeeWorkOnDailyBasisSaveAddEdit(BusinessObject.Module.WorkersInfo.EmployeeWorkOnDailyBasisInfo EmpWorkOnDailyBasisInfo_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.WorkersInfo.WorkersInfo blWorkerTeacherData = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
            string RequestNumber = "";
            var result = blWorkerTeacherData.UpdateEmployeeWorkOnDailyBasisDetail(EmpWorkOnDailyBasisInfo_, CurrentUser.UserID , out RequestNumber);
            Session["EmpWorkDailyBasisID"] = result;
            //if (result == 1) // 1 for Add Item; 2 for update item
            //{
            //    Msg = RHome.AddEmpsWorkDailyBasisMsg;
            //}
            //else
            //{
            //    Msg = RHome.UpdateEmpsWorkDailyBasisMsg;
            //}
            return Json(new { result, Msg = Msg, RequestNumber }, JsonRequestBehavior.AllowGet);
            
        }

        [HttpGet]
        public JsonResult GetEmployeeWorkOnDailyBasisCounts()
        {
            try
            {
                BusinessLogic.Module.WorkersInfo.WorkersInfo blCount = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                var Count = blCount.GetEmployeeWorkOnDailyBasisCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllEmployeeWorkOnDailyBasisDetails(int Id)
        {
            BusinessLogic.Module.WorkersInfo.WorkersInfo blRegistrationInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
            if (Session["EmpWorkDailyBasisID"] != null)
                Id = int.Parse(Session["EmpWorkDailyBasisID"].ToString());
            var List = blRegistrationInfo.GetAllEmployeeWorkOnDailyBasisDetail(Id);
            foreach (var User in List)
            {
                User.EmpWorkDailyBasisApproval = (User.EmpWorkDailyBasisApproval.ToLower().ToString() == "approved") ? RHome.Approved : 
               (User.EmpWorkDailyBasisApproval == null || User.EmpWorkDailyBasisApproval == "") ? User.EmpWorkDailyBasisApproval = "" : RHome.UnApproved;

                User.EmpWorkDailyBasisPerformanceStatus = (User.EmpWorkDailyBasisPerformanceStatus.ToString() == "Poor") ? RHome.Poor :
               (User.EmpWorkDailyBasisPerformanceStatus.ToString() == "Mediums") ? RHome.Mediums :
               (User.EmpWorkDailyBasisPerformanceStatus.ToString() == "Good") ? RHome.Good :
               (User.EmpWorkDailyBasisPerformanceStatus.ToString() == "Excellent") ? RHome.Excellent :
               (User.EmpWorkDailyBasisPerformanceStatus.ToString() == "Mumtaz") ? RHome.Mumtaz : User.EmpWorkDailyBasisPerformanceStatus = "";
               

                //if (User.EmpWorkDailyBasisApproval == null || User.EmpWorkDailyBasisApproval == "")
                //{
                //    User.EmpWorkDailyBasisApproval = "";
                //}
                //else if (User.EmpWorkDailyBasisApproval.ToLower().ToString() == "approved")
                //{
                //    User.EmpWorkDailyBasisApproval = RHome.Approved;
                //}
                //else
                //{
                //    User.EmpWorkDailyBasisApproval = RHome.UnApproved;
                //}
            }
            Session["EmpWorkDailyBasisID"] = null;
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllEmployeeWorkOnDailyBasisInfos()
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var List = new List<Entity.SMS_GetAllEmployeeWorkOnDailyBasis_Result>();
                BusinessLogic.Module.WorkersInfo.WorkersInfo blRegistrationInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                if(CurrentUser.UserID ==3109  || CurrentUser.UserID == 14295)
                { 
                    List = blRegistrationInfo.GetAllEmployeeWorkOnDailyBasis().ToList();
                }
                else
                {
                    List = blRegistrationInfo.GetAllEmployeeWorkOnDailyBasis().Where(x => x.CreatedBy == CurrentUser.UserID).ToList();
                }
                return new JsonResult()
                {
                    Data = List,
                    MaxJsonLength = Int32.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
                //return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteEmpWorkDailyBasisInfos(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.WorkersInfo.WorkersInfo blInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                var result = blInfo.DeleteEmpWorkDailyBasisInfo(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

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

        public JsonResult GetFetchData2(string Number, string Type)
        {
            try
            {
                BusinessLogic.Module.Account.Account bl = new BusinessLogic.Module.Account.Account();
                var result = bl.GetFetchData2(Number, Type);
                if (!string.IsNullOrEmpty(result.PictureSrc))
                {
                    string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + result.PictureSrc.Replace("/Files/", "");
                    if (System.IO.File.Exists(path))
                    {
                        byte[] imageByteData = System.IO.File.ReadAllBytes(path);
                        string imageBase64Data = Convert.ToBase64String(imageByteData);
                        string imageDataURL = string.Format("data:image/jpeg;base64,{0}", imageBase64Data);
                        ViewBag.ImageData = imageDataURL;
                        result.PictureSrc = ViewBag.ImageData;
                    }
                    else
                    {
                        ViewBag.ImageData = "";
                        result.PictureSrc = ViewBag.ImageData;
                    }

                    //  result.PictureSrc = "";
                }


                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult DeleteEmployeeWorkOnDailyBasisItem(int Id)
        {

            BusinessLogic.Module.WorkersInfo.WorkersInfo blWorkersInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
            var Item = blWorkersInfo.DeleteEmployeeWorkOnDailyBasisItem(Id);


            return Json(Item, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult UpdateApprovalPriorityWise(int DetailId, string EmpWorkDailyBasisApproval, string Priority, string PerformanceStatus, string NatureWork, string DurationTime, string DateStartDuration, string DateEndDuration ,string JobDescription)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.WorkersInfo.WorkersInfo blWorkersInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                var List = blWorkersInfo.UpdateApprovalPriorityWises(DetailId, EmpWorkDailyBasisApproval, Priority,  PerformanceStatus,  NatureWork,  DurationTime,  DateStartDuration,  DateEndDuration , JobDescription);

                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region Import

        public JsonResult SaveWorkersInfoImportDocument(HttpPostedFileBase PathWorkersInfo)
        {
            try
            {
                BusinessLogic.Module.WorkersInfo.WorkersInfo blObject = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                Entity.InventoryManagementEntities context = new Entity.InventoryManagementEntities();
                var Culture = CultureInfo.CurrentCulture.ToString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Msg = "";
                var Msg2 = "";
                DataSet ds = new DataSet();
                if (PathWorkersInfo.ContentLength > 0)
                {
                    var Dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                    string fileExtension = System.IO.Path.GetExtension(PathWorkersInfo.FileName);
                    if (fileExtension == ".xls" || fileExtension == ".xlsx")
                    {
                        string filename = DateTime.Now.ToString("ddMMyyyHmmss") + PathWorkersInfo.FileName;
                        string fileLocation = Dir + filename;
                        if (System.IO.File.Exists(fileLocation))
                        {
                            System.IO.File.Delete(fileLocation);
                        }
                        PathWorkersInfo.SaveAs(fileLocation);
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
                        var result = blObject.InporWorkersInfoInfotDataSet(ds, CurrentUser.UserID, Culture);
                        Msg2 = result.ToString() + " Records Import Successfully";
                    }
                }

                return Json(new { resultID = 1, Msg = Msg2 }, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ImportTemplate()
        {
            try
            {
                BusinessLogic.Module.WorkersInfo.WorkersInfo Blobject = new BusinessLogic.Module.WorkersInfo.WorkersInfo();

                var Culture = CultureInfo.CurrentCulture.ToString();
                string filepath = "";
                string contentType = "";
                byte[] filedata = null;
                if (Culture == "en-US")
                {
                    filedata = Blobject.ImportTemplateDownload(Culture);
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/WorkerInfoImportTemplate_En.xls";
                    contentType = MimeMapping.GetMimeMapping(filepath);
                }
                else
                {
                    filedata = Blobject.ImportTemplateDownload(Culture);
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/WorkerInfoImportTemplate_Ur.xls";
                    contentType = MimeMapping.GetMimeMapping(filepath);
                }

                return File(filedata, contentType);
            }
            catch (Exception)
            {
                return View("Error");
            }
        }

        #endregion Import

        #region Documents

        [HttpPost]
        public JsonResult SaveStdDocument(Entity.SMSDocument obj, HttpPostedFileBase Path, string controller)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Document.DocumentUpload blDocument = new BusinessLogic.Module.Document.DocumentUpload();
                if (Path.ContentLength > 0)
                {
                    // Random objRand = new Random(DateTime.Now.Millisecond);
                    var Dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                    string extension = System.IO.Path.GetExtension(Path.FileName);
                    string filename = DateTime.Now.ToString("ddMMyyyHmmss") + Path.FileName;
                    var filePath = Dir + filename;
                    Path.SaveAs(filePath);
                    obj.Path = "/Files/UploadDocument/" + filename;
                    obj.EntityName = controller;
                    //obj.EntityId = obj.IDKey;
                    obj.EntityId = int.Parse(Session["DocumentUploadID"].ToString());
                }
                blDocument.AddDocumentSMS(obj, CurrentUser.UserID);
                Session["ControllerName"] = controller;
                return Json(new { resultID = 1 }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetAllDocumentStd()
        {
            try
            {
                string ControllerName = Session["ControllerName"].ToString();
                int id = int.Parse(Session["DocumentUploadID"].ToString());
                BusinessLogic.Module.Document.DocumentUpload blDocument = new BusinessLogic.Module.Document.DocumentUpload();
                var check = blDocument.GetAllDocumentSMS().Where(x => x.EntityId == id && x.EntityName == ControllerName).ToList();

                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult DeleteDocumentStd(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Document.DocumentUpload blDocument = new BusinessLogic.Module.Document.DocumentUpload();
                var item = blDocument.GetDocumentSMSById(Id);
                var FileName = item.Path;
                var FilePath = FileName.Split('/');
                var filePath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/" + FilePath[3];
                System.IO.File.Delete(filePath);
                var result = blDocument.DeleteDocumentSMS(Id, int.Parse(CurrentUser.UserID.ToString()));
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion Documents
    }
}
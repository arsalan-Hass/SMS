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
    public class StudentInfoController : BaseController
    {
        #region AddEditListSearch

        [HttpGet]
        public ActionResult AddEditforMale(int? id)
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

        [HttpGet]
        public ActionResult AddEditforFemale(int? id)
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

                        Item.Student.StdProfilePictureURL = "";
                    }
                    ViewBag.Page = "Edit";
                    Session["DocumentUploadID"] = id;
                    ViewBag.DocumentModel = new Entity.SMSDocument();

                    return View(Item);
                }
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(BusinessObject.Module.StudentInfo.StudentInfo obj)
        {
            try
            {
                int Id = 0;
                var Msg = string.Empty;
                var TabType = obj.TabType.ToString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                if (TabType == "1" || TabType == "2" || TabType == "3" || TabType == "4" || TabType == "5" || TabType == "6" || TabType == "7" || TabType == "8" || TabType == "9")
                {
                    if (obj.StdInfoID != 0)
                    {
                        TempData["StuID"] = obj.StdInfoID;
                    }
                    if (obj.editForm == "0")
                    {
                        TempData.Clear();
                        obj.Student.SerialNumber = blStudentInfo.GetStudentCount();
                    }
                    if (TempData["StuID"] != null && Convert.ToUInt32(TempData["StuID"]) != 0) { obj.StdInfoID = Convert.ToInt32(TempData["StuID"].ToString()); }
                    var result = blStudentInfo.UpdateStudentInfo(obj, CurrentUser.UserID, out Id);
                    if (result == -1)
                    {
                        Msg = RHome.NicValidMsg;
                    }
                    else if (result == 1)
                    {
                        if (TabType == "1") { TempData["StuID"] = Id; }

                        Msg = RHome.FormAddMsg;
                    }
                    else if (result == 2)
                    {
                        Msg = RHome.FormUpdateMsg;
                    }
                    if (Msg == string.Empty) { Msg = RHome.FormAddMsg; }
                    TempData.Keep("StuID");

                    return Json(new { result, Msg = Msg, Id, TabType }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var result = string.Empty; return Json(new { result, Msg = Msg, Id, TabType }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetStudentCount()
        {
            try
            {
                BusinessLogic.Module.StudentInfo.StudentInfo blDocument = new BusinessLogic.Module.StudentInfo.StudentInfo();
                var Count = blDocument.GetStudentCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [AjaxAuthorize]
        public ActionResult StudentList()
        {
            try
            {
                return View();
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public ActionResult StudentListMale()
        {
            try
            {
                return View();
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllStudents(string GenderType)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllStudent_Result>();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
                if (CurrentUser.UserID == 3109)
                {
                    List = blStudent.GetAllStudent(GenderType).ToList();
                }
                else if (CurrentUser.UserLoginID == "Raza2" || CurrentUser.UserLoginID == "yasir" || CurrentUser.UserLoginID == "arif" || CurrentUser.UserLoginID == "mukhtar")
                {
                    List = blStudent.GetAllStudent(GenderType).Where(x => x.CreatedBy == 14281).ToList();
                }
                else
                {
                    List = blStudent.GetAllStudent(GenderType).Where(x=> x.CreatedBy == CurrentUser.UserID).ToList();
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

        public JsonResult DeleteStudentInfo(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                var result = blStudentInfo.DeleteStudentInfo(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteStdFamilyDetail(int Id)
        {
            try
            {
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                var result = blStudentInfo.DeleteStdFamilyDetail(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteStdFamilyFamDetail(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                var result = blStudentInfo.DeleteStdFamilyFamDetail(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteStdFamilyScholarDetail(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                var result = blStudentInfo.DeleteStdFamilyScholarDetail(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteStdReligionInstDetail(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                var result = blStudentInfo.DeleteStdReligionInstDetail(Id);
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
                var ListCity = blStudentInfo.GetAllCities().Where(x=> x.ProvinceID == Id).Select(a => new { Value = a.CityID, Text = a.CityName_Ur });

                return Json(ListCity, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion AddEditListSearch

        #region Student Leaves Add Edit
        // GET: Project
        public ActionResult StudentLeavesList()
        {
            return View();
        }

        public ActionResult FemaleStudentLeavesList()
        {
            return View();
        }

        public ActionResult StudentLeavesAddEdit(int? id)
        {
            string GenderType = "1";
            BusinessObject.Module.StudentInfo.StudentLeavesInfo ObjStdLeavesInfo = new BusinessObject.Module.StudentInfo.StudentLeavesInfo();
            if (id == null)
            {
                             
                BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                BusinessLogic.Module.TeacherInfo.TeacherInfo blTeachInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                ViewBag.Heading = RHome.AddStudentLeavesTitile;
                ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                ViewBag.ListStaffName = blTeachInfo.SMS_GetAllStaff().Where(x => x.StaffCode != null).Select(a => new { Value = a.StaffID, Text = a.FirstName + " " + a.LastName });               
                
                ObjStdLeavesInfo.StudentLeavesInfoMasters = new Entity.StudentLeaf();                
                return View(ObjStdLeavesInfo);
            }
            else
            {
                BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                BusinessLogic.Module.TeacherInfo.TeacherInfo blTeachInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                BusinessLogic.Module.Settings.Project blProject = new BusinessLogic.Module.Settings.Project();
                ViewBag.Heading = RHome.UpdateStudentLeavesTitile;

                // var Item = blProject.GetProjectbyId(id);

                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.StudentLeaf StdLeav = blStdInfo.GetStudentLeavesbyId(id);
                //BusinessObject.Module.StudentInfo.StudentLeavesInfo ObjStdLeavesInfo = new BusinessObject.Module.StudentInfo.StudentLeavesInfo;


                //ObjStdLeavesInfo.StudentLeavesInfoMasters.StudentLeavesID = StdLeav.StudentLeavesID;
                //ObjStdLeavesInfo.StudentLeavesInfoMasters.StudentLeavesCode = StdLeav.StudentLeavesCode;
                //ObjStdLeavesInfo.StudentLeavesInfoMasters.StudentID = StdLeav.StudentID;
                //ObjStdLeavesInfo.StudentLeavesInfoMasters.StudentCode = StdLeav.StudentCode;
                //ObjStdLeavesInfo.StudentLeavesInfoMasters.DepartureDate = StdLeav.DepartureDate;
                //ObjStdLeavesInfo.StudentLeavesInfoMasters.ReturnDate = StdLeav.ReturnDate;
                //ObjStdLeavesInfo.StudentLeavesInfoMasters.PermissionName = StdLeav.PermissionName;
                //ObjStdLeavesInfo.StudentLeavesInfoMasters.ComeBackDate = StdLeav.ComeBackDate;
                //ObjStdLeavesInfo.StudentLeavesInfoMasters.Remarks = StdLeav.Remarks;
                //ObjStdLeavesInfo.StudentLeavesInfoMasters.IsDeleted = StdLeav.IsDeleted;
                //ObjStdLeavesInfo.StudentLeavesInfoMasters.CreatedAt = StdLeav.CreatedAt;
                //ObjStdLeavesInfo.StudentLeavesInfoMasters.ModifiedAt = StdLeav.ModifiedAt;
                //ObjStdLeavesInfo.StudentLeavesInfoMasters.CreatedBy = StdLeav.CreatedBy;
                //ObjStdLeavesInfo.StudentLeavesInfoMasters.ModifiedBy = StdLeav.ModifiedBy;
                //ObjStdLeavesInfo.StudentLeavesInfoMasters.CardNumber = StdLeav.CardNumber;
                  
                

                //ViewBag.Heading = RHome.AddStudentLeavesTitile;
                ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                ViewBag.ListStaffName = blTeachInfo.SMS_GetAllStaff().Where(x => x.StaffCode != null).Select(a => new { Value = a.StaffID, Text = a.FirstName +" "+ a.LastName });
                ObjStdLeavesInfo = blStdInfo.GetStudentLeavesInfoDetailsbyId(StdLeav.StudentLeavesID);
                return View(ObjStdLeavesInfo);
            }
        }

        [HttpGet]
        public ActionResult FemaleStudentLeavesAddEdit(int? id)
        {
            string GenderType = "2";
            BusinessObject.Module.StudentInfo.StudentLeavesInfo ObjStdLeavesInfo = new BusinessObject.Module.StudentInfo.StudentLeavesInfo();
            if (id == null)
            {

                BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                BusinessLogic.Module.TeacherInfo.TeacherInfo blTeachInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                ViewBag.Heading = RHome.AddFemaleStudentLeavesTitile;
                ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                ViewBag.ListStaffName = blTeachInfo.SMS_GetAllStaff().Where(x => x.StaffCode != null).Select(a => new { Value = a.StaffID, Text = a.FirstName + " " + a.LastName });

                ObjStdLeavesInfo.StudentLeavesInfoMasters = new Entity.StudentLeaf();
                return View(ObjStdLeavesInfo);
            }
            else
            {
                BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                BusinessLogic.Module.TeacherInfo.TeacherInfo blTeachInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                BusinessLogic.Module.Settings.Project blProject = new BusinessLogic.Module.Settings.Project();
                ViewBag.Heading = RHome.UpdateStudentLeavesTitile;

                // var Item = blProject.GetProjectbyId(id);

                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.StudentLeaf StdLeav = blStdInfo.GetStudentLeavesbyId(id);
                ObjStdLeavesInfo.StudentLeavesInfoMasters.StudentLeavesID = StdLeav.StudentLeavesID;
                ObjStdLeavesInfo.StudentLeavesInfoMasters.StudentLeavesCode = StdLeav.StudentLeavesCode;
                ObjStdLeavesInfo.StudentLeavesInfoMasters.StudentID = StdLeav.StudentID;
                ObjStdLeavesInfo.StudentLeavesInfoMasters.StudentCode = StdLeav.StudentCode;
                ObjStdLeavesInfo.StudentLeavesInfoMasters.DepartureDate = StdLeav.DepartureDate;
                ObjStdLeavesInfo.StudentLeavesInfoMasters.ReturnDate = StdLeav.ReturnDate;
                ObjStdLeavesInfo.StudentLeavesInfoMasters.PermissionName = StdLeav.PermissionName;
                ObjStdLeavesInfo.StudentLeavesInfoMasters.ComeBackDate = StdLeav.ComeBackDate;
                ObjStdLeavesInfo.StudentLeavesInfoMasters.Remarks = StdLeav.Remarks;
                ObjStdLeavesInfo.StudentLeavesInfoMasters.IsDeleted = StdLeav.IsDeleted;
                ObjStdLeavesInfo.StudentLeavesInfoMasters.CreatedAt = StdLeav.CreatedAt;
                ObjStdLeavesInfo.StudentLeavesInfoMasters.ModifiedAt = StdLeav.ModifiedAt;
                ObjStdLeavesInfo.StudentLeavesInfoMasters.CreatedBy = StdLeav.CreatedBy;
                ObjStdLeavesInfo.StudentLeavesInfoMasters.ModifiedBy = StdLeav.ModifiedBy;
                ObjStdLeavesInfo.StudentLeavesInfoMasters.CardNumber = StdLeav.CardNumber;

                ViewBag.Heading = RHome.AddStudentLeavesTitile;
                ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                ViewBag.ListStaffName = blTeachInfo.SMS_GetAllStaff().Where(x => x.StaffCode != null).Select(a => new { Value = a.StaffID, Text = a.FirstName + " " + a.LastName });
                ObjStdLeavesInfo = blStdInfo.GetStudentLeavesInfoDetailsbyId(StdLeav.StudentLeavesID);
                return View(ObjStdLeavesInfo);
            }
        }

        [HttpPost]
        public JsonResult StudentLeavesSaveAddEdit(BusinessObject.Module.StudentInfo.StudentLeavesInfo obj)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();

            var result = blStudentInfo.UpdateStudentLeavesInfo(obj, CurrentUser.UserID);
            if (result > 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.StdLeavesAddMsg;
            }
            else
            {
                Msg = RHome.StdLeavesUpdateMsg;
            }
            return Json(new { result, Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetStudentLeavesCounts()
        {
            try
            {
                BusinessLogic.Module.StudentInfo.StudentInfo blDocument = new BusinessLogic.Module.StudentInfo.StudentInfo();
                var Count = blDocument.GetStudentLeavesCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetAllStudentsByCode(string StudentCode, string GenderType)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllStudent_Result>();
                BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
                List = blStudent.GetAllStudent(GenderType).Where(x=> x.StdCode == StudentCode).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllStudentLeavesList(string GenderType)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllStudentLeaves_Result>();
                BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
                List = blStudent.GetAllStudentLeaves(GenderType).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpPost]
        public JsonResult DeleteSTDLeaves(int Id)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
            var result = blStudent.DeleteStudentLeaves(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeleteStdLeavesInfoItemDeatils(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
                var result = blStudent.DeleteStdLeavesInfoItemDeatil(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteStdLeavesInfoDetails(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
                var result = blStudent.DeleteStdLeavesInfoDetail(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult PrintSTDLeaves(string STDLeavesID_)
        {
            try
            {
                BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                Int32 STDLeavesID  = Convert.ToInt32(STDLeavesID_);
                obj = blStudent.StudentLeavesPrintList(STDLeavesID, CurrentUser, Culture);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult FetchByPOS(string Number)
        {
            try
            {
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var result = blAccount.FetchByPOS(Number);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region Student Contact / Message Details

        public ActionResult StudentContMsgList()
        {
            return View();
        }
        public ActionResult StudentContMsgAddEdit(int? id)
        {
            string GenderType = "1";
            if (id == null)
            {

                BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                BusinessLogic.Module.TeacherInfo.TeacherInfo blTeachInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                ViewBag.Heading = RHome.AddStudentContMsgTitile;
                ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                ViewBag.ListStaffName = blTeachInfo.SMS_GetAllStaff().Where(x => x.StaffCode != null).Select(a => new { Value = a.StaffID, Text = a.FirstName + " " + a.LastName });
                BusinessObject.Module.StudentInfo.StudentContactMessageInfo ObjStdContMsgInfo = new BusinessObject.Module.StudentInfo.StudentContactMessageInfo();
                return View(ObjStdContMsgInfo);
            }
            else
            {
                BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                BusinessLogic.Module.TeacherInfo.TeacherInfo blTeachInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                BusinessLogic.Module.Settings.Project blProject = new BusinessLogic.Module.Settings.Project();
                ViewBag.Heading = RHome.UpdateStudentContMsgTitile;

                // var Item = blProject.GetProjectbyId(id);

                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.StudentContactMessage StdContMsg = blStdInfo.GetStudentContactMessagebyId(id);
                BusinessObject.Module.StudentInfo.StudentContactMessageInfo ObjStdContMsgInfo = new BusinessObject.Module.StudentInfo.StudentContactMessageInfo
                {
                    StudentContMsgID = StdContMsg.StudentContMsgID,
                    StudentContMsgCode = StdContMsg.StudentContMsgCode,
                    StudentContMsgType = StdContMsg.StudentContMsgType,
                    StudentID = StdContMsg.StudentID,
                    StudentCode = StdContMsg.StudentCode,
                    ContactDate = StdContMsg.ContactDate,
                    ContactDuration = StdContMsg.ContactDuration,
                    ContactPermission = StdContMsg.ContactPermission,
                    ContactNoSendMessage = StdContMsg.ContactNoSendMessage,
                    RelativeTo = StdContMsg.RelativeTo,
                    MessageDetails = StdContMsg.MessageDetails,
                    AnswerDetails = StdContMsg.AnswerDetails,
                    IsDeleted = StdContMsg.IsDeleted,
                    CreatedAt = StdContMsg.CreatedAt,
                    ModifiedAt = StdContMsg.ModifiedAt,
                    CreatedBy = StdContMsg.CreatedBy,
                    ModifiedBy = StdContMsg.ModifiedBy
                };
                ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                ViewBag.ListStaffName = blTeachInfo.SMS_GetAllStaff().Where(x => x.StaffCode != null).Select(a => new { Value = a.StaffID, Text = a.FirstName + " " + a.LastName });

                return View(ObjStdContMsgInfo);
            }
        }

        [HttpPost]
        public JsonResult StudentContMsgSaveAddEdit(BusinessObject.Module.StudentInfo.StudentContactMessageInfo obj)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();

            var result = blStudentInfo.UpdateStudentContMsgInfo(obj, CurrentUser.UserID);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.StdContMsgAddMsg;
            }
            else
            {
                Msg = RHome.StdContMsgUpdateMsg;
            }
            return Json(new { result, Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetStudentContactMessageCounts()
        {
            try
            {
                BusinessLogic.Module.StudentInfo.StudentInfo blDocument = new BusinessLogic.Module.StudentInfo.StudentInfo();
                var Count = blDocument.GetStudentContactMessageCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllStudentContMsgLists(string GenderType)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllStudentContactMessage_Result>();
                BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
                List = blStudent.GetAllStudentContactMessage(GenderType).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpPost]
        public JsonResult DeleteStudentContMsgs(int Id)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
            var result = blStudent.DeleteStudentContactMessage(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Class Master Info

        public ActionResult StudentMaleClassMasterList()
        {
            return View();
        }

        public ActionResult StudentMaleClassMasterAddEdit(int? id)
        {
            string GenderType = "1";
            BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            ViewBag.ListStudentClass = blStdInfo.GetAllStudent(GenderType).Where(x => x.Class != null && x.Class != "").Select(a => new { Value = a.Class, Text = a.Class }).Distinct().ToList();
            ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
            if (id == null)
            {
                ViewBag.Heading = RHome.AddMaleClassMaster;
                Entity.StudentClassMasterCollection obj = new Entity.StudentClassMasterCollection();
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                ViewBag.Heading = RHome.UpdateMaleClassMaster;

                // var Item = blProject.GetProjectbyId(id);

                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.StudentClassMasterCollection obj = blStudentInfo.GetStudentClassMasterDetailbyId(id);
                //obj.DocumentModel = new Entity.Document();
                ViewData["EmpId"] = obj.ClassMasterID;
                return View(obj);
            }

        }

        [HttpPost]
        public JsonResult ClassMasterSaveAddEdit(Entity.StudentClassMasterCollection objClassMasterCollection_)
        {
            long id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();

            var result = blStudentInfo.ClassMasterCollectionUpdateDetail(objClassMasterCollection_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AddStudentClassMasterMsg;
            }
            else
            {
                Msg = RHome.UpdateStudentClassMasterMsg;
            }
            return Json(new { result, Msg = Msg, id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllStudentClassMasterDetails()
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
            if (CurrentUser.UserLoginID == "ashraf" || CurrentUser.UserLoginID == "ummulkitab" || CurrentUser.UserLoginID == "FAdmUser1")
            {
                var check = blStudentInfo.GetAllStudentClassMasterDetail().Where(x => x.CreatedBy == 14282 || x.CreatedBy == 14287 || x.CreatedBy == 14293).ToList(); ; ;
                foreach (var item in check)
                {
                    item.ClassApplicableFromDate = item.ClassApplicableFromDate.Value.Date;
                    item.ClassApplicableToDate = item.ClassApplicableToDate.Value.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var check = blStudentInfo.GetAllStudentClassMasterDetail().Where(x => x.CreatedBy != 14282 && x.CreatedBy != 14287 && x.CreatedBy != 14293).ToList(); ;
                foreach (var item in check)
                {
                    item.ClassApplicableFromDate = item.ClassApplicableFromDate.Value.Date;
                    item.ClassApplicableToDate = item.ClassApplicableToDate.Value.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);

            }
        }

        [HttpGet]
        public JsonResult GetStudentClassMasterCounts()
        {
            try
            {
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                var Count = blStudentInfo.GetStudentClassMasterCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpPost]
        public JsonResult DeleteStudentClassMasterCollections(int Id)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
            var result = blStudent.DeleteStudentClassMasterCollection(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllAdmissionInfoes(string InstitutionNameCenter, string ExamLevelSubjectsLevel, string Subject, string StartRollNumber, string EndRollNumber)
        {
            Int32 count = 1;
            string Type = "Search";
            string Mode = "";
            string SystemCode = "";
            if (StartRollNumber == null)
            { StartRollNumber = ""; }
            if (EndRollNumber == null)
            { EndRollNumber = ""; }
            var List = new List<Entity.SMS_GetAllAdmissionInfoSearch_Result>();
            BusinessLogic.Module.AdmissionInfo.AdmissionInfo blAdmissionInfo = new BusinessLogic.Module.AdmissionInfo.AdmissionInfo();
            string SearchClause = blAdmissionInfo.AdmissionInfoFilterClause(InstitutionNameCenter, ExamLevelSubjectsLevel, Subject, StartRollNumber, EndRollNumber);
            List = blAdmissionInfo.GetAllAdmissionInfoSearch(Type, SearchClause, InstitutionNameCenter, ExamLevelSubjectsLevel, Subject, StartRollNumber, EndRollNumber, out Mode, out SystemCode);
            foreach (var item in List)
            {
                item.SNo = count;
                count++;

            }
            Session["ExamGetMarkSubjectWiseCode"] = SystemCode;
            Session["ExamGetMarkSubjectWise"] = Mode;
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllStudentsByClass(string StudentClass, string GenderType)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllStudent_Result>();
                BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
                List = blStudent.GetAllStudent(GenderType).Where(x => x.Class == StudentClass && x.CurrentStatus == "StudyingUniversity").ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion

        #region Student Funf Deposit

        public ActionResult StudentFundDepositList()
        {
            return View();
        }

        public ActionResult StudentFundDepositAddEdit(int? id)
        {
            string GenderType = "1";
            //var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            //var IsRecievedDateAllowed = CurrentUser != null && CurrentUser.UserID == 14283 ? false : true;
            if (id == null)
            {

                BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                BusinessLogic.Module.TeacherInfo.TeacherInfo blTeachInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                ViewBag.Heading = RHome.AddFundDepositTittle;
                ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null && x.StdCode != string.Empty && x.StdCode != "").Select(a => new { Value = a.StdCode, Text = a.StdCode + " " + a.Name });
                ViewBag.ListStaffName = blTeachInfo.SMS_GetAllStaff().Where(x => x.StaffCode != null).Select(a => new { Value = a.StaffID, Text = a.FirstName + " " + a.LastName });
                BusinessObject.Module.StudentInfo.StudentFundDeposit ObjStdFundDepositInfo = new BusinessObject.Module.StudentInfo.StudentFundDeposit();
                ViewBag.Page = "Add";
                //ViewBag.RecievedDateAllowed = IsRecievedDateAllowed;
                return View(ObjStdFundDepositInfo);
            }
            else
            {
                BusinessLogic.Module.StudentInfo.StudentInfo blStdInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                BusinessLogic.Module.TeacherInfo.TeacherInfo blTeachInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                BusinessLogic.Module.Settings.Project blProject = new BusinessLogic.Module.Settings.Project();
                BusinessObject.Module.StudentInfo.StudentFundDeposit ObjStdContMsgInfo = new BusinessObject.Module.StudentInfo.StudentFundDeposit();
                ViewBag.Heading = RHome.UpdateFundDepositTittle;

                // var Item = blProject.GetProjectbyId(id);
                //ViewBag.RecievedDateAllowed = IsRecievedDateAllowed;
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.StudentFundDeposit StdContMsg = blStdInfo.GetStudentFundDepositbyId(id);
                ObjStdContMsgInfo = blStdInfo.GetStudentFundDepositDetailsbyId(StdContMsg.StudentFundDepositID);
                //BusinessObject.Module.StudentInfo.StudentFundDeposit ObjStdContMsgInfo = new BusinessObject.Module.StudentInfo.StudentFundDeposit
                //{
                //    StudentFundDepositID = StdContMsg.StudentFundDepositID,
                //    StudentFundDepositCode = StdContMsg.StudentFundDepositCode,
                //    StudentID = StdContMsg.StudentID,
                //    StudentCode = StdContMsg.StudentCode,
                //    DateOfRemittance = StdContMsg.DateOfRemittance,
                //    StudentFundDepositAmount = StdContMsg.StudentFundDepositAmount,
                //    StudentFundDepositTransID = StdContMsg.StudentFundDepositTransID,
                //    ResponseName = StdContMsg.ResponseName,
                //    DateOfEnrollment = StdContMsg.DateOfEnrollment,
                //    DateOfReceive = StdContMsg.DateOfReceive,
                //    Notes = StdContMsg.Notes,
                //    IsDeleted = StdContMsg.IsDeleted,
                //    CreatedAt = StdContMsg.CreatedAt,
                //    ModifiedAt = StdContMsg.ModifiedAt,
                //    CreatedBy = StdContMsg.CreatedBy,
                //    ModifiedBy = StdContMsg.ModifiedBy,
                //    StudentName= StdContMsg.StudentName,
                //    ReceiptNo = StdContMsg.ReceiptNo,
                //    CashSenderName = StdContMsg.CashSenderName,
                //    CashSenderMobileNo = StdContMsg.CashSenderMobileNo
                //};
                ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null && x.StdCode != string.Empty && x.StdCode != "").Select(a => new { Value = a.StdCode, Text = a.StdCode + " " + a.Name });
                //ViewBag.ListStudentCode = blStdInfo.GetAllStudent(GenderType).Where(x => x.StdCode != null).Select(a => new { Value = a.StdCode, Text = a.StdCode });
                ViewBag.ListStaffName = blTeachInfo.SMS_GetAllStaff().Where(x => x.StaffCode != null).Select(a => new { Value = a.StaffID, Text = a.FirstName + " " + a.LastName });

                return View(ObjStdContMsgInfo);
            }
        }

        [HttpPost]
        public JsonResult StudentFundDepositSaveAddEdit(BusinessObject.Module.StudentInfo.StudentFundDeposit obj)
        {
            string RequestNumber = "";
            var Msg = string.Empty;
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();

            var result = blStudentInfo.UpdateStudentFundDepositInfo(obj, CurrentUser.UserID, out RequestNumber);
            if (result > 0) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.FundDepositAddMsg;
            }
            else
            {
                Msg = RHome.FundDepositUpdateMsg;
            }
            return Json(new { result, Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetStudentFundDepositCounts()
        {
            try
            {
                BusinessLogic.Module.StudentInfo.StudentInfo blDocument = new BusinessLogic.Module.StudentInfo.StudentInfo();
                var Count = blDocument.GetStudentFundDepositCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllStudentFundDepositLists(string GenderType)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllStudentFundDeposit_Result>();
                BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
                List = blStudent.GetAllStudentFundDeposit(GenderType).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpPost]
        public JsonResult DeleteStudentFundDeposit(int Id)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.StudentInfo.StudentInfo blStudent = new BusinessLogic.Module.StudentInfo.StudentInfo();
            var result = blStudent.DeleteStudentFundDeposit(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllStudentsByName(string StudentCode, string GenderType)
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

        #endregion

        #region Document

        public JsonResult SaveStudentInfoImportDocument(HttpPostedFileBase PathStudentInfo)
        {
            try
            {
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                Entity.InventoryManagementEntities context = new Entity.InventoryManagementEntities();
                var Culture = CultureInfo.CurrentCulture.ToString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Msg = "";
                var Msg2 = "";
                DataSet ds = new DataSet();
                if (PathStudentInfo.ContentLength > 0)
                {
                    var Dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                    string fileExtension = System.IO.Path.GetExtension(PathStudentInfo.FileName);
                    if (fileExtension == ".xls" || fileExtension == ".xlsx")
                    {
                        string filename = DateTime.Now.ToString("ddMMyyyHmmss") + PathStudentInfo.FileName;
                        string fileLocation = Dir + filename;
                        if (System.IO.File.Exists(fileLocation))
                        {
                            System.IO.File.Delete(fileLocation);
                        }
                        PathStudentInfo.SaveAs(fileLocation);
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
                        var result = blStudentInfo.InportDataSet(ds, CurrentUser.UserID, Culture);
                        Msg2 = result.ToString() + " Records Import Successfully";
                    }
                }

                return Json(new { resultID = 1, Msg = Msg2 }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ImportTemplate()
        {
            try { } catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
            try
            {
                BusinessLogic.Module.StudentInfo.StudentInfo Blobject = new BusinessLogic.Module.StudentInfo.StudentInfo();
                var Culture = CultureInfo.CurrentCulture.ToString();
                string filepath = "";
                string contentType = "";
                byte[] filedata = null;
                if (Culture == "en-US")
                {
                    filedata = Blobject.StudentInfoImportTemplateDownload(Culture);
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/StudentInfoImportTemplate.xls";
                    contentType = MimeMapping.GetMimeMapping(filepath);
                }
                else
                {
                    filedata = Blobject.StudentInfoImportTemplateDownload(Culture);
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/StudentInfoImportTemplate_Ur.xls";
                    contentType = MimeMapping.GetMimeMapping(filepath);
                }

                return File(filedata, contentType);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return View("Error");
            }
        }

        public ActionResult StudentInfoDocExport(string CurrentStatus)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                BusinessLogic.Module.StudentInfo.StudentInfo Blobject = new BusinessLogic.Module.StudentInfo.StudentInfo();
                string filepath = "";
                string contentType = "";
                byte[] filedata = null;
                
                    filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/StudentInfoExportTemplate.xls";
                    filedata = Blobject.Export("Templates\\StudentInfoExportTemplate.xls", Culture , CurrentStatus , CurrentUser.UserID);
                    contentType = MimeMapping.GetMimeMapping(filepath);
               

                var cd = new System.Net.Mime.ContentDisposition
                {
                    FileName = "Export.xls",
                    Inline = true,
                };

                return File(filedata, contentType);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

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

        #endregion Document
    }
}
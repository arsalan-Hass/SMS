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
    public class VisitorInfoController : BaseController
    {

        #region Guest Information

        public ActionResult GuestInfoList()
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            ViewBag.UserID = CurrentUser.UserID;
            return View();
        }

        public ActionResult GuestInfoAddEdit(int? id)
        {
            try
            {
                {
                    var Culture = CultureInfo.CurrentCulture.ToString();
                    BusinessObject.Module.VisitorInfo.GuestInfo ObjGuestInfo = new BusinessObject.Module.VisitorInfo.GuestInfo();
                    ObjGuestInfo.GuestInfoMaster = new Entity.GuestInfoMaster();
                    //ObjGuestInfo.GuestInfoDetail = new Entity.GuestInfoDetail();
                    BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                    if (id == null)
                    {
                        ViewBag.Heading = RHome.AddGuestsInfoTitle;
                        ObjGuestInfo.Department = blAccount.GetDepartment();                       
                        ViewBag.Page = "Add";
                        return View(ObjGuestInfo);
                    }
                    else
                    {
                        BusinessLogic.Module.VisitorInfo.GuestInfo blGuestInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();                        
                        ViewBag.Heading = RHome.UpdateGuestsInfoTitle;

                        // var Item = blProject.GetProjectbyId(id);

                        ViewBag.Page = "Edit";
                        ViewBag.DocumentModel = new Entity.Document();
                        Entity.GuestInfoMaster EmpWDBMsg = blGuestInfo.GetGuestInfoMasterbyId(id);

                        ObjGuestInfo.GuestInfoMaster.GuestInfoID = EmpWDBMsg.GuestInfoID;
                        ObjGuestInfo.GuestInfoMaster.GuestCode = EmpWDBMsg.GuestCode;
                        ObjGuestInfo.GuestInfoMaster.GuestDate = EmpWDBMsg.GuestDate;
                        ObjGuestInfo.GuestInfoMaster.GuestPhoneNumber = EmpWDBMsg.GuestPhoneNumber;
                        ObjGuestInfo.GuestInfoMaster.GuestNIC = EmpWDBMsg.GuestNIC;
                        ObjGuestInfo.GuestInfoMaster.GuestName = EmpWDBMsg.GuestName;
                        ObjGuestInfo.GuestInfoMaster.GuestFatherName = EmpWDBMsg.GuestFatherName;

                        ObjGuestInfo.GuestInfoMaster.GuestAddress = EmpWDBMsg.GuestAddress;
                        ObjGuestInfo.GuestInfoMaster.CityName = EmpWDBMsg.CityName;
                        ObjGuestInfo.GuestInfoMaster.GuestArrivalDate = EmpWDBMsg.GuestArrivalDate;
                        ObjGuestInfo.GuestInfoMaster.GuestReturnDate = EmpWDBMsg.GuestReturnDate;
                        ObjGuestInfo.GuestInfoMaster.HostName = EmpWDBMsg.HostName;
                        ObjGuestInfo.GuestInfoMaster.GuestGoodTrust = EmpWDBMsg.GuestGoodTrust;
                        ObjGuestInfo.GuestInfoMaster.GuestEducation = EmpWDBMsg.GuestEducation;
                        ObjGuestInfo.GuestInfoMaster.GuestProfession = EmpWDBMsg.GuestProfession;
                        ObjGuestInfo.GuestInfoMaster.GuestEquipmentIncluded = EmpWDBMsg.GuestEquipmentIncluded;
                        ObjGuestInfo.GuestInfoMaster.IsDeleted = EmpWDBMsg.IsDeleted;
                        ObjGuestInfo.GuestInfoMaster.CreatedAt = EmpWDBMsg.CreatedAt;
                        ObjGuestInfo.GuestInfoMaster.ModifiedAt = EmpWDBMsg.ModifiedAt;
                        ObjGuestInfo.GuestInfoMaster.CreatedBy = EmpWDBMsg.CreatedBy;
                        ObjGuestInfo.GuestInfoMaster.ModifiedBy = EmpWDBMsg.ModifiedBy;
                        ObjGuestInfo.GuestInfoMaster.GuestInfoTypes = EmpWDBMsg.GuestInfoTypes;
                        if (EmpWDBMsg.GuestInfoTypes == "Ummul Kitab Guest")
                        {
                            ObjGuestInfo.GuestInfoType = "1";
                        }
                        else if (EmpWDBMsg.GuestInfoTypes == "Jamia Guest")
                        {
                            ObjGuestInfo.GuestInfoType = "2";
                        }
                        else
                        {
                            ObjGuestInfo.GuestInfoType = "2"; // default
                        }
                        if (!string.IsNullOrEmpty(EmpWDBMsg.GuestProfilePictureURL))
                        {
                            string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + EmpWDBMsg.GuestProfilePictureURL.Replace("/Files/", "");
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

                            ObjGuestInfo.GuestInfoMaster.GuestProfilePictureURL = EmpWDBMsg.GuestProfilePictureURL;
                        }
                        ObjGuestInfo = blGuestInfo.GetGuestInfoDetailsbyId(EmpWDBMsg.GuestInfoID);
                        if (EmpWDBMsg.GuestInfoTypes == "Ummul Kitab Guest")
                        {
                            ObjGuestInfo.GuestInfoType = "1";
                        }
                        else if (EmpWDBMsg.GuestInfoTypes == "Jamia Guest")
                        {
                            ObjGuestInfo.GuestInfoType = "2";
                        }
                        else
                        {
                            ObjGuestInfo.GuestInfoType = "2"; // default
                        }
                        Session["EmpWorkDailyBasisID"] = EmpWDBMsg.GuestInfoID;
                        return View(ObjGuestInfo);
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
        public JsonResult GuestInfoSaveAddEdit(BusinessObject.Module.VisitorInfo.GuestInfo GuestInfo_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.VisitorInfo.GuestInfo blWorkerTeacherData = new BusinessLogic.Module.VisitorInfo.GuestInfo();
            string RequestNumber = "";
            var result = blWorkerTeacherData.UpdateGuestInfoDetail(GuestInfo_, CurrentUser.UserID , out RequestNumber);
            Session["EmpWorkDailyBasisID"] = result;
            if (result > 0) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AddGuestInfoMsg;
            }
            else
            {
                Msg = RHome.UpdateGuestInfoMsg;
            }
            return Json(new { result, Msg = Msg, RequestNumber }, JsonRequestBehavior.AllowGet);
            
        }

        [HttpGet]
        public JsonResult GetGuestInfoCounts()
        {
            try
            {
                BusinessLogic.Module.VisitorInfo.GuestInfo blCount = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                var Count = blCount.GetGuestInfoCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllGuestInfoDetails(int Id)
        {
            BusinessLogic.Module.VisitorInfo.GuestInfo blGuestInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
            if (Session["EmpWorkDailyBasisID"] != null)
                Id = int.Parse(Session["EmpWorkDailyBasisID"].ToString());
            var List = blGuestInfo.GetAllGuestInfoDetail(Id);            
            Session["EmpWorkDailyBasisID"] = null;
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllGuestInfoMasterInfos()
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var List = new List<Entity.SMS_GetAllGuestInfoMaster_Result>();
                BusinessLogic.Module.VisitorInfo.GuestInfo blRegistrationInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();              
                List = blRegistrationInfo.GetAllGuestInfoMaster().ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteGuestInfos(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.VisitorInfo.GuestInfo blGuestInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                var result = blGuestInfo.DeleteGuestInfo(Id);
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
        public JsonResult DeleteEGuestInfoDetailItems(int Id)
        {

            BusinessLogic.Module.VisitorInfo.GuestInfo blGuestInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
            var Item = blGuestInfo.DeleteEGuestInfoDetailItem(Id);


            return Json(Item, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeleteGuestInfoItemDeatils(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.VisitorInfo.GuestInfo blGuestInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                var result = blGuestInfo.DeleteGuestInfoItemDeatil(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteGuestInfoDetails(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.VisitorInfo.GuestInfo blGuestInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                var result = blGuestInfo.DeleteGuestInfoDetail(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }
        #endregion

        #region Worker Leaves Add Edit
        // GET: Project
        public ActionResult WorkerLeavesInfoList()
        {
            return View();
        }
      
        public ActionResult WorkerLeavesInfoAddEdit(int? id)
        {
            BusinessObject.Module.VisitorInfo.WorkerLeavesInfo  ObjWorkerLeavesInfo = new BusinessObject.Module.VisitorInfo.WorkerLeavesInfo();
            BusinessLogic.Module.WorkersInfo.WorkersInfo blWorkersInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
            BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
            if (id == null)
            {

    
                
                ViewBag.Heading = RHome.AddWorkerLeavesTitile;               
                ViewBag.ListStaffName = blWorkersInfo.SMS_GetAllWorkers().Where(x => x.JamiaCode != null).Select(a => new { Value = a.JamiaCode, Text = a.JamiaCode });
                ObjWorkerLeavesInfo.Department = blAccount.GetDepartment();
                ObjWorkerLeavesInfo.WorkerLeavesInfoMasters = new Entity.WorkerLeavesInfo();
                return View(ObjWorkerLeavesInfo);
            }
            else
            {
                BusinessLogic.Module.VisitorInfo.GuestInfo blStdInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                BusinessLogic.Module.TeacherInfo.TeacherInfo blTeachInfo = new BusinessLogic.Module.TeacherInfo.TeacherInfo();
                BusinessLogic.Module.Settings.Project blProject = new BusinessLogic.Module.Settings.Project();
                ViewBag.Heading = RHome.UpdateWorkerLeavesTitile;

                // var Item = blProject.GetProjectbyId(id);

                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.WorkerLeavesInfo WorkerLeav = blStdInfo.GetWorkerLeavesbyId(id);
                //BusinessObject.Module.WorkerInfo.WorkerLeavesInfo ObjStdLeavesInfo = new BusinessObject.Module.WorkerInfo.WorkerLeavesInfo;
                //ObjWorkerLeavesInfo.WorkerLeavesInfoMasters.DepartmentID = WorkerLeav.DepartmentID;

                
                ViewBag.ListStaffName = blWorkersInfo.SMS_GetAllWorkers().Where(x => x.JamiaCode != null).Select(a => new { Value = a.JamiaCode, Text = a.JamiaCode });
                ObjWorkerLeavesInfo = blStdInfo.GetWorkerLeavesInfoDetailsbyId(id);
                ObjWorkerLeavesInfo.Department = blAccount.GetDepartment();
                ObjWorkerLeavesInfo.DateLeaveFrom = WorkerLeav.DateLeaveFrom.ToString();
                ObjWorkerLeavesInfo.DateLeaveTo = WorkerLeav.DateLeaveTo.ToString();
                ObjWorkerLeavesInfo.DepartureDate = WorkerLeav.DepartureDate.ToString();
                ObjWorkerLeavesInfo.ReturnDate = WorkerLeav.ReturnDate.ToString();
                return View(ObjWorkerLeavesInfo);
            }
        }

        [HttpPost]
        public JsonResult WorkerLeavesSaveAddEdit(BusinessObject.Module.VisitorInfo.WorkerLeavesInfo obj)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.VisitorInfo.GuestInfo blWorkerInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();

            var result = blWorkerInfo.UpdateWorkerLeavesInfo(obj, CurrentUser.UserID);
            if (result >= 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.WorkerLeavesAddMsg;
            }
            else
            {
                Msg = RHome.WorkerLeavesUpdateMsg;
            }
            return Json(new { result, Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllWorkerLeavesList()
        {
            try
            {
                var List = new List<Entity.SMS_GetAllWorkerLeavesInfo_Result>();
                BusinessLogic.Module.VisitorInfo.GuestInfo blGuestInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                List = blGuestInfo.GetAllWorkerLeavesInfo().ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetWorkerLeavesCounts()
        {
            try
            {
                BusinessLogic.Module.VisitorInfo.GuestInfo blDocument = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                var Count = blDocument.GetWorkerLeavesCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpPost]
        public JsonResult DeleteWorkerLeaves(int Id)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.VisitorInfo.GuestInfo blWorker = new BusinessLogic.Module.VisitorInfo.GuestInfo();
            var result = blWorker.DeleteWorkerLeaves(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeleteWorkerLeavesInfoItemDeatils(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.VisitorInfo.GuestInfo blGuestInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                var result = blGuestInfo.DeleteWorkerLeavesInfoItemDeatil(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteWorkerLeavesInfoDetails(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.VisitorInfo.GuestInfo blGuestInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                var result = blGuestInfo.DeleteWorkerLeavesInfoDetail(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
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

        public JsonResult GetFetchByCardNumber(string CardNumber)

        {
            try
            {
                BusinessLogic.Module.POS.POS blObj = new BusinessLogic.Module.POS.POS();
                var result = blObj.GetFetchByCardNumber(CardNumber);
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
                }
                if (!string.IsNullOrEmpty(result.SignatureSrc))
                {
                    string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages\\" + result.SignatureSrc.Replace("/Files/", "");
                    if (System.IO.File.Exists(path))
                    {
                        byte[] imageByteData = System.IO.File.ReadAllBytes(path);
                        string imageBase64Data = Convert.ToBase64String(imageByteData);
                        string imageDataURL = string.Format("data:image/jpeg;base64,{0}", imageBase64Data);
                        ViewBag.SignatureData = imageDataURL;
                        result.SignatureSrc = ViewBag.SignatureData;
                    }
                    else
                    {
                        ViewBag.ImageSignatureDataData = "";
                        result.SignatureSrc = ViewBag.SignatureData;
                    }

                    //  result.PictureSrc = "";
                }

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        #endregion

        #region IN/Out Record Details

        public ActionResult InOutRecordList()
        {
            BusinessLogic.Module.Settings.InstitutionName blInstitutionNameInfo = new BusinessLogic.Module.Settings.InstitutionName();
            ViewBag.ListInstitutionName = blInstitutionNameInfo.GetAllInstitutionDetail().Where(x => x.InstitutionName != null).Select(a => new { Value = a.InstitutionAffiliateNumber, Text = a.InstitutionName });
            return View();
        }

        public ActionResult InOutRecordAddEdit(int? id)
        {
            BusinessObject.Module.VisitorInfo.InOutRecordsInfo ObjInOutRecordsInfo = new BusinessObject.Module.VisitorInfo.InOutRecordsInfo();
            ObjInOutRecordsInfo.InOutRecordMasters = new Entity.InOutRecordMaster();
            var Culture = CultureInfo.CurrentCulture.ToString();
            if (id == null)
            {
                ViewBag.Heading = RHome.AddInOutRecords;
                ObjInOutRecordsInfo.InOutRecordMasters = new Entity.InOutRecordMaster();
                return View(ObjInOutRecordsInfo);
            }
            else
            {

                BusinessLogic.Module.VisitorInfo.GuestInfo blGuestInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                ViewBag.Heading = RHome.UpdateInOutRecords;

                // var Item = blProject.GetProjectbyId(id);

                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.InOutRecordMaster EmpWDBMsg = blGuestInfo.GetInOutRecordInfoMasterbyId(id);

                ObjInOutRecordsInfo.InOutRecordMasters.InOutRecordID = EmpWDBMsg.InOutRecordID;
                ObjInOutRecordsInfo.InOutRecordMasters.InOutRecordSystemCode = EmpWDBMsg.InOutRecordSystemCode;
                ObjInOutRecordsInfo.InOutRecordMasters.InOutRecordCardNumber = EmpWDBMsg.InOutRecordCardNumber;
                ObjInOutRecordsInfo.InOutRecordMasters.InOutRecordStatusType = EmpWDBMsg.InOutRecordStatusType;
                ObjInOutRecordsInfo.InOutRecordMasters.InOutRecordName = EmpWDBMsg.InOutRecordName;
                ObjInOutRecordsInfo.InOutRecordMasters.InOutRecordCode = EmpWDBMsg.InOutRecordCode;
                ObjInOutRecordsInfo.InOutRecordMasters.InOutRecordDataType = EmpWDBMsg.InOutRecordDataType;
                ObjInOutRecordsInfo.InOutRecordMasters.InOutRecordDeptName = EmpWDBMsg.InOutRecordDeptName;
                ObjInOutRecordsInfo.InOutRecordMasters.InOutRecordStatusAffairs = EmpWDBMsg.InOutRecordStatusAffairs;
                ObjInOutRecordsInfo.InOutRecordMasters.IsDeleted = EmpWDBMsg.IsDeleted;
                ObjInOutRecordsInfo.InOutRecordMasters.CreatedDate = EmpWDBMsg.CreatedDate;
                ObjInOutRecordsInfo.InOutRecordMasters.ModifiedDate = EmpWDBMsg.ModifiedDate;
                ObjInOutRecordsInfo.InOutRecordMasters.CreatedBy = EmpWDBMsg.CreatedBy;
                ObjInOutRecordsInfo.InOutRecordMasters.ModifiedBy = EmpWDBMsg.ModifiedBy;

                          
                Session["EmpWorkDailyBasisID"] = EmpWDBMsg.InOutRecordID;
                return View(ObjInOutRecordsInfo);
            }

        }

        [HttpPost]
        public JsonResult InOutRecordSaveAddEdit(BusinessObject.Module.VisitorInfo.InOutRecordsInfo InOutRecordsInfo_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.VisitorInfo.GuestInfo blInOutRecordsInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();

            var result = blInOutRecordsInfo.UpdateInOutRecordDetail(InOutRecordsInfo_, CurrentUser.UserID);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.InOutRecordAddMsg;
            }
            else
            {
                Msg = RHome.InOutRecordUpdateMsg;
            }
            return Json(new { result, Msg }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllInOutRecordMasteDetailInfos()
        {
            try
            {
                var List = new List<Entity.SMS_GetAllInOutRecordMasteDetail_Result>();
                BusinessLogic.Module.VisitorInfo.GuestInfo blInOutRecordsInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                List = blInOutRecordsInfo.GetAllInOutRecordMasteDetail().ToList();

                var FinalList = List.Select(x => new Entity.SMS_GetAllInOutRecordMasteDetail_Result
                {
                    InOutRecordStatusType = x.InOutRecordStatusType == "Arrival" ? RHome.Arrival : RHome.Exit,
                    InOutRecordStatusAffairs = x.InOutRecordStatusAffairs == "PersonalesAffairs" ? RHome.PersonalesAffairs : RHome.AdministrativosAffairs,
                    InOutRecordID = x.InOutRecordID,
                    InOutRecordSystemCode = x.InOutRecordSystemCode,
                    InOutRecordCardNumber = x.InOutRecordCardNumber,
                    InOutRecordName = x.InOutRecordName,
                    InOutRecordCode = x.InOutRecordCode,
                    InOutRecordDeptName = x.InOutRecordDeptName,
                    InOutRecordDataType = x.InOutRecordDataType,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    ModifiedBy = x.ModifiedBy,
                    ModifiedDate = x.ModifiedDate,
                    IsDeleted = x.IsDeleted,
                }).OrderByDescending(x=> x.InOutRecordID).ToList();
                return new JsonResult()
                {
                    Data = FinalList,
                    MaxJsonLength = Int32.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
                // return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetInOutRecordCounts()
        {
            try
            {
                BusinessLogic.Module.VisitorInfo.GuestInfo blCount = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                var Count = blCount.GetInOutRecordCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult GetFetchByCardNumberInOut(string CardNumber)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllWorkerTeacherDataInfo_Result>();
                BusinessLogic.Module.WorkersInfo.WorkersInfo blRegistrationInfo = new BusinessLogic.Module.WorkersInfo.WorkersInfo();
                List = blRegistrationInfo.GetAllWorkerTeacherDataInfo().Where(x => x.CardNumber == CardNumber).ToList();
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

        [HttpPost]
        public JsonResult DeleteInOutRecordInfoDetails(int Id)
        {

            BusinessLogic.Module.VisitorInfo.GuestInfo blGuestInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
            var Item = blGuestInfo.DeleteInOutRecordInfoDetail(Id);


            return Json(Item, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Craftsman Information

        public ActionResult CraftsmanInfoList()
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            ViewBag.UserID = CurrentUser.UserID;
            return View();
        }

        public ActionResult CraftsmanInfoAddEdit(int? id)
        {
            try
            {
                {
                    var Culture = CultureInfo.CurrentCulture.ToString();
                    BusinessObject.Module.VisitorInfo.CraftsmanInfo ObjCraftsmanInfo = new BusinessObject.Module.VisitorInfo.CraftsmanInfo();
                    ObjCraftsmanInfo.CraftsmanInfoMaster = new Entity.CraftsmanInfoMaster();
                    //ObjCraftsmanInfo.CraftsmanInfoDetail = new Entity.CraftsmanInfoDetail();
                    BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                    if (id == null)
                    {
                        ViewBag.Heading = RHome.AddCraftsmanInfoTitle;
                        ObjCraftsmanInfo.Department = blAccount.GetDepartment();
                        ViewBag.Page = "Add";
                        return View(ObjCraftsmanInfo);
                    }
                    else
                    {
                        BusinessLogic.Module.VisitorInfo.GuestInfo blCraftsmanInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                        ViewBag.Heading = RHome.UpdateCraftsmanInfoTitle;

                        // var Item = blProject.GetProjectbyId(id);

                        ViewBag.Page = "Edit";
                        ViewBag.DocumentModel = new Entity.Document();
                        Entity.CraftsmanInfoMaster EmpWDBMsg = blCraftsmanInfo.GetCraftsmanInfoMasterbyId(id);

                        ObjCraftsmanInfo.CraftsmanInfoMaster.CraftsmanInfoID = EmpWDBMsg.CraftsmanInfoID;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.CraftsmanCode = EmpWDBMsg.CraftsmanCode;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.CraftsmanDate = EmpWDBMsg.CraftsmanDate;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.CraftsmanPhoneNumber = EmpWDBMsg.CraftsmanPhoneNumber;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.CraftsmanNIC = EmpWDBMsg.CraftsmanNIC;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.ContractorName = EmpWDBMsg.ContractorName;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.CraftsmanFatherName = EmpWDBMsg.CraftsmanFatherName;

                        ObjCraftsmanInfo.CraftsmanInfoMaster.CraftsmanAddress = EmpWDBMsg.CraftsmanAddress;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.CityName = EmpWDBMsg.CityName;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.CraftsmanArrivalDate = EmpWDBMsg.CraftsmanArrivalDate;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.CraftsmanReturnDate = EmpWDBMsg.CraftsmanReturnDate;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.HostName = EmpWDBMsg.HostName;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.CraftsmanGoodTrust = EmpWDBMsg.CraftsmanGoodTrust;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.CraftsmanEquipmentIncluded = EmpWDBMsg.CraftsmanEquipmentIncluded;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.IsDeleted = EmpWDBMsg.IsDeleted;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.CreatedAt = EmpWDBMsg.CreatedAt;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.ModifiedAt = EmpWDBMsg.ModifiedAt;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.CreatedBy = EmpWDBMsg.CreatedBy;
                        ObjCraftsmanInfo.CraftsmanInfoMaster.ModifiedBy = EmpWDBMsg.ModifiedBy;

                        if (!string.IsNullOrEmpty(EmpWDBMsg.CraftsmanProfilePictureURL))
                        {
                            string path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + EmpWDBMsg.CraftsmanProfilePictureURL.Replace("/Files/", "");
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

                            ObjCraftsmanInfo.CraftsmanInfoMaster.CraftsmanProfilePictureURL = EmpWDBMsg.CraftsmanProfilePictureURL;
                        }
                        ObjCraftsmanInfo = blCraftsmanInfo.GetCraftsmanInfoDetailsbyId(EmpWDBMsg.CraftsmanInfoID);
                        Session["EmpWorkDailyBasisID"] = EmpWDBMsg.CraftsmanInfoID;
                        return View(ObjCraftsmanInfo);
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
        public JsonResult CraftsmanInfoSaveAddEdit(BusinessObject.Module.VisitorInfo.CraftsmanInfo CraftsmanInfo_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.VisitorInfo.GuestInfo blCraftsmanInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
            string RequestNumber = "";
            var result = blCraftsmanInfo.UpdateCraftsmanInfoDetail(CraftsmanInfo_, CurrentUser.UserID, out RequestNumber);
            Session["EmpWorkDailyBasisID"] = result;
            if (result > 0) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AddCraftsmanInfoMsg;
            }
            else
            {
                Msg = RHome.UpdateCraftsmanInfoMsg;
            }
            return Json(new { result, Msg = Msg, RequestNumber }, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public JsonResult GetCraftsmanInfoCounts()
        {
            try
            {
                BusinessLogic.Module.VisitorInfo.GuestInfo blCraftsmanCount = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                var Count = blCraftsmanCount.GetCraftsmanInfoCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAllCraftsmanInfoDetails(int Id)
        {
            BusinessLogic.Module.VisitorInfo.GuestInfo blCraftsmanInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
            if (Session["EmpWorkDailyBasisID"] != null)
                Id = int.Parse(Session["EmpWorkDailyBasisID"].ToString());
            var List = blCraftsmanInfo.GetAllCraftsmanInfoDetail(Id);
            Session["EmpWorkDailyBasisID"] = null;
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllCraftsmanInfoMasterInfos()
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var List = new List<Entity.SMS_GetAllCraftsmanInfoMaster_Result>();
                BusinessLogic.Module.VisitorInfo.GuestInfo blCraftsmanInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                List = blCraftsmanInfo.GetAllCraftsmanInfoMaster().ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteCraftsmanInfos(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.VisitorInfo.GuestInfo blCraftsmanInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                var result = blCraftsmanInfo.DeleteCraftsmanInfo(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpPost]
        public JsonResult DeleteECraftsmanInfoDetailItems(int Id)
        {

            BusinessLogic.Module.VisitorInfo.GuestInfo blCraftsmanInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
            var Item = blCraftsmanInfo.DeleteECraftsmanInfoDetailItem(Id);


            return Json(Item, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeleteCraftsmanInfoItemDeatils(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.VisitorInfo.GuestInfo blCraftsmanInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                var result = blCraftsmanInfo.DeleteCraftsmanInfoItemDeatil(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteCraftsmanInfoDetails(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.VisitorInfo.GuestInfo blCraftsmanInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                var result = blCraftsmanInfo.DeleteCraftsmanInfoDetail(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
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

        public JsonResult GetFetchByPhoneNumber(string GuestPhoneNumber)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllGuestInfoMaster_Result>();
                BusinessLogic.Module.VisitorInfo.GuestInfo blRegistrationInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                List = blRegistrationInfo.GetAllGuestInfoMaster().Where(x=> x.GuestPhoneNumber == GuestPhoneNumber).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetFetchByGuestNIC(string GuestNIC)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllGuestInfoMaster_Result>();
                BusinessLogic.Module.VisitorInfo.GuestInfo blRegistrationInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                List = blRegistrationInfo.GetAllGuestInfoMaster().Where(x => x.GuestNIC == GuestNIC).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetFetchCraftsmanPhoneNumber(string CraftsmanPhoneNumber)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllCraftsmanInfoMaster_Result>();
                BusinessLogic.Module.VisitorInfo.GuestInfo blRegistrationInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                List = blRegistrationInfo.GetAllCraftsmanInfoMaster().Where(x => x.CraftsmanPhoneNumber == CraftsmanPhoneNumber).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetFetchCraftsmanNIC(string CraftsmanNIC)
        {
            try
            {
                var List = new List<Entity.SMS_GetAllCraftsmanInfoMaster_Result>();
                BusinessLogic.Module.VisitorInfo.GuestInfo blRegistrationInfo = new BusinessLogic.Module.VisitorInfo.GuestInfo();
                List = blRegistrationInfo.GetAllCraftsmanInfoMaster().Where(x => x.CraftsmanNIC == CraftsmanNIC).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Json("false", JsonRequestBehavior.AllowGet);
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

        #endregion Documents
    }
}
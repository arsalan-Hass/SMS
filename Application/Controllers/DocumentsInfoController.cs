using REPPortal.Content.Texts;
using REPPortal.Helpers;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class DocumentsInfoController : BaseController
    {
        #region Documents Info Management
    
        #region Land Document Record

        [AjaxAuthorize]
        public ActionResult LandDocumentRecordAddEdit(int? id, string type)
        {
            try
            {
                BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord  = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                var Culture = CultureInfo.CurrentCulture.ToString();
                ViewData["ddlProvince"] = blStudentInfo.GetAllProvinces();
                ViewBag.ListCity = blStudentInfo.GetAllCities().Select(a => new { Value = a.CityID, Text = a.CityName_Ur }).ToList();
                
                if (id == null)
                {
                    ViewBag.Heading = RHome.AddLandDocumentRecord;
                    BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord Item = new BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord();
                    Item.LandDocumentRecords = new Entity.LandDocumentRecord();
                    ViewBag.Page = "Add";
                    return View(Item);
                }
                else
                {
                    ViewBag.Page = "Edit";
                    ViewBag.Heading = RHome.UpdateLandDocumentRecord;
                    BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord Item = new BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord();
                    Item.LandDocumentRecords = bldocumentsInfoRecord.GetLandDocumentRecordbyID(id);
                    Item = bldocumentsInfoRecord.GetLandDocumentsDetailsbyId(Item.LandDocumentRecords.LandDocumentRecordID);
                    return View(Item);
                }
            }
            catch (Exception ex) { return View("Error"); }
        }

        [AjaxAuthorize]
        public ActionResult LandDocumentRecordList()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "LandDocumentRecordList")]
        public JsonResult GetALLLandDocumentRecord()
        {
            try
            {
                BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
                var check = bldocumentsInfoRecord.GetALLLandDocumentRecord();
                if (Session["Lang"].ToString() == "ur-PK")
                {
                    foreach (var User in check)
                    {
                        if (User.LandDocumentRecordType.ToString() == "Copy")
                        {
                            User.LandDocumentRecordType = RHome.Copy;
                        }
                        else
                        {
                            User.LandDocumentRecordType = RHome.Original;
                        }
                    }
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpPost]
        public JsonResult LandDocumentRecordSaveAddEdit(BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord obj)
        {
            try
            {
                string RequestNumber = "";
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
                var result = bldocumentsInfoRecord.LandDocumentsInfoRecordAddEdit(obj, CurrentUser.UserID, out RequestNumber);
                if (result > 0) // 1 for Add Item; 2 for update item
                {
                    Msg = RHome.FormAddMsg;
                }
                else
                {
                    Msg = RHome.FormUpdateMsg;
                }
                return Json(new { result, Msg = Msg, RequestNumber }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetLandDocumentRecordCounts()
        {
            try
            {
                BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
                var Count = bldocumentsInfoRecord.GetLandDocumentRecordCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteLandDocumentRecord(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
                var result = bldocumentsInfoRecord.DeleteLandDocumentRecord(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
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
        [HttpGet]
        public JsonResult LandDocumentRecordItemDeatilByMasterId(int Id)
        {
           
            BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
            var check = bldocumentsInfoRecord.GetAllLandDocumentRecordItemDeatilByMasterId(Id);
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        #endregion Land Document Record

        #region Office Document Record

        [AjaxAuthorize]
        public ActionResult OfficeDocumentRecordAddEdit(int? id, string type)
        {
            try
            {
                BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var Culture = CultureInfo.CurrentCulture.ToString();
                ViewData["ddlProvince"] = blStudentInfo.GetAllProvinces();
                ViewBag.ListCity = blStudentInfo.GetAllCities().Select(a => new { Value = a.CityID, Text = a.CityName_Ur }).ToList();

                if (id == null)
                {
                    ViewBag.Heading = RHome.AddOfficeDocumentRecord;
                    BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord Item = new BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord();                    
                    Item.OfficeDocumentRecords = new Entity.OfficeDocumentRecord();
                    Item.Department = blAccount.GetDepartment();
                    ViewBag.Page = "Add";
                    return View(Item);
                }
                else
                {
                    ViewBag.Page = "Edit";
                    ViewBag.Heading = RHome.UpdateOfficeDocumentRecord;
                    BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord Item = new BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord();
                    Item.OfficeDocumentRecords = bldocumentsInfoRecord.GetOfficeDocumentRecordbyID(id);
                    Item = bldocumentsInfoRecord.GetOfficeDocumentsDetailsbyId(Item.OfficeDocumentRecords.OfficeDocumentRecordID);
                    Item.Department = blAccount.GetDepartment();                                                        
                    return View(Item);
                }
            }
            catch (Exception ex) { return View("Error"); }
        }

        [AjaxAuthorize]
        public ActionResult OfficeDocumentRecordList()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "OfficeDocumentRecordList")]
        public JsonResult GetALLOfficeDocumentRecord()
        {
            try
            {
                BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
                var check = bldocumentsInfoRecord.GetALLOfficeDocumentRecord();                
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpPost]
        public JsonResult OfficeDocumentRecordSaveAddEdit(BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord obj)
        {
            try
            {
                string RequestNumber = "";
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
                var result = bldocumentsInfoRecord.OfficeDocumentsInfoRecordAddEdit(obj, CurrentUser.UserID, out RequestNumber);
                if (result > 0) // 1 for Add Item; 2 for update item
                {
                    Msg = RHome.FormAddMsg;
                }
                else
                {
                    Msg = RHome.FormUpdateMsg;
                }
                return Json(new { result, Msg = Msg, RequestNumber }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetOfficeDocumentRecordCounts()
        {
            try
            {
                BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
                var Count = bldocumentsInfoRecord.GetOfficeDocumentRecordCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteOfficeDocumentRecord(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
                var result = bldocumentsInfoRecord.DeleteOfficeDocumentRecord(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult OfficeDocumentRecordItemDeatilByMasterId(int Id)
        {
            //Get List All Departments

            BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
            var check = bldocumentsInfoRecord.GetAllOfficeDocumentRecordItemDeatilByMasterId(Id);          
            return Json(check, JsonRequestBehavior.AllowGet);
        }


        #endregion Office Document Record

        #region Audio And Video Record

        [AjaxAuthorize]
        public ActionResult AudioAndVideoRecordAddEdit(int? id, string type)
        {
            try
            {
                BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
                BusinessLogic.Module.StudentInfo.StudentInfo blStudentInfo = new BusinessLogic.Module.StudentInfo.StudentInfo();
                BusinessLogic.Module.Account.Account blAccount = new BusinessLogic.Module.Account.Account();
                var Culture = CultureInfo.CurrentCulture.ToString();
                ViewData["ddlProvince"] = blStudentInfo.GetAllProvinces();
                ViewBag.ListCity = blStudentInfo.GetAllCities().Select(a => new { Value = a.CityID, Text = a.CityName_Ur }).ToList();

                if (id == null)
                {
                    ViewBag.Heading = RHome.AddAudioAndVideoRecord;
                    BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord Item = new BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord();
                    Item.AudioAndVideoRecords = new Entity.AudioAndVideoRecord();
                    ViewBag.Page = "Add";
                    return View(Item);
                }
                else
                {
                    ViewBag.Page = "Edit";
                    ViewBag.Heading = RHome.UpdateAudioAndVideoRecord;
                    BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord Item = new BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord();
                    Item.AudioAndVideoRecords = bldocumentsInfoRecord.GetAudioAndVideoRecordbyID(id);
                    Item = bldocumentsInfoRecord.GetOAudioAndVideoDetailsbyId(Item.AudioAndVideoRecords.AudioAndVideoRecordID);
                    Item.Department = blAccount.GetDepartment();
                    
                    return View(Item);
                }
            }
            catch (Exception ex) { return View("Error"); }
        }

        [AjaxAuthorize]
        public ActionResult AudioAndVideoRecordList()
        {
            return View();
        }

        [AjaxAuthorize(actionName: "AudioAndVideoRecordList")]
        public JsonResult GetALLAudioAndVideoRecord()
        {
            try
            {
                BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
                var check = bldocumentsInfoRecord.GetALLAudioAndVideoRecord();
                if (Session["Lang"].ToString() == "ur-PK")
                {
                    foreach (var User in check)
                    {
                        if (User.AudioAndVideoRecordType.ToString() == "Video")
                        {
                            User.AudioAndVideoRecordType = RHome.Video;
                        }
                        else
                        {
                            User.AudioAndVideoRecordType = RHome.Audio;
                        }
                    }
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpPost]
        public JsonResult AudioAndVideoRecordSaveAddEdit(BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord obj)
        {
            try
            {
                string RequestNumber = "";
                var Msg = string.Empty;
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
                var result = bldocumentsInfoRecord.AudioAndVideoInfoRecordAddEdit(obj, CurrentUser.UserID, out RequestNumber);
                if (result > 0) // 1 for Add Item; 2 for update item
                {
                    Msg = RHome.FormAddMsg;
                }
                else
                {
                    Msg = RHome.FormUpdateMsg;
                }
                return Json(new { result, Msg = Msg, RequestNumber }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult GetAudioAndVideoRecordCounts()
        {
            try
            {
                BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
                var Count = bldocumentsInfoRecord.GetAudioAndVideoRecordCount();
                return Json(Count, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        public JsonResult DeleteAudioAndVideoRecord(int Id)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
                var result = bldocumentsInfoRecord.DeleteAudioAndVideoRecord(Id);
                return Json(new { result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) { return Json("false", JsonRequestBehavior.AllowGet); }
        }

        [HttpGet]
        public JsonResult AudioAndVideoRecordItemDeatilByMasterId(int Id)
        {
            //Get List All Departments

            BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord bldocumentsInfoRecord = new BusinessLogic.Module.DocumentsInfo.DocumentsInfoRecord();
            var check = bldocumentsInfoRecord.GetAllAudioAndVideoRecordItemDeatilByMasterId(Id);
            return Json(check, JsonRequestBehavior.AllowGet);
        }



        #endregion Audio And Video Record

        #endregion

    }
}
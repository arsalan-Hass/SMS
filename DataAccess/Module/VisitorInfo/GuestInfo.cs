using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.VisitorInfo
{
    public class GuestInfo : DataAccess.Base
    {
        #region Guest Info

        protected int UpdateGuestInfoDetail(BusinessObject.Module.VisitorInfo.GuestInfo GuestInfo_, int UserId, out string RequestNumber)
        {
            RequestNumber = "";
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExistPOM = context.GuestInfoMasters.Where(x => x.GuestCode == GuestInfo_.GuestInfoMaster.GuestCode && x.CreatedBy != UserId).FirstOrDefault();
                    //var IsExistPOD = context.EmployeeWorkOnDailyBasisDetails.Where(x => x.EmployeeWorkOnDailyBasisMasterID == IsExistPOM.EmployeeWorkOnDailyBasisMasterID).ToList();
                    if (IsExistPOM != null)
                    {
                        var Count = context.SMS_GetGuestInfoCount().FirstOrDefault();
                        GuestInfo_.GuestInfoMaster.GuestCode = "GI-" + Count;
                        RequestNumber = GuestInfo_.GuestInfoMaster.GuestCode;
                    }
                    if (!string.IsNullOrEmpty(GuestInfo_.PictureSrc))
                    {
                        string[] imageUrl;
                        imageUrl = GuestInfo_.PictureSrc.Split(',');
                        string[] imageUrlSplit = imageUrl[0].Split(':', '/', ';');
                        byte[] data = Convert.FromBase64String(imageUrl[1]);
                        var path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "ProfilePicture/";
                        var fileName = DateTime.Now.ToString("ddMMyyyHmmss") + '.' + imageUrlSplit[2];
                        if (!System.IO.Directory.Exists(path))
                        {
                            System.IO.Directory.CreateDirectory(path);
                        }
                        System.IO.File.WriteAllBytes(path + fileName, data);
                        GuestInfo_.GuestInfoMaster.GuestProfilePictureURL = "/Files/ProfilePicture/" + fileName;
                    }
                    var IsExist_GuestInfoMasters = context.GuestInfoMasters.Where(x => x.GuestInfoID == GuestInfo_.GuestInfoMaster.GuestInfoID).FirstOrDefault();
                    if (IsExist_GuestInfoMasters == null)
                    {
                        if (GuestInfo_.GuestInfoType == "1")
                        {
                            GuestInfo_.GuestInfoMaster.GuestInfoTypes = "Ummul Kitab Guest";
                        }
                        else
                        {
                            GuestInfo_.GuestInfoMaster.GuestInfoTypes = "Jamia Guest";
                        }
                        GuestInfo_.GuestInfoMaster.CreatedAt = DateTime.Now;
                        GuestInfo_.GuestInfoMaster.CreatedBy = UserId;
                        GuestInfo_.GuestInfoMaster.IsDeleted = false;
                        context.GuestInfoMasters.Add(GuestInfo_.GuestInfoMaster);
                        context.SaveChanges();
                        OutputId.Value = GuestInfo_.GuestInfoMaster.GuestInfoID;                      
                    }
                    else
                    {
                        if (GuestInfo_.GuestInfoType == "1")
                        {
                            IsExist_GuestInfoMasters.GuestInfoTypes = "Ummul Kitab Guest";
                        }
                        else
                        {
                            IsExist_GuestInfoMasters.GuestInfoTypes = "Jamia Guest";
                        }
                        IsExist_GuestInfoMasters.ModifiedAt = DateTime.Now;
                        IsExist_GuestInfoMasters.ModifiedBy = UserId;
                        IsExist_GuestInfoMasters.GuestPhoneNumber = GuestInfo_.GuestInfoMaster.GuestPhoneNumber;
                        IsExist_GuestInfoMasters.GuestNIC = GuestInfo_.GuestInfoMaster.GuestNIC;
                        IsExist_GuestInfoMasters.GuestName = GuestInfo_.GuestInfoMaster.GuestName;
                        IsExist_GuestInfoMasters.GuestFatherName = GuestInfo_.GuestInfoMaster.GuestFatherName;
                        IsExist_GuestInfoMasters.GuestAddress = GuestInfo_.GuestInfoMaster.GuestAddress;
                        IsExist_GuestInfoMasters.CityName = GuestInfo_.GuestInfoMaster.CityName;
                        IsExist_GuestInfoMasters.GuestArrivalDate = GuestInfo_.GuestInfoMaster.GuestArrivalDate;
                        IsExist_GuestInfoMasters.GuestReturnDate = GuestInfo_.GuestInfoMaster.GuestReturnDate;
                        IsExist_GuestInfoMasters.HostName = GuestInfo_.GuestInfoMaster.HostName;
                        IsExist_GuestInfoMasters.GuestGoodTrust = GuestInfo_.GuestInfoMaster.GuestGoodTrust;
                        IsExist_GuestInfoMasters.GuestEducation = GuestInfo_.GuestInfoMaster.GuestEducation;
                        IsExist_GuestInfoMasters.GuestProfession = GuestInfo_.GuestInfoMaster.GuestProfession;
                        IsExist_GuestInfoMasters.GuestEquipmentIncluded = GuestInfo_.GuestInfoMaster.GuestEquipmentIncluded;                       
                        context.SaveChanges();
                        OutputId.Value = GuestInfo_.GuestInfoMaster.GuestInfoID;

                    }                   
                    var IsExist_GuestInfoDeatils = context.GuestInfoDetails.Where(x => x.GuestInfoID == (int)OutputId.Value && x.IsDeleted == false).ToList();
                    if (IsExist_GuestInfoDeatils.Count == 0)
                    {
                        for (int i = 0; i < GuestInfo_.GuestInfoDetails.Count; i++)
                        {
                            GuestInfo_.GuestInfoDetails[i].GuestInfoID = (int)OutputId.Value;
                            GuestInfo_.GuestInfoDetails[i].CreatedAt = DateTime.Now;
                            GuestInfo_.GuestInfoDetails[i].CreatedBy = UserId;
                            GuestInfo_.GuestInfoDetails[i].IsDeleted = false;
                            context.GuestInfoDetails.Add(GuestInfo_.GuestInfoDetails[i]);
                            context.SaveChanges();
                        }
                    }
                    else
                    {
                        for (int i = 0; i < GuestInfo_.GuestInfoDetails.Count; i++)
                        {
                            if (GuestInfo_.GuestInfoDetails[i].GuestInfoDetailID != 0)
                            {
                                int IsExist_id = GuestInfo_.GuestInfoDetails[i].GuestInfoDetailID;
                                var IsExist_ = context.GuestInfoDetails.Where(x => x.GuestInfoDetailID == IsExist_id && x.IsDeleted ==false).FirstOrDefault();
                                if (IsExist_ != null)
                                {
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.IsDeleted = false;
                                    IsExist_.GuestRelationShip = GuestInfo_.GuestInfoDetails[i].GuestRelationShip;
                                    IsExist_.GuestRelationShipName = GuestInfo_.GuestInfoDetails[i].GuestRelationShipName;
                                    IsExist_.GuestRelationShipFatherName = GuestInfo_.GuestInfoDetails[i].GuestRelationShipFatherName;
                                    IsExist_.GuestRelationShipCityName = GuestInfo_.GuestInfoDetails[i].GuestRelationShipCityName;

                                    context.SaveChanges();
                                }
                                else
                                {
                                    //GuestInfo_.GuestInfoDetails[i].GuestInfoID = (int)OutputId.Value;
                                    //GuestInfo_.GuestInfoDetails[i].CreatedAt = DateTime.Now;
                                    //GuestInfo_.GuestInfoDetails[i].CreatedBy = UserId;
                                    //GuestInfo_.GuestInfoDetails[i].IsDeleted = false;
                                    //context.GuestInfoDetails.Add(GuestInfo_.GuestInfoDetails[i]);
                                    //context.SaveChanges();
                                }
                            } 
                            else
                            {
                                {
                                    GuestInfo_.GuestInfoDetails[i].GuestInfoID = (int)OutputId.Value;
                                    GuestInfo_.GuestInfoDetails[i].CreatedAt = DateTime.Now;
                                    GuestInfo_.GuestInfoDetails[i].CreatedBy = UserId;
                                    GuestInfo_.GuestInfoDetails[i].IsDeleted = false;
                                    context.GuestInfoDetails.Add(GuestInfo_.GuestInfoDetails[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                    }

                    var IsExist_GuestInfoItemDeatils = context.GuestInfoItemDeatils.Where(x => x.GuestInfoID == (int)OutputId.Value && x.IsDeleted == false).ToList();
                    if (IsExist_GuestInfoItemDeatils.Count == 0)
                    {
                        for (int i = 0; i < GuestInfo_.GuestInfoItemDeatils.Count; i++)
                        {
                            GuestInfo_.GuestInfoItemDeatils[i].GuestInfoID = (int)OutputId.Value;
                            GuestInfo_.GuestInfoItemDeatils[i].CreatedAt = DateTime.Now;
                            GuestInfo_.GuestInfoItemDeatils[i].CreatedBy = UserId;
                            GuestInfo_.GuestInfoItemDeatils[i].IsDeleted = false;
                            context.GuestInfoItemDeatils.Add(GuestInfo_.GuestInfoItemDeatils[i]);
                            context.SaveChanges();
                        }
                    }
                    else
                    {
                        for (int i = 0; i < GuestInfo_.GuestInfoItemDeatils.Count; i++)
                        {
                            if (GuestInfo_.GuestInfoItemDeatils[i].GuestInfoItemDetailID != 0)
                            {
                                int IsExist_id = GuestInfo_.GuestInfoItemDeatils[i].GuestInfoItemDetailID;
                                var IsExist_ = context.GuestInfoItemDeatils.Where(x => x.GuestInfoItemDetailID == IsExist_id && x.IsDeleted ==false).FirstOrDefault();
                                if (IsExist_ != null)
                                {
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.IsDeleted = false;
                                    IsExist_.GuestInfoItemName = GuestInfo_.GuestInfoItemDeatils[i].GuestInfoItemName;
                                    IsExist_.GuestInfoQuantity = GuestInfo_.GuestInfoItemDeatils[i].GuestInfoQuantity;
                                    IsExist_.IsGoodTrust = GuestInfo_.GuestInfoItemDeatils[i].IsGoodTrust;
                                    IsExist_.IsEquipmentIncluded = GuestInfo_.GuestInfoItemDeatils[i].IsEquipmentIncluded;
                                    context.SaveChanges();
                                }
                                else
                                {
                                    //GuestInfo_.GuestInfoItemDeatils[i].GuestInfoID = (int)OutputId.Value;
                                    //GuestInfo_.GuestInfoItemDeatils[i].CreatedAt = DateTime.Now;
                                    //GuestInfo_.GuestInfoItemDeatils[i].CreatedBy = UserId;
                                    //GuestInfo_.GuestInfoItemDeatils[i].IsDeleted = false;
                                    //context.GuestInfoItemDeatils.Add(GuestInfo_.GuestInfoItemDeatils[i]);
                                    //context.SaveChanges();
                                }
                            }  
                            else
                            {
                                {
                                    GuestInfo_.GuestInfoItemDeatils[i].GuestInfoID = (int)OutputId.Value;
                                    GuestInfo_.GuestInfoItemDeatils[i].CreatedAt = DateTime.Now;
                                    GuestInfo_.GuestInfoItemDeatils[i].CreatedBy = UserId;
                                    GuestInfo_.GuestInfoItemDeatils[i].IsDeleted = false;
                                    context.GuestInfoItemDeatils.Add(GuestInfo_.GuestInfoItemDeatils[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                    }

                }
                return (int)OutputId.Value;
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetGuestInfoCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetGuestInfoCount().FirstOrDefault();
                    var GICode = "GI-" + List;
                    return GICode;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.SMS_GetAllGuestInfoDetail_Result> GetAllGuestInfoDetail(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllGuestInfoDetail_Result>();
                    List = context.SMS_GetAllGuestInfoDetail().Where(x => x.GuestInfoID == id).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllGuestInfoMaster_Result> GetAllGuestInfoMaster()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllGuestInfoMaster_Result>();
                    List = context.SMS_GetAllGuestInfoMaster().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.GuestInfoMaster GetGuestInfoMasterbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.GuestInfoMasters.Where(x => x.GuestInfoID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteGuestInfo(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.GuestInfoMasters.Where(x => x.GuestInfoID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteEGuestInfoDetailItem(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.GuestInfoDetails.Where(x => x.GuestInfoDetailID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool UpdateApprovalPriorityWises(int DetailId, string EmpWorkDailyBasisApproval, string Priority, string PerformanceStatus, string NatureWork, string DurationTime, string DateStartDuration, string DateEndDuration)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objMaster = context.EmployeeWorkOnDailyBasisDetails.Where(x => x.EmployeeWorkOnDailyBasisDetailID == DetailId).ToList();
                    foreach (var item in objMaster)
                    {
                        item.EmpWorkDailyBasisApproval = EmpWorkDailyBasisApproval;
                        item.EmpWorkDailyBasisPriority = Priority;
                        item.EmpWorkDailyBasisPerformanceStatus = PerformanceStatus;
                        item.EmpWorkDailyBasisNatureWork = NatureWork;
                        item.EmpWorkDailyBasisDurationTime = DurationTime;
                        item.EmpWorkDailyBasisStartDate = string.IsNullOrEmpty(DateStartDuration) ? (DateTime?)null : Convert.ToDateTime(DateStartDuration);
                        item.EmpWorkDailyBasisEndDate = string.IsNullOrEmpty(DateEndDuration) ? (DateTime?)null : Convert.ToDateTime(DateEndDuration);

                        context.SaveChanges();
                    }
                    return true;

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.Module.VisitorInfo.GuestInfo GetGuestInfoDetailsbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GuestInfoMasters = (from a in context.GuestInfoMasters
                                         where a.GuestInfoID == id && a.IsDeleted == false
                                         select a).FirstOrDefault();

                    var GuestInfoDetails = (from a in context.GuestInfoDetails
                                                             where a.GuestInfoID == id && a.IsDeleted == false
                                            select a).ToList();
                    if (GuestInfoDetails.Count == 0) { GuestInfoDetails = null; }

                    var GuestInfoItemDeatils = (from a in context.GuestInfoItemDeatils
                                                   where a.GuestInfoID == id && a.IsDeleted == false
                                                select a).ToList();
                    if (GuestInfoItemDeatils.Count == 0) { GuestInfoItemDeatils = null; }

                    

                    var model = new BusinessObject.Module.VisitorInfo.GuestInfo
                    {
                        GuestInfoMaster = GuestInfoMasters,
                        GuestInfoDetails = GuestInfoDetails,
                        GuestInfoItemDeatils = GuestInfoItemDeatils,                        
                    };

                    return model;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteGuestInfoItemDeatil(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.GuestInfoItemDeatils.Where(x => x.GuestInfoItemDetailID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool DeleteGuestInfoDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.GuestInfoDetails.Where(x => x.GuestInfoDetailID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Worker Leaves

        public new string GetWorkerLeavesCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetWorkerLeavesInfoCount().FirstOrDefault();
                    var StuId = "WLeave-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        protected long UpdateWorkerLeavesInfo(BusinessObject.Module.VisitorInfo.WorkerLeavesInfo WorkerInfo_, int UserId)
        {
            try
            {

                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(long));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExist_WorkerLeavesInfoMasters = context.WorkerLeavesInfoes.Where(x => x.WorkerLeavesInfoID == WorkerInfo_.WorkerLeavesInfoMasters.WorkerLeavesInfoID).FirstOrDefault();
                    if (IsExist_WorkerLeavesInfoMasters == null)
                    {

                        WorkerInfo_.WorkerLeavesInfoMasters.DateLeaveFrom = DateTime.ParseExact(WorkerInfo_.DateLeaveFrom, "dd/MM/yyyy hh:mm:ss tt", CultureInfo.GetCultureInfo("en-US"));
                        WorkerInfo_.WorkerLeavesInfoMasters.DateLeaveTo = DateTime.ParseExact(WorkerInfo_.DateLeaveTo, "dd/MM/yyyy hh:mm:ss tt", CultureInfo.GetCultureInfo("en-US"));
                        WorkerInfo_.WorkerLeavesInfoMasters.DepartureDate = DateTime.ParseExact(WorkerInfo_.DepartureDate, "dd/MM/yyyy hh:mm:ss tt", CultureInfo.GetCultureInfo("en-US"));
                        WorkerInfo_.WorkerLeavesInfoMasters.ReturnDate = DateTime.ParseExact(WorkerInfo_.ReturnDate, "dd/MM/yyyy hh:mm:ss tt", CultureInfo.GetCultureInfo("en-US"));

                        WorkerInfo_.WorkerLeavesInfoMasters.CreatedAt = DateTime.Now;
                        WorkerInfo_.WorkerLeavesInfoMasters.CreatedBy = UserId;
                        WorkerInfo_.WorkerLeavesInfoMasters.IsDeleted = false;
                        context.WorkerLeavesInfoes.Add(WorkerInfo_.WorkerLeavesInfoMasters);
                        context.SaveChanges();
                        OutputId.Value = WorkerInfo_.WorkerLeavesInfoMasters.WorkerLeavesInfoID;
                    }

                    else
                    {
                        ///*WorkerInfo_.DateLeaveFrom = WorkerInfo_.DateLeaveFrom.Substring(0, 15) + " " + WorkerInfo_.DateLeaveFrom.Substring(16 */
                        //+3);
                        //WorkerInfo_.DateLeaveTo = WorkerInfo_.DateLeaveTo.Substring(0, 15) + " " + WorkerInfo_.DateLeaveTo.Substring(16 + 3);
                        ///*WorkerInfo_.DepartureDate = WorkerInfo_.DepartureDate.Substring(0, 15) + " " + WorkerInfo_.DepartureDate.Substring(16 */
                        //+3);
                        //WorkerInfo_.ReturnDate = WorkerInfo_.ReturnDate.Substring(0, 15) + " " + WorkerInfo_.ReturnDate.Substring(16 + 3);


                        IsExist_WorkerLeavesInfoMasters.CardNumber = WorkerInfo_.WorkerLeavesInfoMasters.CardNumber;
                        IsExist_WorkerLeavesInfoMasters.WorkerCode = WorkerInfo_.WorkerLeavesInfoMasters.WorkerCode;
                        IsExist_WorkerLeavesInfoMasters.WorkerName = WorkerInfo_.WorkerLeavesInfoMasters.WorkerName;
                        IsExist_WorkerLeavesInfoMasters.DepartmentID = WorkerInfo_.WorkerLeavesInfoMasters.DepartmentID;
                        IsExist_WorkerLeavesInfoMasters.DateLeaveFrom = DateTime.ParseExact(WorkerInfo_.DateLeaveFrom, "dd/MM/yyyy hh:mm:ss tt", CultureInfo.GetCultureInfo("en-US"));
                        IsExist_WorkerLeavesInfoMasters.DateLeaveTo = DateTime.ParseExact(WorkerInfo_.DateLeaveTo, "dd/MM/yyyy hh:mm:ss tt", CultureInfo.GetCultureInfo("en-US"));
                        IsExist_WorkerLeavesInfoMasters.DepartureDate = DateTime.ParseExact(WorkerInfo_.DepartureDate, "dd/MM/yyyy hh:mm:ss tt", CultureInfo.GetCultureInfo("en-US"));
                        IsExist_WorkerLeavesInfoMasters.ReturnDate = DateTime.ParseExact(WorkerInfo_.ReturnDate, "dd/MM/yyyy hh:mm:ss tt", CultureInfo.GetCultureInfo("en-US"));

                        IsExist_WorkerLeavesInfoMasters.PermissionName = WorkerInfo_.WorkerLeavesInfoMasters.PermissionName;
                        IsExist_WorkerLeavesInfoMasters.Purpose = WorkerInfo_.WorkerLeavesInfoMasters.Purpose;
                        IsExist_WorkerLeavesInfoMasters.Remarks = WorkerInfo_.WorkerLeavesInfoMasters.Remarks;
                                                                                                                        
                        IsExist_WorkerLeavesInfoMasters.ModifiedAt = DateTime.Now;
                        IsExist_WorkerLeavesInfoMasters.ModifiedBy = UserId;
                        context.SaveChanges();
                        OutputId.Value = WorkerInfo_.WorkerLeavesInfoMasters.WorkerLeavesInfoID;
                    }

                    var IsExist_WorkerLeavesInfoDeatils = context.WorkerLeavesInfoDetails.Where(x => x.WorkerLeavesInfoID == (long)OutputId.Value && x.IsDeleted == false).ToList();
                    if (IsExist_WorkerLeavesInfoDeatils.Count == 0)
                    {
                        for (int i = 0; i < WorkerInfo_.WorkerLeavesInfoDetails.Count; i++)
                        {
                            WorkerInfo_.WorkerLeavesInfoDetails[i].WorkerLeavesInfoID = (long)OutputId.Value;
                            WorkerInfo_.WorkerLeavesInfoDetails[i].CreatedAt = DateTime.Now;
                            WorkerInfo_.WorkerLeavesInfoDetails[i].CreatedBy = UserId;
                            WorkerInfo_.WorkerLeavesInfoDetails[i].IsDeleted = false;
                            context.WorkerLeavesInfoDetails.Add(WorkerInfo_.WorkerLeavesInfoDetails[i]);
                            context.SaveChanges();
                        }
                    }
                    else
                    {
                        for (int i = 0; i < WorkerInfo_.WorkerLeavesInfoDetails.Count; i++)
                        {
                            if (WorkerInfo_.WorkerLeavesInfoDetails[i].WorkerLeavesDetailID != 0)
                            {
                                long IsExist_id = WorkerInfo_.WorkerLeavesInfoDetails[i].WorkerLeavesDetailID;
                                var IsExist_ = context.WorkerLeavesInfoDetails.Where(x => x.WorkerLeavesDetailID == IsExist_id && x.IsDeleted == false).FirstOrDefault();
                                if (IsExist_ != null)
                                {
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.IsDeleted = false;
                                    IsExist_.WorkerRelationShip = WorkerInfo_.WorkerLeavesInfoDetails[i].WorkerRelationShip;
                                    IsExist_.WorkerRelationShipName = WorkerInfo_.WorkerLeavesInfoDetails[i].WorkerRelationShipName;
                                    IsExist_.WorkerRelationShipFatherName = WorkerInfo_.WorkerLeavesInfoDetails[i].WorkerRelationShipFatherName;
                                    IsExist_.WorkerRelationShipCityName = WorkerInfo_.WorkerLeavesInfoDetails[i].WorkerRelationShipCityName;

                                    context.SaveChanges();
                                }
                                else
                                {
                                    //WorkerInfo_.WorkerLeavesInfoDetails[i].WorkerLeavesInfoID = (int)OutputId.Value;
                                    //WorkerInfo_.WorkerLeavesInfoDetails[i].CreatedAt = DateTime.Now;
                                    //WorkerInfo_.WorkerLeavesInfoDetails[i].CreatedBy = UserId;
                                    //WorkerInfo_.WorkerLeavesInfoDetails[i].IsDeleted = false;
                                    //context.WorkerLeavesInfoDetails.Add(WorkerInfo_.WorkerLeavesInfoDetails[i]);
                                    //context.SaveChanges();
                                }
                            }
                            else
                            {
                                {
                                    WorkerInfo_.WorkerLeavesInfoDetails[i].WorkerLeavesInfoID = (long)OutputId.Value;
                                    WorkerInfo_.WorkerLeavesInfoDetails[i].CreatedAt = DateTime.Now;
                                    WorkerInfo_.WorkerLeavesInfoDetails[i].CreatedBy = UserId;
                                    WorkerInfo_.WorkerLeavesInfoDetails[i].IsDeleted = false;
                                    context.WorkerLeavesInfoDetails.Add(WorkerInfo_.WorkerLeavesInfoDetails[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                    }

                    var IsExist_WorkerLeavesInfoItemDeatils = context.WorkerLeavesItemDeatils.Where(x => x.WorkerLeavesInfoID == (long)OutputId.Value && x.IsDeleted == false).ToList();
                    if (IsExist_WorkerLeavesInfoItemDeatils.Count == 0)
                    {
                        for (int i = 0; i < WorkerInfo_.WorkerLeavesInfoItemDeatils.Count; i++)
                        {
                            WorkerInfo_.WorkerLeavesInfoItemDeatils[i].WorkerLeavesInfoID = (long)OutputId.Value;
                            WorkerInfo_.WorkerLeavesInfoItemDeatils[i].CreatedAt = DateTime.Now;
                            WorkerInfo_.WorkerLeavesInfoItemDeatils[i].CreatedBy = UserId;
                            WorkerInfo_.WorkerLeavesInfoItemDeatils[i].IsDeleted = false;
                            context.WorkerLeavesItemDeatils.Add(WorkerInfo_.WorkerLeavesInfoItemDeatils[i]);
                            context.SaveChanges();
                        }
                    }
                    else
                    {
                        for (int i = 0; i < WorkerInfo_.WorkerLeavesInfoItemDeatils.Count; i++)
                        {
                            if (WorkerInfo_.WorkerLeavesInfoItemDeatils[i].WorkerLeavesItemDetailID != 0)
                            {
                                long IsExist_id = WorkerInfo_.WorkerLeavesInfoItemDeatils[i].WorkerLeavesItemDetailID;
                                var IsExist_ = context.WorkerLeavesItemDeatils.Where(x => x.WorkerLeavesItemDetailID == IsExist_id && x.IsDeleted == false).FirstOrDefault();
                                if (IsExist_ != null)
                                {
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.IsDeleted = false;
                                    IsExist_.WorkerLeavesItemName = WorkerInfo_.WorkerLeavesInfoItemDeatils[i].WorkerLeavesItemName;
                                    IsExist_.WorkerLeavesQuantity = WorkerInfo_.WorkerLeavesInfoItemDeatils[i].WorkerLeavesQuantity;
                                    IsExist_.IsGoodTrust = WorkerInfo_.WorkerLeavesInfoItemDeatils[i].IsGoodTrust;
                                    IsExist_.IsEquipmentIncluded = WorkerInfo_.WorkerLeavesInfoItemDeatils[i].IsEquipmentIncluded;
                                    context.SaveChanges();
                                }
                                else
                                {
                                    //WorkerInfo_.WorkerLeavesInfoItemDeatils[i].WorkerLeavesInfoID = (int)OutputId.Value;
                                    //WorkerInfo_.WorkerLeavesInfoItemDeatils[i].CreatedAt = DateTime.Now;
                                    //WorkerInfo_.WorkerLeavesInfoItemDeatils[i].CreatedBy = UserId;
                                    //WorkerInfo_.WorkerLeavesInfoItemDeatils[i].IsDeleted = false;
                                    //context.WorkerLeavesInfoItemDeatils.Add(WorkerInfo_.WorkerLeavesInfoItemDeatils[i]);
                                    //context.SaveChanges();
                                }
                            }
                            else
                            {
                                {
                                    WorkerInfo_.WorkerLeavesInfoItemDeatils[i].WorkerLeavesInfoID = (long)OutputId.Value;
                                    WorkerInfo_.WorkerLeavesInfoItemDeatils[i].CreatedAt = DateTime.Now;
                                    WorkerInfo_.WorkerLeavesInfoItemDeatils[i].CreatedBy = UserId;
                                    WorkerInfo_.WorkerLeavesInfoItemDeatils[i].IsDeleted = false;
                                    context.WorkerLeavesItemDeatils.Add(WorkerInfo_.WorkerLeavesInfoItemDeatils[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                    }

                }
                return (long)OutputId.Value;
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }

        }      

        public Entity.WorkerLeavesInfo GetWorkerLeavesbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.WorkerLeavesInfoes.Where(x => x.WorkerLeavesInfoID == id).FirstOrDefault();
                    return List;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllWorkerLeavesInfo_Result> GetAllWorkerLeavesInfo()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {                   
                    var List = new List<Entity.SMS_GetAllWorkerLeavesInfo_Result>();                  
                    List = context.SMS_GetAllWorkerLeavesInfo().ToList();                    
                    return List;
                }

            }

            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteWorkerLeaves(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objStdLeaves = context.WorkerLeavesInfoes.Where(x => x.WorkerLeavesInfoID == Id).FirstOrDefault();
                    objStdLeaves.IsDeleted = true;
                    context.SaveChanges();
                    return true;

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool DeleteWorkerLeavesInfoItemDeatil(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.WorkerLeavesItemDeatils.Where(x => x.WorkerLeavesItemDetailID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool DeleteWorkerLeavesInfoDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.WorkerLeavesInfoDetails.Where(x => x.WorkerLeavesDetailID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.Module.VisitorInfo.WorkerLeavesInfo GetWorkerLeavesInfoDetailsbyId(long? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var WorkerLeavesInfoMasters = (from a in context.WorkerLeavesInfoes
                                                    where a.WorkerLeavesInfoID == id && a.IsDeleted == false
                                                    select a).FirstOrDefault();

                    var WorkerLeavesInfoDetails = (from a in context.WorkerLeavesInfoDetails
                                                    where a.WorkerLeavesInfoID == id && a.IsDeleted == false
                                                    select a).ToList();
                    if (WorkerLeavesInfoDetails.Count == 0) { WorkerLeavesInfoDetails = null; }

                    var WorkerLeavesInfoItemDeatils = (from a in context.WorkerLeavesItemDeatils
                                                        where a.WorkerLeavesInfoID == id && a.IsDeleted == false
                                                        select a).ToList();
                    if (WorkerLeavesInfoItemDeatils.Count == 0) { WorkerLeavesInfoItemDeatils = null; }



                    var model = new BusinessObject.Module.VisitorInfo.WorkerLeavesInfo
                    {
                        WorkerLeavesInfoMasters = WorkerLeavesInfoMasters,
                        WorkerLeavesInfoDetails = WorkerLeavesInfoDetails,
                        WorkerLeavesInfoItemDeatils = WorkerLeavesInfoItemDeatils,
                    };

                    return model;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion

        #region In Out Record

        protected int UpdateInOutRecordDetail(BusinessObject.Module.VisitorInfo.InOutRecordsInfo InOutRecordsInfo_, int UserId)
        {
            
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                                      
                    var IsExist_InOutRecordMasterss = context.InOutRecordMasters.Where(x => x.InOutRecordID == InOutRecordsInfo_.InOutRecordMasters.InOutRecordID).FirstOrDefault();
                    if (IsExist_InOutRecordMasterss == null)
                    {
                        if(InOutRecordsInfo_.InOutRecordStatusType == "1")
                        {
                            InOutRecordsInfo_.InOutRecordMasters.InOutRecordStatusType = "Arrival";
                        }
                        else
                        {
                            InOutRecordsInfo_.InOutRecordMasters.InOutRecordStatusType = "Exit";
                        }
                        if (InOutRecordsInfo_.InOutRecordStatusAffairs == "1")
                        {
                            InOutRecordsInfo_.InOutRecordMasters.InOutRecordStatusAffairs = "PersonalesAffairs";
                        }
                        else
                        {
                            InOutRecordsInfo_.InOutRecordMasters.InOutRecordStatusAffairs = "AdministrativosAffairs";
                        }
                        InOutRecordsInfo_.InOutRecordMasters.CreatedDate = DateTime.Now;
                        InOutRecordsInfo_.InOutRecordMasters.CreatedBy = UserId;
                        InOutRecordsInfo_.InOutRecordMasters.IsDeleted = false;
                        context.InOutRecordMasters.Add(InOutRecordsInfo_.InOutRecordMasters);
                        context.SaveChanges();
                        OutputId.Value = InOutRecordsInfo_.InOutRecordMasters.InOutRecordID;
                        return 1;
                    }
                    else
                    {
                        IsExist_InOutRecordMasterss.ModifiedDate = DateTime.Now;
                        IsExist_InOutRecordMasterss.ModifiedBy = UserId;
                        IsExist_InOutRecordMasterss.InOutRecordCardNumber = InOutRecordsInfo_.InOutRecordMasters.InOutRecordCardNumber;
                        IsExist_InOutRecordMasterss.InOutRecordStatusType = InOutRecordsInfo_.InOutRecordMasters.InOutRecordStatusType;
                        IsExist_InOutRecordMasterss.InOutRecordName = InOutRecordsInfo_.InOutRecordMasters.InOutRecordName;
                        IsExist_InOutRecordMasterss.InOutRecordCode = InOutRecordsInfo_.InOutRecordMasters.InOutRecordCode;
                        IsExist_InOutRecordMasterss.InOutRecordDataType = InOutRecordsInfo_.InOutRecordMasters.InOutRecordDataType;
                        IsExist_InOutRecordMasterss.InOutRecordDeptName = InOutRecordsInfo_.InOutRecordMasters.InOutRecordDeptName;
                        IsExist_InOutRecordMasterss.InOutRecordStatusAffairs = InOutRecordsInfo_.InOutRecordMasters.InOutRecordStatusAffairs;
                        context.SaveChanges();
                        OutputId.Value = InOutRecordsInfo_.InOutRecordMasters.InOutRecordID;
                        return 2;
                    }                   
                }               
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetInOutRecordCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetInOutRecordMasterCount().FirstOrDefault();
                    var GICode = "IN/OUT-" + List;
                    return GICode;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.SMS_GetAllInOutRecordMasteDetail_Result> GetAllInOutRecordMasteDetail()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllInOutRecordMasteDetail_Result>();
                    List = context.SMS_GetAllInOutRecordMasteDetail().Where(x=> x.IsDeleted == false).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.InOutRecordMaster GetInOutRecordInfoMasterbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.InOutRecordMasters.Where(x => x.InOutRecordID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteInOutRecordInfoDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.InOutRecordMasters.Where(x => x.InOutRecordID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Craftsman Info

        protected int UpdateCraftsmanInfoDetail(BusinessObject.Module.VisitorInfo.CraftsmanInfo CraftsmanInfo_, int UserId, out string RequestNumber)
        {
            RequestNumber = "";
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExistPOM = context.CraftsmanInfoMasters.Where(x => x.CraftsmanCode == CraftsmanInfo_.CraftsmanInfoMaster.CraftsmanCode && x.CreatedBy != UserId).FirstOrDefault();
                    //var IsExistPOD = context.EmployeeWorkOnDailyBasisDetails.Where(x => x.EmployeeWorkOnDailyBasisMasterID == IsExistPOM.EmployeeWorkOnDailyBasisMasterID).ToList();
                    if (IsExistPOM != null)
                    {
                        var Count = context.SMS_GetCraftsmanInfoCount().FirstOrDefault();
                        CraftsmanInfo_.CraftsmanInfoMaster.CraftsmanCode = "CMI-" + Count;
                        RequestNumber = CraftsmanInfo_.CraftsmanInfoMaster.CraftsmanCode;
                    }
                    if (!string.IsNullOrEmpty(CraftsmanInfo_.PictureSrc))
                    {
                        string[] imageUrl;
                        imageUrl = CraftsmanInfo_.PictureSrc.Split(',');
                        string[] imageUrlSplit = imageUrl[0].Split(':', '/', ';');
                        byte[] data = Convert.FromBase64String(imageUrl[1]);
                        var path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "ProfilePicture/";
                        var fileName = DateTime.Now.ToString("ddMMyyyHmmss") + '.' + imageUrlSplit[2];
                        if (!System.IO.Directory.Exists(path))
                        {
                            System.IO.Directory.CreateDirectory(path);
                        }
                        System.IO.File.WriteAllBytes(path + fileName, data);
                        CraftsmanInfo_.CraftsmanInfoMaster.CraftsmanProfilePictureURL = "/Files/ProfilePicture/" + fileName;
                    }
                    var IsExist_CraftsmanInfoMasters = context.CraftsmanInfoMasters.Where(x => x.CraftsmanInfoID == CraftsmanInfo_.CraftsmanInfoMaster.CraftsmanInfoID).FirstOrDefault();
                    if (IsExist_CraftsmanInfoMasters == null)
                    {
                        CraftsmanInfo_.CraftsmanInfoMaster.CreatedAt = DateTime.Now;
                        CraftsmanInfo_.CraftsmanInfoMaster.CreatedBy = UserId;
                        CraftsmanInfo_.CraftsmanInfoMaster.IsDeleted = false;
                        context.CraftsmanInfoMasters.Add(CraftsmanInfo_.CraftsmanInfoMaster);
                        context.SaveChanges();
                        OutputId.Value = CraftsmanInfo_.CraftsmanInfoMaster.CraftsmanInfoID;
                    }
                    else
                    {
                        IsExist_CraftsmanInfoMasters.ModifiedAt = DateTime.Now;
                        IsExist_CraftsmanInfoMasters.ModifiedBy = UserId;
                        IsExist_CraftsmanInfoMasters.CraftsmanPhoneNumber = CraftsmanInfo_.CraftsmanInfoMaster.CraftsmanPhoneNumber;
                        IsExist_CraftsmanInfoMasters.CraftsmanNIC = CraftsmanInfo_.CraftsmanInfoMaster.CraftsmanNIC;
                        IsExist_CraftsmanInfoMasters.ContractorName = CraftsmanInfo_.CraftsmanInfoMaster.ContractorName;
                        ;
                        IsExist_CraftsmanInfoMasters.CraftsmanFatherName = CraftsmanInfo_.CraftsmanInfoMaster.CraftsmanFatherName;
                        IsExist_CraftsmanInfoMasters.CraftsmanAddress = CraftsmanInfo_.CraftsmanInfoMaster.CraftsmanAddress;
                        IsExist_CraftsmanInfoMasters.CityName = CraftsmanInfo_.CraftsmanInfoMaster.CityName;
                        IsExist_CraftsmanInfoMasters.CraftsmanArrivalDate = CraftsmanInfo_.CraftsmanInfoMaster.CraftsmanArrivalDate;
                        IsExist_CraftsmanInfoMasters.CraftsmanReturnDate = CraftsmanInfo_.CraftsmanInfoMaster.CraftsmanReturnDate;
                        IsExist_CraftsmanInfoMasters.HostName = CraftsmanInfo_.CraftsmanInfoMaster.HostName;
                        IsExist_CraftsmanInfoMasters.CraftsmanGoodTrust = CraftsmanInfo_.CraftsmanInfoMaster.CraftsmanGoodTrust;
                        IsExist_CraftsmanInfoMasters.CraftsmanEquipmentIncluded = CraftsmanInfo_.CraftsmanInfoMaster.CraftsmanEquipmentIncluded;
                        context.SaveChanges();
                        OutputId.Value = CraftsmanInfo_.CraftsmanInfoMaster.CraftsmanInfoID;

                    }
                    var IsExist_CraftsmanInfoDeatils = context.CraftsmanInfoDetails.Where(x => x.CraftsmanInfoID == (int)OutputId.Value && x.IsDeleted == false).ToList();
                    if (IsExist_CraftsmanInfoDeatils.Count == 0)
                    {
                        for (int i = 0; i < CraftsmanInfo_.CraftsmanInfoDetails.Count; i++)
                        {
                            CraftsmanInfo_.CraftsmanInfoDetails[i].CraftsmanInfoID = (int)OutputId.Value;
                            CraftsmanInfo_.CraftsmanInfoDetails[i].CreatedAt = DateTime.Now;
                            CraftsmanInfo_.CraftsmanInfoDetails[i].CreatedBy = UserId;
                            CraftsmanInfo_.CraftsmanInfoDetails[i].IsDeleted = false;
                            context.CraftsmanInfoDetails.Add(CraftsmanInfo_.CraftsmanInfoDetails[i]);
                            context.SaveChanges();
                        }
                    }
                    else
                    {
                        for (int i = 0; i < CraftsmanInfo_.CraftsmanInfoDetails.Count; i++)
                        {
                            if (CraftsmanInfo_.CraftsmanInfoDetails[i].CraftsmanInfoDetailID != 0)
                            {
                                int IsExist_id = CraftsmanInfo_.CraftsmanInfoDetails[i].CraftsmanInfoDetailID;
                                var IsExist_ = context.CraftsmanInfoDetails.Where(x => x.CraftsmanInfoDetailID == IsExist_id && x.IsDeleted == false).FirstOrDefault();
                                if (IsExist_ != null)
                                {
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.IsDeleted = false;
                                    IsExist_.CraftsmanLabourName = CraftsmanInfo_.CraftsmanInfoDetails[i].CraftsmanLabourName;
                                    IsExist_.CraftsmanLabourFatherName = CraftsmanInfo_.CraftsmanInfoDetails[i].CraftsmanLabourFatherName;
                                    IsExist_.CraftsmanLabourPhoneNumber = CraftsmanInfo_.CraftsmanInfoDetails[i].CraftsmanLabourPhoneNumber;
                                    IsExist_.CraftsmanLabourCityName = CraftsmanInfo_.CraftsmanInfoDetails[i].CraftsmanLabourCityName;

                                    context.SaveChanges();
                                }
                                else
                                {
                                    //CraftsmanInfo_.CraftsmanInfoDetails[i].CraftsmanInfoID = (int)OutputId.Value;
                                    //CraftsmanInfo_.CraftsmanInfoDetails[i].CreatedAt = DateTime.Now;
                                    //CraftsmanInfo_.CraftsmanInfoDetails[i].CreatedBy = UserId;
                                    //CraftsmanInfo_.CraftsmanInfoDetails[i].IsDeleted = false;
                                    //context.CraftsmanInfoDetails.Add(CraftsmanInfo_.CraftsmanInfoDetails[i]);
                                    //context.SaveChanges();
                                }
                            }
                            else
                            {
                                {
                                    CraftsmanInfo_.CraftsmanInfoDetails[i].CraftsmanInfoID = (int)OutputId.Value;
                                    CraftsmanInfo_.CraftsmanInfoDetails[i].CreatedAt = DateTime.Now;
                                    CraftsmanInfo_.CraftsmanInfoDetails[i].CreatedBy = UserId;
                                    CraftsmanInfo_.CraftsmanInfoDetails[i].IsDeleted = false;
                                    context.CraftsmanInfoDetails.Add(CraftsmanInfo_.CraftsmanInfoDetails[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                    }

                    var IsExist_CraftsmanInfoItemDeatils = context.CraftsmanInfoItemDeatils.Where(x => x.CraftsmanInfoID == (int)OutputId.Value && x.IsDeleted == false).ToList();
                    if (IsExist_CraftsmanInfoItemDeatils.Count == 0)
                    {
                        for (int i = 0; i < CraftsmanInfo_.CraftsmanInfoItemDeatils.Count; i++)
                        {
                            CraftsmanInfo_.CraftsmanInfoItemDeatils[i].CraftsmanInfoID = (int)OutputId.Value;
                            CraftsmanInfo_.CraftsmanInfoItemDeatils[i].CreatedAt = DateTime.Now;
                            CraftsmanInfo_.CraftsmanInfoItemDeatils[i].CreatedBy = UserId;
                            CraftsmanInfo_.CraftsmanInfoItemDeatils[i].IsDeleted = false;
                            context.CraftsmanInfoItemDeatils.Add(CraftsmanInfo_.CraftsmanInfoItemDeatils[i]);
                            context.SaveChanges();
                        }
                    }
                    else
                    {
                        for (int i = 0; i < CraftsmanInfo_.CraftsmanInfoItemDeatils.Count; i++)
                        {
                            if (CraftsmanInfo_.CraftsmanInfoItemDeatils[i].CraftsmanInfoItemDetailID != 0)
                            {
                                int IsExist_id = CraftsmanInfo_.CraftsmanInfoItemDeatils[i].CraftsmanInfoItemDetailID;
                                var IsExist_ = context.CraftsmanInfoItemDeatils.Where(x => x.CraftsmanInfoItemDetailID == IsExist_id && x.IsDeleted == false).FirstOrDefault();
                                if (IsExist_ != null)
                                {
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.IsDeleted = false;
                                    IsExist_.CraftsmanInfoItemName = CraftsmanInfo_.CraftsmanInfoItemDeatils[i].CraftsmanInfoItemName;
                                    IsExist_.CraftsmanInfoQuantity = CraftsmanInfo_.CraftsmanInfoItemDeatils[i].CraftsmanInfoQuantity;
                                    IsExist_.IsGoodTrust = CraftsmanInfo_.CraftsmanInfoItemDeatils[i].IsGoodTrust;
                                    IsExist_.IsEquipmentIncluded = CraftsmanInfo_.CraftsmanInfoItemDeatils[i].IsEquipmentIncluded;
                                    context.SaveChanges();
                                }
                                else
                                {
                                    //CraftsmanInfo_.CraftsmanInfoItemDeatils[i].CraftsmanInfoID = (int)OutputId.Value;
                                    //CraftsmanInfo_.CraftsmanInfoItemDeatils[i].CreatedAt = DateTime.Now;
                                    //CraftsmanInfo_.CraftsmanInfoItemDeatils[i].CreatedBy = UserId;
                                    //CraftsmanInfo_.CraftsmanInfoItemDeatils[i].IsDeleted = false;
                                    //context.CraftsmanInfoItemDeatils.Add(CraftsmanInfo_.CraftsmanInfoItemDeatils[i]);
                                    //context.SaveChanges();
                                }
                            }
                            else
                            {
                                {
                                    CraftsmanInfo_.CraftsmanInfoItemDeatils[i].CraftsmanInfoID = (int)OutputId.Value;
                                    CraftsmanInfo_.CraftsmanInfoItemDeatils[i].CreatedAt = DateTime.Now;
                                    CraftsmanInfo_.CraftsmanInfoItemDeatils[i].CreatedBy = UserId;
                                    CraftsmanInfo_.CraftsmanInfoItemDeatils[i].IsDeleted = false;
                                    context.CraftsmanInfoItemDeatils.Add(CraftsmanInfo_.CraftsmanInfoItemDeatils[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                    }

                }
                return (int)OutputId.Value;
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetCraftsmanInfoCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetCraftsmanInfoCount().FirstOrDefault();
                    var GICode = "CMI-" + List;
                    return GICode;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.SMS_GetAllCraftsmanInfoDetail_Result> GetAllCraftsmanInfoDetail(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCraftsmanInfoDetail_Result>();
                    List = context.SMS_GetAllCraftsmanInfoDetail().Where(x => x.CraftsmanInfoID == id).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllCraftsmanInfoMaster_Result> GetAllCraftsmanInfoMaster()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCraftsmanInfoMaster_Result>();
                    List = context.SMS_GetAllCraftsmanInfoMaster().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.CraftsmanInfoMaster GetCraftsmanInfoMasterbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.CraftsmanInfoMasters.Where(x => x.CraftsmanInfoID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteCraftsmanInfo(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.CraftsmanInfoMasters.Where(x => x.CraftsmanInfoID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteECraftsmanInfoDetailItem(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.CraftsmanInfoDetails.Where(x => x.CraftsmanInfoDetailID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
     
        public BusinessObject.Module.VisitorInfo.CraftsmanInfo GetCraftsmanInfoDetailsbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var CraftsmanInfoMasters = (from a in context.CraftsmanInfoMasters
                                            where a.CraftsmanInfoID == id && a.IsDeleted == false
                                            select a).FirstOrDefault();

                    var CraftsmanInfoDetails = (from a in context.CraftsmanInfoDetails
                                            where a.CraftsmanInfoID == id && a.IsDeleted == false
                                            select a).ToList();
                    if (CraftsmanInfoDetails.Count == 0) { CraftsmanInfoDetails = null; }

                    var CraftsmanInfoItemDeatils = (from a in context.CraftsmanInfoItemDeatils
                                                where a.CraftsmanInfoID == id && a.IsDeleted == false
                                                select a).ToList();
                    if (CraftsmanInfoItemDeatils.Count == 0) { CraftsmanInfoItemDeatils = null; }



                    var model = new BusinessObject.Module.VisitorInfo.CraftsmanInfo
                    {
                        CraftsmanInfoMaster = CraftsmanInfoMasters,
                        CraftsmanInfoDetails = CraftsmanInfoDetails,
                        CraftsmanInfoItemDeatils = CraftsmanInfoItemDeatils,
                    };

                    return model;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteCraftsmanInfoItemDeatil(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.CraftsmanInfoItemDeatils.Where(x => x.CraftsmanInfoItemDetailID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool DeleteCraftsmanInfoDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.CraftsmanInfoDetails.Where(x => x.CraftsmanInfoDetailID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion
    }
}

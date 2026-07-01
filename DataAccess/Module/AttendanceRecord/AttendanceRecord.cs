using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace DataAccess.Module.AttendanceRecord
{
    public class AttendanceRecord : DataAccess.Base
    {
        private int ReturnType;
        protected int UpdateAttendanceRecordInfoDetail(BusinessObject.Module.AttendanceRecord.AttendanceRecord AttendanceRecord_, int UserId, out int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExist_AttendanceInfo = context.AttendanceMasterRecords.Where(x => x.AttendanceID == AttendanceRecord_.AttendanceMasterRecords.AttendanceID).FirstOrDefault();
                    if (IsExist_AttendanceInfo == null)
                    {

                        AttendanceRecord_.AttendanceMasterRecords.CreatedAt = DateTime.Now;
                        AttendanceRecord_.AttendanceMasterRecords.CreatedBy = UserId;
                        AttendanceRecord_.AttendanceMasterRecords.IsDeleted = false;
                        context.AttendanceMasterRecords.Add(AttendanceRecord_.AttendanceMasterRecords);
                        context.SaveChanges();
                        Id = AttendanceRecord_.AttendanceMasterRecords.AttendanceID;
                        ReturnType = 1;
                        return ReturnType;
                    }
                    else
                    {
                        //for Update

                        IsExist_AttendanceInfo.ModifiedAt = DateTime.Now;
                        IsExist_AttendanceInfo.ModifiedBy = UserId;
                        IsExist_AttendanceInfo.AttendanceDateTime = AttendanceRecord_.AttendanceMasterRecords.AttendanceDateTime;


                        context.SaveChanges();
                        Id = AttendanceRecord_.AttendanceMasterRecords.AttendanceID;
                        ReturnType = 2;
                        return ReturnType;
                        // For Student Update
                    }
                }


            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.Module.AttendanceRecord.AttendanceRecord GetAttendanceRecordDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var AttendanceRecord = new BusinessObject.Module.AttendanceRecord.AttendanceRecord();
                    AttendanceRecord.AttendanceMasterRecords = context.AttendanceMasterRecords.Where(x => x.AttendanceID == id).FirstOrDefault();
                    return AttendanceRecord;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.AttendanceRecord.AttendanceRecord GetAttendanceRecordPreAbsDetailbyId(string id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var AttendancePreAbsRecord = new BusinessObject.Module.AttendanceRecord.AttendanceRecord();
                    AttendancePreAbsRecord.AttendanceMasterRecords = context.AttendanceMasterRecords.Where(x => x.JamiaCode == id).FirstOrDefault();
                    return AttendancePreAbsRecord;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllAttendanceMasterRecordInfo_Result> GetAllAttendanceMasterRecordInfo()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllAttendanceMasterRecordInfo_Result>();
                    List = context.SMS_GetAllAttendanceMasterRecordInfo().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string ImportAttendanceInfoDataSet(DataSet ds, int UserId, string Culture)
        {
            int count = 0;
            using (var context = new Entity.InventoryManagementEntities())
            {
                using (DbContextTransaction dbTran = context.Database.BeginTransaction())
                {
                    try
                    {
                        if (Culture == "en-US" || Culture == "ur-PK")
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                Entity.AttendanceMasterRecord EntyObject = new Entity.AttendanceMasterRecord();
                                EntyObject.DepartmentName = ds.Tables[0].Rows[i][0].ToString();
                                EntyObject.Name = ds.Tables[0].Rows[i][1].ToString();
                                EntyObject.JamiaCode = ds.Tables[0].Rows[i][2].ToString();
                                //EntyObject.AttendanceDateTime = string.IsNullOrEmpty(ds.Tables[0].Rows[i][3].ToString()) ? (DateTime?)null : Convert.ToDateTime(Convert.ToString(ds.Tables[0].Rows[i][3].ToString()).ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
                                EntyObject.AttendanceDateTime = string.IsNullOrEmpty(ds.Tables[0].Rows[i][3].ToString()) ? (DateTime?)null : Convert.ToDateTime(ds.Tables[0].Rows[i][3].ToString());
                                EntyObject.Status = ds.Tables[0].Rows[i][4].ToString();
                                EntyObject.LocationID = string.IsNullOrEmpty(ds.Tables[0].Rows[i][5].ToString()) ? (Int32?)null : Convert.ToInt32(ds.Tables[0].Rows[i][5].ToString());
                                EntyObject.IDNumber = ds.Tables[0].Rows[i][6].ToString();
                                EntyObject.WorkCode = ds.Tables[0].Rows[i][7].ToString();
                                EntyObject.VerifyCode = ds.Tables[0].Rows[i][8].ToString();
                                EntyObject.CardNo = ds.Tables[0].Rows[i][9].ToString();
                                EntyObject.CreatedAt = DateTime.Now;
                                EntyObject.CreatedBy = UserId;
                                EntyObject.IsDeleted = false;
                                context.AttendanceMasterRecords.Add(EntyObject);
                                context.SaveChanges();
                                count += 1;
                            }
                        }
                        else                      
                        {

                        }
                        dbTran.Commit();
                        return count.ToString();
                    }

                    catch (Exception e)
                    {
                        dbTran.Rollback();
                        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                        return string.Empty;
                        //
                    }
                }
            }
        }
        

        protected int UpdateAttendanceRecordPresAbsDetail(BusinessObject.Module.AttendanceRecord.AttendanceRecord AttendanceRecord_, int UserId, out int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExist_AttendanceInfo = context.AttendanceMasterRecords.Where(x => x.AttendanceID == AttendanceRecord_.AttendanceMasterRecords.AttendanceID).FirstOrDefault();
                    if (IsExist_AttendanceInfo == null || IsExist_AttendanceInfo.AttendanceStatus == null)
                    {

                        AttendanceRecord_.AttendanceMasterRecords.CreatedAt = DateTime.Now;
                        AttendanceRecord_.AttendanceMasterRecords.CreatedBy = UserId;
                        AttendanceRecord_.AttendanceMasterRecords.IsDeleted = false;
                        AttendanceRecord_.AttendanceMasterRecords.Status = "C/Out";
                        context.AttendanceMasterRecords.Add(AttendanceRecord_.AttendanceMasterRecords);
                        context.SaveChanges();
                        Id = AttendanceRecord_.AttendanceMasterRecords.AttendanceID;
                        ReturnType = 1;
                        return ReturnType;
                    }
                    else
                    {
                        //for Update

                        IsExist_AttendanceInfo.ModifiedAt = DateTime.Now;
                        IsExist_AttendanceInfo.ModifiedBy = UserId;
                        IsExist_AttendanceInfo.AttendanceStatus = AttendanceRecord_.AttendanceMasterRecords.AttendanceStatus;
                        //IsExist_AttendanceInfo.AttendanceDateTime = AttendanceRecord_.AttendanceMasterRecords.AttendanceDateTime;


                        context.SaveChanges();
                        Id = AttendanceRecord_.AttendanceMasterRecords.AttendanceID;
                        ReturnType = 2;
                        return ReturnType;
                        // For Student Update
                    }
                }


            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<Entity.SMS_GetAllCheckInAttendanceRecordInfo_Result> GetAllCheckInAttendanceRecordInfo(int? month)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCheckInAttendanceRecordInfo_Result>();
                    List = context.SMS_GetAllCheckInAttendanceRecordInfo(month).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public string GetStaffLeaveRecordDetailCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetStaffLeaveRecordDetailCount().FirstOrDefault();
                    var Code = "Leave-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        protected int UpdateStaffLeaveRecordDetail(BusinessObject.Module.AttendanceRecord.AttendanceRecord StaffLeaveRecord_, int UserId, out int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExist_taffLeaveRecordInfo = context.StaffLeaveRecordDetails.Where(x => x.LeaveRecordID == StaffLeaveRecord_.StaffLeaveRecordDetails.LeaveRecordID).FirstOrDefault();
                    if (IsExist_taffLeaveRecordInfo == null)
                    {

                        StaffLeaveRecord_.StaffLeaveRecordDetails.CreatedDate = DateTime.Now;
                        StaffLeaveRecord_.StaffLeaveRecordDetails.CreatedBy = UserId;
                        StaffLeaveRecord_.StaffLeaveRecordDetails.IsDeleted = false;
                        context.StaffLeaveRecordDetails.Add(StaffLeaveRecord_.StaffLeaveRecordDetails);
                        context.SaveChanges();
                        Id = StaffLeaveRecord_.StaffLeaveRecordDetails.LeaveRecordID;
                        ReturnType = 1;
                        return ReturnType;
                    }
                    else
                    {
                        //for Update

                        IsExist_taffLeaveRecordInfo.ModifiedDate = DateTime.Now;
                        IsExist_taffLeaveRecordInfo.ModifiedBy = UserId;
                        IsExist_taffLeaveRecordInfo.LeaveRecordJamiaCode = StaffLeaveRecord_.StaffLeaveRecordDetails.LeaveRecordJamiaCode;
                        IsExist_taffLeaveRecordInfo.LeaveRecordName = StaffLeaveRecord_.StaffLeaveRecordDetails.LeaveRecordName;
                        IsExist_taffLeaveRecordInfo.LeaveRecordDeptTitle = StaffLeaveRecord_.StaffLeaveRecordDetails.LeaveRecordDeptTitle;
                        

                        IsExist_taffLeaveRecordInfo.LeaveStartDate = StaffLeaveRecord_.StaffLeaveRecordDetails.LeaveStartDate;
                        IsExist_taffLeaveRecordInfo.LeaveEndDate = StaffLeaveRecord_.StaffLeaveRecordDetails.LeaveEndDate;
                        IsExist_taffLeaveRecordInfo.NoOfLeaveDays = StaffLeaveRecord_.StaffLeaveRecordDetails.NoOfLeaveDays;

                        context.SaveChanges();
                        Id = StaffLeaveRecord_.StaffLeaveRecordDetails.LeaveRecordID;
                        ReturnType = 2;
                        return ReturnType;
                        // For Student Update
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllStaffLeaveRecordDetail_Result> GetAllStaffLeaveRecordDetail()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllStaffLeaveRecordDetail_Result>();
                    List = context.SMS_GetAllStaffLeaveRecordDetail().ToList();
                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.AttendanceRecord.AttendanceRecord GetLeaveRecordDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var AttendanceRecord = new BusinessObject.Module.AttendanceRecord.AttendanceRecord();
                    AttendanceRecord.StaffLeaveRecordDetails = context.StaffLeaveRecordDetails.Where(x => x.LeaveRecordID == id).FirstOrDefault();
                    return AttendanceRecord;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteLeaveRecordDetail(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.StaffLeaveRecordDetails.Where(x => x.LeaveRecordID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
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

    }
}

using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.EducationInfo
{
   
    public class EducationInfo : DataAccess.Base
    {
        private int ReturnType;

        #region Education Student Info 
        protected int UpdateEducationStudentInfoDetail(BusinessObject.Module.EducationInfo.EducationInfo EducationInfo_, int UserId, out int Id)
        {
            try
            {


                using (var context = new Entity.InventoryManagementEntities())
                {
                    Int32 StdID = context.Students.Where(x => x.StdCode == EducationInfo_.EducationStuentInfos.StdCode).Select(x => x.StdID).FirstOrDefault();
                    var IsExist_EducationStuentInfo = context.EducationStuentInfoes.Where(x => x.EducationStdID == EducationInfo_.EducationStuentInfos.EducationStdID).FirstOrDefault();
                    if (IsExist_EducationStuentInfo == null)
                    {
                        // for Add

                        EducationInfo_.EducationStuentInfos.CreatedAt = DateTime.Now;
                        EducationInfo_.EducationStuentInfos.CreatedBy = UserId;
                        EducationInfo_.EducationStuentInfos.IsDeleted = false;
                        EducationInfo_.EducationStuentInfos.StdID = StdID;
                        context.EducationStuentInfoes.Add(EducationInfo_.EducationStuentInfos);
                        context.SaveChanges();
                        Id = EducationInfo_.EducationStuentInfos.EducationStdID;
                        ReturnType = 1;
                        return ReturnType;
                    }
                    else
                    {
                        //for Update

                        IsExist_EducationStuentInfo.ModifiedAt = DateTime.Now;
                        IsExist_EducationStuentInfo.ModifiedBy = UserId;

                        IsExist_EducationStuentInfo.StdCode = EducationInfo_.EducationStuentInfos.StdCode;
                        IsExist_EducationStuentInfo.StdID = StdID;
                        IsExist_EducationStuentInfo.StdCurrentStatus = EducationInfo_.EducationStuentInfos.StdCurrentStatus;
                        IsExist_EducationStuentInfo.StdCurrentStatusDate = EducationInfo_.EducationStuentInfos.StdCurrentStatusDate;
                        IsExist_EducationStuentInfo.StdLevelWiseCurrentClass = EducationInfo_.EducationStuentInfos.StdLevelWiseCurrentClass;
                        IsExist_EducationStuentInfo.StdLevelWiseCurrentClassStartDate = EducationInfo_.EducationStuentInfos.StdLevelWiseCurrentClassStartDate;
                        IsExist_EducationStuentInfo.StdLevelWiseCurrentClassEndDate = EducationInfo_.EducationStuentInfos.StdLevelWiseCurrentClassEndDate;
                        IsExist_EducationStuentInfo.StdHostelNumber = EducationInfo_.EducationStuentInfos.StdHostelNumber;
                        IsExist_EducationStuentInfo.StdFloorNumber = EducationInfo_.EducationStuentInfos.StdFloorNumber;
                        IsExist_EducationStuentInfo.StdRoomNumber = EducationInfo_.EducationStuentInfos.StdRoomNumber;
                        IsExist_EducationStuentInfo.StdHostelNumberStartDate = EducationInfo_.EducationStuentInfos.StdHostelNumberStartDate;
                        IsExist_EducationStuentInfo.StdHostelNumberEndDate = EducationInfo_.EducationStuentInfos.StdHostelNumberEndDate;
                        IsExist_EducationStuentInfo.StdLevelWiseCurrentClassType = EducationInfo_.EducationStuentInfos.StdLevelWiseCurrentClassType;
                        IsExist_EducationStuentInfo.StdLevelWiseCurrentSection = EducationInfo_.EducationStuentInfos.StdLevelWiseCurrentSection;

                        context.SaveChanges();
                        Id = EducationInfo_.EducationStuentInfos.EducationStdID;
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

        public string GetEducationStuentInfoCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetEducationStuentInfoCount().FirstOrDefault();
                    var Code = "ESTUD-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public new List<Entity.SMS_GetAllEducationStudentInfo_Result> GetAllEducationStudentInfo()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllEducationStudentInfo_Result>();
                    List = context.SMS_GetAllEducationStudentInfo().ToList();
                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.EducationInfo.EducationInfo GetEducationStudentbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //Get Student detail as per student ID
                    var EducationStuentInfoes = (from a in context.EducationStuentInfoes
                                    where a.EducationStdID == id
                                    select a).FirstOrDefault();
                  
                    var model = new BusinessObject.Module.EducationInfo.EducationInfo
                    {
                        EducationStuentInfos = EducationStuentInfoes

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

        protected bool DeleteEducationStuentInfoDetail(int Id, int CUserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.EducationStuentInfoes.Where(x => x.EducationStdID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    objitem.ModifiedBy = CUserId;
                    objitem.ModifiedAt = DateTime.Now;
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

        #endregion

        #region Leave Record Details
        protected int UpdateStudentVacationInfoDetail(BusinessObject.Module.EducationInfo.EducationInfo EducationInfo_, int UserId, out long Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    Int32 StdID = context.Students.Where(x => x.StdCode == EducationInfo_.StudentVacationInfos.StudentCode && x.StdCode != null).Select(x => x.StdID).FirstOrDefault();
                    var IsExist_StudentVacationInfo = context.StudentVacationInfoes.Where(x => x.StudentVacationID == EducationInfo_.StudentVacationInfos.StudentVacationID).FirstOrDefault();
                    if (IsExist_StudentVacationInfo == null)
                    {

                        EducationInfo_.StudentVacationInfos.CreatedAt = DateTime.Now;
                        EducationInfo_.StudentVacationInfos.CreatedBy = UserId;
                        EducationInfo_.StudentVacationInfos.IsDeleted = false;
                        EducationInfo_.StudentVacationInfos.StudentID = StdID != 0 ? StdID : 0;
                        context.StudentVacationInfoes.Add(EducationInfo_.StudentVacationInfos);
                        context.SaveChanges();
                        Id = EducationInfo_.StudentVacationInfos.StudentVacationID;
                        ReturnType = 1;
                        return ReturnType;
                    }
                    else
                    {
                        //for Update

                        IsExist_StudentVacationInfo.ModifiedAt = DateTime.Now;
                        IsExist_StudentVacationInfo.ModifiedBy = UserId;
                        IsExist_StudentVacationInfo.StudentID = StdID;
                        IsExist_StudentVacationInfo.StudentCode = EducationInfo_.StudentVacationInfos.StudentCode;
                        IsExist_StudentVacationInfo.StudentName = EducationInfo_.StudentVacationInfos.StudentName;
                        IsExist_StudentVacationInfo.StudentFatherName = EducationInfo_.StudentVacationInfos.StudentFatherName;
                        IsExist_StudentVacationInfo.StudentClass = EducationInfo_.StudentVacationInfos.StudentClass;
                        IsExist_StudentVacationInfo.StudentCurrentAddress = EducationInfo_.StudentVacationInfos.StudentCurrentAddress;
                        IsExist_StudentVacationInfo.Purpose = EducationInfo_.StudentVacationInfos.Purpose;
                        IsExist_StudentVacationInfo.DateLeaveFrom = EducationInfo_.StudentVacationInfos.DateLeaveFrom;
                        IsExist_StudentVacationInfo.DateLeaveTo = EducationInfo_.StudentVacationInfos.DateLeaveTo;
                        IsExist_StudentVacationInfo.StudentReturnDate = EducationInfo_.StudentVacationInfos.StudentReturnDate;
                        IsExist_StudentVacationInfo.EducationDepartmentRemarks = EducationInfo_.StudentVacationInfos.EducationDepartmentRemarks;
                        IsExist_StudentVacationInfo.DisciplineDepartmentRemarks = EducationInfo_.StudentVacationInfos.DisciplineDepartmentRemarks;
                        IsExist_StudentVacationInfo.ManagementDepartmentRemarks = EducationInfo_.StudentVacationInfos.ManagementDepartmentRemarks;
                        IsExist_StudentVacationInfo.ManagementDateLeaveFrom = EducationInfo_.StudentVacationInfos.ManagementDateLeaveFrom;
                        IsExist_StudentVacationInfo.ManagementDateLeaveTo = EducationInfo_.StudentVacationInfos.ManagementDateLeaveTo;
                        context.SaveChanges();
                        Id = EducationInfo_.StudentVacationInfos.StudentVacationID;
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

        public string GetStudentVacationInfoCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetStudentVacationInfoCount().FirstOrDefault();
                    var Code = "STDL-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public new List<Entity.SMS_GetAllSStudentVacationInfoDetail_Result> GetAllStudentVacationInfoDetail()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllSStudentVacationInfoDetail_Result>();
                    List = context.SMS_GetAllSStudentVacationInfoDetail().ToList();
                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.EducationInfo.EducationInfo GetStudentVacationDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var StudentVacationInfo = new BusinessObject.Module.EducationInfo.EducationInfo();
                    StudentVacationInfo.StudentVacationInfos = context.StudentVacationInfoes.Where(x => x.StudentVacationID == id).FirstOrDefault();
                    return StudentVacationInfo;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteStudentVacationInfoDetail(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.StudentVacationInfoes.Where(x => x.StudentVacationID == Id).FirstOrDefault();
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
        #endregion

        #region Student Daily Attendance

        protected int UpdateStudentDailyAttendance(BusinessObject.Module.EducationInfo.EducationInfo obj, string StdDailyAttend, int UserId, string Mode, string SystemCode)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    Int16 _InstitutionId = Convert.ToInt16(obj.StudentDailyAttendanceMasters.StudentDailyAttendanceCenter);
                    var RQM = context.StudentDailyAttendanceMasters.Where(x => x.StudentDailyAttendanceCode == obj.StudentDailyAttendanceMasters.StudentDailyAttendanceCode).FirstOrDefault();
                    obj.StudentDailyAttendanceMasters.StudentDailyAttendanceCenter = context.InstitutionDetails.Where(x => x.InstitutionId == _InstitutionId).Select(y => y.InstitutionName).FirstOrDefault();
                    if (RQM != null)
                    {
                        return -1;
                    }
                    if (Mode == "Add")
                    {
                        //var Count = context.SMS_GetStudentDailyAttendanceCount().FirstOrDefault();
                        //obj.StudentDailyAttendanceMasters.StudentDailyAttendanceCode = "STDDA-" + Count;
                        //SystemCode = obj.StudentDailyAttendanceMasters.StudentDailyAttendanceCode;

                    }
                    //var Status = context.LookupTypes.Where(x => x.Type == "PurchaseOrderStatus" && x.Values == "1").Select(x => x.Text).FirstOrDefault();
                    base.SMS_Save_StudentDailyAttendance(obj.StudentDailyAttendanceMasters.StudentDailyAttendanceCode,
                        obj.StudentDailyAttendanceMasters.StudentDailyAttendanceCenter,
                        obj.StudentDailyAttendanceMasters.StudentDailyAttendanceSubjectsLevel,
                        obj.StudentDailyAttendanceMasters.StudentDailyAttendanceSubjects,
                        obj.StudentDailyAttendanceMasters.StudentDailyAttendanceEducationSystem,
                        obj.StudentDailyAttendanceMasters.StudentDailyAttendanceCurrentSection,
                        obj.StudentDailyAttendanceMasters.StudentDailyAttendanceCurrentDate,
                        UserId,
                        DateTime.Now,
                        "Add",
                        StdDailyAttend,
                        OutputId);
                    return (int)OutputId.Value;

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public string GetStudentDailyAttendanceCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetStudentDailyAttendanceCount().FirstOrDefault();
                    var Code = "STDDA-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public new List<Entity.SMS_GetAllStudentDailyAttendanceMaster_Result> GetAllStudentDailyAttendanceMaster()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllStudentDailyAttendanceMaster_Result>();
                    List = context.SMS_GetAllStudentDailyAttendanceMaster().ToList();
                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllStudentDailyAttendanceDetail_Result> GetAllStudentDailyAttendanceByMasterId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var STDDailyAttend = context.SMS_GetAllStudentDailyAttendanceDetail().Where(x => x.StudentDailyAttendanceMasterID == id).ToList();

                    return STDDailyAttend;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion

        #region Exam Get Marks Monthly Wise

        protected int UpdateStudentObtainedMarksMonthlyWise(BusinessObject.Module.EducationInfo.EducationInfo obj, string StdObtMarksMonthly, int UserId, string Mode, string SystemCode)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    Int16 _InstitutionId = Convert.ToInt16(obj.StudentObtainedMarksMonthlyWiseMasters.StudentObtainedMarksMonthlyWiseCenter);
                    var RQM = context.StudentObtainedMarksMonthlyWiseMasters.Where(x => x.StudentObtainedMarksMonthlyWiseCode == obj.StudentObtainedMarksMonthlyWiseMasters.StudentObtainedMarksMonthlyWiseCode).FirstOrDefault();
                    obj.StudentObtainedMarksMonthlyWiseMasters.StudentObtainedMarksMonthlyWiseCenter = context.InstitutionDetails.Where(x => x.InstitutionId == _InstitutionId).Select(y => y.InstitutionName).FirstOrDefault();
                    if (RQM != null)
                    {
                        return -1;
                    }
                    if (Mode == "Add")
                    {
                        //var Count = context.SMS_GetStudentDailyAttendanceCount().FirstOrDefault();
                        //obj.StudentObtainedMarksMonthlyWiseMasters.StudentDailyAttendanceCode = "STDDA-" + Count;
                        //SystemCode = obj.StudentObtainedMarksMonthlyWiseMasters.StudentDailyAttendanceCode;

                    }
                    //var Status = context.LookupTypes.Where(x => x.Type == "PurchaseOrderStatus" && x.Values == "1").Select(x => x.Text).FirstOrDefault();
                    base.SMS_Save_StudentObtainedMarksMonthlyWise(obj.StudentObtainedMarksMonthlyWiseMasters.StudentObtainedMarksMonthlyWiseCode,
                        obj.StudentObtainedMarksMonthlyWiseMasters.StudentObtainedMarksMonthlyWiseType,
                        obj.StudentObtainedMarksMonthlyWiseMasters.StudentObtainedMarksMonthlyWiseCenter,
                        obj.StudentObtainedMarksMonthlyWiseMasters.StudentObtainedMarksMonthlyWiseLevel,
                        obj.StudentObtainedMarksMonthlyWiseMasters.StudentObtainedMarksMonthlyWiseSubjects,
                        obj.StudentObtainedMarksMonthlyWiseMasters.StudentObtainedMarksMonthlyWiseClassType,
                        obj.StudentObtainedMarksMonthlyWiseMasters.StudentObtainedMarksMonthlyWiseCurrentSection,
                        UserId,
                        DateTime.Now,
                        "Add",
                        StdObtMarksMonthly,
                        OutputId);
                    return (int)OutputId.Value;

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public string GetStudentObtainedMarksMonthlyWiseCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetStudentObtainedMarksMonthlyWiseCount().FirstOrDefault();
                    var Code = "GMM-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public new List<Entity.SMS_GetAllStudentObtainedMarksMonthlyWiseMaster_Result> GetAllStudentObtainedMarksMonthlyWiseMaster()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllStudentObtainedMarksMonthlyWiseMaster_Result>();
                    List = context.SMS_GetAllStudentObtainedMarksMonthlyWiseMaster().ToList();
                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllStudentObtainedMarksMonthlyWiseDetail_Result> GetAllStudentObtainedMarksMonthlyWiseByMasterId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var STDDailyAttend = context.SMS_GetAllStudentObtainedMarksMonthlyWiseDetail().Where(x => x.StudentObtainedMarksMonthlyWiseMasterID == id).ToList();

                    return STDDailyAttend;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion
    }
}

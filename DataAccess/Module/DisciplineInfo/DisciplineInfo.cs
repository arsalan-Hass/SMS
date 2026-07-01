using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DataAccess.Module.DisciplineInfo
{
    public class DisciplineInfo : DataAccess.Base
    {
        private int ReturnType;

        #region Student Discipline Info
        protected int UpdateStudentDisciplineInfoDetail(BusinessObject.Module.DisciplineInfo.DisciplineInfo DisciplineInfo_, int UserId, out long Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    Int32 StdID = context.Students.Where(x => x.StdCode == DisciplineInfo_.StudentDisciplineInfos.StudentCode && x.StdCode != null).Select(x => x.StdID).FirstOrDefault();
                    Int32 TeacherID = context.Staffs.Where(x => x.StaffJamiaCode == DisciplineInfo_.StudentDisciplineInfos.TeacherCode && x.StaffJamiaCode != null).Select(x => x.StaffID).FirstOrDefault();
                    var IsExist_StudentDisciplineInfo = context.StudentDisciplineInfoes.Where(x => x.StudentDisciplineID == DisciplineInfo_.StudentDisciplineInfos.StudentDisciplineID).FirstOrDefault();
                    if (IsExist_StudentDisciplineInfo == null)
                    {

                        DisciplineInfo_.StudentDisciplineInfos.CreatedAt = DateTime.Now;
                        DisciplineInfo_.StudentDisciplineInfos.CreatedBy = UserId;
                        DisciplineInfo_.StudentDisciplineInfos.IsDeleted = false;
                        DisciplineInfo_.StudentDisciplineInfos.StudentID = StdID != 0 ? StdID : 0;
                        DisciplineInfo_.StudentDisciplineInfos.TeacherID = TeacherID != 0 ? TeacherID  : 0;
                        context.StudentDisciplineInfoes.Add(DisciplineInfo_.StudentDisciplineInfos);
                        context.SaveChanges();
                        Id = DisciplineInfo_.StudentDisciplineInfos.StudentDisciplineID;
                        ReturnType = 1;
                        return ReturnType;
                    }
                    else
                    {
                        //for Update

                        IsExist_StudentDisciplineInfo.ModifiedAt = DateTime.Now;
                        IsExist_StudentDisciplineInfo.ModifiedBy = UserId;
                        IsExist_StudentDisciplineInfo.StudentID = StdID;
                        IsExist_StudentDisciplineInfo.TeacherID = TeacherID;
                        IsExist_StudentDisciplineInfo.StudentDisciplineDate = DisciplineInfo_.StudentDisciplineInfos.StudentDisciplineDate;
                        IsExist_StudentDisciplineInfo.StudentCode = DisciplineInfo_.StudentDisciplineInfos.StudentCode;
                        IsExist_StudentDisciplineInfo.StudentName = DisciplineInfo_.StudentDisciplineInfos.StudentName;
                        IsExist_StudentDisciplineInfo.StudentFatherName = DisciplineInfo_.StudentDisciplineInfos.StudentFatherName;
                        IsExist_StudentDisciplineInfo.StudentClass = DisciplineInfo_.StudentDisciplineInfos.StudentClass;
                        IsExist_StudentDisciplineInfo.Lesson = DisciplineInfo_.StudentDisciplineInfos.Lesson;
                        IsExist_StudentDisciplineInfo.TeacherCode = DisciplineInfo_.StudentDisciplineInfos.TeacherCode;
                       IsExist_StudentDisciplineInfo.Violation = DisciplineInfo_.StudentDisciplineInfos.Violation;
                        IsExist_StudentDisciplineInfo.Nature = DisciplineInfo_.StudentDisciplineInfos.Nature;
                       context.SaveChanges();
                        Id = DisciplineInfo_.StudentDisciplineInfos.StudentDisciplineID;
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

        public string GetStudentDisciplineInfoCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetStudentDisciplineInfoCount().FirstOrDefault();
                    var Code = "STDD-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public new List<Entity.SMS_GetAllStudentDisciplineInfoDetail_Result> GetAllStudentDisciplineInfoDetails()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllStudentDisciplineInfoDetail_Result>();
                    List = context.SMS_GetAllStudentDisciplineInfoDetail().ToList();
                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.DisciplineInfo.DisciplineInfo GetStudentDisciplineDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var StudentDisciplineInfo = new BusinessObject.Module.DisciplineInfo.DisciplineInfo();
                    StudentDisciplineInfo.StudentDisciplineInfos = context.StudentDisciplineInfoes.Where(x => x.StudentDisciplineID == id).FirstOrDefault();
                    return StudentDisciplineInfo;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteStudentDisciplineInfoDetail(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.StudentDisciplineInfoes.Where(x => x.StudentDisciplineID == Id).FirstOrDefault();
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

        #region Report
        public List<Entity.SMS_ReportStudentDisciplineInfoDetail_Result> GetReportStudentDisciplineInfoDetail(string type, string SearchClause)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_ReportStudentDisciplineInfoDetail_Result>();
                    List = context.SMS_ReportStudentDisciplineInfoDetail(type, SearchClause).ToList();
                    return List;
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

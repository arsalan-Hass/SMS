using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
    public class InstitutionName  : Base
    {
        #region Institution Name Details
        protected int UpdateInstitutionDetail(Entity.InstitutionDetail InstitutionDetail_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (InstitutionDetail_.InstitutionId == 0)
                    {

                        InstitutionDetail_.CreatedDate = DateTime.Now;
                        InstitutionDetail_.CreatedBy = UserId;
                        InstitutionDetail_.IsDeleted = false;
                        context.InstitutionDetails.Add(InstitutionDetail_);
                        context.SaveChanges();
                        id = InstitutionDetail_.InstitutionId;
                        return 1;
                    }
                    else
                    {
                        var obj = context.InstitutionDetails.Where(x => x.InstitutionId == InstitutionDetail_.InstitutionId).FirstOrDefault();
                        obj.InstitutionName = InstitutionDetail_.InstitutionName;
                        obj.InstitutionAffiliateNumber = InstitutionDetail_.InstitutionAffiliateNumber;
                        obj.InstitutionAddress = InstitutionDetail_.InstitutionAddress;
                        obj.InstitutionSuperintendentName = InstitutionDetail_.InstitutionSuperintendentName;
                        obj.InstitutionSuperintendentMobileNo = InstitutionDetail_.InstitutionSuperintendentMobileNo;
                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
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

        protected bool DeleteInstitutionDetail(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.InstitutionDetails.Where(x => x.InstitutionId == Id).FirstOrDefault();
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
        public new List<Entity.SMS_GetAllInstitutionDetails_Result> GetAllInstitutionDetail()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllInstitutionDetails_Result>();
                    List = context.SMS_GetAllInstitutionDetails().ToList();

                    return List.ToList();
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.InstitutionDetail GetInstitutionDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.InstitutionDetails.Where(x => x.InstitutionId == id).FirstOrDefault();

                    return List;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public string GetInstitutionNameCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetInstitutionDetailsCount().FirstOrDefault();
                    var Code = "INST-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        protected bool GetProjectNameExistDb(string ProjectName)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Projects.Where(x => x.Title == ProjectName && x.IsDeleted == false).Select(x => x.Title).Any();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Institution Fee Details
        protected int UpdateInstitutionFeeStructure(Entity.InstitutionFeeStructure InstitutionFeeStructure_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (InstitutionFeeStructure_.InstitutionFeeStructureID == 0)
                    {

                        InstitutionFeeStructure_.CreatedDate = DateTime.Now;
                        InstitutionFeeStructure_.CreatedBy = UserId;
                        InstitutionFeeStructure_.IsDeleted = false;
                        context.InstitutionFeeStructures.Add(InstitutionFeeStructure_);
                        context.SaveChanges();
                        id = InstitutionFeeStructure_.InstitutionFeeStructureID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.InstitutionFeeStructures.Where(x => x.InstitutionFeeStructureID == InstitutionFeeStructure_.InstitutionFeeStructureID).FirstOrDefault();
                        obj.InstitutionFeeStructureLevel = InstitutionFeeStructure_.InstitutionFeeStructureLevel;
                        obj.InstitutionFeeStructureType = InstitutionFeeStructure_.InstitutionFeeStructureType;
                        obj.InstitutionFeeStructureAmount = InstitutionFeeStructure_.InstitutionFeeStructureAmount;
                        obj.InstitutionFeeStructureApplicableDate = InstitutionFeeStructure_.InstitutionFeeStructureApplicableDate;
                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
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

        public string GetInstitutionFeeCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetInstitutionFeeStructureCount().FirstOrDefault();
                    var Code = "FEE-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public new List<Entity.SMS_GetAllInstitutionFeeStructure_Result> GetAllInstitutionFeeStructure()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllInstitutionFeeStructure_Result>();
                    List = context.SMS_GetAllInstitutionFeeStructure().ToList();

                    return List.ToList();
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.InstitutionFeeStructure GetInstitutionFeeStructurebyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.InstitutionFeeStructures.Where(x => x.InstitutionFeeStructureID == id).FirstOrDefault();

                    return List;
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteInstitutionFeeStructure(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.InstitutionFeeStructures.Where(x => x.InstitutionFeeStructureID == Id).FirstOrDefault();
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

        #region Institution Exam Level Subject

        protected int UpdateInstitutionExamLevelSubject(Entity.InstitutionExamLevelSubject InstitutionExamLevelSubject_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (InstitutionExamLevelSubject_.ExamLevelSubjectsID == 0)
                    {

                        InstitutionExamLevelSubject_.CreatedDate = DateTime.Now;
                        InstitutionExamLevelSubject_.CreatedBy = UserId;
                        InstitutionExamLevelSubject_.IsDeleted = false;                     
                        context.InstitutionExamLevelSubjects.Add(InstitutionExamLevelSubject_);
                        context.SaveChanges();
                        id = InstitutionExamLevelSubject_.ExamLevelSubjectsID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.InstitutionExamLevelSubjects.Where(x => x.ExamLevelSubjectsID == InstitutionExamLevelSubject_.ExamLevelSubjectsID).FirstOrDefault();
                        obj.ExamLevelSubjectsLevel = InstitutionExamLevelSubject_.ExamLevelSubjectsLevel;
                        obj.ExamLevelSubjects1 = InstitutionExamLevelSubject_.ExamLevelSubjects1;
                        obj.ExamLevelSubjects2 = InstitutionExamLevelSubject_.ExamLevelSubjects2;
                        obj.ExamLevelSubjects3 = InstitutionExamLevelSubject_.ExamLevelSubjects3;
                        obj.ExamLevelSubjects4 = InstitutionExamLevelSubject_.ExamLevelSubjects4;
                        obj.ExamLevelSubjects5 = InstitutionExamLevelSubject_.ExamLevelSubjects5;
                        obj.ExamLevelSubjects6 = InstitutionExamLevelSubject_.ExamLevelSubjects6;
                        obj.ExamLevelSubjects7 = InstitutionExamLevelSubject_.ExamLevelSubjects7;
                        obj.ExamLevelSubjects8 = InstitutionExamLevelSubject_.ExamLevelSubjects8;
                        obj.ExamLevelSubjects9 = InstitutionExamLevelSubject_.ExamLevelSubjects9;
                        obj.ExamLevelSubjects10 = InstitutionExamLevelSubject_.ExamLevelSubjects10;
                        obj.ExamLevelSubjects11 = InstitutionExamLevelSubject_.ExamLevelSubjects11;
                        obj.ExamLevelSubjects12 = InstitutionExamLevelSubject_.ExamLevelSubjects12;

                        obj.TotalNumberSubject1 = InstitutionExamLevelSubject_.TotalNumberSubject1;
                        obj.TotalNumberSubject2 = InstitutionExamLevelSubject_.TotalNumberSubject2;
                        obj.TotalNumberSubject3 = InstitutionExamLevelSubject_.TotalNumberSubject3;
                        obj.TotalNumberSubject4 = InstitutionExamLevelSubject_.TotalNumberSubject4;
                        obj.TotalNumberSubject5 = InstitutionExamLevelSubject_.TotalNumberSubject5;
                        obj.TotalNumberSubject6 = InstitutionExamLevelSubject_.TotalNumberSubject6;
                        obj.TotalNumberSubject7 = InstitutionExamLevelSubject_.TotalNumberSubject7;
                        obj.TotalNumberSubject8 = InstitutionExamLevelSubject_.TotalNumberSubject8;
                        obj.TotalNumberSubject9 = InstitutionExamLevelSubject_.TotalNumberSubject9;
                        obj.TotalNumberSubject10 = InstitutionExamLevelSubject_.TotalNumberSubject10;
                        obj.TotalNumberSubject11 = InstitutionExamLevelSubject_.TotalNumberSubject11;
                        obj.TotalNumberSubject12 = InstitutionExamLevelSubject_.TotalNumberSubject12;

                        obj.Book1 = InstitutionExamLevelSubject_.Book1;
                        obj.Book2 = InstitutionExamLevelSubject_.Book2;
                        obj.Book3 = InstitutionExamLevelSubject_.Book3;
                        obj.Book4 = InstitutionExamLevelSubject_.Book4;
                        obj.Book5 = InstitutionExamLevelSubject_.Book5;
                        obj.Book6 = InstitutionExamLevelSubject_.Book6;
                        obj.Book7 = InstitutionExamLevelSubject_.Book7;
                        obj.Book8 = InstitutionExamLevelSubject_.Book8;
                        obj.Book9 = InstitutionExamLevelSubject_.Book9;
                        obj.Book10 = InstitutionExamLevelSubject_.Book10;
                        obj.Book11 = InstitutionExamLevelSubject_.Book11;
                        obj.Book12 = InstitutionExamLevelSubject_.Book12;

                        obj.ExamLevelSubjectsApplicableDate = InstitutionExamLevelSubject_.ExamLevelSubjectsApplicableDate;
                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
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

        public string GetInstitutionExamLevelSubjectCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetInstitutionExamLevelSubjectCount().FirstOrDefault();
                    var Code = "ELS-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public new List<Entity.SMS_GetAllInstitutionExamLevelSubject_Result> GetAllInstitutionExamLevelSubject()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllInstitutionExamLevelSubject_Result>();
                    List = context.SMS_GetAllInstitutionExamLevelSubject().ToList();

                    return List.ToList();
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.Class> GetAllClassLevelWise()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.Classes.Where(x => x.IsActive == true).ToList();

                    return List;
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.InstitutionExamLevelSubject GetInstitutionExamLevelSubjectbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.InstitutionExamLevelSubjects.Where(x => x.ExamLevelSubjectsID == id).FirstOrDefault();

                    return List;
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteInstitutionExamLevelSubject(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.InstitutionExamLevelSubjects.Where(x => x.ExamLevelSubjectsID == Id).FirstOrDefault();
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

        #region Institution Exam Obtained Marks Subject

        protected int UpdateInstitutionExamGetMarkSubject(BusinessObject.Module.InstitutionName.ExamGetMarkSubject obj, string StdExamObtList, int UserId,string Mode,string SystemCode)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var RQM = context.StudentObtainedMarksExamMasters.Where(x => x.StudentObtainedMarksExamCode == obj.StdObtainedMarksExamMaster.StudentObtainedMarksExamCode).FirstOrDefault();
                    if (RQM != null)
                    {
                        return -1;
                    }
                    if(Mode =="Add")
                    {
                        var Count = context.SMS_GetInstitutionExamGetMarkSubjectCount().FirstOrDefault();
                        obj.StdObtainedMarksExamMaster.StudentObtainedMarksExamCode = "OM-" + Count;
                        SystemCode = obj.StdObtainedMarksExamMaster.StudentObtainedMarksExamCode;

                    }                  
                    //var Status = context.LookupTypes.Where(x => x.Type == "PurchaseOrderStatus" && x.Values == "1").Select(x => x.Text).FirstOrDefault();
                    base.SMS_Save_StudentObtainedMarksExam(SystemCode,
                        obj.StdObtainedMarksExamMaster.StudentObtainedMarksExamExamCenter,
                        obj.StdObtainedMarksExamMaster.StudentObtainedMarksExamSubjectsLevel,
                        obj.StdObtainedMarksExamMaster.StudentObtainedMarksSubjects,
                        UserId,
                        DateTime.Now,
                        Mode,
                        StdExamObtList,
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

        public new List<Entity.SMS_GetAllInstitutionExamGetMarkSubject_Result> GetAllInstitutionExamGetMarkSubject()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllInstitutionExamGetMarkSubject_Result>();
                    List = context.SMS_GetAllInstitutionExamGetMarkSubject().ToList();
                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }


        public new int RollNumberMin()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    return context.AdmissionInfoes.ToList().Where(x=> x.IsDeleted == false).Min(x => Convert.ToInt32(x.RollNumber));
                  
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return 0;
            }
        }

        public new int RollNumberMax()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    return context.AdmissionInfoes.ToList().Where(x => x.IsDeleted == false).Max(x => Convert.ToInt32(x.RollNumber));

                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return 0;
            }
        }

        public Entity.InstitutionExamGetMarkSubject GetInstitutionExamGetMarkSubjectbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.InstitutionExamGetMarkSubjects.Where(x => x.ExamGetMarkSubjectsID == id).FirstOrDefault();

                    return List;
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteInstitutionExamGetMarkSubject(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.StudentObtainedMarksExamMDetails.Where(x => x.StudentObtainedMarksExamDetailID == Id).FirstOrDefault();
                    context.StudentObtainedMarksExamMDetails.Remove(objitem);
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

        public string GetExamGetMarkSubjectCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetInstitutionExamGetMarkSubjectCount().FirstOrDefault();
                    var Code = "OM-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.SMS_GetAllInstitutionExamGetMarkSubjectDetail_Result> GetAllExamGetMarkByMasterId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var STDExamObtMark = context.SMS_GetAllInstitutionExamGetMarkSubjectDetail().Where(x => x.StudentObtainedMarksExamMasterID == id).ToList();

                    return STDExamObtMark;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllCheckInstitutionExamLevelSubject_Result> GetSubjectListbyExamLevel(string ExamLevelSubject)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCheckInstitutionExamLevelSubject_Result>();
                    List = context.SMS_GetAllCheckInstitutionExamLevelSubject(ExamLevelSubject).ToList();
                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllCheckInstitutionExamLevelSubjectWiseBook_Result> GetSubjectListbyExamLevelWiseBook(string ExamLevelSubject)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllCheckInstitutionExamLevelSubjectWiseBook_Result>();
                    List = context.SMS_GetAllCheckInstitutionExamLevelSubjectWiseBook(ExamLevelSubject).ToList();
                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }


        protected bool UpdateObtainedVerbalNo(int Id, string UpdateObtainedMark, string UpdateVerbalNumber)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var POMId = context.StudentObtainedMarksExamMDetails.Where(x => x.StudentObtainedMarksExamDetailID == Id).FirstOrDefault();
                    if (POMId != null)
                    {
                        POMId.StudentObtainedMarksExamObtainedNumber = Convert.ToDecimal(UpdateObtainedMark);
                        POMId.StudentObtainedMarksExamVerbalNumber = Convert.ToDecimal(UpdateVerbalNumber);
                        context.SaveChanges();
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Level Wise Date Sheet

        protected int UpdateLevelWiseDateSheet(Entity.InstitutionLevelWiseDateSheet InstitutionLevelWiseDateSheet_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (InstitutionLevelWiseDateSheet_.LevelWiseDateSheetID == 0)
                    {

                        InstitutionLevelWiseDateSheet_.CreatedDate = DateTime.Now;
                        InstitutionLevelWiseDateSheet_.CreatedBy = UserId;
                        InstitutionLevelWiseDateSheet_.IsDeleted = false;
                        context.InstitutionLevelWiseDateSheets.Add(InstitutionLevelWiseDateSheet_);
                        context.SaveChanges();
                        id = InstitutionLevelWiseDateSheet_.LevelWiseDateSheetID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.InstitutionLevelWiseDateSheets.Where(x => x.LevelWiseDateSheetID == InstitutionLevelWiseDateSheet_.LevelWiseDateSheetID).FirstOrDefault();
                        obj.LevelWiseDateSheetLevel = InstitutionLevelWiseDateSheet_.LevelWiseDateSheetLevel;
                        obj.NatureOfExam = InstitutionLevelWiseDateSheet_.NatureOfExam;
                        obj.LevelWiseDateSheet1 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheet1;
                        obj.LevelWiseDateSheet2 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheet2;
                        obj.LevelWiseDateSheet3 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheet3;
                        obj.LevelWiseDateSheet4 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheet4;
                        obj.LevelWiseDateSheet5 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheet5;
                        obj.LevelWiseDateSheet6 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheet6;
                        obj.LevelWiseDateSheet7 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheet7;
                        obj.LevelWiseDateSheet8 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheet8;
                        obj.LevelWiseDateSheet9 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheet9;
                        obj.LevelWiseDateSheet10 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheet10;
                        obj.LevelWiseDateSheet11 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheet11;
                        obj.LevelWiseDateSheet12 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheet12;

                        obj.LevelWiseDateSheetDate1 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheetDate1;
                        obj.LevelWiseDateSheetDate2 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheetDate2;
                        obj.LevelWiseDateSheetDate3 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheetDate3;
                        obj.LevelWiseDateSheetDate4 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheetDate4;
                        obj.LevelWiseDateSheetDate5 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheetDate5;
                        obj.LevelWiseDateSheetDate6 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheetDate6;
                        obj.LevelWiseDateSheetDate7 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheetDate7;
                        obj.LevelWiseDateSheetDate8 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheetDate8;
                        obj.LevelWiseDateSheetDate9 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheetDate9;
                        obj.LevelWiseDateSheetDate10 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheetDate10;
                        obj.LevelWiseDateSheetDate11 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheetDate11;
                        obj.LevelWiseDateSheetDate12 = InstitutionLevelWiseDateSheet_.LevelWiseDateSheetDate12;

               
                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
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
       
        public string GetLevelWiseDateSheetCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetInstitutionLevelWiseDateSheetCount().FirstOrDefault();
                    var Code = "LWDS-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public Entity.InstitutionLevelWiseDateSheet GetInstitutionLevelWiseDateSheetbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.InstitutionLevelWiseDateSheets.Where(x => x.LevelWiseDateSheetID == id).FirstOrDefault();

                    return List;
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllInstitutionLevelWiseDateSheet_Result> GetAllInstitutionLevelWiseDateSheet()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllInstitutionLevelWiseDateSheet_Result>();
                    List = context.SMS_GetAllInstitutionLevelWiseDateSheet().ToList();
                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteInstitutionLevelWiseDateSheets(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.InstitutionLevelWiseDateSheets.Where(x => x.LevelWiseDateSheetID == Id).FirstOrDefault();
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

    }
}

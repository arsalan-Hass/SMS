using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
    public sealed class InstitutionName : DataAccess.Module.Settings.InstitutionName
    {
        #region Institution Name Details

        public new int UpdateInstitutionDetail(Entity.InstitutionDetail InstitutionDetail_, int UserId, out int id)
        {
            try
            {
                return base.UpdateInstitutionDetail(InstitutionDetail_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteInstitutionDetail(int Id)
        {
            try
            {
                return base.DeleteInstitutionDetail(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.SMS_GetAllInstitutionDetails_Result> GetAllInstitutionDetail()
        {
            try
            {
                return base.GetAllInstitutionDetail();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.InstitutionDetail GetInstitutionDetailbyId(int? id)
        {
            try
            {
                return base.GetInstitutionDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
      
        public new string GetInstitutionNameCounts()
        {
            try
            {
                return base.GetInstitutionNameCounts();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool GetProjectNameExistDb(string ProjectName)
        {
            return base.GetProjectNameExistDb(ProjectName);
        }

        #endregion

        #region Institution Fee Details
        public new int UpdateInstitutionFeeStructure(Entity.InstitutionFeeStructure InstitutionFeeStructure_, int UserId, out int id)
        {
            try
            {
                return base.UpdateInstitutionFeeStructure(InstitutionFeeStructure_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetInstitutionFeeCounts()
        {
            try
            {
                return base.GetInstitutionFeeCounts();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllInstitutionFeeStructure_Result> GetAllInstitutionFeeStructure()
        {
            try
            {
                return base.GetAllInstitutionFeeStructure();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.InstitutionFeeStructure GetInstitutionFeeStructurebyId(int? id)
        {
            try
            {
                return base.GetInstitutionFeeStructurebyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteInstitutionFeeStructure(int Id)
        {
            try
            {
                return base.DeleteInstitutionFeeStructure(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Institution Exam Level Subject

        public new int UpdateInstitutionExamLevelSubject(Entity.InstitutionExamLevelSubject InstitutionExamLevelSubject_, int UserId, out int id)
        {
            try
            {
                return base.UpdateInstitutionExamLevelSubject(InstitutionExamLevelSubject_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetInstitutionExamLevelSubjectCounts()
        {
            try
            {
                return base.GetInstitutionExamLevelSubjectCounts();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllInstitutionExamLevelSubject_Result> GetAllInstitutionExamLevelSubject()
        {
            try
            {
                return base.GetAllInstitutionExamLevelSubject();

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
                return base.GetAllClassLevelWise();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.InstitutionExamLevelSubject GetInstitutionExamLevelSubjectbyId(int? id)
        {
            try
            {
                return base.GetInstitutionExamLevelSubjectbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteInstitutionExamLevelSubject(int Id)
        {
            try
            {
                return base.DeleteInstitutionExamLevelSubject(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Institution Exam Obtained Marks Subject
        public new int UpdateInstitutionExamGetMarkSubject(BusinessObject.Module.InstitutionName.ExamGetMarkSubject obj, string List, int UserId,string Mode,string SystemCode)
        {
            try
            {
                List<BusinessObject.StudentExamObtainedMarks> myDeserializedObjList = (List<BusinessObject.StudentExamObtainedMarks>)Newtonsoft.Json.JsonConvert.DeserializeObject(List, typeof(List<BusinessObject.StudentExamObtainedMarks>));
                string ItemRequirement = CommonFunctions.StdExamObtMarksToXml(myDeserializedObjList);
                return base.UpdateInstitutionExamGetMarkSubject(obj, ItemRequirement, UserId, Mode, SystemCode);
                // return "true";

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllInstitutionExamGetMarkSubject_Result> GetAllInstitutionExamGetMarkSubject()
        {
            try
            {
                return base.GetAllInstitutionExamGetMarkSubject();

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
                return base.RollNumberMin();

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
                return base.RollNumberMax();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return 0;
            }
        }

        public new Entity.InstitutionExamGetMarkSubject GetInstitutionExamGetMarkSubjectbyId(int? id)
        {
            try
            {
                return base.GetInstitutionExamGetMarkSubjectbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteInstitutionExamGetMarkSubject(int Id)
        {
            try
            {
                return base.DeleteInstitutionExamGetMarkSubject(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetExamGetMarkSubjectCount()
        {
            try
            {
                return base.GetExamGetMarkSubjectCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllInstitutionExamGetMarkSubjectDetail_Result> GetAllExamGetMarkByMasterId(int? id)
        {
            try
            {
                return base.GetAllExamGetMarkByMasterId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllCheckInstitutionExamLevelSubject_Result> GetSubjectListbyExamLevel(string ExamLevelSubject)
        {
            try
            {
                return base.GetSubjectListbyExamLevel(ExamLevelSubject);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllCheckInstitutionExamLevelSubjectWiseBook_Result> GetSubjectListbyExamLevelWiseBook(string ExamLevelSubject)
        {
            try
            {
                return base.GetSubjectListbyExamLevelWiseBook(ExamLevelSubject);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool UpdateObtainedVerbalNo(int Id, string UpdateObtainedMark, string UpdateVerbalNumber)
        {
            try
            {
                return base.UpdateObtainedVerbalNo( Id,  UpdateObtainedMark,  UpdateVerbalNumber);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region  Level Wise Date Sheet

        public new int UpdateLevelWiseDateSheet(Entity.InstitutionLevelWiseDateSheet InstitutionLevelWiseDateSheet_, int UserId, out int id)
        {
            try
            {
                return base.UpdateLevelWiseDateSheet(InstitutionLevelWiseDateSheet_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        
        public new string GetLevelWiseDateSheetCounts()
        {
            try
            {
                return base.GetLevelWiseDateSheetCounts();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.InstitutionLevelWiseDateSheet GetInstitutionLevelWiseDateSheetbyId(int? id)
        {
            try
            {
                return base.GetInstitutionLevelWiseDateSheetbyId(id);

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
                return base.GetAllInstitutionLevelWiseDateSheet();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteInstitutionLevelWiseDateSheets(int Id)
        {
            try
            {
                return base.DeleteInstitutionLevelWiseDateSheets(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


        #endregion
    }
}

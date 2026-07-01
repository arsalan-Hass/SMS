using System;
using System.Collections.Generic;
using System.Data;

namespace BusinessLogic.Module.TeacherInfo
{
    public sealed class TeacherInfo : DataAccess.Module.TeacherInfo.TeacherInfo
    {
        #region Add/Update/Delete

        public int UpdateTeacherInfo(BusinessObject.Module.TeacherInfo.TeacherInfo TeacherInfo_, int UserId, out int Id)
        {
            try
            {
                return base.UpdateTeacherInfos(TeacherInfo_, UserId, out Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteTeacherInfo(int Id)
        {
            try
            {
                return base.DeleteTeacherInfo(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion Add/Update/Delete

        public new string GetStaffCount()
        {
            try
            {
                return base.GetStaffCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllStaff_Result> GetAllStaff()
        {
            try
            {
                return base.GetAllStaff();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.TeacherInfo.TeacherInfo GetStaffbyId(int? id)
        {
            try
            {
                return base.GetStaffbyId(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool StafEducationalDetail(int Id)
        {
            try
            {
                return base.StafEducationalDetail(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool StafReligionInstDetail(int Id)
        {
            try
            {
                return base.StafReligionInstDetail(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool StafCourseExpertiseDetail(int Id)
        {
            try
            {
                return base.StafCourseExpertiseDetail(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool StafLanguageExpertDetail(int Id)
        {
            try
            {
                return base.StafLanguageExpertDetail(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool StafBookReadDetail(int Id)
        {
            try
            {
                return base.StafBookReadDetail(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool StafTeachingExpertiseDetail(int Id)
        {
            try
            {
                return base.StafTeachingExpertiseDetail(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool GetFetchByNic(string Nic)
        {
            return base.GetFetchByNic(Nic);
        }

        public byte[] ImportTemplateDownload(string Culture)
        {
            try
            {
                string TemplateFile = "";
                if (Culture == "en-US")
                {
                    TemplateFile = "Templates\\TeacherInfoImportTemplate_En.xls";
                }
                else
                {
                    TemplateFile = "Templates\\TeacherInfoImportTemplate_Ur.xls";
                }
                Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile, "bin");
                Aspose.Cells.Worksheet sheet = wb.Worksheets[0];
                //sheet = FillSheet(CurrentUser, Search, sheet, plist, type_, Filter, IsArchived);
                sheet.AutoFitColumns();
                sheet.Name = "Import Template";
                return wb.SaveToStream().ToArray();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string InporTeacherInfotDataSet(DataSet ds, int UserId, string Culture)
        {
            try
            {
                return base.InporTeacherInfotDataSet(ds, UserId, Culture);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
                //
            }
        }
    }
}
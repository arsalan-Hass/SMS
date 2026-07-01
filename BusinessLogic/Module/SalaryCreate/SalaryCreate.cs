using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.SalaryCreate
{
    public sealed class SalaryCreate : DataAccess.Module.SalaryCreate.SalaryCreate
    {
        #region Employee Record Details
        public new int UpdateEmployeeRecordDetail(BusinessObject.Module.SalaryCreate.EmployeeRecord ObjEmployeeRecord_, int UserId, out int id)
        {
            try
            {
                return base.UpdateEmployeeRecordDetail(ObjEmployeeRecord_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetEmployeeMasterRecordCounts()
        {
            try
            {
                return base.GetEmployeeMasterRecordCounts();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllEmployeeMasterRecordDetails_Result> GetAllEmployeeMasterRecordDetails()
        {
            try
            {
                return base.GetAllEmployeeMasterRecordDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.SalaryCreate.EmployeeRecord GetEmployeeMasterRecordDetailbyId(int? id)
        {
            try
            {
                return base.GetEmployeeMasterRecordDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteEmployeeRecordDetail(int Id)
        {
            try
            {
                return base.DeleteEmployeeRecordDetail(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Salary Record Details

        public new int UpdateSalaryRecordDetail(BusinessObject.Module.SalaryCreate.EmployeeRecord ObjEmployeeRecord_, int UserId, out int id)
        {
            try
            {
                return base.UpdateSalaryRecordDetail(ObjEmployeeRecord_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetSalaryMasterRecordCounts()
        {
            try
            {
                return base.GetSalaryMasterRecordCounts();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllSalaryMasterRecordDetails_Result> GetAllSalaryMasterRecordDetails()
        {
            try
            {
                return base.GetAllSalaryMasterRecordDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.SalaryCreate.EmployeeRecord GetSalaryMasterRecordDetailbyId(int? id)
        {
            try
            {
                return base.GetSalaryMasterRecordDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteSalaryRecordDetail(int Id)
        {
            try
            {
                return base.DeleteSalaryRecordDetail(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region Allowance And Deduction
        public new int UpdateAllowanceTypeDetail(Entity.AllowanceType ObjAllowanceType_, int UserId, out int id)
        {
            try
            {
                return base.UpdateAllowanceTypeDetail(ObjAllowanceType_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetAllowanceTypeCounts()
        {
            try
            {
                return base.GetAllowanceTypeCounts();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.AllowanceType GetAllowanceTypeDetailbyId(int? id)
        {
            try
            {
                return base.GetAllowanceTypeDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllAllowanceTypeDetails_Result> GetAllAllowanceTypeDetails()
        {
            try
            {
                return base.GetAllAllowanceTypeDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new int UpdateDeductionTypeDetail(Entity.DeductionType ObDeductionType_, int UserId, out int id)
        {
            try
            {
                return base.UpdateDeductionTypeDetail(ObDeductionType_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetDeductionTypeCounts()
        {
            try
            {
                return base.GetDeductionTypeCounts();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.DeductionType GetDeductionTypeDetailbyId(int? id)
        {
            try
            {
                return base.GetDeductionTypeDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetDeductionTypeDetails_Result> GetDeductionTypeDetails()
        {
            try
            {
                return base.GetDeductionTypeDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteAllowanceTypeRecordDetail(int Id)
        {
            try
            {
                return base.DeleteAllowanceTypeRecordDetail(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteDeductionTypeRecordDetail(int Id)
        {
            try
            {
                return base.DeleteDeductionTypeRecordDetail(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Allowance Record Info

        public new int UpdateAllowanceRecordDetail(BusinessObject.Module.SalaryCreate.EmployeeRecord ObjEmployeeRecord_, int UserId, out int id)
        {
            try
            {
                return base.UpdateAllowanceRecordDetail(ObjEmployeeRecord_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
       
        public new string GetAllowanceRecordCounts()
        {
            try
            {
                return base.GetAllowanceRecordCounts();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllAllowanceRecordDetails_Result> GetAllAllowanceRecordDetails()
        {
            try
            {
                return base.GetAllAllowanceRecordDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.SalaryCreate.EmployeeRecord GetAllowanceRecordDetailbyId(int? id)
        {
            try
            {
                return base.GetAllowanceRecordDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteAllowanceRecordDetail(int Id)
        {
            try
            {
                return base.DeleteAllowanceRecordDetail(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Deduction Record Info

        public new int UpdateDeductionRecordDetail(BusinessObject.Module.SalaryCreate.EmployeeRecord ObjEmployeeRecord_, int UserId, out int id)
        {
            try
            {
                return base.UpdateDeductionRecordDetail(ObjEmployeeRecord_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetDeductionRecordCounts()
        {
            try
            {
                return base.GetDeductionRecordCounts();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllDeductionRecordDetails_Result> GetAllDeductionRecordDetails()
        {
            try
            {
                return base.GetAllDeductionRecordDetails();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.SalaryCreate.EmployeeRecord GetDeductionRecordDetailbyId(int? id)
        {
            try
            {
                return base.GetDeductionRecordDetailbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteDeductionRecordDetail(int Id)
        {
            try
            {
                return base.DeleteDeductionRecordDetail(Id);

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

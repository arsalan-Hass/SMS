using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.SalaryCreate
{
    public class SalaryCreate : DataAccess.Base
    {
        #region Employee Record Details
        protected int UpdateEmployeeRecordDetail(BusinessObject.Module.SalaryCreate.EmployeeRecord ObjEmployeeRecord_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ObjEmployeeRecord_.EmployeeMasterRecords.EmployeeSalRecId == 0)
                    {

                        ObjEmployeeRecord_.EmployeeMasterRecords.CreatedDate = DateTime.Now;
                        ObjEmployeeRecord_.EmployeeMasterRecords.CreatedBy = UserId;
                        ObjEmployeeRecord_.EmployeeMasterRecords.IsDeleted = false;
                        context.EmployeeMasterRecords.Add(ObjEmployeeRecord_.EmployeeMasterRecords);
                        context.SaveChanges();
                        id = ObjEmployeeRecord_.EmployeeMasterRecords.EmployeeSalRecId;
                        return 1;
                    }
                    else
                    {
                        var obj = context.EmployeeMasterRecords.Where(x => x.EmployeeSalRecId == ObjEmployeeRecord_.EmployeeMasterRecords.EmployeeSalRecId).FirstOrDefault();
                        obj.EmployeeJamiaCode = ObjEmployeeRecord_.EmployeeMasterRecords.EmployeeJamiaCode;
                        obj.EmployeeType = ObjEmployeeRecord_.EmployeeMasterRecords.EmployeeType;
                        obj.DepartmentId = ObjEmployeeRecord_.EmployeeMasterRecords.DepartmentId;
                        obj.EmployeeName = ObjEmployeeRecord_.EmployeeMasterRecords.EmployeeName;
                        obj.EmployeeDesignation = ObjEmployeeRecord_.EmployeeMasterRecords.EmployeeDesignation;
                        obj.EmployeeDateInduction = ObjEmployeeRecord_.EmployeeMasterRecords.EmployeeDateInduction;
                        obj.MaritalStatus = ObjEmployeeRecord_.EmployeeMasterRecords.MaritalStatus;
                        obj.City = ObjEmployeeRecord_.EmployeeMasterRecords.City;
                        obj.EmployeeMobileNo = ObjEmployeeRecord_.EmployeeMasterRecords.EmployeeMobileNo;
                        obj.Address = ObjEmployeeRecord_.EmployeeMasterRecords.Address;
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

        public string GetEmployeeMasterRecordCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetEmployeeMasterRecordCount().FirstOrDefault();
                    var Code = "EMPR-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public new List<Entity.SMS_GetAllEmployeeMasterRecordDetails_Result> GetAllEmployeeMasterRecordDetails()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllEmployeeMasterRecordDetails_Result>();
                    List = context.SMS_GetAllEmployeeMasterRecordDetails().ToList();

                    return List.ToList();
                }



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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var EmployeeRecord = new BusinessObject.Module.SalaryCreate.EmployeeRecord();
                    EmployeeRecord.EmployeeMasterRecords = context.EmployeeMasterRecords.Where(x => x.EmployeeSalRecId == id).FirstOrDefault();
                    return EmployeeRecord;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteEmployeeRecordDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.EmployeeMasterRecords.Where(x => x.EmployeeSalRecId == Id).FirstOrDefault();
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

        #region Salary Record Details

        protected int UpdateSalaryRecordDetail(BusinessObject.Module.SalaryCreate.EmployeeRecord ObjEmployeeRecord_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ObjEmployeeRecord_.SalaryMasterRecords.SalaryRecordID == 0)
                    {

                        ObjEmployeeRecord_.SalaryMasterRecords.CreatedDate = DateTime.Now;
                        ObjEmployeeRecord_.SalaryMasterRecords.CreatedBy = UserId;
                        ObjEmployeeRecord_.SalaryMasterRecords.IsDeleted = false;
                        context.SalaryMasterRecords.Add(ObjEmployeeRecord_.SalaryMasterRecords);
                        context.SaveChanges();
                        id = ObjEmployeeRecord_.SalaryMasterRecords.SalaryRecordID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.SalaryMasterRecords.Where(x => x.SalaryRecordID == ObjEmployeeRecord_.SalaryMasterRecords.SalaryRecordID).FirstOrDefault();
                        obj.SalaryRecordJamiaCode = ObjEmployeeRecord_.SalaryMasterRecords.SalaryRecordJamiaCode;               
                        obj.Salary = ObjEmployeeRecord_.SalaryMasterRecords.Salary;
                        obj.SalaryApplicableDate = ObjEmployeeRecord_.SalaryMasterRecords.SalaryApplicableDate;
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

        public string GetSalaryMasterRecordCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetSalaryMasterRecordCount().FirstOrDefault();
                    var Code = "SAL-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public new List<Entity.SMS_GetAllSalaryMasterRecordDetails_Result> GetAllSalaryMasterRecordDetails()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllSalaryMasterRecordDetails_Result>();
                    List = context.SMS_GetAllSalaryMasterRecordDetails().ToList();

                    return List.ToList();
                }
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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var EmployeeRecord = new BusinessObject.Module.SalaryCreate.EmployeeRecord();
                    EmployeeRecord.SalaryMasterRecords = context.SalaryMasterRecords.Where(x => x.SalaryRecordID == id).FirstOrDefault();
                    return EmployeeRecord;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteSalaryRecordDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.SalaryMasterRecords.Where(x => x.SalaryRecordID == Id).FirstOrDefault();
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

        #region Allowance And Deduction   

        protected int UpdateAllowanceTypeDetail(Entity.AllowanceType ObjAllowanceType_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ObjAllowanceType_.AllowanceTypeID == 0)
                    {

                        ObjAllowanceType_.CreatedDate = DateTime.Now;
                        ObjAllowanceType_.CreatedBy = UserId;
                        ObjAllowanceType_.IsDeleted = false;
                        context.AllowanceTypes.Add(ObjAllowanceType_);
                        context.SaveChanges();
                        id = ObjAllowanceType_.AllowanceTypeID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.AllowanceTypes.Where(x => x.AllowanceTypeID == ObjAllowanceType_.AllowanceTypeID).FirstOrDefault();
                        obj.AllowanceTypeTitle = ObjAllowanceType_.AllowanceTypeTitle;
                        obj.AllowanceTypeDescriptions = ObjAllowanceType_.AllowanceTypeDescriptions;
                                             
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

        public string GetAllowanceTypeCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetAllowanceTypeCount().FirstOrDefault();
                    var Code = "ALWT-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public Entity.AllowanceType GetAllowanceTypeDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.AllowanceTypes.Where(x => x.AllowanceTypeID == id).FirstOrDefault();
                    return List;
                }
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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllAllowanceTypeDetails_Result>();
                    List = context.SMS_GetAllAllowanceTypeDetails().ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected int UpdateDeductionTypeDetail(Entity.DeductionType ObjDeductionType_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ObjDeductionType_.DeductionTypeID == 0)
                    {

                        ObjDeductionType_.CreatedDate = DateTime.Now;
                        ObjDeductionType_.CreatedBy = UserId;
                        ObjDeductionType_.IsDeleted = false;
                        context.DeductionTypes.Add(ObjDeductionType_);
                        context.SaveChanges();
                        id = ObjDeductionType_.DeductionTypeID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.DeductionTypes.Where(x => x.DeductionTypeID == ObjDeductionType_.DeductionTypeID).FirstOrDefault();
                        obj.DeductionTypeTitle = ObjDeductionType_.DeductionTypeTitle;
                        obj.DeductionTypeDescriptions = ObjDeductionType_.DeductionTypeDescriptions;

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

        public string GetDeductionTypeCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetDeductionTypeCount().FirstOrDefault();
                    var Code = "DEDT-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public Entity.DeductionType GetDeductionTypeDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.DeductionTypes.Where(x => x.DeductionTypeID == id).FirstOrDefault();
                    return List;
                }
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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetDeductionTypeDetails_Result>();
                    List = context.SMS_GetDeductionTypeDetails().ToList();
                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteAllowanceTypeRecordDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.AllowanceTypes.Where(x => x.AllowanceTypeID == Id).FirstOrDefault();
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

        protected bool DeleteDeductionTypeRecordDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.DeductionTypes.Where(x => x.DeductionTypeID == Id).FirstOrDefault();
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

        #region Allowance Record Info 

        protected int UpdateAllowanceRecordDetail(BusinessObject.Module.SalaryCreate.EmployeeRecord ObjEmployeeRecord_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ObjEmployeeRecord_.AllowanceRecordInfos.AllowanceRecordID == 0)
                    {

                        ObjEmployeeRecord_.AllowanceRecordInfos.CreatedDate = DateTime.Now;
                        ObjEmployeeRecord_.AllowanceRecordInfos.CreatedBy = UserId;
                        ObjEmployeeRecord_.AllowanceRecordInfos.IsDeleted = false;
                        context.AllowanceRecordInfoes.Add(ObjEmployeeRecord_.AllowanceRecordInfos);
                        context.SaveChanges();
                        id = ObjEmployeeRecord_.AllowanceRecordInfos.AllowanceRecordID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.AllowanceRecordInfoes.Where(x => x.AllowanceRecordID == ObjEmployeeRecord_.AllowanceRecordInfos.AllowanceRecordID).FirstOrDefault();
                        obj.AllowanceType = ObjEmployeeRecord_.AllowanceRecordInfos.AllowanceType;
                        obj.Amount = ObjEmployeeRecord_.AllowanceRecordInfos.Amount;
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

        public string GetAllowanceRecordCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetAllowanceRecordCount().FirstOrDefault();
                    var Code = "ALWR-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public new List<Entity.SMS_GetAllAllowanceRecordDetails_Result> GetAllAllowanceRecordDetails()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllAllowanceRecordDetails_Result>();
                    List = context.SMS_GetAllAllowanceRecordDetails().ToList();
                    return List.ToList();
                }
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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var EmployeeRecord = new BusinessObject.Module.SalaryCreate.EmployeeRecord();
                    EmployeeRecord.AllowanceRecordInfos = context.AllowanceRecordInfoes.Where(x => x.AllowanceRecordID == id).FirstOrDefault();
                    return EmployeeRecord;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteAllowanceRecordDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.AllowanceRecordInfoes.Where(x => x.AllowanceRecordID == Id).FirstOrDefault();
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

        #region Deduction Record Info 

        protected int UpdateDeductionRecordDetail(BusinessObject.Module.SalaryCreate.EmployeeRecord ObjEmployeeRecord_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ObjEmployeeRecord_.DeductionRecordInfos.DeductionRecordID == 0)
                    {

                        ObjEmployeeRecord_.DeductionRecordInfos.CreatedDate = DateTime.Now;
                        ObjEmployeeRecord_.DeductionRecordInfos.CreatedBy = UserId;
                        ObjEmployeeRecord_.DeductionRecordInfos.IsDeleted = false;
                        context.DeductionRecordInfoes.Add(ObjEmployeeRecord_.DeductionRecordInfos);
                        context.SaveChanges();
                        id = ObjEmployeeRecord_.DeductionRecordInfos.DeductionRecordID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.DeductionRecordInfoes.Where(x => x.DeductionRecordID == ObjEmployeeRecord_.DeductionRecordInfos.DeductionRecordID).FirstOrDefault();
                        obj.DeductionType = ObjEmployeeRecord_.DeductionRecordInfos.DeductionType;
                        obj.Amount = ObjEmployeeRecord_.DeductionRecordInfos.Amount;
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

        public string GetDeductionRecordCounts()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetDeductionRecordCount().FirstOrDefault();
                    var Code = "DEDR-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public new List<Entity.SMS_GetAllDeductionRecordDetails_Result> GetAllDeductionRecordDetails()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllDeductionRecordDetails_Result>();
                    List = context.SMS_GetAllDeductionRecordDetails().ToList();
                    return List.ToList();
                }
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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var EmployeeRecord = new BusinessObject.Module.SalaryCreate.EmployeeRecord();
                    EmployeeRecord.DeductionRecordInfos = context.DeductionRecordInfoes.Where(x => x.DeductionRecordID == id).FirstOrDefault();
                    return EmployeeRecord;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteDeductionRecordDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.DeductionRecordInfoes.Where(x => x.DeductionRecordID == Id).FirstOrDefault();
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

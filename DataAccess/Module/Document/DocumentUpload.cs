using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccess.Module.Document
{
    public class DocumentUpload : DataAccess.Base
    {
        protected int AddDocument(Entity.Document Document_, int UserId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Document_.DocumentId == 0)
                    {
                        Document_.CreatedDate = DateTime.Now;
                        Document_.CreatedBy = UserId;
                        Document_.IsDeleted = false;
                        context.Documents.Add(Document_);
                        context.SaveChanges();
                        return 1; // For Add Employee
                    }
                    else
                    {
                        //var obj = context.Employees.Where(x => x.EmployeeId == Employee_.EmployeeId).FirstOrDefault();
                        //obj.EmployeeCode = Employee_.EmployeeCode;
                        //obj.FirstName = Employee_.FirstName;
                        //obj.LastName = Employee_.LastName;
                        //obj.NIC = Employee_.NIC;
                        //obj.Phone = Employee_.Phone;
                        //obj.Mobile = Employee_.Mobile;
                        //obj.Address = Employee_.Address;
                        //obj.Email = Employee_.Email;
                        //obj.UnitId = Employee_.UnitId;
                        //obj.DivisionId = Employee_.DivisionId;
                        //obj.DepartmentId = Employee_.DepartmentId;
                        //obj.ModifiedDate = DateTime.Now;
                        //obj.ModifiedBy = UserId;
                        //context.SaveChanges();
                        return 2; // For Employee Update
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool DeleteDocument(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.Documents.Where(x => x.DocumentId == Id).FirstOrDefault();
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

        protected Entity.Document GetDocumentById(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.Documents.Where(x => x.DocumentId == Id).FirstOrDefault();

                    return objitem;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<Entity.GetAllDocuments_Result> GetAllDocument()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllDocuments_Result>();

                    List = context.GetAllDocuments().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected int AddDocumentSMS(Entity.SMSDocument Document_, int UserId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Document_.DocumentId == 0)
                    {
                        Document_.CreatedDate = DateTime.Now;
                        Document_.CreatedBy = UserId;
                        Document_.IsDeleted = false;
                        context.SMSDocuments.Add(Document_);
                        context.SaveChanges();
                        return 1; // For Add Employee
                    }
                    else
                    {
                        //var obj = context.Employees.Where(x => x.EmployeeId == Employee_.EmployeeId).FirstOrDefault();
                        //obj.EmployeeCode = Employee_.EmployeeCode;
                        //obj.FirstName = Employee_.FirstName;
                        //obj.LastName = Employee_.LastName;
                        //obj.NIC = Employee_.NIC;
                        //obj.Phone = Employee_.Phone;
                        //obj.Mobile = Employee_.Mobile;
                        //obj.Address = Employee_.Address;
                        //obj.Email = Employee_.Email;
                        //obj.UnitId = Employee_.UnitId;
                        //obj.DivisionId = Employee_.DivisionId;
                        //obj.DepartmentId = Employee_.DepartmentId;
                        //obj.ModifiedDate = DateTime.Now;
                        //obj.ModifiedBy = UserId;
                        //context.SaveChanges();
                        return 2; // For Employee Update
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected Entity.SMSDocument GetDocumentSMSById(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.SMSDocuments.Where(x => x.DocumentId == Id).FirstOrDefault();

                    return objitem;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool DeleteDocumentSMS(int Id, int UserId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.SMSDocuments.Where(x => x.DocumentId == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    objitem.ModifiedAt = DateTime.Now;
                    objitem.ModifiedBy = UserId;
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

        protected Entity.SMSDocument GetDocumentByIdSMS(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.SMSDocuments.Where(x => x.DocumentId == Id).FirstOrDefault();

                    return objitem;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<Entity.GetAllStdDocuments_Result> GetAllDocumentSMS()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllStdDocuments_Result>();

                    List = context.GetAllStdDocuments().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetEmployeeCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetEmployeeCount().FirstOrDefault();
                    var EmpId = "EMP-" + List;
                    return EmpId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }
    }
}
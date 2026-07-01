using System;
using System.Collections.Generic;

namespace BusinessLogic.Module.Document
{
    public sealed class DocumentUpload : DataAccess.Module.Document.DocumentUpload
    {
        public new int AddDocument(Entity.Document Document_, int UserId)
        {
            try
            {
                return base.AddDocument(Document_, UserId);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllDocuments_Result> GetAllDocument()
        {
            try
            {
                return base.GetAllDocument();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteDocument(int Id)
        {
            try
            {
                return base.DeleteDocument(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.Document GetDocumentById(int Id)
        {
            try
            {
                return base.GetDocumentById(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new int AddDocumentSMS(Entity.SMSDocument Document_, int UserId)
        {
            try
            {
                return base.AddDocumentSMS(Document_, UserId);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllStdDocuments_Result> GetAllDocumentSMS()
        {
            try
            {
                return base.GetAllDocumentSMS();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.SMSDocument GetDocumentSMSById(int Id)
        {
            try
            {
                return base.GetDocumentSMSById(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteDocumentSMS(int Id, int UserId)
        {
            try
            {
                return base.DeleteDocumentSMS(Id, UserId);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.SMSDocument GetDocumentByIdSMS(int Id)
        {
            try
            {
                return base.GetDocumentByIdSMS(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetEmployeeCount()
        {
            try
            {
                return base.GetEmployeeCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
    }
}
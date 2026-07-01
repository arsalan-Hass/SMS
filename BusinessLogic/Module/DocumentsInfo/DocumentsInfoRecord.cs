using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.DocumentsInfo
{
    public sealed class DocumentsInfoRecord : DataAccess.Module.DocumentsInfo.DocumentsInfoRecord
    {
        #region Land Document Record

        public int LandDocumentsInfoRecordAddEdit(BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord Obj_, int UserId, out string RequestNumber)
        {
            try
            {
                return base.LandDocumentsInfoRecordAddEdit(Obj_, UserId, out RequestNumber);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteLandDocumentRecord(int Id)
        {
            try
            {
                return base.DeleteLandDocumentRecord(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetALLLandDocumentRecord_Result> GetALLLandDocumentRecord()
        {
            try
            {
                return base.GetALLLandDocumentRecord();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetLandDocumentRecordCount()
        {
            try
            {
                return base.GetLandDocumentRecordCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.LandDocumentRecord GetLandDocumentRecordbyID(int? id)
        {
            try
            {
                return base.GetLandDocumentRecordbyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord GetLandDocumentsDetailsbyId(int? id)
        {
            try
            {
                return base.GetLandDocumentsDetailsbyId(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllLandDocumentRecordItemDeatil_Result> GetAllLandDocumentRecordItemDeatilByMasterId(int? id)
        {
            try
            {
                return base.GetAllLandDocumentRecordItemDeatilByMasterId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }


        #endregion Land Document Record

        #region Office Document Record

        public int OfficeDocumentsInfoRecordAddEdit(BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord Obj_, int UserId, out string RequestNumber)
        {
            try
            {
                return base.OfficeDocumentsInfoRecordAddEdit(Obj_, UserId, out RequestNumber);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteOfficeDocumentRecord(int Id)
        {
            try
            {
                return base.DeleteOfficeDocumentRecord(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetALLOfficeDocumentRecord_Result> GetALLOfficeDocumentRecord()
        {
            try
            {
                return base.GetALLOfficeDocumentRecord();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetOfficeDocumentRecordCount()
        {
            try
            {
                return base.GetOfficeDocumentRecordCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.OfficeDocumentRecord GetOfficeDocumentRecordbyID(int? id)
        {
            try
            {
                return base.GetOfficeDocumentRecordbyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord GetOfficeDocumentsDetailsbyId(int? id)
        {
            try
            {
                return base.GetOfficeDocumentsDetailsbyId(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllOfficeDocumentRecordItemDeatil_Result> GetAllOfficeDocumentRecordItemDeatilByMasterId(int? id)
        {
            try
            {
                return base.GetAllOfficeDocumentRecordItemDeatilByMasterId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion Office Document Record

        #region Office Document Record

        public int AudioAndVideoInfoRecordAddEdit(BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord Obj_, int UserId, out string RequestNumber)
        {
            try
            {
                return base.AudioAndVideoInfoRecordAddEdit(Obj_, UserId, out RequestNumber);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteAudioAndVideoRecord(int Id)
        {
            try
            {
                return base.DeleteAudioAndVideoRecord(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetALLAudioAndVideoRecord_Result> GetALLAudioAndVideoRecord()
        {
            try
            {
                return base.GetALLAudioAndVideoRecord();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetAudioAndVideoRecordCount()
        {
            try
            {
                return base.GetAudioAndVideoRecordCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new Entity.AudioAndVideoRecord GetAudioAndVideoRecordbyID(int? id)
        {
            try
            {
                return base.GetAudioAndVideoRecordbyID(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord GetOAudioAndVideoDetailsbyId(int? id)
        {
            try
            {
                return base.GetAudioAndVideoDetailsbyId(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllAudioAndVideoRecordItemDeatil_Result> GetAllAudioAndVideoRecordItemDeatilByMasterId(int? id)
        {
            try
            {
                return base.GetAllAudioAndVideoRecordItemDeatilByMasterId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion Office Document Record

    }
}

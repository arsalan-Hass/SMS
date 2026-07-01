using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.VisitorInfo
{
    public sealed class GuestInfo : DataAccess.Module.VisitorInfo.GuestInfo
    {
        #region GuestInfo

        public int UpdateGuestInfoDetail(BusinessObject.Module.VisitorInfo.GuestInfo GuestInfo_, int UserId, out string RequestNumber)
        {
            try
            {
                return base.UpdateGuestInfoDetail(GuestInfo_, UserId, out RequestNumber);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetGuestInfoCount()
        {
            try
            {
                return base.GetGuestInfoCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllGuestInfoMaster_Result> GetAllGuestInfoMaster()
        {
            try
            {
                return base.GetAllGuestInfoMaster();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.GuestInfoMaster GetGuestInfoMasterbyId(int? id)
        {
            try
            {
                return base.GetGuestInfoMasterbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.VisitorInfo.GuestInfo GetGuestInfoDetailsbyId(int? id)
        {
            try
            {
                return base.GetGuestInfoDetailsbyId(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteGuestInfo(int Id)
        {
            try
            {
                return base.DeleteGuestInfo(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteEGuestInfoDetailItem(int Id)
        {
            try
            {
                return base.DeleteEGuestInfoDetailItem(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool UpdateApprovalPriorityWises(int DetailId, string EmpWorkDailyBasisApproval, string Priority, string PerformanceStatus, string NatureWork, string DurationTime, string DateStartDuration, string DateEndDuration)
        {
            try
            {
                return base.UpdateApprovalPriorityWises(DetailId, EmpWorkDailyBasisApproval, Priority, PerformanceStatus, NatureWork, DurationTime, DateStartDuration, DateEndDuration);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteGuestInfoItemDeatil(int Id)
        {
            try
            {
                return base.DeleteGuestInfoItemDeatil(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteGuestInfoDetail(int Id)
        {
            try
            {
                return base.DeleteGuestInfoDetail(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Worker Leaves
        public new string GetWorkerLeavesCount()
        {
            try
            {
                return base.GetWorkerLeavesCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public long UpdateWorkerLeavesInfo(BusinessObject.Module.VisitorInfo.WorkerLeavesInfo WorkerInfo_, int UserId)
        {
            try
            {
                return base.UpdateWorkerLeavesInfo(WorkerInfo_, UserId);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllWorkerLeavesInfo_Result> GetAllWorkerLeavesInfo()
        {
            try
            {
                return base.GetAllWorkerLeavesInfo();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.WorkerLeavesInfo GetWorkerLeavesbyId(int? id)
        {
            try
            {
                return base.GetWorkerLeavesbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteWorkerLeaves(int Id)
        {
            try
            {
                return base.DeleteWorkerLeaves(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteWorkerLeavesInfoItemDeatil(int Id)
        {
            try
            {
                return base.DeleteWorkerLeavesInfoItemDeatil(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteWorkerLeavesInfoDetail(int Id)
        {
            try
            {
                return base.DeleteWorkerLeavesInfoDetail(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new BusinessObject.Module.VisitorInfo.WorkerLeavesInfo GetWorkerLeavesInfoDetailsbyId(long? id)
        {
            try
            {
                return base.GetWorkerLeavesInfoDetailsbyId(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion

        #region In Out Record

        public int UpdateInOutRecordDetail(BusinessObject.Module.VisitorInfo.InOutRecordsInfo InOutRecordsInfo_, int UserId)
        {
            try
            {
                return base.UpdateInOutRecordDetail(InOutRecordsInfo_, UserId );
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetInOutRecordCount()
        {
            try
            {
                return base.GetInOutRecordCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllInOutRecordMasteDetail_Result> GetAllInOutRecordMasteDetail()
        {
            try
            {
                return base.GetAllInOutRecordMasteDetail();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.InOutRecordMaster GetInOutRecordInfoMasterbyId(int? id)
        {
            try
            {
                return base.GetInOutRecordInfoMasterbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteInOutRecordInfoDetail(int Id)
        {
            try
            {
                return base.DeleteInOutRecordInfoDetail(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        #region CraftsmanInfo

        public int UpdateCraftsmanInfoDetail(BusinessObject.Module.VisitorInfo.CraftsmanInfo CraftsmanInfo_, int UserId, out string RequestNumber)
        {
            try
            {
                return base.UpdateCraftsmanInfoDetail(CraftsmanInfo_, UserId, out RequestNumber);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetCraftsmanInfoCount()
        {
            try
            {
                return base.GetCraftsmanInfoCount();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.SMS_GetAllCraftsmanInfoMaster_Result> GetAllCraftsmanInfoMaster()
        {
            try
            {
                return base.GetAllCraftsmanInfoMaster();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.CraftsmanInfoMaster GetCraftsmanInfoMasterbyId(int? id)
        {
            try
            {
                return base.GetCraftsmanInfoMasterbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new BusinessObject.Module.VisitorInfo.CraftsmanInfo GetCraftsmanInfoDetailsbyId(int? id)
        {
            try
            {
                return base.GetCraftsmanInfoDetailsbyId(id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteCraftsmanInfo(int Id)
        {
            try
            {
                return base.DeleteCraftsmanInfo(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteECraftsmanInfoDetailItem(int Id)
        {
            try
            {
                return base.DeleteECraftsmanInfoDetailItem(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
       
        public new bool DeleteCraftsmanInfoItemDeatil(int Id)
        {
            try
            {
                return base.DeleteCraftsmanInfoItemDeatil(Id);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteCraftsmanInfoDetail(int Id)
        {
            try
            {
                return base.DeleteCraftsmanInfoDetail(Id);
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

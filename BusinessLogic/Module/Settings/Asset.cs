using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
   public sealed class Asset : DataAccess.Module.Settings.Asset
    {
        #region Add/Update/Delete

        public new int UpdateAsset(Entity.Asset IT_, int UserId)
        {
            try
            {
                return base.UpdateAsset(IT_, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteAsset(int Id)
        {
            try
            {
                return base.DeleteAsset(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllAsset_Result> GetAllAsset()
        {
            try
            {
                return base.GetAllAssets();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.Asset GetAssetbyId(int? id)
        {
            try
            {
                return base.GetAssetbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }



        public new string GetAssetCount()
        {
            try
            {
                return base.GetAssetCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllAsset_Result> GetAllAssetById(int? id)
        {
            return base.GetAllAssetById(id);
        }
        #endregion

        public new Entity.Asset GetAssetCharges(int? id)
        {
            try
            {
                return base.GetAssetCharges(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
    }
}

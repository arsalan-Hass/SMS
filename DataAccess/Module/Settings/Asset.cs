using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
    public class Asset : Base
    {

        protected int UpdateAsset(Entity.Asset IT_, int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (IT_.AssetID == 0)
                    {
                        IT_.CreatedDate = DateTime.Now;
                        IT_.CreatedBy = UserId;
                        IT_.IsDeleted = false;
                        context.Assets.Add(IT_);
                        context.SaveChanges();
                        return 1;
                    }
                    else
                    {
                        var obj = context.Assets.Where(x => x.AssetID == IT_.AssetID).FirstOrDefault();
                        obj.AssetCode = IT_.AssetCode;
                        obj.AssetName = IT_.AssetName;
                        obj.AssetLocation = IT_.AssetLocation;
                        //obj.AssetMergeCode = IT_.AssetMergeCode;
                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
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

        protected bool DeleteAsset(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.Assets.Where(x => x.AssetID == Id).FirstOrDefault();                  
                    if (obj != null)
                        obj.IsDeleted = true;
                    else
                   {
                        return false;
                   }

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
        public List<Entity.GetAllAsset_Result> GetAllAssets()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllAsset_Result>();
                    List = context.GetAllAsset().ToList();
                    return List;
                }


            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.Asset GetAssetbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ServicesList = BusinessObject.Module.Servicess.Services;
                    var objServices = context.Assets.Where(x => x.AssetID == id).FirstOrDefault();

                    return objServices;
                }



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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetAssetCount().FirstOrDefault();
                    var Code = "A-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.GetAllAsset_Result> GetAllAssetById(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllAsset_Result>();

                    List = context.GetAllAsset().Where(x=>x.AssetID == id).ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.Asset GetAssetCharges(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var ItemList = context.Assets.Where(x => x.AssetID == id).FirstOrDefault();
                    return ItemList;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
    }
}

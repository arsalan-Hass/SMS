using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
    public class SubStore : Base
    {
        protected int UpdateSubStore(Entity.SubStore SubStore_, int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (SubStore_.SubStoreID == 0)
                    {
                        SubStore_.CreatedDate = DateTime.Now;
                        SubStore_.CreatedBy = UserId;
                        SubStore_.IsDeleted = false;
                        context.SubStores.Add(SubStore_);
                        context.SaveChanges();
                        return 1;
                    }
                    else
                    {
                        var obj = context.SubStores.Where(x => x.SubStoreID == SubStore_.SubStoreID).FirstOrDefault();
                        obj.SubStoreTitle = SubStore_.SubStoreTitle;
                        obj.SubStoreDescription = SubStore_.SubStoreDescription;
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

        protected bool DeleteSubStore(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.SubStores.Where(x => x.SubStoreID == Id).FirstOrDefault();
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

        public List<Entity.SMS_GetAllSubStoreDetails_Result> GetAllSubStoreDetails()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllSubStoreDetails_Result>();
                    List = context.SMS_GetAllSubStoreDetails().ToList();
                    return List;
                }


            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.SubStore GetSubStorebyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ServicesList = BusinessObject.Module.Servicess.Services;
                    var objSubStores = context.SubStores.Where(x => x.SubStoreID == id).FirstOrDefault();

                    return objSubStores;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetSubStoreCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetSubStoreCount().FirstOrDefault();
                    var Code = "SS-" + Count;
                    return Code;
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

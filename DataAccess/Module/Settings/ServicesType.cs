using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
    public class ServicesType : Base
    {

        protected int UpdateServicesType(Entity.ServicesType IT_, int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (IT_.ServicesId == 0)
                    {
                        IT_.CreatedDate = DateTime.Now;
                        IT_.CreatedBy = UserId;
                        IT_.IsDeleted = false;
                        context.ServicesTypes.Add(IT_);
                        context.SaveChanges();
                        return 1;
                    }
                    else
                    {
                        var obj = context.ServicesTypes.Where(x => x.ServicesId == IT_.ServicesId).FirstOrDefault();
                        obj.ServicesCode = IT_.ServicesCode;
                        obj.Title = IT_.Title;
                        obj.Description = IT_.Description;
                        obj.ServiceCharges = IT_.ServiceCharges;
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

        protected bool DeleteServicesType(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.ServicesTypes.Where(x => x.ServicesId == Id).FirstOrDefault();                  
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
        public List<Entity.GetAllServicesType_Result> GetAllServicesTypes()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllServicesType_Result>();
                    List = context.GetAllServicesType().ToList();
                    return List;
                }


            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.ServicesType GetServicesTypebyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ServicesList = BusinessObject.Module.Servicess.Services;
                    var objServices = context.ServicesTypes.Where(x => x.ServicesId == id).FirstOrDefault();

                    return objServices;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        //protected bool UnitStatusChange(List<BusinessObject.CommonID> lst, string type, int id)
        //{
        //    try
        //    {

        //        using (var context = new Entity.InventoryManagementEntities())
        //        {
        //            foreach (var Services in lst)
        //            {
        //                int _ID = int.Parse(Services.Id);
        //                Entity.Unit obj = context.Units.Where(x => x.UnitId == _ID).FirstOrDefault();



        //                if (type == "Delete")
        //                {
        //                    obj.IsDeleted = true;
        //                }
        //                context.SaveChanges();
        //            }

        //            return true;
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}

        //protected List<Entity.Unit> GetUnit()
        //{
        //    try
        //    {

        //        using (var context = new Entity.InventoryManagementEntities())
        //        {
        //            return context.Units.Where(x => x.IsDeleted == false).ToList();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}

        public new string GetServicesTypeCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetServicesTypeCount().FirstOrDefault();
                    var Code = "SER-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.GetAllServicesType_Result> GetAllServicesTypeById(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllServicesType_Result>();

                    List = context.GetAllServicesType().Where(x=>x.ServicesId == id).ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.ServicesType GetServicesTypeCharges(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var ItemList = context.ServicesTypes.Where(x => x.ServicesId == id).FirstOrDefault();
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

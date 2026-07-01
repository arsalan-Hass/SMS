using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
   public class ItemSubType : Base
    {
        protected int UpdateItemSubType(Entity.ItemSubType IST_, int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (IST_.ItemSubTypeId == 0)
                    {
                        IST_.CreatedDate = DateTime.Now;
                        IST_.CreatedBy = UserId;
                        IST_.IsDeleted = false;
                        context.ItemSubTypes.Add(IST_);
                        context.SaveChanges();
                        return 1;
                    }
                    else
                    {
                        var obj = context.ItemSubTypes.Where(x => x.ItemSubTypeId == IST_.ItemSubTypeId).FirstOrDefault();
                        //obj.DepartmentID = IST_.DepartmentID;
                        obj.ItemTypeId = IST_.ItemTypeId;
                        obj.Title = IST_.Title;
                        obj.Description = IST_.Description;
                        //obj.DivisionID = IST_.DivisionID;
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

        protected bool DeleteItemSubType(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.ItemSubTypes.Where(x => x.ItemSubTypeId == Id).FirstOrDefault();
                    var objitem = context.Items.Where(x => x.ItemSubTypeId == Id).FirstOrDefault();

                    if (objitem == null)
                    {
                        obj.IsDeleted = true;
                    }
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
        public List<Entity.GetAllItemSubType_Result> GetAllItemSubTypes()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllItemSubType_Result>();
                    List = context.GetAllItemSubType ().ToList();
                    return List;
                }


            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.ItemSubType GetItemSubTypebyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var objItem = context.ItemSubTypes.Where(x => x.ItemSubTypeId == id).FirstOrDefault();

                    return objItem;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllItemSubType_Result> GetAllItemSubTypebyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.GetAllItemSubType().Where(x=>x.ItemTypeId == id).ToList();

                    return List;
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
        //            foreach (var item in lst)
        //            {
        //                int _ID = int.Parse(item.Id);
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

        public new string GetItemSubTypeCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetItemSubTypeCount().FirstOrDefault();
                    var Code = "IST-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.ItemType> GetItemTypebyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var objItem = context.ItemTypes.Where(x => x.DepartmentId == id && x.IsDeleted == false).ToList();
                    return objItem;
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

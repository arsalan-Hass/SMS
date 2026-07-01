using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
    public class ItemType : Base
    {

        protected int UpdateItemType(Entity.ItemType IT_, int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (IT_.ItemTypeId == 0)
                    {
                        IT_.CreatedDate = DateTime.Now;
                        IT_.CreatedBy = UserId;
                        IT_.IsDeleted = false;
                        context.ItemTypes.Add(IT_);
                        context.SaveChanges();
                        return 1;
                    }
                    else
                    {
                        var obj = context.ItemTypes.Where(x => x.ItemTypeId == IT_.ItemTypeId).FirstOrDefault();
                        obj.ItemTypeCode = IT_.ItemTypeCode;
                        obj.Title = IT_.Title;
                        obj.Description = IT_.Description;
                        //obj.DivisionID = IT_.DivisionID;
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

        protected bool DeleteItemType(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.ItemTypes.Where(x => x.ItemTypeId == Id).FirstOrDefault();
                    var objItemType = context.ItemSubTypes.Where(x => x.ItemTypeId == Id).FirstOrDefault();

                    if (objItemType == null)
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
        public List<Entity.GetAllItemType_Result> GetAllItemTypes()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllItemType_Result>();
                    List = context.GetAllItemType().ToList();
                    return List;
                }


            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.ItemType GetItemTypebyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var objItem = context.ItemTypes.Where(x => x.ItemTypeId == id).FirstOrDefault();

                    return objItem;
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

        public new string GetItemTypeCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetItemTypeCount().FirstOrDefault();
                    var Code = "ITT-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.GetAllItemType_Result> GetAllItemTypeById(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllItemType_Result>();

                    List = context.GetAllItemType().Where(x=>x.ItemTypeId == id).ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllItemType_Result> GetAllItemTypeByDeptID(int DeptID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllItemType_Result>();

                    List = context.GetAllItemType().Where(x => x.DepartmentId == DeptID).ToList();

                    return List.ToList();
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

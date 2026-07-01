using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Items
{
   public class Items : DataAccess.Base
    {
        protected int UpdateItems(BusinessObject.Module.Items.Item item_ ,int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (item_.ID == 0)
                    {
                        Entity.Item Item = new Entity.Item();
                        Item.ItemName_en = item_.ItemName_en;
                        Item.ItemName_ur = item_.ItemName_ur;
                        Item.ItemCode = item_.ItemCode;
                        Item.Price = item_.Price;
                        Item.UnitMeasures = item_.UnitMeasures;
                        Item.UnitQuantity = item_.UnitQuantity;
                        Item.ProjectID = item_.ProjectID;
                        Item.ItemSubTypeId = item_.ItemSubTypeId;
                        Item.ItemTypeId = item_.ItemTypeId;
                        Item.CreatedDate = DateTime.Now;
                        Item.CreatedBy = UserId;
                        Item.IsDeleted = false;
                        if (item_.isChecked)
                        {
                            Item.Status = "Active";
                        }
                        else
                        {
                            Item.Status = "InActive";
                        }

                        if (item_.isItemStoreTypeChecked)
                        { 
                            Item.ItemInStoreType = "Main Store";
                        }
                        else
                        { 
                            Item.ItemInStoreType = "Sub Store";
                        }
                        if (item_.isCheckedFastMovingItem)
                        {
                            Item.IsFastMovingItem = "No";
                        }
                        else
                        {
                            Item.IsFastMovingItem = "Yes";
                        }
                        if (item_.isItemConsumableChecked)
                        {
                            Item.ItemInConsumable = "Consumable";
                        }
                        else
                        {
                            Item.ItemInConsumable = "Non-Consumable";
                        }
                        Item.ItemInStock =  item_.ItemInStock == null ? 0 : item_.ItemInStock;
                        Item.DepartmentID = item_.DepartmentID;
                        Item.PointOfPurchase = item_.PointOfPurchase;
                        Item.LocationInStoreId = item_.LocationInStoreId;
                        Item.LocationInStoreDetail = item_.LocationInStoreDetail;
                        Item.JamiaLocation = item_.JamiaLocation;
                        //Item.DivisionID = item_.DivisionID;
                        context.Items.Add(Item);
                        context.SaveChanges();
                        return 1;
                    }
                    else {
                        var objitem = context.Items.Where(x => x.ID == item_.ID).FirstOrDefault();
                        //objitem.ItemName_en = item_.ItemName_en;
                        //objitem.ItemName_ur = item_.ItemName_ur;
                        //objitem.ItemCode = item_.ItemCode;
                        //objitem.Price = item_.Price;
                        //objitem.UnitMeasures = item_.UnitMeasures;
                        //objitem.UnitQuantity = item_.UnitQuantity;
                        //objitem.ItemSubTypeId = item_.ItemSubTypeId;
                        //objitem.ItemTypeId = item_.ItemTypeId;
                        //objitem.ProjectID = item_.ProjectID;
                        //objitem.DepartmentID = item_.DepartmentID;
                        //objitem.PointOfPurchase = item_.PointOfPurchase;
                        //objitem.LocationInStoreId = item_.LocationInStoreId;
                        //objitem.LocationInStoreDetail = item_.LocationInStoreDetail;
                        //objitem.JamiaLocation = item_.JamiaLocation;
                        ////objitem.DivisionID = item_.DivisionID;
                        //objitem.ModifiedDate = DateTime.Now;
                        //objitem.ModifiedBy = UserId;
                        //objitem.ItemInStock = item_.ItemInStock == null ? 0 : item_.ItemInStock;
                        //if (item_.isChecked)
                        //{ 
                        //    objitem.Status = "Active";
                        //}
                        //else
                        //{ 
                        //    objitem.Status = "InActive";
                        //}

                        //if (item_.isItemStoreTypeChecked)
                        //{ 
                        //    objitem.ItemInStoreType = "Main Store";
                        //}
                        //else
                        //{ 
                        //    objitem.ItemInStoreType = "Sub Store";
                        //}
                        //if (item_.isCheckedFastMovingItem)
                        //{
                        //    objitem.IsFastMovingItem = "No";
                        //}
                        //else
                        //{
                        //    objitem.IsFastMovingItem = "Yes";
                        //}
                        //if (item_.isItemConsumableChecked)
                        //{
                        //    objitem.ItemInConsumable = "Consumable";
                        //}
                        //else
                        //{
                        //    objitem.ItemInConsumable = "Non-Consumable";
                        //}
                        objitem.ItemBarCode = item_.ItemBarCode;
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

        protected bool DeleteItems(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                        var objitem = context.Items.Where(x => x.ID == Id).FirstOrDefault();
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
        public new List<Entity.GetAllItems_Result> GetAllItems()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var ItemList = new List<Entity.GetAllItems_Result>();
                    ItemList = context.GetAllItems().ToList();
                    
                    return ItemList.ToList();
                }

                  

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.Item GetItembyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var ItemList = context.Items.Where(x => x.ID == id).FirstOrDefault();

                    return ItemList;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool ItemStatusChange(List<BusinessObject.CommonID> lst, string type, int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    foreach (var item in lst)
                    {
                        int _ID = int.Parse(item.Id);
                        Entity.Item obj = context.Items.Where(x => x.ID == _ID).FirstOrDefault();

                        if (type == "Delete")
                        {
                            obj.IsDeleted = true;
                        }
                        else
                        {
                            if (obj.Status == "Active")
                                obj.Status = "InActive";
                            else
                                obj.Status = "Active";
                        }

                        context.SaveChanges();
                    }

                    return true;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public  string GetItemCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetitemCount().FirstOrDefault();
                    var Code = "ITM-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public new List<Entity.GetTotalItems_Result> GetNoOfItems()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = new List<Entity.GetTotalItems_Result>();
                    obj = context.GetTotalItems().ToList();
                    return obj;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new int GetTotolCountOfItems(int UserDepartmentId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    int Obj = 0;
                    if (UserDepartmentId != 0)
                    {
                        Obj = (from Items in context.Items
                               join u in context.Users
                                   on Items.CreatedBy equals u.UserID
                               where Items.Status == "Active" && u.DepartmentId == UserDepartmentId && Items.IsDeleted == false
                               select Items).Count();
                    }
                    else
                    {
                        Obj = context.Items.Where(x => x.Status == "Active" && x.IsDeleted == false).Count();
                    }
                    
                    return Obj;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return 0;
            }
        }

        public string GetTotolCostOfItems(int UserDepartmentId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    var obj = context.GetTotalAmountOfItems(UserDepartmentId).FirstOrDefault().ToString();
                    return obj;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        protected List<Entity.Item> GetAllItemByExport()
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Items.Where(x => x.IsDeleted == false).ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<Entity.Item> GetItemListbyDepart(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    string DepartmentCode = context.Departments.Where(x => x.IsDeleted == false && x.DepartmentId == id).Select(x => x.DepartmentCode).FirstOrDefault();
                    if (DepartmentCode == "DPT-0006")
                    {
                        var List = new List<Entity.Item>();
                        List = context.Items.Where(x => x.IsDeleted == false && x.DepartmentID == id && x.ItemInStoreType == "Main Store").ToList();
                        return List.ToList();
                    }
                  else
                    {
                        var List = new List<Entity.Item>();
                        List = context.Items.Where(x => x.IsDeleted == false).ToList();
                        return List.ToList();
                    }
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.ExportItems_Result> GetFilterItems(string type, string SearchClause)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    var List = new List<Entity.ExportItems_Result>();
                    List = context.ExportItems(type,SearchClause).ToList();
                    return List;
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

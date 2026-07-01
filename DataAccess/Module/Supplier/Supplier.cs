using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Supplier
{
 public class Supplier : DataAccess.Base
    {

        protected int UpdateSupplier(BusinessObject.Module.Supplier.Supplier supplier_, int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (supplier_.ID == 0)
                    {
                        Entity.Supplier supplier = new Entity.Supplier();
                        supplier.CompanyName = supplier_.CompanyName;
                        supplier.ContactPerson = supplier_.ContactPerson;
                        supplier.ContactNumber1 = supplier_.ContactNumber1;
                        supplier.ContactNumber2 = supplier_.ContactNumber2;
                        supplier.Address = supplier_.Address;
                        supplier.SupplierCode = supplier_.SupplierCode;
                        supplier.CreatedDate = DateTime.Now;
                        supplier.CreatedBy = UserId;
                        if (supplier_.isChecked)
                        {
                            supplier.Status = "Active";
                        }
                        else
                        {
                            supplier.Status = "InActive";
                        }
                        if (supplier_.isSupplierTypeChecked)
                        {
                            supplier.SupplierTypes = "Goods";
                        }
                        else
                        {
                            supplier.SupplierTypes = "Services";
                        }
                        supplier.IsDeleted = false;
                        context.Suppliers.Add(supplier);
                        context.SaveChanges();
                        return 1; // For add
                    }
                    else
                    {
                        var objSupplier = context.Suppliers.Where(x => x.ID == supplier_.ID).FirstOrDefault();
                        objSupplier.CompanyName = supplier_.CompanyName;
                        objSupplier.ContactPerson = supplier_.ContactPerson;
                        objSupplier.ContactNumber1 = supplier_.ContactNumber1;
                        objSupplier.ContactNumber2 = supplier_.ContactNumber2;
                        objSupplier.SupplierCode = supplier_.SupplierCode;
                        if (supplier_.isChecked)
                        {
                            objSupplier.Status = "Active";
                        }
                        else
                        {
                            objSupplier.Status = "InActive";
                        }
                        if (supplier_.isSupplierTypeChecked)
                        {
                            objSupplier.SupplierTypes = "Goods";
                        }
                        else
                        {
                            objSupplier.SupplierTypes = "Services";
                        }
                        objSupplier.Address = supplier_.Address;
                        objSupplier.ModifiedDate = DateTime.Now;
                        objSupplier.ModifiedBy = UserId;
                        context.SaveChanges();
                        return 2; // For update
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool DeleteSupplier(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objsupplier = context.Suppliers.Where(x => x.ID == Id).FirstOrDefault();
                    objsupplier.IsDeleted = true;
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
        public List<Entity.Supplier> GetAllSupplier()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var SupplierList = new List<Entity.Supplier>();
                    SupplierList = context.Suppliers.Where(x => x.IsDeleted == false).ToList();

                    return SupplierList.ToList();
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public Entity.Supplier GetSupplierbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var SupplierList = context.Suppliers.Where(x => x.ID == id).FirstOrDefault();

                    return SupplierList;
                } 

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.Supplier> GetSupplierbyServices(string Name)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var SupplierList = context.Suppliers.Where(x => x.SupplierTypes == Name).ToList();

                    return SupplierList.ToList();
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.Supplier> GetSupplierbyEditable(string MergeOrderID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    Entity.PurchaseOrderMaster obj = context.PurchaseOrderMasters.Where(x => x.MergeOrderID == MergeOrderID).FirstOrDefault();
                    var SupplierList = context.Suppliers.Where(x => x.ID == obj.SupplierId).ToList();

                    return SupplierList.ToList();
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool SupplierStatusChange(List<BusinessObject.CommonID> lst, string type, int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    foreach (var item in lst)
                    {
                        int _ID = int.Parse(item.Id);
                        Entity.Supplier obj = context.Suppliers.Where(x => x.ID == _ID).FirstOrDefault();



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

        public new string GetSupplierCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetSupplierCount().FirstOrDefault();
                    var Code = "SUP-" + Count;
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

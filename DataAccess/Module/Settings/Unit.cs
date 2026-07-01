using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings 
{
    public class Unit: Base
    {
        protected int UpdateUnits(Entity.Unit Unit_, int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Unit_.UnitId == 0)
                    {
                        Unit_.CreatedDate = DateTime.Now;
                        Unit_.CreatedBy = UserId;
                        Unit_.IsDeleted = false;
                        context.Units.Add(Unit_);
                        context.SaveChanges();
                        return 1;
                    }
                    else
                    {
                        var objunit = context.Units.Where(x => x.UnitId == Unit_.UnitId).FirstOrDefault();
                        objunit.UnitCode = Unit_.UnitCode;
                        objunit.Title = Unit_.Title;
                        objunit.Description = Unit_.Description;
                        objunit.ModifiedDate = DateTime.Now;
                        objunit.ModifiedBy = UserId;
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

        protected bool DeleteUnit(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.Units.Where(x => x.UnitId == Id).FirstOrDefault();
                    var objdiv = context.Divisions.Where(x => x.UnitId == Id).FirstOrDefault();
                   
                    if (objdiv == null )
                        objitem.IsDeleted = true;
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
        public List<Entity.GetAllUnits_Result> GetAllUnits()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var UnitList = new List<Entity.GetAllUnits_Result>();
                    UnitList= context.GetAllUnits().ToList();
                    return UnitList;
                }
                

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.Unit GetUnitbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var UnitList = context.Units.Where(x => x.UnitId == id).FirstOrDefault();

                    return UnitList;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool UnitStatusChange(List<BusinessObject.CommonID> lst, string type, int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    foreach (var item in lst)
                    {
                        int _ID = int.Parse(item.Id);
                        Entity.Unit obj = context.Units.Where(x => x.UnitId == _ID).FirstOrDefault();



                        if (type == "Delete")
                        {
                            obj.IsDeleted = true;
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

        protected List<Entity.Unit> GetUnit()
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Units.Where(x=>x.IsDeleted == false).ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetUnitCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetUnitCount().FirstOrDefault();
                    var Code = "UNT-" + Count;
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

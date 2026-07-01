using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
    public class MilkSaleConsumption: Base
    {
        protected int UpdateMilkSaleConsumption(Entity.MilkSaleConsumption MilkSaleConsumption_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (MilkSaleConsumption_.MilkSaleConsumptionID == 0)
                    {

                        MilkSaleConsumption_.CreatedDate = DateTime.Now;
                        MilkSaleConsumption_.CreatedBy = UserId;
                        MilkSaleConsumption_.IsDeleted = false;
                        context.MilkSaleConsumptions.Add(MilkSaleConsumption_);
                        context.SaveChanges();
                        id = MilkSaleConsumption_.MilkSaleConsumptionID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.MilkSaleConsumptions.Where(x => x.MilkSaleConsumptionID == MilkSaleConsumption_.MilkSaleConsumptionID).FirstOrDefault();
                        obj.MilkSaleConsumptionDateTime = MilkSaleConsumption_.MilkSaleConsumptionDateTime;
                        obj.MilkSaleConsumptionTime = MilkSaleConsumption_.MilkSaleConsumptionTime;
                        obj.MilkSaleConsumptionQty = MilkSaleConsumption_.MilkSaleConsumptionQty;
                        obj.MilkSaleConsumptionUser = MilkSaleConsumption_.MilkSaleConsumptionUser;
                        obj.MilkSaleConsumptionStaffName = MilkSaleConsumption_.MilkSaleConsumptionStaffName;
                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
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

        protected bool DeleteMilkSaleConsumption(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.MilkSaleConsumptions.Where(x => x.MilkSaleConsumptionID == Id).FirstOrDefault();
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
        public new List<Entity.GetAllMilkSaleConsumption_Result> GetAllMilkSaleConsumption()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllMilkSaleConsumption_Result>();
                    List = context.GetAllMilkSaleConsumption().ToList();

                    return List.ToList();
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.MilkSaleConsumption GetMilkSaleConsumptionbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.MilkSaleConsumptions.Where(x => x.MilkSaleConsumptionID == id).FirstOrDefault();

                    return List;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public string GetMilkSaleConsumptionCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetMilkSaleConsumptionCount().FirstOrDefault();
                    var Code = "Milk-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.GetMilkSaleConsumptionMonthlyReport_Result> GetMilkSaleConsumptionMonthlyReport(string fromDate, string toDate, int itemId, int DeparmetId, string IsFastMovingItem)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    var List = new List<Entity.GetMilkSaleConsumptionMonthlyReport_Result>();
                    List = context.GetMilkSaleConsumptionMonthlyReport(fromDate, toDate).ToList();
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

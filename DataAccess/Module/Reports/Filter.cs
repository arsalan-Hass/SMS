using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Reports
{
   public class Filter: Base
    {
        public List<Entity.ExportItems_Result> GetFilterItems(string type , string SearchClause)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = new List<Entity.ExportItems_Result>();
                    List = context.ExportItems(type, SearchClause).ToList();

                    return List;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.ReportEmployeer_Result> GetReportEmployee(string type, string SearchClause)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    
                    var List = new List<Entity.ReportEmployeer_Result>();
                    List = context.ReportEmployeer(type, SearchClause).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
   


        public List<Entity.OrderSummaryReport_Result> GetOrderSummaryReport(string type, string SearchClause,string Quantity)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    var List = new List<Entity.OrderSummaryReport_Result>();
                    List = context.OrderSummaryReport(type, SearchClause, Quantity).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public List<Entity.OrderDetailReport_Result> GetOrderDetailReport(string type, string SearchClause, string Quantity)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    var List = new List<Entity.OrderDetailReport_Result>();
                    List = context.OrderDetailReport(type, SearchClause, Quantity).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.LookupType> GetOrderStatus()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    var List = new List<Entity.LookupType>();
                    List = context.LookupTypes.Where(x=>x.Type == "PurchaseOrderStatus").ToList();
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

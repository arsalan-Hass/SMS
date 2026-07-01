using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.PurchaseOrder
{
    public class PurchaseOrder : Base
    {
        protected int UpdatePurchaseOrder(BusinessObject.Module.PurchaseOrder.PurchaseOrder obj, int UserId ,out string RequestNumber)
        {
            RequestNumber = "";
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExistPOM = context.PurchaseOrderMasters.Where(x => x.RequestNumber == obj.PurchaseOrderMaster.RequestNumber && x.CreatedBy !=UserId).FirstOrDefault();
                    //var IsExistPOD = context.PurchaseOrderDetails.Where(x => x.PurchaseOrderMasterID == IsExistPOM.PurchaseOrderMasterID).ToList();
                    if (IsExistPOM != null)
                    {
                        var Count = context.GetPurchaseOrderCount().FirstOrDefault();
                        obj.PurchaseOrderMaster.RequestNumber = "PR-" + Count;
                        RequestNumber = obj.PurchaseOrderMaster.RequestNumber;
                    }
                        if (obj.PurchaseOrderMaster.SupplierTypes == "1")
                    {
                        obj.PurchaseOrderMaster.SupplierTypes = "Services";
                    }
                    else if (obj.PurchaseOrderMaster.SupplierTypes == "2")
                    {
                        obj.PurchaseOrderMaster.SupplierTypes = "Goods";
                    }
                    else if (obj.PurchaseOrderMaster.SupplierTypes == "3")
                    {
                        obj.PurchaseOrderMaster.SupplierTypes = "Repair";
                    }
                    if (obj.isSupplierTypeChecked)
                    {
                        obj.AssetStatus = "InHouse";
                    }
                    else
                    {
                        obj.AssetStatus = "OutSide";
                    }
                    if(obj.PurchaseOrderMaster.SupplierTypes == "Repair" && obj.AssetStatus == "OutSide")
                    {
                        obj.RepairReturnDate = obj.PurchaseOrderMaster.RepairReturnDate;
                    }
                    else
                    {
                        obj.RepairReturnDate = null;
                    }
                    //var Status = context.LookupTypes.Where(x => x.Type == "PurchaseOrderStatus" && x.Values == "1").Select(x => x.Text).FirstOrDefault();
                    base.SavePurchase_Order(obj.PurchaseOrderMaster.RequestNumber,
                        obj.PurchaseOrderMaster.DepartmentId,
                        obj.PurchaseOrderMaster.Status,
                        obj.PurchaseOrderMaster.RequestBy,
                        obj.PurchaseOrderMaster.VerifiedBy,
                        obj.PurchaseOrderMaster.ApprovedBy,
                        UserId,
                        obj.PurchaseOrderMaster.CreatedDate,
                        obj.PurchaseOrderMaster.ModifiedBy,
                        obj.PurchaseOrderMaster.ModifiedDate,
                        obj.PurchaseOrderDetail.ItemId,
                        obj.PurchaseOrderDetail.ServicesId,
                        obj.PurchaseOrderDetail.AssetId,
                        obj.PurchaseOrderDetail.Rate,
                        obj.PurchaseOrderDetail.Rate,
                        obj.PurchaseOrderDetail.UnitMeasures,
                        obj.PurchaseOrderDetail.RequestQuantity,
                        obj.PurchaseOrderDetail.AcceptedQuantity,
                        obj.PurchaseOrderDetail.ItemStatus,
                        obj.PurchaseOrderDetail.ApprovedQuantity,
                        obj.PurchaseOrderDetail.RecievedQuantity,
                        obj.PurchaseOrderDetail.ActualRateByUnit,
                        obj.PurchaseOrderDetail.ItemPayableAmount,
                        obj.PurchaseOrderDetail.ItemRecievedBy,
                        obj.PurchaseOrderDetail.ItemRecievedDate,
                        obj.PurchaseOrderMaster.SupplierId,
                        obj.PurchaseOrderMaster.SupplierTypes,
                        obj.PurchaseOrderMaster.Observation,
                        obj.PurchaseOrderMaster.ShortDescription,
                        obj.PurchaseOrderDetail.ItemWiseComment,
                        obj.AssetStatus,
                        obj.Type,
                        obj.PurchaseOrderMaster.SectionID,
                        //obj.RepairReturnDate,
                        //obj.PurchaseOrderMaster.DepartmentId,
                        OutputId);
                    return (int)OutputId.Value;

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected int ItemReceiveOrder(List<BusinessObject.ItemReceivedOrder> lst, string type, int UserId)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    foreach (var item in lst)
                    {

                        base.SavePurchaseReceiveItem_Order(item.RequestNumber,
                            item.ItemReceiptNo,
                            item.RequestDate,
                            item.DepartmentId,
                            item.ItemId,
                            item.UnitMeasures,
                            item.RequestQuantity,
                            item.Rate,
                            item.SupplierId,
                            item.EmployeeID,
                            item.EmployeeName,
                            item.ReceivedBy,
                            item.Explanation,
                            UserId,
                            item.SectionID,
                            item.Commission,
                            item.Labor,
                            item.Fare,
                            item.Miscellaneous,
                            //item.DivisionID,
                            OutputId);
                       
                    }

                    return (int)OutputId.Value;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected int UpdatePurchaseAdjOrder(BusinessObject.Module.PurchaseOrder.PurchaseOrder obj, int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.PurchaseOrderMasters.Where(x => x.MergeOrderID == obj.PurchaseOrderMaster.MergeOrderID).FirstOrDefault();
                    if (objitem != null)
                    {
                        objitem.AdjustmentOrderNo = obj.PurchaseOrderMaster.AdjustmentOrderNo;
                        objitem.AdjustmentBy = UserId;
                        //////////Charges////////
                        objitem.Fare = obj.PurchaseOrderMaster.Fare;
                        objitem.Labor = obj.PurchaseOrderMaster.Labor;
                        objitem.Commission = obj.PurchaseOrderMaster.Commission;
                        objitem.Miscellaneous = obj.PurchaseOrderMaster.Miscellaneous;
                        ////////////////////////
                        context.SaveChanges();
                        return 1;
                    }
                    else
                    {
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

        protected bool DeletePurchaseItem(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.PurchaseOrderDetails.Where(x => x.PurchaseOrderDetailId == Id).FirstOrDefault();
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

        protected bool DeletePurchaseDetailIssuanceItem(int Id, int POMId ,string SupplierTypes)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (SupplierTypes == "Goods")
                    {
                        var objitem = context.PurchaseOrderDetails.Where(x => x.PurchaseOrderMasterID == POMId && x.ItemId == Id).FirstOrDefault();
                        //context.PurchaseOrderDetails.Remove(objitem);
                        objitem.IsDeleted = true;
                        context.SaveChanges();
                    }
                    else if (SupplierTypes == "Services")
                    {
                        var objitem = context.PurchaseOrderDetails.Where(x => x.PurchaseOrderMasterID == POMId && x.ServicesId == Id).FirstOrDefault();
                        //context.PurchaseOrderDetails.Remove(objitem);
                        objitem.IsDeleted = true;
                        context.SaveChanges();
                    }
                    else
                    {
                        var objitem = context.PurchaseOrderDetails.Where(x => x.PurchaseOrderMasterID == POMId && x.AssetId == Id).FirstOrDefault();
                        //context.PurchaseOrderDetails.Remove(objitem);
                        objitem.IsDeleted = true;
                        context.SaveChanges();
                    }
                    return true;

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        protected bool UpdateOrder(int Id, string Quantity, string type, string UnitPrice, int UnitId, string OrderId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (type == "Approve") {

                        //var Unit = context.Items.Where(x => x.ID == UnitId).FirstOrDefault();
                        //if (Unit.Price != UnitPrice)
                        //{
                        //    Unit.LastUpdateUnitPrice = Unit.Price;
                        //    Unit.Price = UnitPrice;
                        //    context.SaveChanges();
                        //}
                        base.UpdateReceivedQuanity(UnitId, Quantity, UnitPrice, OrderId);
                        return true;
                    }
                    else {
                        var objitem = context.PurchaseOrderDetails.Where(x => x.PurchaseOrderDetailId == Id).FirstOrDefault();
                        objitem.ApprovedQuantity = int.Parse(Quantity);
                        objitem.RecievedQuantity = int.Parse(Quantity);
                        ///////////////////////////// Accept Qty Pending //////////////////////
                        if (type == "Pending")
                        {
                            objitem.AcceptedQuantity = int.Parse(Quantity);
                        }
                        //////////////////////////////////////////////////////////////
                        context.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool UpdateServiceOrder(int Id, string Quantity, string type, string UnitPrice, int UnitId, string OrderId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (type == "Approve")
                    {

                        //var Unit = context.Items.Where(x => x.ID == UnitId).FirstOrDefault();
                        //if (Unit.Price != UnitPrice)
                        //{
                        //    Unit.LastUpdateUnitPrice = Unit.Price;
                        //    Unit.Price = UnitPrice;
                        //    context.SaveChanges();
                        //}
                        base.UpdateServiceReceivedQuanity(UnitId, Quantity, UnitPrice, OrderId);
                        return true;
                    }
                    else
                    {
                        var objitem = context.PurchaseOrderDetails.Where(x => x.PurchaseOrderDetailId == Id).FirstOrDefault();
                        objitem.ApprovedQuantity = int.Parse(Quantity);
                        objitem.RecievedQuantity = int.Parse(Quantity);
                        context.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool UpdateAssetOrder(int Id, string Quantity, string type, string UnitPrice, int UnitId, string OrderId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (type == "Approve")
                    {

                        //var Unit = context.Items.Where(x => x.ID == UnitId).FirstOrDefault();
                        //if (Unit.Price != UnitPrice)
                        //{
                        //    Unit.LastUpdateUnitPrice = Unit.Price;
                        //    Unit.Price = UnitPrice;
                        //    context.SaveChanges();
                        //}
                        base.UpdateSAssetReceivedQuanity(UnitId, Quantity, UnitPrice, OrderId);
                        return true;
                    }
                    else
                    {
                        var objitem = context.PurchaseOrderDetails.Where(x => x.PurchaseOrderDetailId == Id).FirstOrDefault();
                        objitem.ApprovedQuantity = int.Parse(Quantity);
                        objitem.RecievedQuantity = int.Parse(Quantity);
                        context.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool UpdateAdjustmentOrder(int Id, string Quantity, string type, string UnitPrice, int UnitId, string OrderId , string OldQuantity)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (type == "Approve")
                    {
                        base.UpdateAdjustmentQuantity(UnitId, Quantity, UnitPrice, OrderId, OldQuantity);
                        return true;
                    }
                    else
                    {
                        return false;
                    }                 
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool UpdateSupplier(string Id, string Supplier,string AdvanceAmount , string Remarks)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objMaster = context.PurchaseOrderMasters.Where(x => x.MergeOrderID == Id).ToList();
                    foreach (var item in objMaster)
                    { 
                    //item.SupplierId = int.Parse(Supplier);
                    item.VerifiedBy= int.Parse(Supplier);
                    item.AdvPaymentAmount = Convert.ToDecimal(AdvanceAmount);
                    item.Explanation = Remarks;
                    context.SaveChanges();
                }
                        return true;
                    
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool UpdateAmoutCharges(string OrderNum,string OrderType, string FarePrice, string LaborPrice, string CommissionPrice, string MiscellaneousPrice,string DiscountPrice)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    if (OrderType == "PO")
                    {
                        var objitem = context.PurchaseOrderMasters.Where(x => x.MergeOrderID == OrderNum).FirstOrDefault();
                        objitem.Fare = decimal.Parse(FarePrice == string.Empty ? "0.00" : FarePrice);
                        objitem.Labor = decimal.Parse(LaborPrice == string.Empty ? "0.00" : LaborPrice);
                        objitem.Commission = decimal.Parse(CommissionPrice == string.Empty ? "0.00" : CommissionPrice);
                        objitem.Miscellaneous = decimal.Parse(MiscellaneousPrice == string.Empty ? "0.00" : MiscellaneousPrice);
                        //objitem.TotalDiscount = decimal.Parse(DiscountPrice == string.Empty ? "0.00" : DiscountPrice);
                        context.SaveChanges();
                        return true;
                    }
                    else
                    {
                        var objitem = context.RequestExpensePaymentMasters.Where(x => x.EPRequestNumber == OrderNum).FirstOrDefault();
                        //objitem.EPFare = decimal.Parse(FarePrice == string.Empty ? "0.00" : FarePrice);
                        //objitem.EPLabor = decimal.Parse(LaborPrice == string.Empty ? "0.00" : LaborPrice);
                        //objitem.EPCommission = decimal.Parse(CommissionPrice == string.Empty ? "0.00" : CommissionPrice);
                        //objitem.EpMiscellaneous = decimal.Parse(MiscellaneousPrice == string.Empty ? "0.00" : MiscellaneousPrice);
                        //objitem.EPTotalDiscount = decimal.Parse(DiscountPrice == string.Empty ? "0.00" : DiscountPrice);
                        context.SaveChanges();
                        return true;
                    }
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
        public new string GetPurchaseOrderCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetPurchaseOrderCount().FirstOrDefault();
                    var Code = "PR-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.GetLastPOOrderNumDetail_Result> GetLastPOOrderNumDetail(int? Id , int? DepartmentId, string ItemOrderType)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetLastPOOrderNumDetail(Id, DepartmentId, ItemOrderType).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetTopThreePOAndIssuanceDetail_Result> GetTopThreePOorderDetail(int? Id, string ItemOrderType)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetTopThreePOAndIssuanceDetail(Id, ItemOrderType).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public List<Entity.GetTopThreeIssuanceOrderDetail_Result> GetTopThreeIssuanceOrderDetails(int? Id, string ItemOrderType)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetTopThreeIssuanceOrderDetail(Id, ItemOrderType).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetPurchaseOrderAdjustmentCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetPurchaseOrderAdjustmentCount().FirstOrDefault();
                    var Code = "ADJ-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.GetAllPurchaseMasterOrder_Result> GetAllPurchaseMasterList(){
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllPurchaseMasterOrder().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public List<Entity.GetAllPurchaseDetailOrder_Result> GetAllPurchaseDetailList(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllPurchaseDetailOrder_Result>();
                    if (id != 0)
                    {
                        var Check = context.PurchaseOrderMasters.Where(x => x.PurchaseOrderMasterID == id).FirstOrDefault();
                        if (Check.Status == 4)
                            List = context.GetAllPurchaseDetailOrder().Where(x => x.PurchaseOrderMasterID == id && x.ItemStatus == "4" && x.IsDeleted == false).ToList();
                        else
                            List = context.GetAllPurchaseDetailOrder().Where(x => x.PurchaseOrderMasterID == id && x.IsDeleted == false).ToList();
                    }
                        return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllPurchaseDetailAdjustmentOrder_Result> GetAllPurchaseDetailAdjOrder(string id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllPurchaseDetailAdjustmentOrder_Result>();
                    if (id != string.Empty)
                    {
                        var Check = context.PurchaseOrderMasters.Where(x => x.MergeOrderID == id).FirstOrDefault();
                        if(Check!= null)
                        { 
                        if (Check.Status == 4)
                            List = context.GetAllPurchaseDetailAdjustmentOrder().Where(x => x.MergeOrderId == id && x.ItemStatus == "4" && x.IsDeleted == false).ToList();
                        else
                            List = context.GetAllPurchaseDetailAdjustmentOrder().Where(x => x.MergeOrderId == id && x.IsDeleted == false).ToList();
                        }
                    }
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllPurchaseOrderMaster_Result> GetAllPurchaseOrderMaster()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllPurchaseOrderMaster().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllPendingOrders_Result> GetAllPendingOrder(string SearchID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllPendingOrders().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public List<Entity.GetAllPendingOrderDetail_Result> GetAllPendingOrderDetail(int id, string _SessionId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (_SessionId == "1")
                    {
                        var List = context.GetAllPendingOrderDetail().Where(x => x.PurchaseOrderMasterID == id && x.IsDeleted == true).ToList();
                        return List;
                    }
                   else  if (_SessionId == "2")
                    {
                        var List = context.GetAllPendingOrderDetail().Where(x => x.PurchaseOrderMasterID == id && x.IsDeleted == false && x.ItemStatus == "3").ToList();
                        return List;
                    }
                    else
                    {
                        var List = context.GetAllPendingOrderDetail().Where(x => x.PurchaseOrderMasterID == id && x.IsDeleted == false).ToList();
                        return List;
                    }
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }


        #region Status Update
        //Upate Status of Order in Master Table
        protected string OrderStatusUpdate(string Status, string Id, int UserId)
        {
            string StatusType = "";
            try
            {
                
                ObjectParameter OutputStatus = new ObjectParameter("OutputStatus", typeof(string));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    #region Old Code

                    //var OrderStatus = context.PurchaseOrderMasters.Where(x=>x.PurchaseOrderMasterID == Id).FirstOrDefault();
                    //var ItemList = context.PurchaseOrderDetails.Where(x => x.PurchaseOrderMasterID == Id).ToList();
                    //foreach (var Item in ItemList)
                    //{
                    //    if ((Item.ItemStatus == "1" || Item.ItemStatus == "2") && Status == "Approve")
                    //    {
                    //        Item.ItemStatus = "2";
                    //        Item.ItemRecievedBy = UserId;
                    //        Item.ItemRecievedDate = DateTime.Now;
                    //        context.SaveChanges();
                    //        OrderStatus.Status = 2;
                    //        OrderStatus.ModifiedDate = DateTime.Now;
                    //        OrderStatus.ModifiedBy = UserId;
                    //        OrderStatus.ApprovedBy = UserId;
                    //        context.SaveChanges();
                    //        StatusType = "Approve";
                    //    }
                    //    else if ((Item.ItemStatus == "2" || Item.ItemStatus == "4") && Status == "Received")
                    //    {
                    //        if (Item.ItemStatus == "2")
                    //        {
                    //            Item.ItemStatus = "4";
                    //            context.SaveChanges();
                    //            OrderStatus.Status = 5;
                    //            OrderStatus.ModifiedDate = DateTime.Now;
                    //            OrderStatus.ModifiedBy = UserId;
                    //            OrderStatus.ApprovedBy = UserId;
                    //            OrderStatus.ReceivedBy = UserId;
                    //            context.SaveChanges();
                    //            var objitem = context.Items.Where(x => x.ID == Item.ItemId).FirstOrDefault();
                    //            objitem.ItemInStock = (objitem.ItemInStock == null ? 0 : objitem.ItemInStock) + Item.ApprovedQuantity;
                    //            objitem.LastReceivedDate = DateTime.Now;
                    //            context.SaveChanges();
                    //        }
                    //        else {
                    //            OrderStatus.Status = 5;
                    //            OrderStatus.ModifiedDate = DateTime.Now;
                    //            OrderStatus.ModifiedBy = UserId;
                    //            OrderStatus.ApprovedBy = UserId;
                    //            OrderStatus.ReceivedBy = UserId;

                    //            context.SaveChanges();
                    //        }
                    //        StatusType = "Received";
                    //    }
                    //    else if (Item.ItemStatus != "2" && Status == "Reject")
                    //    {
                    //        Item.ItemStatus = "3";
                    //        context.SaveChanges();
                    //        OrderStatus.Status = 3;
                    //        OrderStatus.ModifiedDate = DateTime.Now;
                    //        OrderStatus.ModifiedBy = UserId;
                    //        OrderStatus.ApprovedBy = UserId;
                    //        context.SaveChanges();
                    //        StatusType = "Reject";
                    //    }
                    //    if (Status == "Payment")
                    //    {
                    //        OrderStatus.Status = 4;
                    //        OrderStatus.ModifiedBy = UserId;
                    //        OrderStatus.ModifiedDate = DateTime.Now;
                    //        context.SaveChanges();
                    //        return "Payment";
                    //    }
                    //    if (ItemList.Count == 1)
                    //    {
                    //        if (Item.ItemStatus == "1" && Status == "Received")
                    //        {
                    //            return "NotReceived";
                    //        }
                    //        else if (Item.ItemStatus == "3" && Status == "Approve")
                    //        {
                    //            return "NotApprove";
                    //        }
                    //    }
                    //    if (Status == "PendingOrder")
                    //    {
                    //        OrderStatus.Status = 1;
                    //        OrderStatus.ModifiedDate = DateTime.Now;
                    //        OrderStatus.ModifiedBy = UserId;
                    //        context.SaveChanges();
                    //        return "Pending Approval";
                    //    }
                    //}

                    #endregion
                    base.UpdateMasterStatus(Status, Id, UserId, OutputStatus);
                    return OutputStatus.Value.ToString();
                    //return StatusType;

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        //Updat Payment Process Status
        protected string PaymentProcessupdates(string Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objPur = context.PurchaseOrderMasters.Where(x => x.InvoiceMergeNumber == Id.ToString()).ToList();
                    var objReq = context.RequestExpensePaymentMasters.Where(x => x.EPInvoiceMergeNumber == Id.ToString()).ToList();
                    if (objPur.Count != 0)
                    {
                        foreach (var item in objPur)
                        {
                            if (item.MergeOrderID != null)
                                item.PaymentMode = "Paid";
                                context.SaveChanges();

                        }
                    }
                    else
                    {
                        foreach (var item in objReq)
                        {
                            if (item.EPRequestNumber != null)
                                item.ExpensePaymentMode = "Paid";
                                context.SaveChanges();

                        }
                    }
                    
                }
                return "Paid";
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }

        }

        //Upate Status of Items
        protected string ItemStatusUpdate(string Status, int Id, int UserId , int ItemId)
        {
            try
            {
                ObjectParameter OutputStatus = new ObjectParameter("OutputStatus", typeof(string));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    base.UpdateItemStatus(Status, Id, UserId, ItemId, OutputStatus);
                    return OutputStatus.Value.ToString();

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected string UpdatePendingOrder(string Status, int Id, int UserId)
        {
            try
            {
                //ObjectParameter OutputStatus = new ObjectParameter("OutputStatus", typeof(string));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Order = context.PurchaseOrderMasters.Where(x => x.PurchaseOrderMasterID == Id).FirstOrDefault();
                    Order.Status = 6;
                    Order.ModifiedBy = UserId;
                    Order.ModifiedDate = DateTime.Now;
                    context.SaveChanges();
                    return "Pending";

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        public List<Entity.GetAllApproveOrder_Result> GetAllApproveOrderList()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllApproveOrder().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public List<Entity.GetAllGenerateMasterOrder_Result> GetAllGenerateOrderList()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllGenerateMasterOrder().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllApprovedForFinanceOrder_Result> GetAllApprovedForFinanceOrderList()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllApprovedForFinanceOrder().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetTopPendingOrders_Result> GetTop5PendingOrderList()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetTopPendingOrders().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public List<Entity.GetAllApproveDetailOrder_Result> GetAllApproveDetailList(string id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllApproveDetailOrder(id).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public List<Entity.GetAllGenerateDetailOrder_Result> GetAllGenerateDetailList(string MergeId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllGenerateDetailOrder(MergeId).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllApprovedForFinanceDetailOrder_Result> GetAllApprovedForFinanceDetailOrderList(string MergeId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllApprovedForFinanceDetailOrder(MergeId).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #region Received Order
        public List<Entity.GetAllReceivedOrder_Result> GetAllReceivedOrderList()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllReceivedOrder().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public List<Entity.GetAllReceivedDetailOrder_Result> GetAllReceivedDetailList(string id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllReceivedDetailOrder(id).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllReceivedDetailOrderByInvNumber_Result> GetAllReceivedDetailOrderByInvNumber(string id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllReceivedDetailOrderByInvNumber(id).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        #endregion

        #region Payment Order
        public List<Entity.GetAllPaymentOrder_Result> GetAllPaymentOrderList(string InvNum)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllPaymentOrder(InvNum).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public List<Entity.GetAllPaymentDetailOrder_Result> GetAllPaymentDetailList(string id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllPaymentDetailOrder(id).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllPaymentOrderByInvNum_Result> GetAllPaymentOrdersByInvNum()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllPaymentOrderByInvNum().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        #endregion
        public new  List<Entity.GetOrderDatailForPrint_Result> GetOrderDatailForPrint(string ID, string Type)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetOrderDatailForPrint(ID,Type).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.GetGeneratePrintDetail_Result> GetGeneratePrintDetail(string ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetGeneratePrintDetail(ID).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new List<Entity.GetApprovedFinanacePrintDetail_Result> GetApprovedFinanacePrintDetails(string ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetApprovedFinanacePrintDetail(ID).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new List<Entity.GetApprovedPrintDetail_Result> GetApprovedPrintDetail(string ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetApprovedPrintDetail(ID).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.GetPendingPaymentPrintDetail_Result> GetPendingPaymentPrintDetail(string ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetPendingPaymentPrintDetail(ID).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.GetPendingApprovalPrintDetail_Result> GetPendingApprovalPrintDetail(string ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetPendingApprovalPrintDetail(ID).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.GetPaymentPrintDetail_Result> GetPaymentPrintDetail(string ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetPaymentPrintDetail(ID).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetIssuanceReceivedItem_Result> GetReportIssuanceReceivedItem(string type, string SearchClause)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    var List = new List<Entity.GetIssuanceReceivedItem_Result>();
                    List = context.GetIssuanceReceivedItem(type, SearchClause).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetStockStatusItemReport_Result> GetReporStockStatusItem(string fromDate, string toDate, int itemId , int DeparmetId , string IsFastMovingItem)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    var List = new List<Entity.GetStockStatusItemReport_Result>();
                    List = context.GetStockStatusItemReport(fromDate, toDate, itemId, DeparmetId, IsFastMovingItem).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetStockStatusSummaryReport_Result> GetReporStockStatusSummary(string fromDate, string toDate, string itemId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    var List = new List<Entity.GetStockStatusSummaryReport_Result>();
                    List = context.GetStockStatusSummaryReport(fromDate, toDate, itemId).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetHistoricReceiptsReport_Result> GetReportHistoricReceipts(string type, string SearchClause)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    var List = new List<Entity.GetHistoricReceiptsReport_Result>();
                    List = context.GetHistoricReceiptsReport(type, SearchClause).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.GetRepairOutsidePrintOrderDetail_Result> GetRepairOutsidePrintOrderDetail(string ReqNum)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetRepairOutsidePrintOrderDetail(ReqNum).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public Entity.PurchaseOrderMaster GetMasterOrder(int? Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Order = context.PurchaseOrderMasters.Where(x=>x.PurchaseOrderMasterID == Id).FirstOrDefault();
                    return Order;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetTopReceipt_Result> GetToReceiptList()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List =new  List<Entity.GetTopReceipt_Result>();
                    List = context.GetTopReceipt().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public bool MergeOrder(string OrderID, int UserId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    context.MergeApproveOrderSP(OrderID, UserId);

                    return true;
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return false;
            }
        }

        protected string UpdateComments(int ItemId, int PurchasedetailId, string Remarks ,string SupplierTypes)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (SupplierTypes == "Items")
                    {
                        var objitem = context.PurchaseOrderDetails.Where(x => x.PurchaseOrderDetailId == PurchasedetailId && x.ItemId == ItemId).FirstOrDefault();
                        objitem.ItemWiseRemarks = Remarks;
                        context.SaveChanges();
                    }
                    else if (SupplierTypes == "Services")
                    {
                        var objitem = context.PurchaseOrderDetails.Where(x => x.PurchaseOrderDetailId == PurchasedetailId && x.ServicesId == ItemId).FirstOrDefault();
                        objitem.ItemWiseRemarks = Remarks;
                        context.SaveChanges();
                    }
                    else
                    {
                        var objitem = context.PurchaseOrderDetails.Where(x => x.PurchaseOrderDetailId == PurchasedetailId && x.AssetId == ItemId).FirstOrDefault();                 
                        objitem.ItemWiseRemarks = Remarks;
                        context.SaveChanges();
                    }
                }
                return "Pending";
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public string ConvertToEasternArabicNumerals(string input)
        {
            System.Text.UTF8Encoding utf8Encoder = new UTF8Encoding();
            System.Text.Decoder utf8Decoder = utf8Encoder.GetDecoder();
            System.Text.StringBuilder convertedChars = new System.Text.StringBuilder();
            char[] convertedChar = new char[1];
            byte[] bytes = new byte[] { 217, 160 };
            char[] inputCharArray = input.ToCharArray();
            foreach (char c in inputCharArray)
            {
                if (char.IsDigit(c))
                {
                    bytes[1] = Convert.ToByte(160 + char.GetNumericValue(c));
                    utf8Decoder.GetChars(bytes, 0, 2, convertedChar, 0);
                    convertedChars.Append(convertedChar[0]);
                }
                else
                {
                    convertedChars.Append(c);
                }
            }
            return convertedChars.ToString();
        }

        #region Amount To Word
        public String changeToWords(String numb, bool isCurrency)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            String val = "", wholeNo = numb, points = "", andStr = "", pointStr = "";
            String endStr = (isCurrency) ? ("Only") : ("");
            try
            {
                int decimalPlace = numb.IndexOf(".");
                if (decimalPlace > 0)
                {
                    wholeNo = numb.Substring(0, decimalPlace);
                    points = numb.Substring(decimalPlace + 1);
                    if (Convert.ToInt32(points) > 0)
                    {
                        andStr = (isCurrency) ? ("and") : (".");// just to separate whole numbers from points/cents
                        endStr = (isCurrency) ? ("Cents " + endStr) : ("");
                        pointStr = translateCents(points);
                    }
                }
                if(Culture == "en-US")
                val = String.Format("{0} {1}{2} {3}", translateWholeNumberInEng(wholeNo).Trim(), andStr, pointStr, endStr);
                else
                {
                    val = String.Format("{0} {1}{2} {3}", translateWholeNumberInUrdu(wholeNo).Trim(), andStr, pointStr, endStr);
                }
            }
            catch {; }
            return val;
        }
        private String translateWholeNumberInEng(String number)
        {
            string word = "";
            try
            {
                bool beginsZero = false;//tests for 0XX
                bool isDone = false;//test if already translated
                double dblAmt = (Convert.ToDouble(number));
                //if ((dblAmt > 0) && number.StartsWith("0"))
                if (dblAmt > 0)
                {//test for zero or digit zero in a nuemric
                    beginsZero = number.StartsWith("0");
                    int numDigits = number.Length;
                    int pos = 0;//store digit grouping
                    String place = "";//digit grouping name:hundres,thousand,etc...
                    switch (numDigits)
                    {
                        case 1://ones' range
                            word = onesInEng(number);
                            isDone = true;
                            break;
                        case 2://tens' range
                            word = tensInEng(number);
                            isDone = true;
                            break;
                        case 3://hundreds' range
                            if (beginsZero == false)
                            {
                                pos = (numDigits % 3) + 1;
                                place = " Hundred ";
                            }
                            else
                            {
                                pos = (numDigits % 3) + 1;
                                place = "";
                            }
                            break;
                        case 4://thousands' range
                        case 5:
                        case 6:
                            pos = (numDigits % 4) + 1;
                            place = " Thousand ";
                            break;
                        case 7://millions' range
                        case 8:
                        case 9:
                            pos = (numDigits % 7) + 1;
                            place = " Million ";
                            break;
                        case 10://Billions's range
                            pos = (numDigits % 10) + 1;
                            place = " Billion ";
                            break;
                        //add extra case options for anything above Billion...
                        default:
                            isDone = true;
                            break;
                    }
                    if (!isDone)
                    {//if transalation is not done, continue...(Recursion comes in now!!)
                        word = translateWholeNumberInEng(number.Substring(0, pos)) + place + translateWholeNumberInEng(number.Substring(pos));
                        //check for trailing zeros
                        if (beginsZero) word = " and " + word.Trim();
                    }
                    //ignore digit grouping names
                    if (word.Trim().Equals(place.Trim())) word = "";
                }
            }
            catch {; }
            return word.Trim();
        }

        private String translateWholeNumberInUrdu(String number)
        {
            string word = "";
            try
            {
                bool beginsZero = false;//tests for 0XX
                bool isDone = false;//test if already translated
                double dblAmt = (Convert.ToDouble(number));
                //if ((dblAmt > 0) && number.StartsWith("0"))
                if (dblAmt > 0)
                {//test for zero or digit zero in a nuemric
                    beginsZero = number.StartsWith("0");
                    int numDigits = number.Length;
                    int pos = 0;//store digit grouping
                    String place = "";//digit grouping name:hundres,thousand,etc...
                    switch (numDigits)
                    {
                        case 1://ones' range
                            word = onesInUrdu(number);
                            isDone = true;
                            break;
                        case 2://tens' range
                            word = tensInUrdu(number);
                            isDone = true;
                            break;
                        case 3://hundreds' range
                            if (beginsZero == false)
                            {
                                pos = (numDigits % 3) + 1;
                                place = " سو ";
                            }
                            else
                            {
                                pos = (numDigits % 3) + 1;
                                place = "";
                            }
                            break;
                        case 4://thousands' range
                        case 5:
                        case 6:
                            pos = (numDigits % 4) + 1;
                            place = " ہزار ";
                            break;
                        case 7://millions' range
                        case 8:
                        case 9:
                            pos = (numDigits % 7) + 1;
                            place = " دس لاکھ ";
                             break;
                        case 10://Billions's range
                            pos = (numDigits % 10) + 1;
                            place = " ارب ";
                            break;
                        //add extra case options for anything above Billion...
                        default:
                            isDone = true;
                            break;
                    }
                    if (!isDone)
                    {//if transalation is not done, continue...(Recursion comes in now!!)
                        word = translateWholeNumberInUrdu(number.Substring(0, pos)) + place + translateWholeNumberInUrdu(number.Substring(pos));
                        //check for trailing zeros
                        if (beginsZero) word = " اور " + word.Trim();
                    }
                    //ignore digit grouping names
                    if (word.Trim().Equals(place.Trim())) word = "";
                }
            }
            catch {; }
            return word.Trim();
        }

        private String tensInEng(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = null;
            switch (digt)
            {
                case 10:
                    name = "Ten";
                    break;
                case 11:
                    name = "Eleven";
                    break;
                case 12:
                    name = "Twelve";
                    break;
                case 13:
                    name = "Thirteen";
                    break;
                case 14:
                    name = "Fourteen";
                    break;
                case 15:
                    name = "Fifteen";
                    break;
                case 16:
                    name = "Sixteen";
                    break;
                case 17:
                    name = "Seventeen";
                    break;
                case 18:
                    name = "Eighteen";
                    break;
                case 19:
                    name = "Nineteen";
                    break;
                case 20:
                    name = "Twenty";
                    break;
                case 30:
                    name = "Thirty";
                    break;
                case 40:
                    name = "Fourty";
                    break;
                case 50:
                    name = "Fifty";
                    break;
                case 60:
                    name = "Sixty";
                    break;
                case 70:
                    name = "Seventy";
                    break;
                case 80:
                    name = "Eighty";
                    break;
                case 90:
                    name = "Ninety";
                    break;
                default:
                    if (digt > 0)
                    {
                        name = tensInEng(digit.Substring(0, 1) + "0") + " " + onesInEng(digit.Substring(1));
                    }
                    break;
            }
            return name;
        }

        private String tensInUrdu(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = null;
            switch (digt)
            {
                case 10:
                    name = "دس";
                    break;
                case 11:
                    name = "گیارہ";
                    break;
                case 12:
                    name = "بارہ";
                    break;
                case 13:
                    name = "تیرہ";
                    break;
                case 14:
                    name = "چودہ";
                    break;
                case 15:
                    name = "پندرہ";
                    break;
                case 16:
                    name = "سولہ";
                    break;
                case 17:
                    name = "سترہ";
                    break;
                case 18:
                    name = "اٹھارہ";
                    break;
                case 19:
                    name = "انیس";
                    break;
                case 20:
                    name = "بیس";
                    break;
                case 21:
                    name = "اکیس";
                    break;
                case 22:
                    name = "بائیس";
                    break;
                case 23:
                    name = "تائیس";
                    break;
                case 24:
                    name = "چوبیس";
                    break;
                case 25:
                    name = "پچیس";
                    break;
                case 26:
                    name = "چھببیس";
                    break;
                case 27:
                    name = "ستائیس";
                    break;
                case 28:
                    name = "اٹھائیس";
                    break;
                case 29:
                    name = "انتیس";
                    break;
                case 30:
                    name = "تیس";
                    break;
                case 31:
                    name = "اکتیس";
                    break;
                case 32:
                    name = "بتیس";
                    break;
                case 33:
                    name = "تینتیس";
                    break;
                case 34:
                    name = "چونتیس";
                    break;
                case 35:
                    name = "پینتیس";
                    break;
                case 36:
                    name = "چھتیس";
                    break;
                case 37:
                    name = "سینتیس";
                    break;
                case 38:
                    name = "اٹھتیس";
                    break;
                case 39:
                    name = "انتالیس";
                    break;
                case 40:
                    name = "چالیس";
                    break;
                case 41:
                    name = "اکتالیس";
                    break;
                case 42:
                    name = "بیالیس";
                    break;
                case 43:
                    name = "تینتالیس";
                    break;
                case 44:
                    name = "چوالیس";
                    break;
                case 45:
                    name = "پینتالس";
                    break;
                case 46:
                    name = "چھیالیس";
                    break;
                case 47:
                    name = "سینتالیس";
                    break;
                case 48:
                    name = "اڑتالیس";
                    break;
                case 49:
                    name = "انچاس";
                    break;
                case 50:
                    name = "پچاس";
                    break;
                case 51:
                    name = "اکیاون";
                    break;
                case 52:
                    name = "باون";
                    break;
                case 53:
                    name = "تریپن";
                    break;
                case 54:
                    name = "چون";
                    break;
                case 55:
                    name = "پچپن";
                    break;
                case 56:
                    name = "چھپن";
                    break;
                case 57:
                    name = "ستاون";
                    break;
                case 58:
                    name = "اٹھاون";
                    break;
                case 59:
                    name = "انسٹھ";
                    break;
                case 60:
                    name = "ساٹھ";
                    break;
                case 61:
                    name = "اکسٹھ";
                    break;
                case 62:
                    name = "باسٹھ";
                    break;
                case 63:
                    name = "تریسٹھ";
                    break;
                case 64:
                    name = "چوسٹھ";
                    break;
                case 65:
                    name = "پینسٹھ";
                    break;
                case 66:
                    name = "چھیاسٹھ";
                    break;
                case 67:
                    name = "سڑساٹھ";
                    break;
                case 68:
                    name = "اڑسٹھ";
                    break;
                case 69:
                    name = "انہتر";
                    break;
                case 70:
                    name = "ستر";
                    break;
                case 71:
                    name = "اکھتر";
                    break;
                case 72:
                    name = "بھتر";
                    break;
                case 73:
                    name = "تہتر";
                    break;
                case 74:
                    name = "چوہتر";
                    break;
                case 75:
                    name = "پچھتر";
                    break;
                case 76:
                    name = "چھہتر";
                    break;
                case 77:
                    name = "ستتر";
                    break;
                case 78:
                    name = "اٹھہتر";
                    break;
                case 79:
                    name = "اناسی";
                    break;
                case 80:
                    name = "اسی";
                    break;
                case 81:
                    name = "اکیاسی";
                    break;
                case 82:
                    name = "بیاسی";
                    break;
                case 83:
                    name = "تراسی";
                    break;
                case 84:
                    name = "چوراسی";
                    break;
                case 85:
                    name = "پچھاسي";
                    break;
                case 86:
                    name = "چھیاسی";
                    break;
                case 87:
                    name = "ستاسی";
                    break;
                case 88:
                    name = "اٹھاسی";
                    break;
                case 89:
                    name = "نواسی";
                    break;
                case 90:
                    name = "نوے";
                    break;
                case 91:
                    name = "اکانوے";
                    break;
                case 92:
                    name = "بانوے";
                    break;
                case 93:
                    name = "ترانوے";
                    break;
                case 94:
                    name = "چورانوے";
                    break;
                case 95:
                    name = "پچانوے";
                    break;
                case 96:
                    name = "چھیانوے";
                    break;
                case 97:
                    name = "ستانوے";
                    break;
                case 98:
                    name = "اٹھانوے";
                    break;
                case 99:
                    name = "ننانوے";
                    break;
                    default:
                    if (digt > 0)
                    {
                        name = tensInUrdu(digit.Substring(0, 1) + "0") + " " + onesInUrdu(digit.Substring(1));
                    }
                    break;
            }
            return name;
        }


        private String onesInEng(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = "";
            switch (digt)
            {
                case 1:
                    name = "One";
                    break;
                case 2:
                    name = "Two";
                    break;
                case 3:
                    name = "Three";
                    break;
                case 4:
                    name = "Four";
                    break;
                case 5:
                    name = "Five";
                    break;
                case 6:
                    name = "Six";
                    break;
                case 7:
                    name = "Seven";
                    break;
                case 8:
                    name = "Eight";
                    break;
                case 9:
                    name = "Nine";
                    break;
            }
            return name;
        }

        private String onesInUrdu(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = "";
            switch (digt)
            {
                case 1:
                    name = "ایک";
                    break;
                case 2:
                    name = "دو";
                    break;
                case 3:
                    name = "تین";
                    break;
                case 4:
                    name = "چار";
                    break;
                case 5:
                    name = "پانچ";
                    break;
                case 6:
                    name = "چھ";
                    break;
                case 7:
                    name = "سات";
                    break;
                case 8:
                    name = "آٹھ";
                    break;
                case 9:
                    name = "نو";
                    break;
            }
            return name;
        }

        private String translateCents(String cents)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            String cts = "", digit = "", engOne = "";
            for (int i = 0; i < cents.Length; i++)
            {
                digit = cents[i].ToString();
                if (digit.Equals("0"))
                    if (Culture == "en-US")
                    {
                        engOne = "Zero";
                    }
                else
                    {
                        engOne = "صفر";
                    }
               
                else
                {
                    if(Culture == "en-US")
                    {
                        engOne = onesInEng(digit);
                    }
                    else
                    {
                        engOne = onesInUrdu(digit);
                    }                    
                }
                cts += " " + engOne;
            }
            return cts;
        }
    


        #endregion
    }
}

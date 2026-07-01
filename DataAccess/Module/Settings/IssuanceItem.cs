using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
   public class IssuanceItem: Base
    {

        protected int UpdateIssuanceItem(BusinessObject.Module.Settings.IssuanceItem IssuanceItem_, int UserId)
        {
            try
            {
                bool IsDiscount = false;
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    if(IssuanceItem_.IssuanceProcess == "کرنسی")
                    {
                        IssuanceItem_.IssuanceProcess = "Currency";
                    }
                    else if (IssuanceItem_.IssuanceProcess == "منظوری")
                    {
                        IssuanceItem_.IssuanceProcess = "Approval";
                    }
                    else if (IssuanceItem_.IssuanceProcess == "ادھار")
                    {
                        IssuanceItem_.IssuanceProcess = "Credit";
                    }
                    if(IssuanceItem_.DiscountRate == null)
                    {
                        IsDiscount = false;
                    }
                    else
                    {
                        IsDiscount = true;
                    }
                    var ItemPrice = context.Items.Where(x => x.ID == IssuanceItem_.ItemID).Select(x => x.Price).FirstOrDefault();
                    var DiscountPrItem = (ItemPrice - ((ItemPrice * IssuanceItem_.DiscountRate) / 100));
                    base.SaveIssuanceItem(IssuanceItem_.ItemIssuanceCode
                        , UserId
                        , IssuanceItem_.IssuedTo
                        , DateTime.Now
                        ,IssuanceItem_.ItemID
                        ,IssuanceItem_.TotalAmount
                        ,IssuanceItem_.Quantity
                        ,IssuanceItem_.DepartmentID
                        ,IssuanceItem_.UnitMeasures
                        ,IssuanceItem_.Explanation
                        ,IssuanceItem_.IssuanceReceiptNo
                        ,IssuanceItem_.IssuanceProcess
                        , IssuanceItem_.ApprovedBy
                        ,IssuanceItem_.IssuanceStockDate
                        ,IssuanceItem_.DiscountRate
                        , IsDiscount
                        , ItemPrice
                        , DiscountPrItem
                        ,IssuanceItem_.IssuanceAmountReceived
                        //,IssuanceItem_.DivisionID
                        , OutputId);
                    return (int)OutputId.Value;
                    #region Old Issuance Item Save
                    //if (IssuanceItem_.ItemIssuanceID == 0)
                    //{
                    //    var objIssuanceItem = new Entity.ItemIssuance();
                    //    objIssuanceItem.ItemID = IssuanceItem_.ItemID;
                    //    objIssuanceItem.Quantity = (int)IssuanceItem_.Quantity;
                    //    objIssuanceItem.IssueBy = UserId;
                    //    objIssuanceItem.IssuedTo = IssuanceItem_.EmployeeID;
                    //    objIssuanceItem.IssueDate = DateTime.Now;
                    //    context.ItemIssuances.Add(objIssuanceItem);
                    //    context.SaveChanges();
                    //    id = objIssuanceItem.ItemIssuanceID;

                    //    var ItemQuantity = context.Items.Where(x => x.ID == IssuanceItem_.ItemID).FirstOrDefault();
                    //    ItemQuantity.ItemInStock = ItemQuantity.ItemInStock - (int)IssuanceItem_.Quantity;
                    //    context.SaveChanges();

                    //    return 1;
                    //}
                    //else
                    //{
                    //    var objIssuanceItem = context.ItemIssuances.Where(x => x.ItemIssuanceID == IssuanceItem_.ItemIssuanceID).FirstOrDefault();
                    //    objIssuanceItem.ItemID = IssuanceItem_.ItemID;
                    //    objIssuanceItem.Quantity = (int)IssuanceItem_.Quantity;
                    //    //objIssuanceItem.IssueBy = IssuanceItem_.IssueBy;
                    //    objIssuanceItem.IssuedTo = IssuanceItem_.EmployeeID;
                    //    //objdepartment.ModifiedDate = DateTime.Now;
                    //    //objdepartment.ModifiedBy = UserId;
                    //    context.SaveChanges();
                    //    id = 0;
                    //    return 2;
                    //} 
                    #endregion

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool IssuanceReturnItem(BusinessObject.Module.Settings.IssuanceReturn IssuanceReturn__, int UserId)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var ItemIssuanceMasterId = context.ItemIssuanceMasters.Where(x => x.RequestNumber == IssuanceReturn__.IssuanceCode).Select(x => x.ItemIssuanceMasterId).FirstOrDefault();
                    base.AddReturnItems(IssuanceReturn__.Items
                         , IssuanceReturn__.DepartmentID,
                         //IssuanceReturn__.DivisionID,
                         IssuanceReturn__.ReturnedBy,
                         IssuanceReturn__.QuantityReturn,
                         IssuanceReturn__.IssuanceCode,
                         UserId,
                         IssuanceReturn__.IssuanceReturnNumber,
                         ItemIssuanceMasterId);
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool DeleteDepartment(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.Departments.Where(x => x.DepartmentId == Id).FirstOrDefault();
                    var objJob = context.JobTitles.Where(x => x.DepartmentId == Id).FirstOrDefault();
                    if (objJob == null)
                        objitem.IsDeleted = true;
                    else
                        return false;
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
        public List<Entity.GetAllIssuanceItem_Result> GetAllIssuanceItems()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IssuanceItemList = new List<Entity.GetAllIssuanceItem_Result>();

                    IssuanceItemList = context.GetAllIssuanceItem().ToList();

                    return IssuanceItemList;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllIssuanceRequestNum_Result> GetAllIssuanceRequestNum()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IssuanceReqNumList = new List<Entity.GetAllIssuanceRequestNum_Result>();

                    IssuanceReqNumList = context.GetAllIssuanceRequestNum().ToList();

                    return IssuanceReqNumList;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllItemIssuanceMaster_Result> GetAllIssuanceItemMaster(String Search)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IssuanceItemList = new List<Entity.GetAllItemIssuanceMaster_Result>();

                    IssuanceItemList = context.GetAllItemIssuanceMaster(Search).ToList();

                    return IssuanceItemList;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllItemIssuanceMasterDetail_Result> GetAllIssuanceItemMasterDetails(String Search)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IssuanceItemList = new List<Entity.GetAllItemIssuanceMasterDetail_Result>();

                    IssuanceItemList = context.GetAllItemIssuanceMasterDetail(Search).ToList();

                    return IssuanceItemList;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.GetAllIssuanceItem_Result GetIssuanceItembyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var IssucanceItem = context.GetAllIssuanceItem().Where(x => x.ItemIssuanceID == id).FirstOrDefault();

                    return IssucanceItem;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public List<Entity.GetAllIssuanceItem_Result> GetIssuanceItemByMasterId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var IssucanceItem = context.GetAllIssuanceItem().Where(x => x.ItemIssuanceMasterId == id).ToList();

                    return IssucanceItem;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DepartmentStatusChange(List<BusinessObject.CommonID> lst, string type, int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    foreach (var item in lst)
                    {
                        int _ID = int.Parse(item.Id);
                        Entity.Department obj = context.Departments.Where(x => x.DepartmentId == _ID).FirstOrDefault();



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

        protected List<Entity.Item> GetItemBySubType(int ID)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Items.Where(x => x.Status == "Active" && x.ItemSubTypeId == ID).ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected List<Entity.Item> GetItemByItemType(int ID)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Items.Where(x => x.Status == "Active" && x.ItemTypeId == ID).ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        //Get Employee List By Id's
        protected List<Entity.Employee> GetEmployeeById(int ID, string By)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.Employee>();
                    if(By=="Unit")
                       List= context.Employees.Where(x=>x.UnitId == ID).ToList();
                    else if (By == "Division")
                        List = context.Employees.Where(x => x.DivisionId== ID).ToList();
                    else if (By == "Department")
                        List = context.Employees.Where(x => x.DepartmentId == ID).ToList();
                    else if (By == "Job")
                        List = context.Employees.Where(x => x.EmployeeJobs.Any(y=>y.JobTitleId==ID)).ToList();
                    return List;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected List<Entity.Department> GetDepartmentbyDivision(int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Departments.Where(x => x.DivisionId == id && x.IsDeleted == false).ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public string GetIssuanceItemCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetItemIssuanceCount().FirstOrDefault();
                    var Code = "IIS-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public new string GetIssuanceCollectiveOrderCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetIssuanceCollectiveOrderCount().FirstOrDefault();
                    var Code = "IIC-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public string GetIssuanceReturnItemCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetIssuanceReturnItemCount().FirstOrDefault();
                    var Code = "IR-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public string GetCompleteIssuanceReturnCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetCompleteIssuanceReturnCount().FirstOrDefault();
                    var Code = "IR-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public Entity.Item GetItemQuantity(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var ItemQuantity = context.Items.Where(x=>x.ID == Id).FirstOrDefault();
                    return ItemQuantity;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.Item GetAllItemDetail(string ItemBarCode)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var ItemQuantity = context.Items.Where(x => x.ItemBarCode == ItemBarCode).FirstOrDefault();
                    return ItemQuantity;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public decimal? GetItemQuantityRate(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var ItemQuantityRate = context.Items.Where(x => x.ID == Id).Select(x => x.Price).FirstOrDefault();
                    return ItemQuantityRate;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return 0;
            }
        }
        public Entity.GetRefrenceByEmployee_Result GetRefrenceByEmployee(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.GetRefrenceByEmployee(Id).FirstOrDefault();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public Entity.GetAllIssuanceItem_Result GetIssuanceItemsForPrint(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IssuanceItemList = new Entity.GetAllIssuanceItem_Result();

                    IssuanceItemList = context.GetAllIssuanceItem().Where(x=>x.ItemIssuanceID == Id).FirstOrDefault();

                    return IssuanceItemList;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.GetTopIssuance_Result> GetTopIssuance() {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IssuanceItemList = new List<Entity.GetTopIssuance_Result>();

                    IssuanceItemList = context.GetTopIssuance().ToList();

                    return IssuanceItemList;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetIssuanceItemPrint_Result> GetIssuancePrint(int IssuanceID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetIssuanceItemPrint(IssuanceID).ToList();
                   
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllIssuanceReturnByItem_Result> GetDepartmentReturnPerson(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllIssuanceReturnByItem_Result>(); 

                    List = context.GetAllIssuanceReturnByItem(Id).ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetItemAndDepartmentAgainstIssuance_Result> GetItemAndDepartmentIssuanceWise(string IssuanceNumber)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetItemAndDepartmentAgainstIssuance_Result>();

                    List = context.GetItemAndDepartmentAgainstIssuance(IssuanceNumber).ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected int IssuanceReceiptItem(BusinessObject.Module.Settings.IssuanceItem IssuanceItem_, string IssuanceItemList, int UserId ,string MergeOrderId)
        {
            try
            {

                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    
                   // foreach (var item in  IssuanceItem_)
                   // {

                        base.SaveIssuanceReceiptItem(IssuanceItem_.ItemIssuanceCode
                         , UserId
                         , IssuanceItem_.IssuedTo
                         , DateTime.Now
                         , IssuanceItem_.DepartmentID
                         , IssuanceItem_.Explanation
                         , IssuanceItem_.IssuanceReceiptNo
                         ,IssuanceItem_.SerialNo
                         , IssuanceItem_.ApprovedBy
                         , DateTime.Now
                         , MergeOrderId
                         //,IssuanceItem_.DivisionID
                         , IssuanceItemList
                         , OutputId);


                    // }

                    return (int)OutputId.Value;
                    //return 1;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool IssuanceCompletedReturnItem(BusinessObject.Module.Settings.IssuanceItem IssuanceReturnItem, string IssuanceItemList, int UserId, string MergeOrderId)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    base.SaveIssuanceCompletedReturn(IssuanceReturnItem.DepartmentID
                         //,IssuanceReturnItem.DivisionID
                         ,IssuanceReturnItem.IssuedTo,
                         MergeOrderId,
                         UserId,
                         IssuanceReturnItem.ItemIssuanceCode,
                         IssuanceItemList);
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool UpdateApproveQty(int Id, string Quantity, string OrderId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var POMId = context.PurchaseOrderMasters.Where(x => x.MergeOrderID == OrderId).FirstOrDefault();
                    var objitem = context.PurchaseOrderDetails.Where(x => x.PurchaseOrderMasterID == POMId.PurchaseOrderMasterID && x.ItemId == Id).FirstOrDefault();
                    if (objitem != null)
                    {
                        objitem.ApprovedQuantity = Convert.ToDecimal(Quantity);                     
                        context.SaveChanges();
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

        protected bool UpdateIssuanceReturnQty(int Id, string Quantity, string OrderId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IIMId = context.ItemIssuanceMasters.Where(x => x.RequestNumber == OrderId).Select( x => x.ItemIssuanceMasterId).FirstOrDefault();
                    var objitem = context.ItemIssuances.Where(x => x.ItemIssuanceMasterId == IIMId && x.ItemID == Id).FirstOrDefault();
                    var objitemReturn = context.IssuanceReturns.Where(x => x.IssuanceCode == OrderId && x.ItemId == Id).FirstOrDefault();
                    if (objitem != null)
                    {
                        if(objitem.ReturnQuantity == null)
                        {
                            objitem.ReturnQuantity = 0;
                        }
                        objitem.ReturnQuantity += Convert.ToDecimal(Quantity);
                        context.SaveChanges();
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

        public List<Entity.GetAllIssuanceMasterDetail_Result> GetAllIssuanceByRequestNo(string RequestNo)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var IssucanceItem = context.GetAllIssuanceMasterDetail(RequestNo).ToList();
                    return IssucanceItem;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllIssuanceDetailAgainstPayment_Result> GetAllIssuancePaymentByRequestNo(string RequestNo)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var IssucanceItem = context.GetAllIssuanceDetailAgainstPayment(RequestNo).ToList();
                    return IssucanceItem;
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllIssaunceAgainstRequestNo_Result> GetAllIssaunceDetailByRequestNo(string RequestNo)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllIssaunceAgainstRequestNo_Result>();
                    if (RequestNo != string.Empty)
                    {
                        List = context.GetAllIssaunceAgainstRequestNo(RequestNo).ToList();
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

        protected bool DeleteIssuanceDetailItem(int Id , int? POMId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {                  
                        var objitem = context.ItemIssuances.Where(x => x.ItemIssuanceMasterId == POMId && x.ItemID == Id).FirstOrDefault();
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

        public List<Entity.GetIssuanceLoanStatusPrint_Result> GetIssuanceLoanStatusPrint(string type, string SearchClause)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    var List = new List<Entity.GetIssuanceLoanStatusPrint_Result>();
                    List = context.GetIssuanceLoanStatusPrint(type, SearchClause).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
      
        public List<Entity.IssuanceReport_Result> GetReportIssuance(string type, string SearchClause)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    var List = new List<Entity.IssuanceReport_Result>();
                    List = context.IssuanceReport(type, SearchClause).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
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
                if (Culture == "en-US")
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
                    if (Culture == "en-US")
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

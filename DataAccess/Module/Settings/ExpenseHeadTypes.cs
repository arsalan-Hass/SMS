using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
    public class ExpenseHeadTypes : Base
    {

        protected int UpdateRequestExpensePayment(BusinessObject.Module.ExpensePaymentType.ExpensePaymentType obj, int UserId)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                                   
                    base.SaveRequestExpensePayment(obj.ExpensePaymentMaster.EPRequestNumber,
                       obj.ExpensePaymentMaster.EPDepartmentId,
                       obj.ExpensePaymentMaster.EPSectionId,
                       obj.ExpensePaymentMaster.EPRequestBy,
                       obj.ExpensePaymentMaster.EPProviderBy,
                       UserId,
                       obj.ExpensePaymentMaster.EPCreatedDate,
                       obj.ExpensePaymentMaster.EPExplanation,
                       obj.ExpensePaymentDetail.ExpensePaymentTitleID,
                       obj.ExpensePaymentDetail.ExpensePaymentAmount,
                       obj.ExpensePaymentDetail.ExpensePaymentUtilityNo,         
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

        protected int UpdateExpenseHeadType(Entity.ExpenseHeadsType EH_, int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (EH_.ExpenseHeadID == 0)
                    {
                        EH_.CreatedDate = DateTime.Now;
                        EH_.CreatedBy = UserId;
                        EH_.IsDeleted = false;
                        context.ExpenseHeadsTypes.Add(EH_);
                        context.SaveChanges();
                        return 1;
                    }
                    else
                    {
                        var obj = context.ExpenseHeadsTypes.Where(x => x.ExpenseHeadID == EH_.ExpenseHeadID).FirstOrDefault();
                        obj.ExpenseHeadCode = EH_.ExpenseHeadCode;
                        obj.ExpenseHeadTitle = EH_.ExpenseHeadTitle;
                        obj.ExpenseHeadTypes = EH_.ExpenseHeadTypes;
                        obj.ExpenseHeadUtilityNo = EH_.ExpenseHeadUtilityNo;
                        obj.Description = EH_.Description;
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

        protected bool DeleteExpenseHeadsType(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.ExpenseHeadsTypes.Where(x => x.ExpenseHeadID == Id).FirstOrDefault();                  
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
        public List<Entity.GetAllExpenseHeadType_Result> GetAllExpenseHeadType()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllExpenseHeadType_Result>();
                    List = context.GetAllExpenseHeadType().ToList();
                    return List;
                }


            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.ExpenseHeadsType GetExpenseHeadsTypebyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                   
                    var objExpense = context.ExpenseHeadsTypes.Where(x => x.ExpenseHeadID == id).FirstOrDefault();

                    return objExpense;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }    

        public new string GetExpenseHeadTypeCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetExpenseHeadTypeCount().FirstOrDefault();
                    var Code = "RQ-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }    

        public Entity.RequestExpensePaymentMaster GetExpensePaymentMaster(int? Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Order = context.RequestExpensePaymentMasters.Where(x => x.ExpensePaymentMasterID == Id).FirstOrDefault();
                    return Order;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public List<Entity.RequestExpensePaymentMaster> GetExpensePaymentMasterList()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Order = context.RequestExpensePaymentMasters.ToList();
                    return Order;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllRequestExpensePaymentDetail_Result> GetAllRequestExpensePaymentDetailList(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllRequestExpensePaymentDetail_Result>();
                  
                     List = context.GetAllRequestExpensePaymentDetail().Where(x => x.ExpensePaymentMasterID == id && x.EPIsDeleted == false).ToList();
                     return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetExpensePaymentCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetRequestExpensePaymentCount().FirstOrDefault();
                    var Code = "RQE-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        protected bool DeleteExpensePayment(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.RequestExpensePaymentDetails.Where(x => x.ExpensePaymentDetailID == Id).FirstOrDefault();
                    objitem.EPIsDeleted = true;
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

        protected bool DeleteRequestExpensePaymentOrder(string OrderID, string OrderType)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var ExpensePaymentMaster = context.RequestExpensePaymentMasters.Where(x => x.EPRequestNumber == OrderID).FirstOrDefault();
                    var ExpensePaymentDetails = context.RequestExpensePaymentDetails.Where(x => x.ExpensePaymentMasterID == ExpensePaymentMaster.ExpensePaymentMasterID).ToList();
                    ExpensePaymentMaster.EPStatus = null;
                    foreach (var item in ExpensePaymentDetails)
                    {
                        item.EPIsDeleted = true;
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
        public List<Entity.GetLastPymentExpense_Result> GetLastPymentExpense(int? Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetLastPymentExpense(Id).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
     
        public List<Entity.GetAllReceivedAndPaymentOrder_Result> GetAllMergeReceivedAndPaymentOrder()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllReceivedAndPaymentOrder().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllReceivedAndPaymentDetail_Result> GetAllReceivedAndPaymentDetailList(string Id, string OrderTypes)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllReceivedAndPaymentDetail(Id,OrderTypes).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllOrdersDetailsByPaymentTypes_Result> GetAllOrdersDetailsByPaymentTypes(string Id ,int SupplierId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllOrdersDetailsByPaymentTypes(Id ,SupplierId).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public bool MergeInvoiceOrder(string OrderID , string OrderType, int UserId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    context.MergeApproveInvoiceOrderSP(OrderID, OrderType, UserId);

                    return true;
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return false;
            }
        }

        public new List<Entity.GetAllMergedPaymentPrintList_Result> GetAllMergedPaymentPrintList(string ID , string OrderType)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllMergedPaymentPrintList(ID, OrderType).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetComprehensiveReportForExpenses_Result> GetComprehensiveReportForExpenses(string type, string SearchClause)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {

                    var List = new List<Entity.GetComprehensiveReportForExpenses_Result>();
                    List = context.GetComprehensiveReportForExpenses(type, SearchClause).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.GetExpenseOrderDetailPrint_Result> GetExpenseOrderDetailPrintList(string ExpenseReqNo)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetExpenseOrderDetailPrint(ExpenseReqNo).ToList();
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
        public String changeToWords(String numb, bool isCurrency ,String Culture)
        {
            //var Culture = CultureInfo.CurrentCulture.ToString();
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
                        pointStr = translateCents(points,Culture);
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

        private String translateCents(String cents , String Culture)
        {
            //var Culture = CultureInfo.CurrentCulture.ToString();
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

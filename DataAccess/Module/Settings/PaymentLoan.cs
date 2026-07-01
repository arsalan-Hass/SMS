using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
    public class PaymentLoan : Base
    {
        public string GetPaymentLoanCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetPaymentLoanCount().FirstOrDefault();
                    var Code = "PL-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.GetIssuanceProcess_ReceivedAmount_Result> GetIssuanceProcessDetailAmount(string IssuanceNumber)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetIssuanceProcess_ReceivedAmount_Result>();

                    List = context.GetIssuanceProcess_ReceivedAmount(IssuanceNumber).ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected int UpdatePaymentLoans(Entity.PaymentLoan Payment_, int UserId ,string IssuanceNumber)
        {
            try
            {            
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Payment_.PaymentIssuanceProcess == "کرنسی")
                    {
                        Payment_.PaymentIssuanceProcess = "Currency";
                    }
                    else if (Payment_.PaymentIssuanceProcess == "منظوری")
                    {
                        Payment_.PaymentIssuanceProcess = "Approval";
                    }
                    else if (Payment_.PaymentIssuanceProcess == "ادھار")
                    {
                        Payment_.PaymentIssuanceProcess = "Credit";
                    }
                    if (Payment_.PaymentBalanceAmount == 0)
                    {
                        Payment_.IsPaymentLoan = true;
                    }
                    else
                    {
                        Payment_. IsPaymentLoan = false;
                    }  
                    if(Payment_.PaymentPaidAmount == 0)
                    {
                        Payment_.PaymentPaidAmount = Payment_.PaymentCurrentAmount;
                    }
                    else
                    {
                        Payment_.PaymentPaidAmount = (Payment_.PaymentPaidAmount + Payment_.PaymentCurrentAmount);
                    }              
                    base.Save_PaymentLoan(Payment_.PaymentLoanCode
                        , Payment_.PaymentIssuanceNo
                        , Payment_.PaymentIssuanceProcess
                        , Payment_.PaymentTotalIssuance
                        , Payment_.PaymentPaidAmount
                        , Payment_.PaymentCurrentAmount
                        , Payment_.PaymentTotalReceivedAmount
                        , Payment_.PaymentBalanceAmount
                        , Payment_.PaymentPayerName
                        , UserId
                        , Payment_.IsPaymentLoan
                        , OutputId);
                    return (int)OutputId.Value;
                }

            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<Entity.GetAllIssuancePaymentMaster_Result> GetAllIssuancePaymentMaster()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IssuancePaymentList = new List<Entity.GetAllIssuancePaymentMaster_Result>();

                    IssuancePaymentList = context.GetAllIssuancePaymentMaster().ToList();

                    return IssuancePaymentList;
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

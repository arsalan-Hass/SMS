using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.ExpensePaymentType
{
   public class ExpensePaymentType
    {
        public Entity.RequestExpensePaymentMaster ExpensePaymentMaster { get; set; }
        public Entity.RequestExpensePaymentDetail ExpensePaymentDetail { get; set; }
       
    }
}

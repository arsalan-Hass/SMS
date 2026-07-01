using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.IncomeModuleInfo
{
    public class CurrencyRateType
    {
        public Entity.CurrencyRateTypeMaster CurrencyRateTypeMasters { get; set; }     
        public List<Entity.Currency> Currency { get; set; }
       

    }
}

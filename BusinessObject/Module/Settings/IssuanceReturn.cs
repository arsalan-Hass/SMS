using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.Settings
{
  public class IssuanceReturn
    {
        public string IssuanceCode { get; set; }
        public int DepartmentID{ get; set; }
        public int ReturnedBy { get; set; }
        public int Items{ get; set; }
        public decimal? QuantityReturn { get; set; }
        public string IssuanceReturnNumber { get; set; }
        public int DivisionID { get; set; }
    }
}

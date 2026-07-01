using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BusinessObject.Module.Settings
{
    public partial class GeneralSetting
    {
        public GeneralSetting()
        {
            //APISetting = new APISetting();
        
        }
        public int GeneralSettingID { get; set; }
        public int? CalenderDaysOut { get; set; }
        public DateTime? CalenderPriorityTime { get; set; }
        public int? MinAge { get; set; }
        public int? MaxAge { get; set; }
        public int? CreditDaysOutPassing { get; set; }
        public int? CreditDaysOutFailling { get; set; }
        public int? CreditResiThreshold { get; set; }
        public int? CreditCommThreshold { get; set; }
        public string DepositAmount { get; set; }
        public int? kWhTDSPModeId { get; set; }
        public int? kWhNonTDSPModeId { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public bool CreditCheckAPI { get; set; }
        public DateTime? ModifiedDate { get; set; }
       // public virtual List<APISetting> APISetting { get; set; }
        
    }
}

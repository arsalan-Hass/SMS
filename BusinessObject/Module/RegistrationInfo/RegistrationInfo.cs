using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.RegistrationInfo
{
    public class RegistrationInfo
    {   
        public string TabType { get; set; }
        public int RegistrationInfoID { get; set; }
        public Entity.RegistrationInfo RegistrationInfos { get; set; }
        public string PictureSrc { get; set; }
        public string InstitutionCode { get; set; }
        public string InstitutionName { get; set; }
        public string InstitutionAddress { get; set; }
        public string InstitutionSuperintendentName { get; set; }
        public string InstitutionSuperintendentMobileNo { get; set; }
        public bool isStudentStatus { get; set; }
        public bool isGender { get; set; }
        public bool isItemConsumableChecked { get; set; }
    }
}

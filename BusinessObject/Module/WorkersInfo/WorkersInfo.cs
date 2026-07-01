using System.Collections.Generic;

namespace BusinessObject.Module.WorkersInfo
{
    public class WorkersInfo
    {
        public string TabType { get; set; }
        public Entity.WorkersInfo WorkersInfos { get; set; }
        public List<Entity.WorkersEducationalDetail> WorkersEducationalDetail { get; set; }
        public List<Entity.WorkersExperienceDetail> WorkersExperienceDetailS { get; set; }
        public List<Entity.WorkersIntroducerInfo> WorkersIntroducerInfo { get; set; }
        public List<Entity.WorkersVerificationFinalApproval> WorkersVerificationFinalApproval { get; set; }
        public List<Entity.Department> Department { get; set; }
        public string PictureSrc { get; set; }
        public int WorkersInfoID { get; set; }
    }
}
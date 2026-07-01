using System.Collections.Generic;

namespace BusinessObject.Module.StudentInfo
{
    public class StudentInfo
    {
        public int StdInfoID { get; set; }
        public string TabType { get; set; }
        public Entity.Student Student { get; set; }
        public Entity.StdParentDetail StdParentDetail { get; set; }
        public Entity.StdEducationalDetail StdEducationalDetail { get; set; }
        public Entity.StdForeignTravelDetail StdForeignTravelDetail { get; set; }
        public Entity.StdHealthSafety StdHealthSafety { get; set; }
        public Entity.StdInterestDetail StdInterestDetail { get; set; }
        public Entity.StdComittment StdComittment { get; set; }
        public Entity.StdGuarrentyComittment StdGuarrentyComittment { get; set; }
        public Entity.StdParentComittment StdParentComittment { get; set; }
        public Entity.StdResponsibleAdmission StdResponsibleAdmission { get; set; }
        public List<Entity.StdAuthorizeContactDetail> StdAuthorizeContactDetail { get; set; }
        public List<Entity.StdIntroducer> StdIntroducer { get; set; }
        public List<Entity.StdIntroducerComittment> StdIntroducerComittment { get; set; }
        public List<Entity.StdFamilyDetail> StdFamilyDetail { get; set; }
        public List<Entity.StdFamilyFamDetail> StdFamilyFamDetail { get; set; }
        public List<Entity.StdFamilyScholarDetail> StdFamilyScholarDetail { get; set; }
        public List<Entity.StdReligionInstDetail> StdReligionInstDetail { get; set; }
        public string PictureSrc { get; set; }
        public string editForm { get; set; }
        public Entity.InstitutionDetail InstitutionDetails { get; set; }
    }
}
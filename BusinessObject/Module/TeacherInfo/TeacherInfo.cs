using System.Collections.Generic;

namespace BusinessObject.Module.TeacherInfo
{
    public class TeacherInfo
    {
        public int StafInfoID { get; set; }
        public string TabType { get; set; }
        public Entity.Staff Staff { get; set; }
        public Entity.StafInterestDetail StafInterestDetail { get; set; }
        public Entity.StafHealthSafety StafHealthSafety { get; set; }
        public List<Entity.StafIntroducer> StafIntroducer { get; set; }
        public List<Entity.StafIntroducerComittment> StafIntroducerComittment { get; set; }
        public List<Entity.StafEducationalDetail> StafEducationalDetail { get; set; }
        public List<Entity.StafTeachingExpertiseDetail> StafTeachingExpertiseDetail { get; set; }
        public List<Entity.StafReligionInstDetail> StafReligionInstDetail { get; set; }
        public List<Entity.StafLanguageExpertDetail> StafLanguageExpertDetail { get; set; }
        public List<Entity.StafBookReadDetail> StafBookReadDetail { get; set; }
        public List<Entity.StafCourseExpertiseDetail> StafCourseExpertiseDetail { get; set; }
        public string PictureSrc { get; set; }
    }
}
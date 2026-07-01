using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.EducationInfo
{
    public class EducationInfo
    {
        public Entity.EducationStuentInfo EducationStuentInfos { get; set; }
        public Entity.StudentVacationInfo StudentVacationInfos { get; set; }
        public Entity.StudentDailyAttendanceMaster StudentDailyAttendanceMasters { get; set; }
        public Entity.StudentDailyAttendanceDetail StudentDailyAttendanceDetails { get; set; }
        public Entity.StudentObtainedMarksMonthlyWiseMaster StudentObtainedMarksMonthlyWiseMasters { get; set; }
        public Entity.StudentObtainedMarksMonthlyWiseDetail StudentObtainedMarksMonthlyWiseDetails { get; set; }

        public string StdCode { get; set; }
        public string Name { get; set; }
        public string FamilyName { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string GuardianName { get; set; }
        public Nullable<System.DateTime> Dob { get; set; }
        public string LastEducation { get; set; }
        public string LastInstitutionName { get; set; }
        public Nullable<int> LastPassMarks { get; set; }
        public string NIC { get; set; }
        public string FatherNic { get; set; }
        public string IdentityMark { get; set; }
        public string MaritalStatus { get; set; }
        public string Nationality { get; set; }
        public string HomePhone { get; set; }
        public string Mobile { get; set; }
        public string GuardianPhone { get; set; }
        public string EmergencyPhone { get; set; }
        public string Email { get; set; }
        public string CurrentAddress { get; set; }
        public string PermanentAddress { get; set; }
        public string Gender { get; set; }
        public string Bform { get; set; }
        public string StdProfilePictureURL { get; set; }
        public Nullable<System.DateTime> AdmissionDate { get; set; }
        public string SerialNumber { get; set; }
        public string PlaceofBirth { get; set; }
        public string AdmissionFee { get; set; }
        public string CurrentClass { get; set; }
        public string CurrentStatus { get; set; }
        public string AdmissionType { get; set; }
        public string Profession { get; set; }
        public Nullable<int> CityID { get; set; }
        public Nullable<int> ProvinceID { get; set; }
        public string Remarks { get; set; }
        public string PictureSrc { get; set; }
    }
}

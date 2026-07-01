namespace BusinessObject.Module.ReportFilters
{
    public class SearchFilterSMS
    {
        public string TypeAccount { get; set; }
        public string Monthly { get; set; }
        public string Quarterly { get; set; }
        public string Annually { get; set; }
        public string DateStart { get; set; }
        public string DateEnd { get; set; }
        public string AccountNumber { get; set; }
        public string AccountTitle { get; set; }
        public string TypeStatement { get; set; }
        public int DepartmentId { get; set; }
        public int ShopID { get; set; }
        public string JamiaCode { get; set; }
        public string StdName { get; set; }
        public string FatherName { get; set; }
        public string Address { get; set; }
        public string Class { get; set; }
        public string PhoneNumber { get; set; }
        public string StudentStatus { get; set; }
        public int City { get; set; }
        public int Province { get; set; }
        public string ChequeNumber { get; set; }
        public string CardNumber { get; set; }
        public string RollNumber { get; set; }
        public string StartRollNumber { get; set; }
        public string InstitutionNumber { get; set; }
        public string EndRollNumber { get; set; }
        public string InstitutionName { get; set; }
        public string StartRegistrationNumber { get; set; }      
        public string EndRegistrationNumber { get; set; }
        public string Subject { get; set; }
        public string ExamLevelSubjectsLevel { get; set; }
        public string EducationSystem { get; set; }
        public string Section { get; set; }
        public string FeeType { get; set; }
        public bool isCheckedNatureOfExam { get; set; }
        public string NatureOfExam { get; set; }
    }
}
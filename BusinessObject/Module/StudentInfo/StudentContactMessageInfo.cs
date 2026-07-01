using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.StudentInfo
{
    public class StudentContactMessageInfo
    {
        public int StudentContMsgID { get; set; }
        public string StudentContMsgCode { get; set; }
        public string StudentContMsgType { get; set; }
        public int StudentID { get; set; }
        public string StudentCode { get; set; }
        public Nullable<System.DateTime> ContactDate { get; set; }
        public string ContactDuration { get; set; }
        public string ContactPermission { get; set; }
        public string ContactNoSendMessage { get; set; }
        public string RelativeTo { get; set; }
        public string MessageDetails { get; set; }
        public string AnswerDetails { get; set; }
        public string Gender { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        public Nullable<System.DateTime> CreatedAt { get; set; }
        public Nullable<System.DateTime> ModifiedAt { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public string StudentName { get; set; }
        public string StudentFatherName { get; set; }
        public string Class { get; set; }
        public string Area { get; set; }
        public string ContactNo1 { get; set; }
        public string ContactNo2 { get; set; }
    }
}

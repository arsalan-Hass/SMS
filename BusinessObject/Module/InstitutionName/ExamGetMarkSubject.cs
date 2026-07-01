using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.InstitutionName
{
    public class ExamGetMarkSubject
    {
        public Entity.StudentObtainedMarksExamMaster StdObtainedMarksExamMaster { get; set; }
        public Entity.StudentObtainedMarksExamMDetail StdObtainedMarksExamMDetail { get; set; }

        public string Mode { get; set; }

    }
}

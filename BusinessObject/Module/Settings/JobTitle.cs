using BusinessObject.Module.Document;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.Settings
{
   public partial class JobTitle
    {

        public int JobTitleId { get; set; }
        public int DepartmentId { get; set; }
        public string JobCode { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsDeleted { get; set; }
        public int Department  { get; set; }
        public int DivisionID { get; set; }
    }
    public partial class JobTitle
    {
        public DocumentUpload DocumentModel { get; set; }
    }
}

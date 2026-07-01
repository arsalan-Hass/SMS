using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.Document
{
   public partial class DocumentUpload
    {
        public int DocumentId { get; set; }
        public string Entity { get; set; }
        public int EntityId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Path { get; set; }
        public int CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }
    public partial class DocumentUpload
    {
        [NotMapped]
        public int IDKey { get; set; }
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.StudentInfo
{
    public class StudentLeavesInfo
    {

        //public long StudentLeavesID { get; set; }
        //public string StudentLeavesCode { get; set; }
        //public int StudentID { get; set; }
        //public string StudentCode { get; set; }
        //public Nullable<System.DateTime> DepartureDate { get; set; }
        //public Nullable<System.DateTime> ReturnDate { get; set; }
        //public string PermissionName { get; set; }
        //public Nullable<System.DateTime> ComeBackDate { get; set; }
        //public string Remarks { get; set; }
        //public Nullable<int> CreatedBy { get; set; }
        //public Nullable<System.DateTime> CreatedDate { get; set; }
        //public Nullable<int> ModifiedBy { get; set; }
        //public Nullable<System.DateTime> ModifiedDate { get; set; }
        //public Nullable<bool> IsDeleted { get; set; }
        //public string StudentName { get; set; }
        //public string StudentFatherName { get; set; }
        //public string Class { get; set; }
        //public string Area { get; set; }
        //public string Gender { get; set; }
        public string StudentLeavesType { get; set; }
        //public string CardNumber { get; set; }

        public Entity.StudentLeaf StudentLeavesInfoMasters { get; set; }        
        public List<Entity.StudentLeavesInfoDetail> StudentLeavesInfoDetails { get; set; }
        public List<Entity.Department> Department { get; set; }
        public string PictureSrc { get; set; }
        public List<Entity.StudentLeavesItemDeatil> StudentLeavesInfoItemDeatils { get; set; }
    }

   
}

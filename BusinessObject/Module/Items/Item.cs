using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.Items
{
    public partial  class Item
    {
        //public string ItemName_en { get; set; }
        //public string ItemName_ur { get; set; }
        //public string ItemCode { get; set; }
        public int ID { get; set; }
        public string ItemName_en { get; set; }
        public string ItemName_ur { get; set; }
        public string ItemCode { get; set; }
        public decimal Price { get; set; }
        public string UnitMeasures { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsDeleted { get; set; }
        public Nullable<int>  UnitQuantity { get; set; }
        public string Status { get; set; }
        public bool isChecked { get; set; }
        public int ProjectID { get; set; }
        public int ItemTypeId { get; set; }
        public int ItemSubTypeId { get; set; }
        public decimal? ItemInStock { get; set; }
        public Nullable<int> DepartmentID { get; set; }
        public string PointOfPurchase { get; set; }
        public int? LocationInStoreId { get; set; }
        public string LocationInStoreDetail { get; set; }
        public bool isItemStoreTypeChecked { get; set; }
        public bool isCheckedFastMovingItem { get; set; }
        public string JamiaLocation { get; set; }
        public bool isItemConsumableChecked { get; set; }
        public Nullable<int> DivisionID { get; set; }
        public string ItemBarCode { get; set; }
        
    }
}

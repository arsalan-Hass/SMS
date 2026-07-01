using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BusinessObject.Module.DocumentsInfo
{
    public class DocumentsInfoRecord
    {
        public Entity.LandDocumentRecord LandDocumentRecords { get; set; }
        public Entity.OfficeDocumentRecord OfficeDocumentRecords { get; set; }
        public Entity.AudioAndVideoRecord AudioAndVideoRecords { get; set; }
        public List<Entity.Department> Department { get; set; }
        public List<ViewModelLandDocumentRecordItemDeatil> LandDocumentRecordItemDeatils { get; set; }
        public List<ViewModelOfficeDocumentRecordItemDeatil> OfficeDocumentRecordItemDeatils { get; set; }
        public List<ViewModelAudioAndVideoRecordItemDeatil> AudioAndVideoRecordItemDeatils { get; set; }
    }
    public class ViewModelLandDocumentRecordItemDeatil
    {
        public int LandDocumentRecordItemDetailID { get; set; }
        public int LandDocumentRecordID { get; set; }
        public string LandDocumentRecordItemName { get; set; }
        public string LandDocumentRecordItemDetail { get; set; }
        public string LandDocumentRecordWherSafeURL { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        public Nullable<System.DateTime> CreatedAt { get; set; }
        public Nullable<System.DateTime> ModifiedAt { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public HttpPostedFileBase WhereToSafeURL { get; set; }
    }
    public class ViewModelOfficeDocumentRecordItemDeatil
    { 
        public int OfficeDocumentRecordItemDetailID { get; set; }
        public int OfficeDocumentRecordID { get; set; }
        public string OfficeDocumentRecordItemName { get; set; }
        public string OfficeDocumentRecordItemDetail { get; set; }
        public string OfficeDocumentRecordWherSafeURL { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        public Nullable<System.DateTime> CreatedAt { get; set; }
        public Nullable<System.DateTime> ModifiedAt { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public HttpPostedFileBase WhereToSafeURL { get; set; }
    }
    public class ViewModelAudioAndVideoRecordItemDeatil
    {
        public int AudioAndVideoRecordItemDetailID { get; set; }
        public int AudioAndVideoRecordID { get; set; }
        public string AudioAndVideoRecordItemName { get; set; }
        public string AudioAndVideoRecordItemDetail { get; set; }
        public string AudioAndVideoRecordWherSafeURL { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        public Nullable<System.DateTime> CreatedAt { get; set; }
        public Nullable<System.DateTime> ModifiedAt { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public HttpPostedFileBase WhereToSafeURL { get; set; }
    }
}

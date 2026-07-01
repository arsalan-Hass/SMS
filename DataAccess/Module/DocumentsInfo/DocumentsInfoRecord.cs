using BusinessObject.Module.DocumentsInfo;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.DocumentsInfo
{
    public class DocumentsInfoRecord : DataAccess.Base
    {
        #region Land Document Record
        private int LandReturnType;
        protected int LandDocumentsInfoRecordAddEdit(BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord DocumentsInfoRecord_, int UserId, out string RequestNumber)
        {
            RequestNumber = "";
            string path = "";
            var Filepath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExistPOM = context.LandDocumentRecords.Where(x => x.LandDocumentRecordCode == DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordCode && x.CreatedBy != UserId).FirstOrDefault();
                    if (IsExistPOM != null)
                    {
                        var Count = context.SMS_GetGuestInfoCount().FirstOrDefault();
                        DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordCode = "LAND-" + Count;
                        RequestNumber = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordCode;
                    }
                    var IsExist_LandDocumentRecords = context.LandDocumentRecords.Where(x => x.LandDocumentRecordID == DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordID).FirstOrDefault();
                    if (IsExist_LandDocumentRecords == null)
                    {
                        DocumentsInfoRecord_.LandDocumentRecords.CreatedAt = DateTime.Now;
                        DocumentsInfoRecord_.LandDocumentRecords.CreatedBy = UserId;
                        DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordIsDeleted = false;
                        context.LandDocumentRecords.Add(DocumentsInfoRecord_.LandDocumentRecords);
                        context.SaveChanges();
                        OutputId.Value = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordID;
                    }
                    else
                    {
                        IsExist_LandDocumentRecords.ModifiedAt = DateTime.Now;
                        IsExist_LandDocumentRecords.ModifiedBy = UserId;
                        IsExist_LandDocumentRecords.LandDocumentRecordFileNo = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordFileNo;
                        IsExist_LandDocumentRecords.LandDocumentRecordDocumentsDate = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordDocumentsDate;
                        IsExist_LandDocumentRecords.LandDocumentRecordLegalStatus = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordLegalStatus;
                        IsExist_LandDocumentRecords.LandDocumentRecordType = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordType;
                        IsExist_LandDocumentRecords.LandDocumentRecordNature = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordNature;
                        IsExist_LandDocumentRecords.LandDocumentRecordDocumentNo = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordDocumentNo;
                        IsExist_LandDocumentRecords.LandDocumentRecordKhatuniNo = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordKhatuniNo;
                        IsExist_LandDocumentRecords.LandDocumentRecordDeathNo = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordDeathNo;
                        IsExist_LandDocumentRecords.LandDocumentRecordDetail = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordDetail;
                        IsExist_LandDocumentRecords.LandDocumentRecordArea = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordArea;
                        IsExist_LandDocumentRecords.ProvinceID = DocumentsInfoRecord_.LandDocumentRecords.ProvinceID;
                        IsExist_LandDocumentRecords.CityID = DocumentsInfoRecord_.LandDocumentRecords.CityID;
                        IsExist_LandDocumentRecords.LandDocumentRecordCourtesyOf = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordCourtesyOf;
                        IsExist_LandDocumentRecords.LandDocumentRecordReally = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordReally;
                        context.SaveChanges();
                        OutputId.Value = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordID;
                    }
                    var IsExist_LandDocumentRecordItemDeatils = context.LandDocumentRecordItemDeatils.Where(x => x.LandDocumentRecordID == (int)OutputId.Value && x.IsDeleted == false).ToList();
                    if (IsExist_LandDocumentRecordItemDeatils.Count == 0)
                    {
                        for (int i = 0; i < DocumentsInfoRecord_.LandDocumentRecordItemDeatils.Count; i++)
                        {
                            Entity.LandDocumentRecordItemDeatil dbx = new Entity.LandDocumentRecordItemDeatil();
                            dbx.LandDocumentRecordID = (int)OutputId.Value;
                            dbx.CreatedAt = DateTime.Now;
                            dbx.CreatedBy = UserId;
                            dbx.IsDeleted = false;
                            dbx.LandDocumentRecordItemName = DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].LandDocumentRecordItemName;
                            dbx.LandDocumentRecordItemDetail = DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].LandDocumentRecordItemDetail;
                            //dbx.LandDocumentRecordWherSafeURL = DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].WhereToSafeURL;
                            if (DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].WhereToSafeURL != null && DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].WhereToSafeURL.ContentLength > 0)
                            {
                                // Handle file upload
                                var fileName = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordCode + "-" + Path.GetFileName(DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].WhereToSafeURL.FileName);
                                path = Filepath + fileName;
                                DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].WhereToSafeURL.SaveAs(path);
                            }

                            dbx.LandDocumentRecordWherSafeURL = path;
                            context.LandDocumentRecordItemDeatils.Add(dbx);
                            context.SaveChanges();
                        }
                    }
                    else
                    {
                        for (int i = 0; i < DocumentsInfoRecord_.LandDocumentRecordItemDeatils.Count; i++)
                        {
                            if (DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].LandDocumentRecordItemDetailID != 0)
                            {
                                int IsExist_id = DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].LandDocumentRecordItemDetailID;
                                var IsExist_ = context.LandDocumentRecordItemDeatils.Where(x => x.LandDocumentRecordItemDetailID == IsExist_id && x.IsDeleted == false).FirstOrDefault();
                                if (IsExist_ != null)
                                {
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.IsDeleted = false;
                                    IsExist_.LandDocumentRecordItemName = DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].LandDocumentRecordItemName;
                                    IsExist_.LandDocumentRecordItemDetail = DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].LandDocumentRecordItemDetail;
                                    if (DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].WhereToSafeURL != null && DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].WhereToSafeURL.ContentLength > 0)
                                    {
                                        // Handle file upload
                                        var fileName = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordCode + "-" + Path.GetFileName(DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].WhereToSafeURL.FileName);
                                        path = Filepath + fileName;
                                        DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].WhereToSafeURL.SaveAs(path);
                                    }

                                    IsExist_.LandDocumentRecordWherSafeURL =  path;
                                    //IsExist_.LandDocumentRecordWherSafeURL = DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].LandDocumentRecordWherSafeURL;

                                    context.SaveChanges();
                                }
                                else
                                {

                                    //DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].GuestInfoID = (int)OutputId.Value;
                                    //DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].CreatedAt = DateTime.Now;
                                    //DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].CreatedBy = UserId;
                                    //DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].IsDeleted = false;
                                    //context.LandDocumentRecordItemDeatils.Add(DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i]);
                                    //context.SaveChanges();
                                }
                            }
                            else
                            {
                                {
                                    Entity.LandDocumentRecordItemDeatil dbx = new Entity.LandDocumentRecordItemDeatil();
                                    dbx.LandDocumentRecordID = (int)OutputId.Value;
                                    dbx.CreatedAt = DateTime.Now;
                                    dbx.CreatedBy = UserId;
                                    dbx.IsDeleted = false;
                                    dbx.LandDocumentRecordItemName = DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].LandDocumentRecordItemName;
                                    dbx.LandDocumentRecordItemDetail = DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].LandDocumentRecordItemDetail;
                                    //dbx.LandDocumentRecordWherSafeURL = DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].WhereToSafeURL;
                                    if (DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].WhereToSafeURL != null && DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].WhereToSafeURL.ContentLength > 0)
                                    {
                                        // Handle file upload
                                        var fileName = DocumentsInfoRecord_.LandDocumentRecords.LandDocumentRecordCode + "-" + Path.GetFileName(DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].WhereToSafeURL.FileName);
                                        path = Filepath + fileName;
                                        DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].WhereToSafeURL.SaveAs(path);
                                    }

                                    dbx.LandDocumentRecordWherSafeURL =  path;
                                    context.LandDocumentRecordItemDeatils.Add(dbx);
                                    context.SaveChanges();
                                    //DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].LandDocumentRecordID = (int)OutputId.Value;
                                    //DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].CreatedAt = DateTime.Now;
                                    //DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].CreatedBy = UserId;
                                    //DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i].IsDeleted = false;
                                    //context.LandDocumentRecordItemDeatils.Add(DocumentsInfoRecord_.LandDocumentRecordItemDeatils[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                    }
                    }
                return (int)OutputId.Value;
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Convert.ToInt32(string.Empty);
            }
        }

        public new string GetLandDocumentRecordCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetLandDocumentRecordCount().FirstOrDefault();
                    var Code = "LAND-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetALLLandDocumentRecord_Result> GetALLLandDocumentRecord()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetALLLandDocumentRecord_Result>();
                    List = context.SMS_GetALLLandDocumentRecord().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.LandDocumentRecord GetLandDocumentRecordbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new Entity.LandDocumentRecord();
                    List = context.LandDocumentRecords.Where(x => x.LandDocumentRecordID == ID).FirstOrDefault();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteLandDocumentRecord(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.LandDocumentRecords.Where(x => x.LandDocumentRecordID == Id).FirstOrDefault();
                    objitem.LandDocumentRecordIsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord GetLandDocumentsDetailsbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var LandDocumentRecords = (from a in context.LandDocumentRecords
                                            where a.LandDocumentRecordID == id && a.LandDocumentRecordIsDeleted == false
                                            select a).FirstOrDefault();

                    

                    var LandDocumentRecordItemDeatils = (from a in context.LandDocumentRecordItemDeatils
                                                where a.LandDocumentRecordID == id && a.IsDeleted == false
                                                select a).ToList();
                    if (LandDocumentRecordItemDeatils.Count == 0) { LandDocumentRecordItemDeatils = null; }



                    var model = new BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord
                    {
                        LandDocumentRecords = LandDocumentRecords,
                        LandDocumentRecordItemDeatils = LandDocumentRecordItemDeatils.AsEnumerable().Select(x => new ViewModelLandDocumentRecordItemDeatil
                        {
                            LandDocumentRecordID = x.LandDocumentRecordID,
                            LandDocumentRecordItemDetailID = x.LandDocumentRecordItemDetailID,
                            LandDocumentRecordItemName = x.LandDocumentRecordItemName,
                            LandDocumentRecordItemDetail = x.LandDocumentRecordItemDetail,
                            LandDocumentRecordWherSafeURL =  x.LandDocumentRecordWherSafeURL
                        }).ToList(),
                    };
                    return model;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllLandDocumentRecordItemDeatil_Result> GetAllLandDocumentRecordItemDeatilByMasterId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var LandDocument = context.SMS_GetAllLandDocumentRecordItemDeatil().Where(x => x.LandDocumentRecordID == id).ToList();
                    return LandDocument;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }


        #endregion Land Document Record

        #region Office Document Record
        private int OfficeReturnType;
        protected int OfficeDocumentsInfoRecordAddEdit(BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord DocumentsInfoRecord_, int UserId, out string RequestNumber)
        {
            RequestNumber = "";
            string path = "";
            var Filepath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExistPOM = context.OfficeDocumentRecords.Where(x => x.OfficeDocumentRecordCode == DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordCode && x.CreatedBy != UserId).FirstOrDefault();
                    if (IsExistPOM != null)
                    {
                        var Count = context.SMS_GetGuestInfoCount().FirstOrDefault();
                        DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordCode = "Office-" + Count;
                        RequestNumber = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordCode;
                    }
                    var IsExist_OfficeDocumentRecords = context.OfficeDocumentRecords.Where(x => x.OfficeDocumentRecordID == DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordID).FirstOrDefault();
                    if (IsExist_OfficeDocumentRecords == null)
                    {
                        DocumentsInfoRecord_.OfficeDocumentRecords.CreatedAt = DateTime.Now;
                        DocumentsInfoRecord_.OfficeDocumentRecords.CreatedBy = UserId;
                        DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordIsDeleted = false;
                        context.OfficeDocumentRecords.Add(DocumentsInfoRecord_.OfficeDocumentRecords);
                        context.SaveChanges();
                        OutputId.Value = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordID;
                    }
                    else
                    {
                        IsExist_OfficeDocumentRecords.ModifiedAt = DateTime.Now;
                        IsExist_OfficeDocumentRecords.ModifiedBy = UserId;
                        IsExist_OfficeDocumentRecords.OfficeDocumentRecordCode = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordCode;
                        IsExist_OfficeDocumentRecords.OfficeDocumentRecordDocumentsDate = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordDocumentsDate;
                        IsExist_OfficeDocumentRecords.OfficeDocumentRecordCourtesyOf = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordCourtesyOf;
                        IsExist_OfficeDocumentRecords.OfficeDocumentRecordDetail = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordDetail;
                        IsExist_OfficeDocumentRecords.OfficeDocumentRecordTag = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordTag;
                        IsExist_OfficeDocumentRecords.OfficeDocumentRecordSource = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordSource;
                        IsExist_OfficeDocumentRecords.OfficeDocumentRecordTitle = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordTitle;
                        IsExist_OfficeDocumentRecords.OfficeDocumentRecordDepartmentID = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordDepartmentID;
                        IsExist_OfficeDocumentRecords.OfficeDocumentRecordContact = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordContact;
                        IsExist_OfficeDocumentRecords.OfficeDocumentRecordAddress = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordAddress;
                        IsExist_OfficeDocumentRecords.OfficeDocumentRecordWhereSafe = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordWhereSafe;
                        IsExist_OfficeDocumentRecords.OfficeDocumentRecordObservation = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordObservation;
                        IsExist_OfficeDocumentRecords.OfficeDocumentRecordDate = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordDate;
                        IsExist_OfficeDocumentRecords.OfficeDocumentRecordMonth = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordMonth;
                        IsExist_OfficeDocumentRecords.OfficeDocumentRecordYear = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordYear;
                        context.SaveChanges();
                        OutputId.Value = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordID;
                    }
                    var IsExist_OfficeDocumentRecordItemDeatils = context.OfficeDocumentRecordItemDeatils.Where(x => x.OfficeDocumentRecordID == (int)OutputId.Value && x.IsDeleted == false).ToList();
                    if (IsExist_OfficeDocumentRecordItemDeatils.Count == 0)
                    {
                        for (int i = 0; i < DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils.Count; i++)
                        {
                            Entity.OfficeDocumentRecordItemDeatil dbx = new Entity.OfficeDocumentRecordItemDeatil();
                            dbx.OfficeDocumentRecordID = (int)OutputId.Value;
                            dbx.CreatedAt = DateTime.Now;
                            dbx.CreatedBy = UserId;
                            dbx.IsDeleted = false;
                            dbx.OfficeDocumentRecordItemName = DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].OfficeDocumentRecordItemName;
                            dbx.OfficeDocumentRecordItemDetail = DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].OfficeDocumentRecordItemDetail;
                            //dbx.OfficeDocumentRecordWherSafeURL = DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].WhereToSafeURL;
                            if (DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].WhereToSafeURL != null && DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].WhereToSafeURL.ContentLength > 0)
                            {
                                // Handle file upload
                                var fileName = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordCode + "-" + Path.GetFileName(DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].WhereToSafeURL.FileName);
                                path = Filepath + fileName;
                                DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].WhereToSafeURL.SaveAs(path);
                            }

                            dbx.OfficeDocumentRecordWherSafeURL =  path;
                            context.OfficeDocumentRecordItemDeatils.Add(dbx);
                            context.SaveChanges();
                        }
                    }
                    else
                    {
                        for (int i = 0; i < DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils.Count; i++)
                        {
                            if (DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].OfficeDocumentRecordItemDetailID != 0)
                            {
                                int IsExist_id = DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].OfficeDocumentRecordItemDetailID;
                                var IsExist_ = context.OfficeDocumentRecordItemDeatils.Where(x => x.OfficeDocumentRecordItemDetailID == IsExist_id && x.IsDeleted == false).FirstOrDefault();
                                if (IsExist_ != null)
                                {
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.IsDeleted = false;
                                    IsExist_.OfficeDocumentRecordItemName = DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].OfficeDocumentRecordItemName;
                                    IsExist_.OfficeDocumentRecordItemDetail = DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].OfficeDocumentRecordItemDetail;
                                    if (DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].WhereToSafeURL != null && DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].WhereToSafeURL.ContentLength > 0)
                                    {
                                        // Handle file upload
                                        var fileName = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordCode + "-" + Path.GetFileName(DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].WhereToSafeURL.FileName);
                                        path = Filepath + fileName;
                                        DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].WhereToSafeURL.SaveAs(path);
                                    }

                                    IsExist_.OfficeDocumentRecordWherSafeURL = path;
                                    //IsExist_.OfficeDocumentRecordWherSafeURL = DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].OfficeDocumentRecordWherSafeURL;

                                    context.SaveChanges();
                                }
                                else
                                {

                                    //DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].GuestInfoID = (int)OutputId.Value;
                                    //DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].CreatedAt = DateTime.Now;
                                    //DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].CreatedBy = UserId;
                                    //DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].IsDeleted = false;
                                    //context.OfficeDocumentRecordItemDeatils.Add(DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i]);
                                    //context.SaveChanges();
                                }
                            }
                            else
                            {
                                {
                                    Entity.OfficeDocumentRecordItemDeatil dbx = new Entity.OfficeDocumentRecordItemDeatil();
                                    dbx.OfficeDocumentRecordID = (int)OutputId.Value;
                                    dbx.CreatedAt = DateTime.Now;
                                    dbx.CreatedBy = UserId;
                                    dbx.IsDeleted = false;
                                    dbx.OfficeDocumentRecordItemName = DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].OfficeDocumentRecordItemName;
                                    dbx.OfficeDocumentRecordItemDetail = DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].OfficeDocumentRecordItemDetail;
                                    //dbx.OfficeDocumentRecordWherSafeURL = DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].WhereToSafeURL;
                                    if (DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].WhereToSafeURL != null && DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].WhereToSafeURL.ContentLength > 0)
                                    {
                                        // Handle file upload
                                        var fileName = DocumentsInfoRecord_.OfficeDocumentRecords.OfficeDocumentRecordCode + "-" + Path.GetFileName(DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].WhereToSafeURL.FileName);
                                        path = Filepath + fileName;
                                        DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].WhereToSafeURL.SaveAs(path);
                                    }

                                    dbx.OfficeDocumentRecordWherSafeURL = path;
                                    context.OfficeDocumentRecordItemDeatils.Add(dbx);
                                    context.SaveChanges();
                                    //DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].OfficeDocumentRecordID = (int)OutputId.Value;
                                    //DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].CreatedAt = DateTime.Now;
                                    //DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].CreatedBy = UserId;
                                    //DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i].IsDeleted = false;
                                    //context.OfficeDocumentRecordItemDeatils.Add(DocumentsInfoRecord_.OfficeDocumentRecordItemDeatils[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                    }
                }
                return (int)OutputId.Value;
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Convert.ToInt32(string.Empty);
            }
        }

        public new string GetOfficeDocumentRecordCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetOfficeDocumentRecordCount().FirstOrDefault();
                    var Code = "Office-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetALLOfficeDocumentRecord_Result> GetALLOfficeDocumentRecord()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetALLOfficeDocumentRecord_Result>();
                    List = context.SMS_GetALLOfficeDocumentRecord().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.OfficeDocumentRecord GetOfficeDocumentRecordbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new Entity.OfficeDocumentRecord();
                    List = context.OfficeDocumentRecords.Where(x => x.OfficeDocumentRecordID == ID).FirstOrDefault();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteOfficeDocumentRecord(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.OfficeDocumentRecords.Where(x => x.OfficeDocumentRecordID == Id).FirstOrDefault();
                    objitem.OfficeDocumentRecordIsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord GetOfficeDocumentsDetailsbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var OfficeDocumentRecords = (from a in context.OfficeDocumentRecords
                                               where a.OfficeDocumentRecordID == id && a.OfficeDocumentRecordIsDeleted == false
                                               select a).FirstOrDefault();



                    var OfficeDocumentRecordItemDeatils = (from a in context.OfficeDocumentRecordItemDeatils
                                                         where a.OfficeDocumentRecordID == id && a.IsDeleted == false
                                                         select a).ToList();
                    if (OfficeDocumentRecordItemDeatils.Count == 0) { OfficeDocumentRecordItemDeatils = null; }



                    var model = new BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord
                    {
                        OfficeDocumentRecords = OfficeDocumentRecords,
                        OfficeDocumentRecordItemDeatils = OfficeDocumentRecordItemDeatils.AsEnumerable().Select(x => new ViewModelOfficeDocumentRecordItemDeatil
                        {
                            OfficeDocumentRecordID = x.OfficeDocumentRecordID,
                            OfficeDocumentRecordItemDetailID = x.OfficeDocumentRecordItemDetailID,
                            OfficeDocumentRecordItemName = x.OfficeDocumentRecordItemName,
                            OfficeDocumentRecordItemDetail = x.OfficeDocumentRecordItemDetail,
                            OfficeDocumentRecordWherSafeURL = x.OfficeDocumentRecordWherSafeURL
                        }).ToList(),
                    };
                    return model;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllOfficeDocumentRecordItemDeatil_Result> GetAllOfficeDocumentRecordItemDeatilByMasterId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var OfficeDocument = context.SMS_GetAllOfficeDocumentRecordItemDeatil().Where(x => x.OfficeDocumentRecordID == id).ToList();
                    return OfficeDocument;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #endregion Office Document Record

        #region Audio And Video Record
        private int AudioVideoReturnType;
        protected int AudioAndVideoInfoRecordAddEdit(BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord DocumentsInfoRecord_, int UserId, out string RequestNumber)
        {
            RequestNumber = "";
            string path = "";
            var Filepath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExistPOM = context.AudioAndVideoRecords.Where(x => x.AudioAndVideoRecordCode == DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordCode && x.CreatedBy != UserId).FirstOrDefault();
                    if (IsExistPOM != null)
                    {
                        var Count = context.SMS_GetAudioAndVideoRecordCount().FirstOrDefault();
                        DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordCode = "ADVD-" + Count;
                        RequestNumber = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordCode;
                    }
                    var IsExist_AudioAndVideoRecords = context.AudioAndVideoRecords.Where(x => x.AudioAndVideoRecordID == DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordID).FirstOrDefault();
                    if (IsExist_AudioAndVideoRecords == null)
                    {
                        DocumentsInfoRecord_.AudioAndVideoRecords.CreatedAt = DateTime.Now;
                        DocumentsInfoRecord_.AudioAndVideoRecords.CreatedBy = UserId;
                        DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordIsDeleted = false;
                        context.AudioAndVideoRecords.Add(DocumentsInfoRecord_.AudioAndVideoRecords);
                        context.SaveChanges();
                        OutputId.Value = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordID;
                    }
                    else
                    {
                        IsExist_AudioAndVideoRecords.ModifiedAt = DateTime.Now;
                        IsExist_AudioAndVideoRecords.ModifiedBy = UserId;
                        IsExist_AudioAndVideoRecords.AudioAndVideoRecordCode = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordCode;
                        IsExist_AudioAndVideoRecords.AudioAndVideoRecordLessonDate = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordLessonDate;
                        IsExist_AudioAndVideoRecords.AudioAndVideoRecordLessonNo = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordLessonNo;
                        IsExist_AudioAndVideoRecords.AudioAndVideoRecordRelevance = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordRelevance;
                        IsExist_AudioAndVideoRecords.AudioAndVideoRecordMonth = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordMonth;
                        IsExist_AudioAndVideoRecords.AudioAndVideoRecordYear = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordYear;
                        IsExist_AudioAndVideoRecords.AudioAndVideoRecordTopic = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordTopic;
                        IsExist_AudioAndVideoRecords.AudioAndVideoRecordLocation = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordLocation;
                        IsExist_AudioAndVideoRecords.AudioAndVideoRecordType = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordType;
                        IsExist_AudioAndVideoRecords.AudioAndVideoRecordWhereSafe = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordWhereSafe;
                        IsExist_AudioAndVideoRecords.AudioAndVideoRecordObservation = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordObservation;
                        context.SaveChanges();
                        OutputId.Value = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordID;
                    }
                    var IsExist_AudioAndVideoRecordItemDeatils = context.AudioAndVideoRecordItemDeatils.Where(x => x.AudioAndVideoRecordID == (int)OutputId.Value && x.IsDeleted == false).ToList();
                    if (IsExist_AudioAndVideoRecordItemDeatils.Count == 0)
                    {
                        for (int i = 0; i < DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils.Count; i++)
                        {
                            Entity.AudioAndVideoRecordItemDeatil dbx = new Entity.AudioAndVideoRecordItemDeatil();
                            dbx.AudioAndVideoRecordID = (int)OutputId.Value;
                            dbx.CreatedAt = DateTime.Now;
                            dbx.CreatedBy = UserId;
                            dbx.IsDeleted = false;
                            dbx.AudioAndVideoRecordItemName = DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].AudioAndVideoRecordItemName;
                            dbx.AudioAndVideoRecordItemDetail = DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].AudioAndVideoRecordItemDetail;
                            //dbx.AudioAndVideoRecordWherSafeURL = DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].WhereToSafeURL;
                            if (DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].WhereToSafeURL != null && DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].WhereToSafeURL.ContentLength > 0)
                            {
                                // Handle file upload
                                var fileName = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordCode + "-" + Path.GetFileName(DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].WhereToSafeURL.FileName);
                                path = Filepath + fileName;
                                DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].WhereToSafeURL.SaveAs(path);
                            }

                            dbx.AudioAndVideoRecordWherSafeURL = path;
                            context.AudioAndVideoRecordItemDeatils.Add(dbx);
                            context.SaveChanges();
                        }
                    }
                    else
                    {
                        for (int i = 0; i < DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils.Count; i++)
                        {
                            if (DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].AudioAndVideoRecordItemDetailID != 0)
                            {
                                int IsExist_id = DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].AudioAndVideoRecordItemDetailID;
                                var IsExist_ = context.AudioAndVideoRecordItemDeatils.Where(x => x.AudioAndVideoRecordItemDetailID == IsExist_id && x.IsDeleted == false).FirstOrDefault();
                                if (IsExist_ != null)
                                {
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.IsDeleted = false;
                                    IsExist_.AudioAndVideoRecordItemName = DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].AudioAndVideoRecordItemName;
                                    IsExist_.AudioAndVideoRecordItemDetail = DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].AudioAndVideoRecordItemDetail;
                                    if (DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].WhereToSafeURL != null && DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].WhereToSafeURL.ContentLength > 0)
                                    {
                                        // Handle file upload
                                        var fileName = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordCode + "-" + Path.GetFileName(DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].WhereToSafeURL.FileName);
                                        path = Filepath + fileName;
                                        DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].WhereToSafeURL.SaveAs(path);
                                    }

                                    IsExist_.AudioAndVideoRecordWherSafeURL = path;
                                    //IsExist_.AudioAndVideoRecordWherSafeURL = DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].AudioAndVideoRecordWherSafeURL;

                                    context.SaveChanges();
                                }
                                else
                                {

                                    //DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].GuestInfoID = (int)OutputId.Value;
                                    //DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].CreatedAt = DateTime.Now;
                                    //DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].CreatedBy = UserId;
                                    //DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].IsDeleted = false;
                                    //context.AudioAndVideoRecordItemDeatils.Add(DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i]);
                                    //context.SaveChanges();
                                }
                            }
                            else
                            {
                                {
                                    Entity.AudioAndVideoRecordItemDeatil dbx = new Entity.AudioAndVideoRecordItemDeatil();
                                    dbx.AudioAndVideoRecordID = (int)OutputId.Value;
                                    dbx.CreatedAt = DateTime.Now;
                                    dbx.CreatedBy = UserId;
                                    dbx.IsDeleted = false;
                                    dbx.AudioAndVideoRecordItemName = DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].AudioAndVideoRecordItemName;
                                    dbx.AudioAndVideoRecordItemDetail = DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].AudioAndVideoRecordItemDetail;
                                    //dbx.AudioAndVideoRecordWherSafeURL = DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].WhereToSafeURL;
                                    if (DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].WhereToSafeURL != null && DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].WhereToSafeURL.ContentLength > 0)
                                    {
                                        // Handle file upload
                                        var fileName = DocumentsInfoRecord_.AudioAndVideoRecords.AudioAndVideoRecordCode + "-" + Path.GetFileName(DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].WhereToSafeURL.FileName);
                                        path = Filepath + fileName;
                                        DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].WhereToSafeURL.SaveAs(path);
                                    }

                                    dbx.AudioAndVideoRecordWherSafeURL = path;
                                    context.AudioAndVideoRecordItemDeatils.Add(dbx);
                                    context.SaveChanges();
                                    //DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].AudioAndVideoRecordID = (int)OutputId.Value;
                                    //DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].CreatedAt = DateTime.Now;
                                    //DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].CreatedBy = UserId;
                                    //DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i].IsDeleted = false;
                                    //context.AudioAndVideoRecordItemDeatils.Add(DocumentsInfoRecord_.AudioAndVideoRecordItemDeatils[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                    }
                }
                return (int)OutputId.Value;
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return Convert.ToInt32(string.Empty);
            }
        }

        public new string GetAudioAndVideoRecordCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.SMS_GetAudioAndVideoRecordCount().FirstOrDefault();
                    var Code = "ADVD-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetALLAudioAndVideoRecord_Result> GetALLAudioAndVideoRecord()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetALLAudioAndVideoRecord_Result>();
                    List = context.SMS_GetALLAudioAndVideoRecord().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.AudioAndVideoRecord GetAudioAndVideoRecordbyID(int? ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new Entity.AudioAndVideoRecord();
                    List = context.AudioAndVideoRecords.Where(x => x.AudioAndVideoRecordID == ID).FirstOrDefault();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteAudioAndVideoRecord(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.AudioAndVideoRecords.Where(x => x.AudioAndVideoRecordID == Id).FirstOrDefault();
                    objitem.AudioAndVideoRecordIsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord GetAudioAndVideoDetailsbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var AudioAndVideoRecords = (from a in context.AudioAndVideoRecords
                                                 where a.AudioAndVideoRecordID == id && a.AudioAndVideoRecordIsDeleted == false
                                                 select a).FirstOrDefault();



                    var AudioAndVideoRecordItemDeatils = (from a in context.AudioAndVideoRecordItemDeatils
                                                           where a.AudioAndVideoRecordID == id && a.IsDeleted == false
                                                           select a).ToList();
                    if (AudioAndVideoRecordItemDeatils.Count == 0) { AudioAndVideoRecordItemDeatils = null; }



                    var model = new BusinessObject.Module.DocumentsInfo.DocumentsInfoRecord
                    {
                        AudioAndVideoRecords = AudioAndVideoRecords,
                        AudioAndVideoRecordItemDeatils = AudioAndVideoRecordItemDeatils.AsEnumerable().Select(x => new ViewModelAudioAndVideoRecordItemDeatil
                        {
                            AudioAndVideoRecordID = x.AudioAndVideoRecordID,
                            AudioAndVideoRecordItemDetailID = x.AudioAndVideoRecordItemDetailID,
                            AudioAndVideoRecordItemName = x.AudioAndVideoRecordItemName,
                            AudioAndVideoRecordItemDetail = x.AudioAndVideoRecordItemDetail,
                            AudioAndVideoRecordWherSafeURL = x.AudioAndVideoRecordWherSafeURL
                        }).ToList(),
                    };
                    return model;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllAudioAndVideoRecordItemDeatil_Result> GetAllAudioAndVideoRecordItemDeatilByMasterId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var AudioAndVideo = context.SMS_GetAllAudioAndVideoRecordItemDeatil().Where(x => x.AudioAndVideoRecordID == id).ToList();
                    return AudioAndVideo;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }


        #endregion Office Document Record
    }
}

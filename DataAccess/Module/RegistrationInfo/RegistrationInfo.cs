using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace DataAccess.Module.RegistrationInfo
{
    public class RegistrationInfo : DataAccess.Base
    {
        private int ReturnType;

        protected int UpdateRegistrationInfoDetail(BusinessObject.Module.RegistrationInfo.RegistrationInfo RegistrationInfo_, int UserId, out int Id)
        {
            try
            {
              
                    if (!string.IsNullOrEmpty(RegistrationInfo_.PictureSrc))
                    {
                        string[] imageUrl;
                        imageUrl = RegistrationInfo_.PictureSrc.Split(',');
                        string[] imageUrlSplit = imageUrl[0].Split(':', '/', ';');
                        byte[] data = Convert.FromBase64String(imageUrl[1]);
                        var path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "ProfilePicture/";
                        var fileName = DateTime.Now.ToString("ddMMyyyHmmss") + '.' + imageUrlSplit[2];
                        if (!System.IO.Directory.Exists(path))
                        {
                            System.IO.Directory.CreateDirectory(path);
                        }
                        System.IO.File.WriteAllBytes(path + fileName, data);
                         RegistrationInfo_.RegistrationInfos.StdProfilePictureURL = "/Files/ProfilePicture/" + fileName;
                    }

                    using (var context = new Entity.InventoryManagementEntities())
                {               
                    var IsExist_RegistrationInfo = context.RegistrationInfoes.Where(x => x.RegistrationID == RegistrationInfo_.RegistrationInfos.RegistrationID).FirstOrDefault();                   
                    if (IsExist_RegistrationInfo == null)
                        {

                        // for Add
                        
                        RegistrationInfo_.RegistrationInfos.CreatedAt = DateTime.Now;
                            RegistrationInfo_.RegistrationInfos.CreatedBy = UserId;
                            RegistrationInfo_.RegistrationInfos.IsDeleted = false;
                            RegistrationInfo_.RegistrationInfos.IsActive = true;
                            context.RegistrationInfoes.Add(RegistrationInfo_.RegistrationInfos);
                            context.SaveChanges();
                            Id = RegistrationInfo_.RegistrationInfos.RegistrationID;
                            ReturnType = 1;
                            return ReturnType;
                        }
                        else
                        {
                        //for Update

                        IsExist_RegistrationInfo.ModifiedAt = DateTime.Now;
                        IsExist_RegistrationInfo.ModifiedBy = UserId;
                        IsExist_RegistrationInfo.StudentStatus = RegistrationInfo_.RegistrationInfos.StudentStatus;
                        IsExist_RegistrationInfo.Gender = RegistrationInfo_.RegistrationInfos.Gender;

                        IsExist_RegistrationInfo.RegistrationDate = RegistrationInfo_.RegistrationInfos.RegistrationDate;
                        IsExist_RegistrationInfo.StdCode = RegistrationInfo_.RegistrationInfos.StdCode;
                       

                        IsExist_RegistrationInfo.Name = RegistrationInfo_.RegistrationInfos.Name;
                        IsExist_RegistrationInfo.NIC = RegistrationInfo_.RegistrationInfos.NIC;

                        IsExist_RegistrationInfo.FatherName = RegistrationInfo_.RegistrationInfos.FatherName;
                        IsExist_RegistrationInfo.FatherNIC = RegistrationInfo_.RegistrationInfos.FatherNIC;

                        IsExist_RegistrationInfo.Mobile = RegistrationInfo_.RegistrationInfos.Mobile;
                        IsExist_RegistrationInfo.GuardianPhone = RegistrationInfo_.RegistrationInfos.GuardianPhone;
                        IsExist_RegistrationInfo.Dob = RegistrationInfo_.RegistrationInfos.Dob;

                        IsExist_RegistrationInfo.DOBInWords = RegistrationInfo_.RegistrationInfos.DOBInWords;
                        IsExist_RegistrationInfo.Email = RegistrationInfo_.RegistrationInfos.Email;
                        IsExist_RegistrationInfo.CurrentAddress = RegistrationInfo_.RegistrationInfos.CurrentAddress;
                        IsExist_RegistrationInfo.PermanentAddress = RegistrationInfo_.RegistrationInfos.PermanentAddress;

                        IsExist_RegistrationInfo.InstitutionAffiliateNumber = RegistrationInfo_.RegistrationInfos.InstitutionAffiliateNumber;
                        IsExist_RegistrationInfo.ExamStatus = RegistrationInfo_.RegistrationInfos.ExamStatus;
                        IsExist_RegistrationInfo.FeeAccountNumber = RegistrationInfo_.RegistrationInfos.FeeAccountNumber;
                        IsExist_RegistrationInfo.FeeAccountTitle = RegistrationInfo_.RegistrationInfos.FeeAccountTitle;
                        IsExist_RegistrationInfo.BankName = RegistrationInfo_.RegistrationInfos.BankName;

                        IsExist_RegistrationInfo.FeeAmount = RegistrationInfo_.RegistrationInfos.FeeAmount;
                        IsExist_RegistrationInfo.FeeType = RegistrationInfo_.RegistrationInfos.FeeType;
                        IsExist_RegistrationInfo.EasyPaisaTransactionID = RegistrationInfo_.RegistrationInfos.EasyPaisaTransactionID;
                        IsExist_RegistrationInfo.EasyPaisaTransactionDate = RegistrationInfo_.RegistrationInfos.EasyPaisaTransactionDate;
                        IsExist_RegistrationInfo.OfficeUseExamStatus = RegistrationInfo_.RegistrationInfos.OfficeUseExamStatus;

                        IsExist_RegistrationInfo.Bform = RegistrationInfo_.RegistrationInfos.Bform;                                                                 
                        IsExist_RegistrationInfo.StdProfilePictureURL = RegistrationInfo_.RegistrationInfos.StdProfilePictureURL != null ? RegistrationInfo_.RegistrationInfos.StdProfilePictureURL : IsExist_RegistrationInfo.StdProfilePictureURL;
                                                                  
                        context.SaveChanges();
                        Id = RegistrationInfo_.RegistrationInfos.RegistrationID;
                            ReturnType = 2;
                            return ReturnType;
                            // For Student Update
                        }
                    }
                
         
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetRegistrationInfoCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetRegistrationInfoCount().FirstOrDefault();
                    var StuId = "REG-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public new string GetRegistrationNumberCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Year = DateTime.Now.ToString("yy");
                    var List = context.SMS_GetRegistrationInfoCount().FirstOrDefault();
                    var StuId = Year + "-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetAllRegistrationInfo_Result> GetAllRegistrationInfo()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {                   
                    var List = new List<Entity.SMS_GetAllRegistrationInfo_Result>();                   
                    List = context.SMS_GetAllRegistrationInfo().ToList();
                    
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.RegistrationInfo.RegistrationInfo GetRegistrationbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //Get Student detail as per student ID
                    var RegistrationInfo = (from a in context.RegistrationInfoes
                                    where a.RegistrationID == id
                                    select a).FirstOrDefault();

                    var model = new BusinessObject.Module.RegistrationInfo.RegistrationInfo
                    {
                        RegistrationInfos = RegistrationInfo,                      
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

        protected bool DeleteRegistrationInfo(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.RegistrationInfoes.Where(x => x.RegistrationID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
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
     
        public new string ImportDataSet(DataSet ds, int UserId, string Culture)
        {
            try
            {
                int count = 0;
                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Culture == "en-US" || Culture == "ur-PK")
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            var RegCode = ds.Tables[0].Rows[i][0].ToString();
                            string checkNull = Regex.Replace(RegCode, @"\s+", "");
                            if (checkNull != "" && checkNull != null)
                            {
                                var RegCodeCheck = context.RegistrationInfoes.Where(x => x.SerialNo == RegCode).ToList();

                                if (RegCodeCheck.Count == 0)
                                {
                                    Entity.RegistrationInfo RegistrationInfo = new Entity.RegistrationInfo();
                                    //StudentInfo.StdID = 0;
                                    RegistrationInfo.SerialNo = ds.Tables[0].Rows[i][0].ToString();
                                    RegistrationInfo.RegistrationCode = ds.Tables[0].Rows[i][1].ToString();
                                    RegistrationInfo.RegistrationDate = string.IsNullOrEmpty(ds.Tables[0].Rows[i][2].ToString()) ? (DateTime?)null : Convert.ToDateTime(ds.Tables[0].Rows[i][2].ToString());
                                    RegistrationInfo.Gender = ds.Tables[0].Rows[i][3].ToString();

                                    RegistrationInfo.StudentStatus = ds.Tables[0].Rows[i][4].ToString();
                                    RegistrationInfo.StdCode = ds.Tables[0].Rows[i][5].ToString();
                                    RegistrationInfo.Name = ds.Tables[0].Rows[i][6].ToString();
                                    RegistrationInfo.NIC = ds.Tables[0].Rows[i][7].ToString();
                                    
                                    RegistrationInfo.FatherName = ds.Tables[0].Rows[i][8].ToString();
                                    RegistrationInfo.FatherNIC = ds.Tables[0].Rows[i][9].ToString();
                                    RegistrationInfo.Mobile = ds.Tables[0].Rows[i][10].ToString();
                                    RegistrationInfo.GuardianPhone = ds.Tables[0].Rows[i][11].ToString();
                                    RegistrationInfo.Dob = string.IsNullOrEmpty(ds.Tables[0].Rows[i][12].ToString()) ? (DateTime?)null : Convert.ToDateTime(ds.Tables[0].Rows[i][12].ToString());
                                    RegistrationInfo.CurrentAddress = ds.Tables[0].Rows[i][13].ToString();
                                    RegistrationInfo.PermanentAddress = ds.Tables[0].Rows[i][14].ToString();
                                    RegistrationInfo.Email = ds.Tables[0].Rows[i][15].ToString();


                                    RegistrationInfo.InstitutionAffiliateNumber = ds.Tables[0].Rows[i][16].ToString();
                                    RegistrationInfo.ExamStatus = ds.Tables[0].Rows[i][17].ToString();
                                    RegistrationInfo.FeeAccountNumber = ds.Tables[0].Rows[i][18].ToString();
                                    RegistrationInfo.FeeAccountTitle = ds.Tables[0].Rows[i][19].ToString();
                                    RegistrationInfo.BankName = ds.Tables[0].Rows[i][20].ToString();
                                    RegistrationInfo.FeeAmount = string.IsNullOrEmpty(ds.Tables[0].Rows[i][21].ToString()) ? (decimal?)0.00 : decimal.Parse(ds.Tables[0].Rows[i][21].ToString());
                                    RegistrationInfo.FeeType = ds.Tables[0].Rows[i][22].ToString();
                                    RegistrationInfo.OfficeUseRegistrationCode = ds.Tables[0].Rows[i][23].ToString();
                                    RegistrationInfo.OfficeUseExamStatus = ds.Tables[0].Rows[i][24].ToString();
                                    
                                    
                                    RegistrationInfo.CreatedAt = DateTime.Now;
                                    RegistrationInfo.CreatedBy = UserId;
                                    RegistrationInfo.IsDeleted = false;
                                    RegistrationInfo.IsActive = true;

                                    context.RegistrationInfoes.Add(RegistrationInfo);
                                    context.SaveChanges();
                                    count += 1;
                                }
                            }
                        }
                    }
                    else
                    {
                    }
                    return count.ToString();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        protected List<Entity.SMS_GetAllRegistrationInfo_Result> GetAllStudentInfoByExport(string InstitutionNameCode)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllRegistrationInfo_Result>();
                    if(InstitutionNameCode == "")
                    {
                        List = context.SMS_GetAllRegistrationInfo().Where(x => x.IsDeleted == false).OrderBy(x => x.RegistrationID).ToList();
                    }
                    else
                    {
                        List = context.SMS_GetAllRegistrationInfo().Where(x => x.IsDeleted == false && x.InstitutionAffiliateNumber == InstitutionNameCode).OrderBy(x => x.RegistrationID).ToList();
                    }
                    
                    return List;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<Entity.SMS_ReportStudentInfo_Result> GetReportStudentInfo(string type, string SearchClause)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_ReportStudentInfo_Result>();
                    List = context.SMS_ReportStudentInfo(type, SearchClause).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected List<Entity.Province> GetAllProvince()
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Provinces.Where(x => x.IsDeleted == false && x.IsActive == true).ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected List<Entity.City> GetAllCity()
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Cities.Where(x => x.IsDeleted == false && x.IsActive == true).ToList();
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool GetFetchByRegInfoNic(string Nic)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var NICExist =   context.RegistrationInfoes.Where(x => x.NIC == Nic).Select(x => x.Name).FirstOrDefault();
                    if(NICExist !=null)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #region Student Leaves

        public new string GetStudentLeavesCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetStudentLeavesCount().FirstOrDefault();
                    var StuId = "STDLeave-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        //protected int UpdateStudentLeavesInfo(BusinessObject.Module.StudentInfo.StudentLeavesInfo StudentInfo_, int UserId)
        //{
        //    try
        //    {

        //        using (var context = new Entity.InventoryManagementEntities())
        //        {
        //            Int32 StdID = context.Students.Where(x => x.StdCode == StudentInfo_.StudentCode).Select(x => x.StdID).FirstOrDefault();

        //            if (StudentInfo_.StudentLeavesID == 0)
        //            {
        //                var StudentLeaves = new Entity.StudentLeaf
        //                {
        //                    StudentLeavesCode = StudentInfo_.StudentLeavesCode,
        //                    StudentID = StdID,
        //                    StudentCode = StudentInfo_.StudentCode,
        //                    DepartureDate = StudentInfo_.DepartureDate,
        //                    ReturnDate = StudentInfo_.ReturnDate,
        //                    PermissionName = StudentInfo_.PermissionName,
        //                    ComeBackDate = StudentInfo_.ComeBackDate,
        //                    Remarks = StudentInfo_.Remarks,
        //                    Gender = StudentInfo_.Gender,
        //                    IsDeleted = false,
        //                    CreatedAt = DateTime.Now,
        //                    CreatedBy = UserId,
        //                };
        //                context.StudentLeaves.Add(StudentLeaves);
        //                context.SaveChanges();
        //                return 1; // For Add 

        //            }
        //            else
        //            {
        //                var obj = context.StudentLeaves.Where(x => x.StudentLeavesID == StudentInfo_.StudentLeavesID).FirstOrDefault();
        //                obj.StudentCode = StudentInfo_.StudentCode;
        //                obj.StudentID = StdID;
        //                obj.DepartureDate = StudentInfo_.DepartureDate;
        //                obj.ReturnDate = StudentInfo_.ReturnDate;
        //                obj.PermissionName = StudentInfo_.PermissionName;
        //                obj.ComeBackDate = StudentInfo_.ComeBackDate;
        //                obj.Remarks = StudentInfo_.Remarks;
        //                obj.ModifiedAt = DateTime.Now;
        //                obj.ModifiedBy = UserId;
        //                context.SaveChanges();

        //                return 2; // For  Update
        //            }

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }

        //}

        public new List<Entity.SMS_GetAllStudentLeaves_Result> GetAllStudentLeaves(string GenderType)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GenderTypes = string.Empty;
                    var GenderTypesU = string.Empty;

                    var List = new List<Entity.SMS_GetAllStudentLeaves_Result>();

                    if (GenderType == "1")
                    {
                        GenderTypes = "Male";
                        GenderTypesU = "مرد";
                        List = context.SMS_GetAllStudentLeaves().Where(x => x.Gender == GenderTypes || x.Gender == GenderTypesU).ToList();
                    }
                    else if (GenderType == "2")
                    {
                        GenderTypes = "Female";
                        GenderTypesU = "عورت";
                        List = context.SMS_GetAllStudentLeaves().Where(x => x.Gender == GenderTypes || x.Gender == GenderTypesU).ToList();
                    }
                    else
                    {
                        List = context.SMS_GetAllStudentLeaves().ToList();
                    }
                    return List;
                }

            }

            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.StudentLeaf GetStudentLeavesbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.StudentLeaves.Where(x => x.StudentLeavesID == id).FirstOrDefault();
                    return List;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteStudentLeaves(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objStdLeaves = context.StudentLeaves.Where(x => x.StudentLeavesID == Id).FirstOrDefault();
                    objStdLeaves.IsDeleted = true;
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

        public new List<Entity.SMS_StudentLeavesInfoPrint_Result> GetAllSSMS_StudentLeavesInfoPrint(long STDLeavesID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_StudentLeavesInfoPrint(STDLeavesID).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }


        #endregion

        #region TrusteeShip Info

        protected int UpdateTrusteeshipInfoDetail(BusinessObject.Module.RegistrationInfo.TrusteeShipInfo TrusteeShipInfo_, int UserId, out int Id)
        {
            try
            {

            
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExist_TrusteeShipInfo = context.TrusteeShipInfoes.Where(x => x.TrusteeShipInfoID == TrusteeShipInfo_.TrusteeShipInfos.TrusteeShipInfoID).FirstOrDefault();
                    if (IsExist_TrusteeShipInfo == null)
                    {
                        // for Add

                        TrusteeShipInfo_.TrusteeShipInfos.CreatedAt = DateTime.Now;
                        TrusteeShipInfo_.TrusteeShipInfos.CreatedBy = UserId;
                        TrusteeShipInfo_.TrusteeShipInfos.IsDeleted = false;
                        context.TrusteeShipInfoes.Add(TrusteeShipInfo_.TrusteeShipInfos);
                        context.SaveChanges();
                        Id = TrusteeShipInfo_.TrusteeShipInfos.TrusteeShipInfoID; 
                        ReturnType = 1;
                        return ReturnType;
                    }
                    else
                    {
                        //for Update

                        IsExist_TrusteeShipInfo.ModifiedAt = DateTime.Now;
                        IsExist_TrusteeShipInfo.ModifiedBy = UserId;
                        IsExist_TrusteeShipInfo.STDJamiaCode = TrusteeShipInfo_.TrusteeShipInfos.STDJamiaCode;
                        IsExist_TrusteeShipInfo.TrusteeShipInfoDate = TrusteeShipInfo_.TrusteeShipInfos.TrusteeShipInfoDate;
                        IsExist_TrusteeShipInfo.TokenNumber = TrusteeShipInfo_.TrusteeShipInfos.TokenNumber;
                        IsExist_TrusteeShipInfo.RackNumber = TrusteeShipInfo_.TrusteeShipInfos.RackNumber;
                        IsExist_TrusteeShipInfo.BoxNumber = TrusteeShipInfo_.TrusteeShipInfos.BoxNumber;
                        IsExist_TrusteeShipInfo.ItemDetail = TrusteeShipInfo_.TrusteeShipInfos.ItemDetail;
                        IsExist_TrusteeShipInfo.ReturnDate = TrusteeShipInfo_.TrusteeShipInfos.ReturnDate;

                        context.SaveChanges();
                        Id = TrusteeShipInfo_.TrusteeShipInfos.TrusteeShipInfoID;
                        ReturnType = 2;
                        return ReturnType;
                        // For Student Update
                    }
                }


            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.Module.RegistrationInfo.TrusteeShipInfo GetTrusteeShipbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //Get Student detail as per student ID
                    var TrusteeShipInfo = (from a in context.TrusteeShipInfoes
                                            where a.TrusteeShipInfoID == id
                                            select a).FirstOrDefault();

                    var model = new BusinessObject.Module.RegistrationInfo.TrusteeShipInfo
                    {
                        TrusteeShipInfos = TrusteeShipInfo,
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

        public new string GetTrusteeshipInfoCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetTrusteeShipInfoCount().FirstOrDefault();
                    var StuId = "TRU-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetAllTrusteeShipInfo_Result> GetAllTrusteeShipInfo()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllTrusteeShipInfo_Result>();
                    List = context.SMS_GetAllTrusteeShipInfo().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteTrusteeShipInfo(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.TrusteeShipInfoes.Where(x => x.TrusteeShipInfoID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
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
        #endregion

        #region Amount To Word

        public String changeToWords(String numb, bool isCurrency, String Culture)
        {
            String val = "", wholeNo = numb, points = "", andStr = "", pointStr = "";
            String endStr = (isCurrency) ? ("Only") : ("");
            try
            {
                int decimalPlace = numb.IndexOf(".");
                if (decimalPlace > 0)
                {
                    wholeNo = numb.Substring(0, decimalPlace);
                    points = numb.Substring(decimalPlace + 1);
                    if (Convert.ToInt32(points) > 0)
                    {
                        andStr = (isCurrency) ? ("and") : (".");// just to separate whole numbers from points/cents
                        endStr = (isCurrency) ? ("Cents " + endStr) : ("");
                        pointStr = translateCents(points, Culture);
                    }
                }
                if (Culture == "en-US")
                    val = String.Format("{0} {1}{2} {3}", translateWholeNumberInEng(wholeNo).Trim(), andStr, pointStr, endStr);
                else
                {
                    val = String.Format("{0} {1}{2} {3}", translateWholeNumberInUrdu(wholeNo).Trim(), andStr, pointStr, endStr);
                }
            }
            catch {; }
            return val;
        }

        private String translateWholeNumberInEng(String number)
        {
            string word = "";
            try
            {
                bool beginsZero = false;//tests for 0XX
                bool isDone = false;//test if already translated
                double dblAmt = (Convert.ToDouble(number));
                if (dblAmt > 0)
                {//test for zero or digit zero in a nuemric
                    beginsZero = number.StartsWith("0");
                    int numDigits = number.Length;
                    int pos = 0;//store digit grouping
                    String place = "";//digit grouping name:hundres,thousand,etc...
                    switch (numDigits)
                    {
                        case 1://ones' range
                            word = onesInEng(number);
                            isDone = true;
                            break;

                        case 2://tens' range
                            word = tensInEng(number);
                            isDone = true;
                            break;

                        case 3://hundreds' range
                            if (beginsZero == false)
                            {
                                pos = (numDigits % 3) + 1;
                                place = " Hundred ";
                            }
                            else
                            {
                                pos = (numDigits % 3) + 1;
                                place = "";
                            }
                            break;

                        case 4://thousands' range
                        case 5:
                        case 6:
                            pos = (numDigits % 4) + 1;
                            place = " Thousand ";
                            break;

                        case 7://millions' range
                        case 8:
                        case 9:
                            pos = (numDigits % 7) + 1;
                            place = " Million ";
                            break;

                        case 10://Billions's range
                            pos = (numDigits % 10) + 1;
                            place = " Billion ";
                            break;
                        //add extra case options for anything above Billion...
                        default:
                            isDone = true;
                            break;
                    }
                    if (!isDone)
                    {//if transalation is not done, continue...(Recursion comes in now!!)
                        word = translateWholeNumberInEng(number.Substring(0, pos)) + place + translateWholeNumberInEng(number.Substring(pos));
                        //check for trailing zeros
                        if (beginsZero) word = " and " + word.Trim();
                    }
                    //ignore digit grouping names
                    if (word.Trim().Equals(place.Trim())) word = "";
                }
            }
            catch {; }
            return word.Trim();
        }

        private String translateWholeNumberInUrdu(String number)
        {
            string word = "";
            try
            {
                bool beginsZero = false;//tests for 0XX
                bool isDone = false;//test if already translated
                double dblAmt = (Convert.ToDouble(number));
                if (dblAmt > 0)
                {//test for zero or digit zero in a nuemric
                    beginsZero = number.StartsWith("0");
                    int numDigits = number.Length;
                    int pos = 0;//store digit grouping
                    String place = "";//digit grouping name:hundres,thousand,etc...
                    switch (numDigits)
                    {
                        case 1://ones' range
                            word = onesInUrdu(number);
                            isDone = true;
                            break;

                        case 2://tens' range
                            word = tensInUrdu(number);
                            isDone = true;
                            break;

                        case 3://hundreds' range
                            if (beginsZero == false)
                            {
                                pos = (numDigits % 3) + 1;
                                place = " سو ";
                            }
                            else
                            {
                                pos = (numDigits % 3) + 1;
                                place = "";
                            }
                            break;

                        case 4://thousands' range
                        case 5:
                        case 6:
                            pos = (numDigits % 4) + 1;
                            place = " ہزار ";
                            break;

                        case 7://millions' range
                        case 8:
                        case 9:
                            pos = (numDigits % 7) + 1;
                            place = " دس لاکھ ";
                            break;

                        case 10://Billions's range
                            pos = (numDigits % 10) + 1;
                            place = " ارب ";
                            break;
                        //add extra case options for anything above Billion...
                        default:
                            isDone = true;
                            break;
                    }
                    if (!isDone)
                    {//if transalation is not done, continue...(Recursion comes in now!!)
                        word = translateWholeNumberInUrdu(number.Substring(0, pos)) + place + translateWholeNumberInUrdu(number.Substring(pos));
                        //check for trailing zeros
                        if (beginsZero) word = " اور " + word.Trim();
                    }
                    //ignore digit grouping names
                    if (word.Trim().Equals(place.Trim())) word = "";
                }
            }
            catch {; }
            return word.Trim();
        }

        private String tensInEng(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = null;
            switch (digt)
            {
                case 10:
                    name = "Ten";
                    break;

                case 11:
                    name = "Eleven";
                    break;

                case 12:
                    name = "Twelve";
                    break;

                case 13:
                    name = "Thirteen";
                    break;

                case 14:
                    name = "Fourteen";
                    break;

                case 15:
                    name = "Fifteen";
                    break;

                case 16:
                    name = "Sixteen";
                    break;

                case 17:
                    name = "Seventeen";
                    break;

                case 18:
                    name = "Eighteen";
                    break;

                case 19:
                    name = "Nineteen";
                    break;

                case 20:
                    name = "Twenty";
                    break;

                case 30:
                    name = "Thirty";
                    break;

                case 40:
                    name = "Fourty";
                    break;

                case 50:
                    name = "Fifty";
                    break;

                case 60:
                    name = "Sixty";
                    break;

                case 70:
                    name = "Seventy";
                    break;

                case 80:
                    name = "Eighty";
                    break;

                case 90:
                    name = "Ninety";
                    break;

                default:
                    if (digt > 0)
                    {
                        name = tensInEng(digit.Substring(0, 1) + "0") + " " + onesInEng(digit.Substring(1));
                    }
                    break;
            }
            //
            return name;
        }

        private String tensInUrdu(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = null;
            switch (digt)
            {
                case 10:
                    name = "دس";
                    break;

                case 11:
                    name = "گیارہ";
                    break;

                case 12:
                    name = "بارہ";
                    break;

                case 13:
                    name = "تیرہ";
                    break;

                case 14:
                    name = "چودہ";
                    break;

                case 15:
                    name = "پندرہ";
                    break;

                case 16:
                    name = "سولہ";
                    break;

                case 17:
                    name = "سترہ";
                    break;

                case 18:
                    name = "اٹھارہ";
                    break;

                case 19:
                    name = "انیس";
                    break;

                case 20:
                    name = "بیس";
                    break;

                case 21:
                    name = "اکیس";
                    break;

                case 22:
                    name = "بائیس";
                    break;

                case 23:
                    name = "تائیس";
                    break;

                case 24:
                    name = "چوبیس";
                    break;

                case 25:
                    name = "پچیس";
                    break;

                case 26:
                    name = "چھببیس";
                    break;

                case 27:
                    name = "ستائیس";
                    break;

                case 28:
                    name = "اٹھائیس";
                    break;

                case 29:
                    name = "انتیس";
                    break;

                case 30:
                    name = "تیس";
                    break;

                case 31:
                    name = "اکتیس";
                    break;

                case 32:
                    name = "بتیس";
                    break;

                case 33:
                    name = "تینتیس";
                    break;

                case 34:
                    name = "چونتیس";
                    break;

                case 35:
                    name = "پینتیس";
                    break;

                case 36:
                    name = "چھتیس";
                    break;

                case 37:
                    name = "سینتیس";
                    break;

                case 38:
                    name = "اٹھتیس";
                    break;

                case 39:
                    name = "انتالیس";
                    break;

                case 40:
                    name = "چالیس";
                    break;

                case 41:
                    name = "اکتالیس";
                    break;

                case 42:
                    name = "بیالیس";
                    break;

                case 43:
                    name = "تینتالیس";
                    break;

                case 44:
                    name = "چوالیس";
                    break;

                case 45:
                    name = "پینتالس";
                    break;

                case 46:
                    name = "چھیالیس";
                    break;

                case 47:
                    name = "سینتالیس";
                    break;

                case 48:
                    name = "اڑتالیس";
                    break;

                case 49:
                    name = "انچاس";
                    break;

                case 50:
                    name = "پچاس";
                    break;

                case 51:
                    name = "اکیاون";
                    break;

                case 52:
                    name = "باون";
                    break;

                case 53:
                    name = "تریپن";
                    break;

                case 54:
                    name = "چون";
                    break;

                case 55:
                    name = "پچپن";
                    break;

                case 56:
                    name = "چھپن";
                    break;

                case 57:
                    name = "ستاون";
                    break;

                case 58:
                    name = "اٹھاون";
                    break;

                case 59:
                    name = "انسٹھ";
                    break;

                case 60:
                    name = "ساٹھ";
                    break;

                case 61:
                    name = "اکسٹھ";
                    break;

                case 62:
                    name = "باسٹھ";
                    break;

                case 63:
                    name = "تریسٹھ";
                    break;

                case 64:
                    name = "چوسٹھ";
                    break;

                case 65:
                    name = "پینسٹھ";
                    break;

                case 66:
                    name = "چھیاسٹھ";
                    break;

                case 67:
                    name = "سڑساٹھ";
                    break;

                case 68:
                    name = "اڑسٹھ";
                    break;

                case 69:
                    name = "انہتر";
                    break;

                case 70:
                    name = "ستر";
                    break;

                case 71:
                    name = "اکھتر";
                    break;

                case 72:
                    name = "بھتر";
                    break;

                case 73:
                    name = "تہتر";
                    break;

                case 74:
                    name = "چوہتر";
                    break;

                case 75:
                    name = "پچھتر";
                    break;

                case 76:
                    name = "چھہتر";
                    break;

                case 77:
                    name = "ستتر";
                    break;

                case 78:
                    name = "اٹھہتر";
                    break;

                case 79:
                    name = "اناسی";
                    break;

                case 80:
                    name = "اسی";
                    break;

                case 81:
                    name = "اکیاسی";
                    break;

                case 82:
                    name = "بیاسی";
                    break;

                case 83:
                    name = "تراسی";
                    break;

                case 84:
                    name = "چوراسی";
                    break;

                case 85:
                    name = "پچھاسي";
                    break;

                case 86:
                    name = "چھیاسی";
                    break;

                case 87:
                    name = "ستاسی";
                    break;

                case 88:
                    name = "اٹھاسی";
                    break;

                case 89:
                    name = "نواسی";
                    break;

                case 90:
                    name = "نوے";
                    break;

                case 91:
                    name = "اکانوے";
                    break;

                case 92:
                    name = "بانوے";
                    break;

                case 93:
                    name = "ترانوے";
                    break;

                case 94:
                    name = "چورانوے";
                    break;

                case 95:
                    name = "پچانوے";
                    break;

                case 96:
                    name = "چھیانوے";
                    break;

                case 97:
                    name = "ستانوے";
                    break;

                case 98:
                    name = "اٹھانوے";
                    break;

                case 99:
                    name = "ننانوے";
                    break;

                default:
                    if (digt > 0)
                    {
                        name = tensInUrdu(digit.Substring(0, 1) + "0") + " " + onesInUrdu(digit.Substring(1));
                    }
                    break;
            }//
            return name;
        }

        private String onesInEng(String digit)
        {//
            int digt = Convert.ToInt32(digit);
            String name = "";
            switch (digt)
            {
                case 1:
                    name = "One";
                    break;

                case 2:
                    name = "Two";
                    break;

                case 3:
                    name = "Three";
                    break;

                case 4:
                    name = "Four";
                    break;

                case 5:
                    name = "Five";
                    break;

                case 6:
                    name = "Six";
                    break;

                case 7:
                    name = "Seven";
                    break;

                case 8:
                    name = "Eight";
                    break;

                case 9:
                    name = "Nine";
                    break;
            }
            return name;
        }

        private String onesInUrdu(String digit)
        {//
            int digt = Convert.ToInt32(digit);
            String name = "";
            switch (digt)
            {
                case 1:
                    name = "ایک";
                    break;

                case 2:
                    name = "دو";
                    break;

                case 3:
                    name = "تین";
                    break;

                case 4:
                    name = "چار";
                    break;

                case 5:
                    name = "پانچ";
                    break;

                case 6:
                    name = "چھ";
                    break;

                case 7:
                    name = "سات";
                    break;

                case 8:
                    name = "آٹھ";
                    break;

                case 9:
                    name = "نو";
                    break;
            }
            return name;
        }

        private String translateCents(String cents, String Culture)
        {
            String cts = "", digit = "", engOne = "";
            for (int i = 0; i < cents.Length; i++)
            {
                digit = cents[i].ToString();
                if (digit.Equals("0"))
                    if (Culture == "en-US")
                    {
                        engOne = "Zero";
                    }
                    else
                    {
                        engOne = "صفر";
                    }
                else
                {
                    if (Culture == "en-US")
                    {
                        engOne = onesInEng(digit);
                    }
                    else
                    {
                        engOne = onesInUrdu(digit);
                    }
                }
                cts += " " + engOne;
            }
            return cts;
        }

        #endregion Amount To Word
    }
}

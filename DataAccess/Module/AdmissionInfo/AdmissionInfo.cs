using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace DataAccess.Module.AdmissionInfo
{
    public class AdmissionInfo : DataAccess.Base
    {
        private int ReturnType;

        protected int UpdateAdmissionInfoDetail(BusinessObject.Module.AdmissionInfo.AdmissionInfo AdmissionInfo_, int UserId, out int Id)
        {
            try
            {

                if (!string.IsNullOrEmpty(AdmissionInfo_.PictureSrc))
                {
                    string[] imageUrl;
                    imageUrl = AdmissionInfo_.PictureSrc.Split(',');
                    string[] imageUrlSplit = imageUrl[0].Split(':', '/', ';');
                    byte[] data = Convert.FromBase64String(imageUrl[1]);
                    var path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "ProfilePicture/";
                    var fileName = DateTime.Now.ToString("ddMMyyyHmmss") + '.' + imageUrlSplit[2];
                    if (!System.IO.Directory.Exists(path))
                    {
                        System.IO.Directory.CreateDirectory(path);
                    }
                    System.IO.File.WriteAllBytes(path + fileName, data);
                    AdmissionInfo_.AdmissionInfos.StdProfilePictureURL = "/Files/ProfilePicture/" + fileName;
                }

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExist_AdmissionInfo = context.AdmissionInfoes.Where(x => x.AdmissionID == AdmissionInfo_.AdmissionInfos.AdmissionID).FirstOrDefault();
                    if (IsExist_AdmissionInfo == null)
                    {

                        // for Add                        
                        AdmissionInfo_.AdmissionInfos.CreatedAt = DateTime.Now;
                        AdmissionInfo_.AdmissionInfos.CreatedBy = UserId;
                        AdmissionInfo_.AdmissionInfos.IsDeleted = false;
                        AdmissionInfo_.AdmissionInfos.IsActive = true;
                        context.AdmissionInfoes.Add(AdmissionInfo_.AdmissionInfos);
                        context.SaveChanges();
                        Id = AdmissionInfo_.AdmissionInfos.AdmissionID;
                        ReturnType = 1;
                        return ReturnType;
                    }
                    else
                    {
                        //for Update

                        IsExist_AdmissionInfo.ModifiedAt = DateTime.Now;
                        IsExist_AdmissionInfo.ModifiedBy = UserId;

                        IsExist_AdmissionInfo.StudentStatus = AdmissionInfo_.AdmissionInfos.StudentStatus;
                        IsExist_AdmissionInfo.NatureOfExam = AdmissionInfo_.AdmissionInfos.NatureOfExam;
                        IsExist_AdmissionInfo.AdmissionDate = AdmissionInfo_.AdmissionInfos.AdmissionDate;
                        IsExist_AdmissionInfo.InYear = AdmissionInfo_.AdmissionInfos.InYear;


                        IsExist_AdmissionInfo.Name = AdmissionInfo_.AdmissionInfos.Name;
                        IsExist_AdmissionInfo.NIC = AdmissionInfo_.AdmissionInfos.NIC;

                        IsExist_AdmissionInfo.FatherName = AdmissionInfo_.AdmissionInfos.FatherName;
                        IsExist_AdmissionInfo.FatherNIC = AdmissionInfo_.AdmissionInfos.FatherNIC;

                        IsExist_AdmissionInfo.Mobile = AdmissionInfo_.AdmissionInfos.Mobile;
                        IsExist_AdmissionInfo.GuardianPhone = AdmissionInfo_.AdmissionInfos.GuardianPhone;
                        IsExist_AdmissionInfo.Dob = AdmissionInfo_.AdmissionInfos.Dob;

                        IsExist_AdmissionInfo.DOBInWords = AdmissionInfo_.AdmissionInfos.DOBInWords;
                        IsExist_AdmissionInfo.Email = AdmissionInfo_.AdmissionInfos.Email;
                        IsExist_AdmissionInfo.CurrentAddress = AdmissionInfo_.AdmissionInfos.CurrentAddress;
                        IsExist_AdmissionInfo.PermanentAddress = AdmissionInfo_.AdmissionInfos.PermanentAddress;

                        IsExist_AdmissionInfo.InstitutionAffiliateNumber = AdmissionInfo_.AdmissionInfos.InstitutionAffiliateNumber;
                        IsExist_AdmissionInfo.ExamStatus = AdmissionInfo_.AdmissionInfos.ExamStatus;
                        IsExist_AdmissionInfo.FeeAccountNumber = AdmissionInfo_.AdmissionInfos.FeeAccountNumber;
                        IsExist_AdmissionInfo.FeeAccountTitle = AdmissionInfo_.AdmissionInfos.FeeAccountTitle;
                        IsExist_AdmissionInfo.BankName = AdmissionInfo_.AdmissionInfos.BankName;

                        IsExist_AdmissionInfo.ExamLevelSubjects1 = AdmissionInfo_.AdmissionInfos.ExamLevelSubjects1;
                        IsExist_AdmissionInfo.ExamLevelSubjects2 = AdmissionInfo_.AdmissionInfos.ExamLevelSubjects2;
                        IsExist_AdmissionInfo.ExamLevelSubjects3 = AdmissionInfo_.AdmissionInfos.ExamLevelSubjects3;
                        IsExist_AdmissionInfo.ExamLevelSubjects4 = AdmissionInfo_.AdmissionInfos.ExamLevelSubjects4;
                        IsExist_AdmissionInfo.ExamLevelSubjects5 = AdmissionInfo_.AdmissionInfos.ExamLevelSubjects5;
                        IsExist_AdmissionInfo.ExamLevelSubjects6 = AdmissionInfo_.AdmissionInfos.ExamLevelSubjects6;
                        IsExist_AdmissionInfo.ExamLevelSubjects7 = AdmissionInfo_.AdmissionInfos.ExamLevelSubjects7;
                        IsExist_AdmissionInfo.ExamLevelSubjects8 = AdmissionInfo_.AdmissionInfos.ExamLevelSubjects8;
                        IsExist_AdmissionInfo.ExamLevelSubjects9 = AdmissionInfo_.AdmissionInfos.ExamLevelSubjects9;
                        IsExist_AdmissionInfo.ExamLevelSubjects10 = AdmissionInfo_.AdmissionInfos.ExamLevelSubjects10;
                        IsExist_AdmissionInfo.ExamLevelSubjects11 = AdmissionInfo_.AdmissionInfos.ExamLevelSubjects11;
                        IsExist_AdmissionInfo.ExamLevelSubjects12 = AdmissionInfo_.AdmissionInfos.ExamLevelSubjects12;


                        IsExist_AdmissionInfo.FeeAmount = AdmissionInfo_.AdmissionInfos.FeeAmount;
                        IsExist_AdmissionInfo.FeeType = AdmissionInfo_.AdmissionInfos.FeeType;
                        IsExist_AdmissionInfo.EasyPaisaTransactionID = AdmissionInfo_.AdmissionInfos.EasyPaisaTransactionID;
                        IsExist_AdmissionInfo.EasyPaisaTransactionDate = AdmissionInfo_.AdmissionInfos.EasyPaisaTransactionDate;

                        IsExist_AdmissionInfo.OfficeUseExaminationCenter = AdmissionInfo_.AdmissionInfos.OfficeUseExaminationCenter;
                        IsExist_AdmissionInfo.RollNumber = AdmissionInfo_.AdmissionInfos.RollNumber;

                        IsExist_AdmissionInfo.Bform = AdmissionInfo_.AdmissionInfos.Bform;
                        IsExist_AdmissionInfo.StdProfilePictureURL = AdmissionInfo_.AdmissionInfos.StdProfilePictureURL != null ? AdmissionInfo_.AdmissionInfos.StdProfilePictureURL : IsExist_AdmissionInfo.StdProfilePictureURL;

                        context.SaveChanges();
                        Id = AdmissionInfo_.AdmissionInfos.AdmissionID;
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

        public new string GetAdmissionInfoCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetAdmissionInfoCount().FirstOrDefault();
                    var StuId = "ADM-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }


        public List<Entity.SMS_GetAllAdmissionInfo_Result> GetAllAdmissionInfo()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllAdmissionInfo_Result>();
                    List = context.SMS_GetAllAdmissionInfo().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.AdmissionInfo.AdmissionInfo GetAdmissionInfobyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //Get Student detail as per student ID
                    var AdmissionInfo = (from a in context.AdmissionInfoes
                                         where a.AdmissionID == id
                                         select a).FirstOrDefault();

                    var model = new BusinessObject.Module.AdmissionInfo.AdmissionInfo
                    {
                        AdmissionInfos = AdmissionInfo,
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

        protected bool DeleteAdmissionInfo(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.AdmissionInfoes.Where(x => x.AdmissionID == Id).FirstOrDefault();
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

        protected List<Entity.SMS_GetAllAdmissionInfo_Result> GetAllAdmissionInfoByExport(string InstitutionNameCode)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllAdmissionInfo_Result>();
                    if (InstitutionNameCode == "")
                    {
                        List = context.SMS_GetAllAdmissionInfo().Where(x => x.IsDeleted == false).OrderBy(x => x.AdmissionID).ToList();
                    }
                    else
                    {
                        List = context.SMS_GetAllAdmissionInfo().Where(x => x.IsDeleted == false && x.InstitutionAffiliateNumber == InstitutionNameCode).OrderBy(x => x.AdmissionID).ToList();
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

        public List<Entity.SMS_GetAllAdmissionInfoSearch_Result> GetAllAdmissionInfoSearch(string type, string SearchClause, string InstitutionNameCenter, string ExamLevelSubjectsLevel, string Subject, string StartRollNumber, string EndRollNumber,out string Mode , out string SystemCode)
        {
            Mode = "Add";
            SystemCode = "";
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                   
                    var List = new List<Entity.SMS_GetAllAdmissionInfoSearch_Result>();
                    var SOMS = context.StudentObtainedMarksExamMasters.Where(x => x.StudentObtainedMarksExamExamCenter == InstitutionNameCenter && x.StudentObtainedMarksExamSubjectsLevel == ExamLevelSubjectsLevel && x.StudentObtainedMarksSubjects == Subject).FirstOrDefault();
                    if (SOMS != null)
                    {                  
                        var SOMDList = context.StudentObtainedMarksExamMDetails.Where(y=> y.StudentObtainedMarksExamMasterID == SOMS.StudentObtainedMarksExamMasterID).ToList();
                        List = context.SMS_GetAllAdmissionInfoSearch(type, SearchClause).ToList();
                        SOMDList.ForEach(x =>
                        {
                            var dt = List.FirstOrDefault(y => y.RollNumber == x.StudentObtainedMarksExamRollNo);
                            if (dt != null)
                            {
                                dt.ObtainedMarksExam = x.StudentObtainedMarksExamObtainedNumber;
                                dt.VerbalMarksExam = x.StudentObtainedMarksExamVerbalNumber;
                            }
                          
                        });

                        Mode = "Update";
                        SystemCode = SOMS.StudentObtainedMarksExamCode;
                        return List;
                    }
                    else
                    {
                        
                        List = context.SMS_GetAllAdmissionInfoSearch(type, SearchClause).ToList();
                        Mode = "Add";
                        SystemCode = "";
                        return List;
                    }

                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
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

        #region Percentage Type

        protected int UpdatePercentageTypeDetail(Entity.PercentageType ObjPercentageType_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ObjPercentageType_.PercentageTypeID == 0)
                    {

                        ObjPercentageType_.CreatedDate = DateTime.Now;
                        ObjPercentageType_.CreatedBy = UserId;
                        ObjPercentageType_.IsDeleted = false;
                        context.PercentageTypes.Add(ObjPercentageType_);
                        context.SaveChanges();
                        id = ObjPercentageType_.PercentageTypeID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.PercentageTypes.Where(x => x.PercentageTypeID == ObjPercentageType_.PercentageTypeID).FirstOrDefault();
                        obj.PercentageStartNumber = ObjPercentageType_.PercentageStartNumber;
                        obj.PercentageEndNumber = ObjPercentageType_.PercentageEndNumber;
                        obj.PercentageTypeDescriptions = ObjPercentageType_.PercentageTypeDescriptions;

                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetPercentageTypeCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetPercentageTypeCount().FirstOrDefault();
                    var StuId = "Per-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public Entity.PercentageType GetPercentageTypeDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.PercentageTypes.Where(x => x.PercentageTypeID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.SMS_GetAllPercentageTypeDetails_Result> GetAllPercentageTypeDetails()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllPercentageTypeDetails_Result>();
                    List = context.SMS_GetAllPercentageTypeDetails().ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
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

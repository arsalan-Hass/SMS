using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace DataAccess.Module.WorkersInfo
{
    public class WorkersInfo : DataAccess.Base
    {
        private int ReturnType;

        protected int UpdateWorkersInfos(BusinessObject.Module.WorkersInfo.WorkersInfo WorkersInfo_, int UserId, out int Id)
        {
            try
            {
                int TabType = Convert.ToInt32(WorkersInfo_.TabType);
                if (TabType == 1)
                {
                    if (!string.IsNullOrEmpty(WorkersInfo_.PictureSrc))
                    {
                        string[] imageUrl;
                        imageUrl = WorkersInfo_.PictureSrc.Split(',');
                        string[] imageUrlSplit = imageUrl[0].Split(':', '/', ';');
                        byte[] data = Convert.FromBase64String(imageUrl[1]);
                        var path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "ProfilePicture/";
                        var fileName = DateTime.Now.ToString("ddMMyyyHmmss") + '.' + imageUrlSplit[2];
                        if (!System.IO.Directory.Exists(path))
                        {
                            System.IO.Directory.CreateDirectory(path);
                        }
                        System.IO.File.WriteAllBytes(path + fileName, data);
                        WorkersInfo_.WorkersInfos.WorkerProfilePictureURL = "/Files/ProfilePicture/" + fileName;
                    }
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var IsExist_WorkersInfoss = context.WorkersInfoes.Where(x => x.WorkersID == WorkersInfo_.WorkersInfoID).FirstOrDefault();

                        if (IsExist_WorkersInfoss == null)
                        {
                            WorkersInfo_.WorkersInfos.CreatedAt = DateTime.Now;
                            WorkersInfo_.WorkersInfos.CreatedBy = UserId;
                            // WorkersInfo_.WorkersInfos.StafTypeID = 1;
                            WorkersInfo_.WorkersInfos.IsDeleted = false;
                            WorkersInfo_.WorkersInfos.IsActive = true;
                            context.WorkersInfoes.Add(WorkersInfo_.WorkersInfos);
                            context.SaveChanges();
                            Id = WorkersInfo_.WorkersInfos.WorkersID;
                            ReturnType = 1;
                            return ReturnType;
                        }
                        else
                        {
                            IsExist_WorkersInfoss.ModifiedAt = DateTime.Now;
                            IsExist_WorkersInfoss.ModifiedBy = UserId;
                            IsExist_WorkersInfoss.WorkerName = WorkersInfo_.WorkersInfos.WorkerName;
                            IsExist_WorkersInfoss.WorkerFatherName = WorkersInfo_.WorkersInfos.WorkerFatherName;
                            IsExist_WorkersInfoss.WorkerDOB = WorkersInfo_.WorkersInfos.WorkerDOB;
                            IsExist_WorkersInfoss.WorkerEducation = WorkersInfo_.WorkersInfos.WorkerEducation;
                            IsExist_WorkersInfoss.WorkerNationality = WorkersInfo_.WorkersInfos.WorkerNationality;
                            IsExist_WorkersInfoss.WorkerArea = WorkersInfo_.WorkersInfos.WorkerArea;
                            IsExist_WorkersInfoss.WorkerCurrentAddress = WorkersInfo_.WorkersInfos.WorkerCurrentAddress;
                            IsExist_WorkersInfoss.WorkerPermanentAddress = WorkersInfo_.WorkersInfos.WorkerPermanentAddress;
                            IsExist_WorkersInfoss.NumberOfDependents = WorkersInfo_.WorkersInfos.NumberOfDependents;
                            IsExist_WorkersInfoss.FamilyFinancialSituation = WorkersInfo_.WorkersInfos.FamilyFinancialSituation;
                            IsExist_WorkersInfoss.WorkerReligion = WorkersInfo_.WorkersInfos.WorkerReligion;
                            IsExist_WorkersInfoss.WorkerEmail = WorkersInfo_.WorkersInfos.WorkerEmail;
                            IsExist_WorkersInfoss.WorkerFinancialResponsibility = WorkersInfo_.WorkersInfos.WorkerFinancialResponsibility;
                            IsExist_WorkersInfoss.WorkerHomePhone = WorkersInfo_.WorkersInfos.WorkerHomePhone;
                            IsExist_WorkersInfoss.WorkerMaritalstatus = WorkersInfo_.WorkersInfos.WorkerMaritalstatus;
                            IsExist_WorkersInfoss.WorkerMobileNo = WorkersInfo_.WorkersInfos.WorkerMobileNo;
                            IsExist_WorkersInfoss.WorkerNoOfChildren = WorkersInfo_.WorkersInfos.WorkerNoOfChildren;
                            IsExist_WorkersInfoss.WorkersEducationalDetails = WorkersInfo_.WorkersInfos.WorkersEducationalDetails;
                            IsExist_WorkersInfoss.EmergencyContactName1 = WorkersInfo_.WorkersInfos.EmergencyContactName1;
                            IsExist_WorkersInfoss.EmergencyContactName2 = WorkersInfo_.WorkersInfos.EmergencyContactName2;
                            IsExist_WorkersInfoss.EmergencyContactRelative1 = WorkersInfo_.WorkersInfos.EmergencyContactRelative1;
                            IsExist_WorkersInfoss.EmergencyContactRelative2 = WorkersInfo_.WorkersInfos.EmergencyContactRelative2;
                            IsExist_WorkersInfoss.WorkerProfilePictureURL = WorkersInfo_.WorkersInfos.WorkerProfilePictureURL;

                            IsExist_WorkersInfoss.DepartmentID = WorkersInfo_.WorkersInfos.DepartmentID;
                            IsExist_WorkersInfoss.WorkerDailyBasisStatus = WorkersInfo_.WorkersInfos.WorkerDailyBasisStatus;

                            IsExist_WorkersInfoss.WorkerNIC = WorkersInfo_.WorkersInfos.WorkerNIC;
                            context.SaveChanges();
                            Id = WorkersInfo_.WorkersInfoID;
                            ReturnType = 2;
                            return ReturnType;
                        }
                    }
                }
                else if (TabType == 2)
                {
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var IsExist_WorkersEducationalDetails = context.WorkersEducationalDetails.Where(x => x.WorkersID == WorkersInfo_.WorkersInfoID).ToList();
                        var IsExist_WorkersExperienceDetailSs = context.WorkersExperienceDetails.Where(x => x.WorkersID == WorkersInfo_.WorkersInfoID).ToList();

                        if (IsExist_WorkersEducationalDetails == null)
                        {
                            for (int i = 0; i < WorkersInfo_.WorkersEducationalDetail.Count; i++)
                            {
                                WorkersInfo_.WorkersEducationalDetail[i].WorkersID = WorkersInfo_.WorkersInfoID;
                                WorkersInfo_.WorkersEducationalDetail[i].CreatedAt = DateTime.Now;
                                WorkersInfo_.WorkersEducationalDetail[i].CreatedBy = UserId;
                                context.WorkersEducationalDetails.Add(WorkersInfo_.WorkersEducationalDetail[i]);
                                context.SaveChanges();
                                ReturnType = 1;
                            }
                        }
                        else
                        {
                            for (int i = 0; i < WorkersInfo_.WorkersEducationalDetail.Count; i++)
                            {
                                if (WorkersInfo_.WorkersEducationalDetail[i].WorkerEduDetID != 0)
                                {
                                    int IsExist_id = WorkersInfo_.WorkersEducationalDetail[i].WorkerEduDetID;
                                    var IsExist_ = context.WorkersEducationalDetails.Where(x => x.WorkerEduDetID == IsExist_id).FirstOrDefault();
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.InstitutionName = WorkersInfo_.WorkersEducationalDetail[i].InstitutionName;
                                    IsExist_.YearsOfStudy = WorkersInfo_.WorkersEducationalDetail[i].YearsOfStudy;
                                    context.SaveChanges();
                                    ReturnType = 2;
                                }
                                else
                                {
                                    WorkersInfo_.WorkersEducationalDetail[i].WorkersID = WorkersInfo_.WorkersInfoID;
                                    WorkersInfo_.WorkersEducationalDetail[i].CreatedAt = DateTime.Now;
                                    WorkersInfo_.WorkersEducationalDetail[i].CreatedBy = UserId;
                                    context.WorkersEducationalDetails.Add(WorkersInfo_.WorkersEducationalDetail[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                        if (IsExist_WorkersExperienceDetailSs == null)
                        {
                            for (int i = 0; i < WorkersInfo_.WorkersExperienceDetailS.Count; i++)
                            {
                                WorkersInfo_.WorkersExperienceDetailS[i].WorkersID = WorkersInfo_.WorkersInfoID;
                                WorkersInfo_.WorkersExperienceDetailS[i].CreatedAt = DateTime.Now;
                                WorkersInfo_.WorkersExperienceDetailS[i].CreatedBy = UserId;
                                context.WorkersExperienceDetails.Add(WorkersInfo_.WorkersExperienceDetailS[i]);
                                context.SaveChanges();
                            }
                        }
                        else
                        {
                            for (int i = 0; i < WorkersInfo_.WorkersExperienceDetailS.Count; i++)
                            {
                                if (WorkersInfo_.WorkersExperienceDetailS[i].WorkerExpDetID != 0)
                                {
                                    int IsExist_id = WorkersInfo_.WorkersExperienceDetailS[i].WorkerExpDetID;
                                    var IsExist_ = context.WorkersExperienceDetails.Where(x => x.WorkerExpDetID == IsExist_id).FirstOrDefault();
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.OrganizationName = WorkersInfo_.WorkersExperienceDetailS[i].OrganizationName;
                                    IsExist_.Designation = WorkersInfo_.WorkersExperienceDetailS[i].Designation;
                                    IsExist_.YearsOfDuration = WorkersInfo_.WorkersExperienceDetailS[i].YearsOfDuration;
                                    context.SaveChanges();
                                }
                                else
                                {
                                    WorkersInfo_.WorkersExperienceDetailS[i].WorkersID = WorkersInfo_.WorkersInfoID;
                                    WorkersInfo_.WorkersExperienceDetailS[i].CreatedAt = DateTime.Now;
                                    WorkersInfo_.WorkersExperienceDetailS[i].CreatedBy = UserId;
                                    context.WorkersExperienceDetails.Add(WorkersInfo_.WorkersExperienceDetailS[i]);
                                    context.SaveChanges();
                                }
                            }
                        }

                        Id = WorkersInfo_.WorkersInfoID;
                        if (ReturnType == 0) { ReturnType = 2; }
                        return ReturnType;
                    }
                }
                else if (TabType == 3)
                {
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var IsExist_WorkersIntroducerInfoes = context.WorkersIntroducerInfoes.Where(x => x.WorkersID == WorkersInfo_.WorkersInfoID).ToList();
                        //  var IsExist_WorkersExperienceDetails = context.WorkersExperienceDetails.Where(x => x.WorkersID == WorkersInfo_.WorkersInfoID).ToList();

                        if (IsExist_WorkersIntroducerInfoes.Count == 0)
                        {
                            for (int i = 0; i < WorkersInfo_.WorkersIntroducerInfo.Count; i++)
                            {
                                if (WorkersInfo_.WorkersIntroducerInfo[i].WorkersIntroducerSign != null)
                                {
                                    byte[] photo = Convert.FromBase64String(WorkersInfo_.WorkersIntroducerInfo[i].WorkersIntroducerSign);

                                    var dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages/";
                                    if (!System.IO.Directory.Exists(dir))
                                    {
                                        System.IO.Directory.CreateDirectory(dir);
                                    }

                                    using (System.IO.FileStream fs = System.IO.File.Create(Path.Combine(dir, string.Format("Img_{0}.png", Guid.NewGuid()))))
                                    {
                                        fs.Write(photo, 0, photo.Length);
                                    }
                                    string base64ImageRepresentation = Convert.ToBase64String(photo);
                                    WorkersInfo_.WorkersIntroducerInfo[i].WorkersIntroducerSign = base64ImageRepresentation;
                                }
                                //if (WorkersInfo_.WorkersIntroducerInfo[i].WorkerIntroducerName != null && WorkersInfo_.WorkersIntroducerInfo[i].WorkerIntroducerNIC != null && WorkersInfo_.WorkersIntroducerInfo[i].WorkerIntroducemobile != null)
                                //{
                                WorkersInfo_.WorkersIntroducerInfo[i].CreatedAt = DateTime.Now;
                                WorkersInfo_.WorkersIntroducerInfo[i].CreatedBy = UserId;
                                WorkersInfo_.WorkersIntroducerInfo[i].WorkersID = WorkersInfo_.WorkersInfoID;
                                context.WorkersIntroducerInfoes.Add(WorkersInfo_.WorkersIntroducerInfo[i]);
                                context.SaveChanges();
                                ReturnType = 1;
                                //}
                            }
                        }
                        else
                        {
                            for (int i = 0; i < WorkersInfo_.WorkersIntroducerInfo.Count; i++)
                            {
                                if (WorkersInfo_.WorkersIntroducerInfo[i].WorkersIntroducerSign != IsExist_WorkersIntroducerInfoes[i].WorkersIntroducerSign && WorkersInfo_.WorkersIntroducerInfo[i].WorkersIntroducerSign != null)
                                {
                                    byte[] photo = Convert.FromBase64String(WorkersInfo_.WorkersIntroducerInfo[i].WorkersIntroducerSign);

                                    var dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages/";

                                    if (!System.IO.Directory.Exists(dir))
                                    {
                                        System.IO.Directory.CreateDirectory(dir);
                                    }
                                    using (System.IO.FileStream fs = System.IO.File.Create(Path.Combine(dir, string.Format("Img_{0}.png", Guid.NewGuid()))))
                                    {
                                        fs.Write(photo, 0, photo.Length);
                                    }
                                    string base64ImageRepresentation = Convert.ToBase64String(photo);
                                    WorkersInfo_.WorkersIntroducerInfo[i].WorkersIntroducerSign = base64ImageRepresentation;
                                }
                                IsExist_WorkersIntroducerInfoes[i].ModifiedAt = DateTime.Now;
                                IsExist_WorkersIntroducerInfoes[i].ModifiedBy = UserId;
                                IsExist_WorkersIntroducerInfoes[i].WorkerIntroducerName = WorkersInfo_.WorkersIntroducerInfo[i].WorkerIntroducerName;
                                IsExist_WorkersIntroducerInfoes[i].WorkerIntroducerNIC = WorkersInfo_.WorkersIntroducerInfo[i].WorkerIntroducerNIC;
                                IsExist_WorkersIntroducerInfoes[i].WorkerIntroducemobile = WorkersInfo_.WorkersIntroducerInfo[i].WorkerIntroducemobile;
                                IsExist_WorkersIntroducerInfoes[i].WorkersIntroducerSign = WorkersInfo_.WorkersIntroducerInfo[i].WorkersIntroducerSign;
                                context.SaveChanges();
                                ReturnType = 2;
                            }
                        }

                        Id = WorkersInfo_.WorkersInfoID;
                        if (ReturnType == 0) { ReturnType = 2; }
                        return ReturnType;
                    }
                }
                else if (TabType == 4)
                {
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var IsExist_WorkersVerificationFinalApprovals = context.WorkersVerificationFinalApprovals.Where(x => x.WorkersID == WorkersInfo_.WorkersInfoID).ToList();
                        var IsExist_WorkersVerificationFinalApprovalComittments = context.WorkersVerificationFinalApprovals.Where(x => x.WorkersID == WorkersInfo_.WorkersInfoID).FirstOrDefault();

                        if (IsExist_WorkersVerificationFinalApprovals.Count == 0)
                        {
                            for (int i = 0; i < WorkersInfo_.WorkersVerificationFinalApproval.Count; i++)
                            {
                                if (WorkersInfo_.WorkersVerificationFinalApproval[i].WorkersVerificationSign != null)
                                {
                                    byte[] photo = Convert.FromBase64String(WorkersInfo_.WorkersVerificationFinalApproval[i].WorkersVerificationSign);

                                    var dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages/";
                                    if (!System.IO.Directory.Exists(dir))
                                    {
                                        System.IO.Directory.CreateDirectory(dir);
                                    }

                                    using (System.IO.FileStream fs = System.IO.File.Create(Path.Combine(dir, string.Format("Img_{0}.png", Guid.NewGuid()))))
                                    {
                                        fs.Write(photo, 0, photo.Length);
                                    }
                                    string base64ImageRepresentation = Convert.ToBase64String(photo);
                                    WorkersInfo_.WorkersVerificationFinalApproval[i].WorkersVerificationSign = base64ImageRepresentation;
                                }
                                if (WorkersInfo_.WorkersVerificationFinalApproval[i].SignatureManager != null)
                                {
                                    byte[] photo = Convert.FromBase64String(WorkersInfo_.WorkersVerificationFinalApproval[i].SignatureManager);

                                    var dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages/";
                                    if (!System.IO.Directory.Exists(dir))
                                    {
                                        System.IO.Directory.CreateDirectory(dir);
                                    }

                                    using (System.IO.FileStream fs = System.IO.File.Create(Path.Combine(dir, string.Format("Img_{0}.png", Guid.NewGuid()))))
                                    {
                                        fs.Write(photo, 0, photo.Length);
                                    }
                                    string base64ImageRepresentation = Convert.ToBase64String(photo);
                                    WorkersInfo_.WorkersVerificationFinalApproval[i].SignatureManager = base64ImageRepresentation;
                                }

                                WorkersInfo_.WorkersVerificationFinalApproval[i].CreatedAt = DateTime.Now;
                                WorkersInfo_.WorkersVerificationFinalApproval[i].CreatedBy = UserId;
                                WorkersInfo_.WorkersVerificationFinalApproval[i].WorkersID = WorkersInfo_.WorkersInfoID;
                                context.WorkersVerificationFinalApprovals.Add(WorkersInfo_.WorkersVerificationFinalApproval[i]);
                                context.SaveChanges();
                                ReturnType = 1;
                            }
                        }
                        else
                        {
                            for (int i = 0; i < WorkersInfo_.WorkersVerificationFinalApproval.Count; i++)
                            {
                                if (WorkersInfo_.WorkersVerificationFinalApproval[i].WorkersVerificationSign != IsExist_WorkersVerificationFinalApprovals[i].WorkersVerificationSign && WorkersInfo_.WorkersVerificationFinalApproval[i].WorkersVerificationSign != null)
                                {
                                    byte[] photo = Convert.FromBase64String(WorkersInfo_.WorkersVerificationFinalApproval[i].WorkersVerificationSign);

                                    var dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages/";

                                    if (!System.IO.Directory.Exists(dir))
                                    {
                                        System.IO.Directory.CreateDirectory(dir);
                                    }
                                    using (System.IO.FileStream fs = System.IO.File.Create(Path.Combine(dir, string.Format("Img_{0}.png", Guid.NewGuid()))))
                                    {
                                        fs.Write(photo, 0, photo.Length);
                                    }
                                    string base64ImageRepresentation = Convert.ToBase64String(photo);
                                    WorkersInfo_.WorkersVerificationFinalApproval[i].WorkersVerificationSign = base64ImageRepresentation;
                                }
                                if (WorkersInfo_.WorkersVerificationFinalApproval[i].SignatureManager != IsExist_WorkersVerificationFinalApprovals[i].SignatureManager && WorkersInfo_.WorkersVerificationFinalApproval[i].SignatureManager != null)
                                {
                                    byte[] photo = Convert.FromBase64String(WorkersInfo_.WorkersVerificationFinalApproval[i].SignatureManager);

                                    var dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "SignatureImages/";

                                    if (!System.IO.Directory.Exists(dir))
                                    {
                                        System.IO.Directory.CreateDirectory(dir);
                                    }
                                    using (System.IO.FileStream fs = System.IO.File.Create(Path.Combine(dir, string.Format("Img_{0}.png", Guid.NewGuid()))))
                                    {
                                        fs.Write(photo, 0, photo.Length);
                                    }
                                    string base64ImageRepresentation = Convert.ToBase64String(photo);
                                    WorkersInfo_.WorkersVerificationFinalApproval[i].SignatureManager = base64ImageRepresentation;
                                }
                                IsExist_WorkersVerificationFinalApprovals[i].ModifiedAt = DateTime.Now;
                                IsExist_WorkersVerificationFinalApprovals[i].ModifiedBy = UserId;
                                IsExist_WorkersVerificationFinalApprovals[i].DepartmentalName = WorkersInfo_.WorkersVerificationFinalApproval[i].DepartmentalName;
                                IsExist_WorkersVerificationFinalApprovals[i].FinalApprovalDate = WorkersInfo_.WorkersVerificationFinalApproval[i].FinalApprovalDate;
                                IsExist_WorkersVerificationFinalApprovals[i].FinalDepartmentalName = WorkersInfo_.WorkersVerificationFinalApproval[i].FinalDepartmentalName;
                                IsExist_WorkersVerificationFinalApprovals[i].VerificationDate = WorkersInfo_.WorkersVerificationFinalApproval[i].VerificationDate;
                                IsExist_WorkersVerificationFinalApprovals[i].Notes = WorkersInfo_.WorkersVerificationFinalApproval[i].Notes;
                                context.SaveChanges();
                                ReturnType = 2;
                            }
                        }

                        Id = WorkersInfo_.WorkersInfoID;
                        if (ReturnType == 0) { ReturnType = 2; }
                        return ReturnType;
                    }
                }
                else
                {
                    Id = 0;
                    if (ReturnType == 0) { ReturnType = 2; }
                    return ReturnType;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public new string GetWorkersInfofCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetWorkersInfoCount().FirstOrDefault();
                    var StuId = "Worker-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.SMS_GetAllWorkers_Result> GetAllWorkers()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllWorkers_Result>();
                    List = context.SMS_GetAllWorkers().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.WorkersInfo.WorkersInfo GetWorkersInfosbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var WorkersInfoss = (from a in context.WorkersInfoes
                                         where a.WorkersID == id
                                         select a).FirstOrDefault();
                    var WorkersVerificationFinalApprovals = (from a in context.WorkersVerificationFinalApprovals
                                                             where a.WorkersID == id
                                                             select a).ToList();
                    if (WorkersVerificationFinalApprovals.Count == 0) { WorkersVerificationFinalApprovals = null; }

                    var WorkersIntroducerInfoes = (from a in context.WorkersIntroducerInfoes
                                                   where a.WorkersID == id
                                                   select a).ToList();
                    if (WorkersIntroducerInfoes.Count == 0) { WorkersIntroducerInfoes = null; }

                    var WorkersEducationalDetails = (from a in context.WorkersEducationalDetails
                                                     where a.WorkersID == id && a.IsDeleted != true
                                                     select a).ToList();
                    if (WorkersEducationalDetails.Count == 0) { WorkersEducationalDetails = null; }

                    var WorkersExperienceDetails = (from a in context.WorkersExperienceDetails
                                                    where a.WorkersID == id && a.IsDeleted != true
                                                    select a).ToList();
                    if (WorkersExperienceDetails.Count == 0) { WorkersExperienceDetails = null; }

                    var model = new BusinessObject.Module.WorkersInfo.WorkersInfo
                    {
                        WorkersInfos = WorkersInfoss,
                        WorkersIntroducerInfo = WorkersIntroducerInfoes,
                        WorkersVerificationFinalApproval = WorkersVerificationFinalApprovals,
                        WorkersEducationalDetail = WorkersEducationalDetails,
                        WorkersExperienceDetailS = WorkersExperienceDetails,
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

        protected bool DeleteWorkersInfo(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.WorkersInfoes.Where(x => x.WorkersID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    var IsExist_Account = context.Accounts.Where(x => x.Nic == objitem.WorkerNIC && x.AccountNumber != null).FirstOrDefault();
                    if (IsExist_Account != null)
                    {
                        IsExist_Account.IsDeleted = true;
                        context.SaveChanges();
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool DeleteWorkersEducationalDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.WorkersEducationalDetails.Where(x => x.WorkerEduDetID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool DeleteWorkersExperienceDetailS(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.WorkersExperienceDetails.Where(x => x.WorkerExpDetID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool StafCourseExpertiseDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.StafCourseExpertiseDetails.Where(x => x.StafExpDetID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool StafLanguageExpertDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.StafLanguageExpertDetails.Where(x => x.StafLangDetID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool StafBookReadDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.StafBookReadDetails.Where(x => x.StafBookDetID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool StafTeachingExpertiseDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.StafTeachingExpertiseDetails.Where(x => x.StafTeachDetID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool GetFetchByNic(string Nic)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.WorkersInfoes.Where(x => x.WorkerNIC == Nic && x.IsDeleted != true).FirstOrDefault();
                    if (obj != null)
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
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string InporWorkersInfoInfotDataSet(DataSet ds, int UserId, string Culture)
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
                            var WorkerCode = ds.Tables[0].Rows[i][0].ToString();
                            string checkNull = Regex.Replace(WorkerCode, @"\s+", "");
                            if (checkNull != "" && checkNull != null)
                            {
                                var WorkerCodeCheck = context.WorkersInfoes.Where(x => x.WorkerCode == WorkerCode).ToList();
                                if (WorkerCodeCheck.Count == 0)
                                {
                                    Entity.WorkersInfo EntyObject = new Entity.WorkersInfo();
                                    EntyObject.WorkerCode = ds.Tables[0].Rows[i][0].ToString();
                                    EntyObject.JamiaCode = ds.Tables[0].Rows[i][1].ToString();
                                    EntyObject.WorkerDate = string.IsNullOrEmpty(ds.Tables[0].Rows[i][2].ToString()) ? (DateTime?)null : Convert.ToDateTime(ds.Tables[0].Rows[i][2].ToString());
                                    EntyObject.WorkerName = ds.Tables[0].Rows[i][3].ToString();
                                    EntyObject.WorkerFatherName = ds.Tables[0].Rows[i][4].ToString();
                                    EntyObject.WorkerNationality = ds.Tables[0].Rows[i][5].ToString();
                                    EntyObject.WorkerArea = ds.Tables[0].Rows[i][6].ToString();
                                    EntyObject.WorkerDOB = string.IsNullOrEmpty(ds.Tables[0].Rows[i][7].ToString()) ? (DateTime?)null : Convert.ToDateTime(ds.Tables[0].Rows[i][7].ToString());
                                    EntyObject.WorkerEducation = ds.Tables[0].Rows[i][8].ToString();
                                    EntyObject.WorkerNIC = ds.Tables[0].Rows[i][9].ToString();
                                    EntyObject.WorkerMaritalstatus = ds.Tables[0].Rows[i][10].ToString();
                                    EntyObject.WorkerNoOfChildren = string.IsNullOrEmpty(ds.Tables[0].Rows[i][11].ToString()) ? (int?)null : Convert.ToInt16(ds.Tables[0].Rows[i][11].ToString());
                                    EntyObject.WorkerFinancialResponsibility = ds.Tables[0].Rows[i][12].ToString();
                                    EntyObject.NumberOfDependents = string.IsNullOrEmpty(ds.Tables[0].Rows[i][13].ToString()) ? (int?)null : Convert.ToInt16(ds.Tables[0].Rows[i][13].ToString());
                                    EntyObject.WorkerReligion = ds.Tables[0].Rows[i][14].ToString();
                                    EntyObject.WorkerEmail = ds.Tables[0].Rows[i][15].ToString();
                                    EntyObject.WorkerMobileNo = ds.Tables[0].Rows[i][16].ToString();
                                    EntyObject.WorkerHomePhone = ds.Tables[0].Rows[i][17].ToString();
                                    EntyObject.WorkerCurrentAddress = ds.Tables[0].Rows[i][18].ToString();
                                    EntyObject.WorkerPermanentAddress = ds.Tables[0].Rows[i][19].ToString();
                                    EntyObject.FamilyFinancialSituation = ds.Tables[0].Rows[i][20].ToString();
                                    EntyObject.EmergencyContactName1 = ds.Tables[0].Rows[i][21].ToString();
                                    EntyObject.EmergencyContactNo1 = ds.Tables[0].Rows[i][22].ToString();
                                    EntyObject.EmergencyContactRelative1 = ds.Tables[0].Rows[i][23].ToString();

                                    EntyObject.CreatedAt = DateTime.Now;
                                    EntyObject.CreatedBy = UserId;
                                    EntyObject.IsDeleted = false;
                                    EntyObject.IsActive = true;
                                    context.WorkersInfoes.Add(EntyObject);
                                    context.SaveChanges();
                                    count++;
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
                //
            }
        }

        #region Worker/Teacher Data
        protected int UpdateWorkerTeacherDataDetail(BusinessObject.Module.WorkersInfo.WorkerTeacherDataInfo WorkerTeacherDataInfo_, int UserId, out int Id)
        {
            try
            {

                if (!string.IsNullOrEmpty(WorkerTeacherDataInfo_.PictureSrc))
                {
                    string[] imageUrl;
                    imageUrl = WorkerTeacherDataInfo_.PictureSrc.Split(',');
                    string[] imageUrlSplit = imageUrl[0].Split(':', '/', ';');
                    byte[] data = Convert.FromBase64String(imageUrl[1]);
                    var path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "ProfilePicture/";
                    var fileName = DateTime.Now.ToString("ddMMyyyHmmss") + '.' + imageUrlSplit[2];
                    if (!System.IO.Directory.Exists(path))
                    {
                        System.IO.Directory.CreateDirectory(path);
                    }
                    System.IO.File.WriteAllBytes(path + fileName, data);
                    WorkerTeacherDataInfo_.WorkerTeacherDataInfos.StdProfilePictureURL = "/Files/ProfilePicture/" + fileName;
                }

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExist_WorkerTeacherDataInfo = context.WorkerTeacherDataInfoes.Where(x => x.WorkerTeacherDataID == WorkerTeacherDataInfo_.WorkerTeacherDataInfos.WorkerTeacherDataID).FirstOrDefault();
                    if (IsExist_WorkerTeacherDataInfo == null)
                    {

                        //WorkerTeacherDataInfo_.WorkerTeacherDataInfos.StdProfilePictureURL = WorkerTeacherDataInfo_.PictureSrc;
                        WorkerTeacherDataInfo_.WorkerTeacherDataInfos.CreatedAt = DateTime.Now;
                        WorkerTeacherDataInfo_.WorkerTeacherDataInfos.CreatedBy = UserId;
                        WorkerTeacherDataInfo_.WorkerTeacherDataInfos.IsDeleted = false;
                        WorkerTeacherDataInfo_.WorkerTeacherDataInfos.IsActive = true;
                        context.WorkerTeacherDataInfoes.Add(WorkerTeacherDataInfo_.WorkerTeacherDataInfos);
                        context.SaveChanges();
                        Id = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.WorkerTeacherDataID;
                        ReturnType = 1;
                        return ReturnType;
                    }
                    else
                    {
                        //for Update

                        IsExist_WorkerTeacherDataInfo.ModifiedAt = DateTime.Now;
                        IsExist_WorkerTeacherDataInfo.ModifiedBy = UserId;
                        IsExist_WorkerTeacherDataInfo.CardNumber = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.CardNumber;
                        IsExist_WorkerTeacherDataInfo.WorkerTeacherDataType = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.WorkerTeacherDataType;
                        IsExist_WorkerTeacherDataInfo.CodeNumber = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.CodeNumber;
                        IsExist_WorkerTeacherDataInfo.Name = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.Name;
                        IsExist_WorkerTeacherDataInfo.FatherName = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.FatherName;
                        IsExist_WorkerTeacherDataInfo.NIC = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.NIC;
                        IsExist_WorkerTeacherDataInfo.Dob = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.Dob;
                        IsExist_WorkerTeacherDataInfo.Mobile = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.Mobile;
                        IsExist_WorkerTeacherDataInfo.Area = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.Area;
                        IsExist_WorkerTeacherDataInfo.Email = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.Email;
                        IsExist_WorkerTeacherDataInfo.CurrentAddress = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.CurrentAddress;
                        IsExist_WorkerTeacherDataInfo.PermanentAddress = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.PermanentAddress;

                        IsExist_WorkerTeacherDataInfo.DateOfJoin = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.DateOfJoin;
                        IsExist_WorkerTeacherDataInfo.DepartID = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.DepartID;
                        IsExist_WorkerTeacherDataInfo.Status = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.Status;
                        IsExist_WorkerTeacherDataInfo.CurrentEducation = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.CurrentEducation;
                        IsExist_WorkerTeacherDataInfo.CurrentDesignation = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.CurrentDesignation;
                        IsExist_WorkerTeacherDataInfo.FaceBookID = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.FaceBookID;
                        IsExist_WorkerTeacherDataInfo.WhatsAppNo = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.WhatsAppNo;
                        IsExist_WorkerTeacherDataInfo.Notes = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.Notes;
                        IsExist_WorkerTeacherDataInfo.IssuanceCardDate = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.IssuanceCardDate;
                        IsExist_WorkerTeacherDataInfo.StdProfilePictureURL = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.StdProfilePictureURL != null ? WorkerTeacherDataInfo_.WorkerTeacherDataInfos.StdProfilePictureURL : IsExist_WorkerTeacherDataInfo.StdProfilePictureURL;

                        context.SaveChanges();
                        Id = WorkerTeacherDataInfo_.WorkerTeacherDataInfos.WorkerTeacherDataID;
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
        public new string GetWorkerTeacherDataInfoCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetWorkerTeacherDataInfoCount().FirstOrDefault();
                    var WTDID = "SECU-" + List;
                    return WTDID;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetAllWorkerTeacherDataInfo_Result> GetAllWorkerTeacherDataInfo()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllWorkerTeacherDataInfo_Result>();
                    List = context.SMS_GetAllWorkerTeacherDataInfo().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.WorkersInfo.WorkerTeacherDataInfo GetWorkersTeacherDatabyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //Get Student detail as per student ID
                    var WorkerTeacherDataInfo = (from a in context.WorkerTeacherDataInfoes
                                                 where a.WorkerTeacherDataID == id
                                                 select a).FirstOrDefault();

                    var model = new BusinessObject.Module.WorkersInfo.WorkerTeacherDataInfo
                    {
                        WorkerTeacherDataInfos = WorkerTeacherDataInfo,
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

        protected bool DeleteWorkerTeacherDataInfo(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.WorkerTeacherDataInfoes.Where(x => x.WorkerTeacherDataID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Employee Work On Daily Basis

        protected int UpdateEmployeeWorkOnDailyBasisDetail(BusinessObject.Module.WorkersInfo.EmployeeWorkOnDailyBasisInfo EmpWorkOnDailyBasisInfo_, int UserId, out string RequestNumber)
        {
            RequestNumber = "";
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExistPOM = context.EmployeeWorkOnDailyBasisMasters.Where(x => x.EmpWorkDailyBasisCode == EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisMaster.EmpWorkDailyBasisCode && x.CreatedBy != UserId).FirstOrDefault();
                    //var IsExistPOD = context.EmployeeWorkOnDailyBasisDetails.Where(x => x.EmployeeWorkOnDailyBasisMasterID == IsExistPOM.EmployeeWorkOnDailyBasisMasterID).ToList();
                    if (IsExistPOM != null)
                    {
                        var Count = context.SMS_GetEmployeeWorkOnDailyBasisCount().FirstOrDefault();
                        EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisMaster.EmpWorkDailyBasisCode = "EmpWDB-" + Count;
                        RequestNumber = EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisMaster.EmpWorkDailyBasisCode;
                    }
                    
                    //var Status = context.LookupTypes.Where(x => x.Type == "PurchaseOrderStatus" && x.Values == "1").Select(x => x.Text).FirstOrDefault();
                    base.SMS_Save_EmployeeWorkOnDailyBasis(EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisMaster.EmpWorkDailyBasisCode,
                        EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisMaster.EmpWorkDailyBasisType,
                        EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisMaster.Code,
                        EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisMaster.Name,
                        EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisMaster.DepartmentID,
                        EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisMaster.EmpWorkDailyBasisStatus,
                        UserId,
                        EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisDetail.EmpWorkDailyBasisHours,
                        EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisDetail.EmpWorkDailyBasisWork,
                        EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisDetail.EmpWorkDailyBasisPerformanceStatus,
                        EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisDetail.EmpWorkDailyBasisDurationTime,
                        EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisDetail.EmpWorkDailyBasisNatureWork,
                        EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisDetail.EmpWorkDailyBasisApproval,
                        EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisDetail.EmpWorkDailyBasisPriority,
                        EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisDetail.EmpWorkDailyBasisStartDate,
                        EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisDetail.EmpWorkDailyBasisEndDate,
                        EmpWorkOnDailyBasisInfo_.EmployeeWorkOnDailyBasisDetail.EmpWorkHistoryDate,
                        OutputId);
                    return (int)OutputId.Value;

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetEmployeeWorkOnDailyBasisCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetEmployeeWorkOnDailyBasisCount().FirstOrDefault();
                    var StuId = "EmpWDB-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.SMS_GetAllEmployeeWorkOnDailyBasisDetail_Result> GetAllEmployeeWorkOnDailyBasisDetail(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllEmployeeWorkOnDailyBasisDetail_Result>();
                    List = context.SMS_GetAllEmployeeWorkOnDailyBasisDetail().Where(x => x.EmpWorkDailyBasisID == id).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.SMS_GetAllEmployeeWorkOnDailyBasis_Result> GetAllEmployeeWorkOnDailyBasis()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllEmployeeWorkOnDailyBasis_Result>();
                    List = context.SMS_GetAllEmployeeWorkOnDailyBasis().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.EmployeeWorkOnDailyBasisMaster GetEmployeeWorkOnDailyBasibyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.EmployeeWorkOnDailyBasisMasters.Where(x => x.EmpWorkDailyBasisID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteEmpWorkDailyBasisInfo(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.EmployeeWorkOnDailyBasis.Where(x => x.EmpWorkDailyBasisID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteEmployeeWorkOnDailyBasisItem(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.EmployeeWorkOnDailyBasisDetails.Where(x => x.EmployeeWorkOnDailyBasisDetailID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                // base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool UpdateApprovalPriorityWises(int DetailId, string EmpWorkDailyBasisApproval, string Priority, string PerformanceStatus, string NatureWork, string DurationTime, string DateStartDuration, string DateEndDuration ,string JobDescription)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objMaster = context.EmployeeWorkOnDailyBasisDetails.Where(x => x.EmployeeWorkOnDailyBasisDetailID == DetailId).ToList();
                    foreach (var item in objMaster)
                    {
                        item.EmpWorkDailyBasisApproval = EmpWorkDailyBasisApproval;
                        item.EmpWorkDailyBasisPriority = Priority;
                        item.EmpWorkDailyBasisWork = JobDescription;
                        item.EmpWorkDailyBasisPerformanceStatus = PerformanceStatus;
                        item.EmpWorkDailyBasisNatureWork = NatureWork;
                        item.EmpWorkDailyBasisDurationTime = DurationTime;
                        item.EmpWorkDailyBasisStartDate = string.IsNullOrEmpty(DateStartDuration) ? (DateTime?)null : Convert.ToDateTime(DateStartDuration);
                        item.EmpWorkDailyBasisEndDate = string.IsNullOrEmpty(DateEndDuration) ? (DateTime?)null : Convert.ToDateTime(DateEndDuration);

                        context.SaveChanges();
                    }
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
    }
}
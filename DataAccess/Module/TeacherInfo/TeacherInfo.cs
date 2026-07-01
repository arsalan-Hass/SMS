using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace DataAccess.Module.TeacherInfo
{
    public class TeacherInfo : DataAccess.Base
    {
        private int ReturnType;

        protected int UpdateTeacherInfos(BusinessObject.Module.TeacherInfo.TeacherInfo TeacherInfo_, int UserId, out int Id)
        {
            try
            {
                int TabType = Convert.ToInt32(TeacherInfo_.TabType);
                if (TabType == 1)
                {
                    if (!string.IsNullOrEmpty(TeacherInfo_.PictureSrc))
                    {
                        string[] imageUrl;
                        imageUrl = TeacherInfo_.PictureSrc.Split(',');
                        string[] imageUrlSplit = imageUrl[0].Split(':', '/', ';');
                        byte[] data = Convert.FromBase64String(imageUrl[1]);
                        var path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "ProfilePicture/";
                        var fileName = DateTime.Now.ToString("ddMMyyyHmmss") + '.' + imageUrlSplit[2];
                        if (!System.IO.Directory.Exists(path))
                        {
                            System.IO.Directory.CreateDirectory(path);
                        }
                        System.IO.File.WriteAllBytes(path + fileName, data);
                        TeacherInfo_.Staff.StaffProfilePictureURL = "/Files/ProfilePicture/" + fileName;
                    }
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var IsExist_Staffs = context.Staffs.Where(x => x.StaffID == TeacherInfo_.StafInfoID).FirstOrDefault();

                        if (IsExist_Staffs == null)
                        {
                            TeacherInfo_.Staff.CreatedAt = DateTime.Now;
                            TeacherInfo_.Staff.CreatedBy = UserId;
                            TeacherInfo_.Staff.StafTypeID = 1;
                            TeacherInfo_.Staff.IsDeleted = false;
                            TeacherInfo_.Staff.IsActive = true;
                            context.Staffs.Add(TeacherInfo_.Staff);
                            context.SaveChanges();
                            Id = TeacherInfo_.Staff.StaffID;
                            ReturnType = 1;
                            return ReturnType;
                        }
                        else
                        {
                            IsExist_Staffs.ModifiedAt = DateTime.Now;
                            IsExist_Staffs.ModifiedBy = UserId;
                            IsExist_Staffs.FirstName = TeacherInfo_.Staff.FirstName;
                            IsExist_Staffs.LastName = TeacherInfo_.Staff.LastName;
                            IsExist_Staffs.Dob = TeacherInfo_.Staff.Dob;
                            IsExist_Staffs.GuardianName = TeacherInfo_.Staff.GuardianName;
                            IsExist_Staffs.MotherName = TeacherInfo_.Staff.MotherName;
                            IsExist_Staffs.GuardianName = TeacherInfo_.Staff.GuardianName;
                            IsExist_Staffs.NIC = TeacherInfo_.Staff.NIC;
                            IsExist_Staffs.GuardianNic = TeacherInfo_.Staff.GuardianNic;
                            IsExist_Staffs.MaritalStatus = TeacherInfo_.Staff.MaritalStatus;
                            IsExist_Staffs.LastEducation = TeacherInfo_.Staff.LastEducation;
                            IsExist_Staffs.CurrentEducation = TeacherInfo_.Staff.CurrentEducation;
                            IsExist_Staffs.Gender = TeacherInfo_.Staff.Gender;
                            IsExist_Staffs.HomePhone = TeacherInfo_.Staff.HomePhone;
                            IsExist_Staffs.Mobile = TeacherInfo_.Staff.Mobile;
                            IsExist_Staffs.GuardianPhone = TeacherInfo_.Staff.GuardianPhone;
                            IsExist_Staffs.Email = TeacherInfo_.Staff.Email;
                            IsExist_Staffs.CurrentAddress = TeacherInfo_.Staff.CurrentAddress;
                            IsExist_Staffs.PermanentAddress = TeacherInfo_.Staff.PermanentAddress;
                            IsExist_Staffs.StaffJamiaCode = TeacherInfo_.Staff.StaffJamiaCode;
                            IsExist_Staffs.StaffProfilePictureURL = TeacherInfo_.Staff.StaffProfilePictureURL;
                            context.SaveChanges();
                            Id = TeacherInfo_.StafInfoID;
                            ReturnType = 2;
                            return ReturnType;
                        }
                    }
                }
                else if (TabType == 2)
                {
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var IsExist_StafInterestDetails = context.StafInterestDetails.Where(x => x.StaffID == TeacherInfo_.StafInfoID).FirstOrDefault();

                        var IsExist_StafEducationalDetails = context.StafEducationalDetails.Where(x => x.StaffID == TeacherInfo_.StafInfoID).ToList();
                        var IsExist_StafReligionInstDetails = context.StafReligionInstDetails.Where(x => x.StaffID == TeacherInfo_.StafInfoID).ToList();
                        var IsExist_StafTeachingExpertiseDetails = context.StafTeachingExpertiseDetails.Where(x => x.StaffID == TeacherInfo_.StafInfoID).ToList();
                        var IsExist_StafLanguageExpertDetails = context.StafLanguageExpertDetails.Where(x => x.StaffID == TeacherInfo_.StafInfoID).ToList();
                        var IsExist_StafCourseExpertiseDetails = context.StafCourseExpertiseDetails.Where(x => x.StaffID == TeacherInfo_.StafInfoID).ToList();
                        var IsExist_StafBookReadDetails = context.StafBookReadDetails.Where(x => x.StaffID == TeacherInfo_.StafInfoID).ToList();

                        if (IsExist_StafInterestDetails == null)
                        {
                            TeacherInfo_.StafInterestDetail.CreatedAt = DateTime.Now;
                            TeacherInfo_.StafInterestDetail.CreatedBy = UserId;
                            TeacherInfo_.StafInterestDetail.StaffID = TeacherInfo_.StafInfoID;

                            context.StafInterestDetails.Add(TeacherInfo_.StafInterestDetail);
                            context.SaveChanges();
                            ReturnType = 1;
                        }
                        else
                        {
                            IsExist_StafInterestDetails.ModifiedAt = DateTime.Now;
                            IsExist_StafInterestDetails.ModifiedBy = UserId;
                            IsExist_StafInterestDetails.AnyAcademicActivity = TeacherInfo_.StafInterestDetail.AnyAcademicActivity;
                            IsExist_StafInterestDetails.AnyAcademicTrend = TeacherInfo_.StafInterestDetail.AnyAcademicTrend;
                            IsExist_StafInterestDetails.AnyIdealPerson = TeacherInfo_.StafInterestDetail.AnyIdealPerson;
                            IsExist_StafInterestDetails.AnyReligiousTrend = TeacherInfo_.StafInterestDetail.AnyReligiousTrend;
                            IsExist_StafInterestDetails.ConnectedAnyGroup = TeacherInfo_.StafInterestDetail.ConnectedAnyGroup;
                            IsExist_StafInterestDetails.DescAboutLife = TeacherInfo_.StafInterestDetail.DescAboutLife;
                            IsExist_StafInterestDetails.FavWorks = TeacherInfo_.StafInterestDetail.FavWorks;
                            IsExist_StafInterestDetails.OtherComments = TeacherInfo_.StafInterestDetail.OtherComments;
                            IsExist_StafInterestDetails.FollowAnyGuider = TeacherInfo_.StafInterestDetail.FollowAnyGuider;
                            IsExist_StafInterestDetails.NizamOWalyatFaqya = TeacherInfo_.StafInterestDetail.NizamOWalyatFaqya;
                            IsExist_StafInterestDetails.PersonalityFeathers = TeacherInfo_.StafInterestDetail.PersonalityFeathers;
                            context.SaveChanges();
                            ReturnType = 2;
                        }
                        if (IsExist_StafEducationalDetails == null)
                        {
                            for (int i = 0; i < TeacherInfo_.StafEducationalDetail.Count; i++)
                            {
                                TeacherInfo_.StafEducationalDetail[i].StaffID = TeacherInfo_.StafInterestDetail.StaffID;
                                TeacherInfo_.StafEducationalDetail[i].CreatedAt = DateTime.Now;
                                TeacherInfo_.StafEducationalDetail[i].CreatedBy = UserId;
                                context.StafEducationalDetails.Add(TeacherInfo_.StafEducationalDetail[i]);
                                context.SaveChanges();
                            }
                        }
                        else
                        {
                            for (int i = 0; i < TeacherInfo_.StafEducationalDetail.Count; i++)
                            {
                                if (TeacherInfo_.StafEducationalDetail[i].EduDetID != 0)
                                {
                                    int IsExist_id = TeacherInfo_.StafEducationalDetail[i].EduDetID;
                                    var IsExist_ = context.StafEducationalDetails.Where(x => x.EduDetID == IsExist_id).FirstOrDefault();
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.InstitutionName = TeacherInfo_.StafEducationalDetail[i].InstitutionName;
                                    IsExist_.YearsOfStudy = TeacherInfo_.StafEducationalDetail[i].YearsOfStudy;
                                    context.SaveChanges();
                                }
                                else
                                {
                                    TeacherInfo_.StafEducationalDetail[i].StaffID = TeacherInfo_.StafInfoID;
                                    TeacherInfo_.StafEducationalDetail[i].CreatedAt = DateTime.Now;
                                    TeacherInfo_.StafEducationalDetail[i].CreatedBy = UserId;
                                    context.StafEducationalDetails.Add(TeacherInfo_.StafEducationalDetail[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                        if (IsExist_StafReligionInstDetails == null)
                        {
                            for (int i = 0; i < TeacherInfo_.StafReligionInstDetail.Count; i++)
                            {
                                if (TeacherInfo_.StafReligionInstDetail.Count != 0)
                                {
                                    TeacherInfo_.StafReligionInstDetail[i].StaffID = TeacherInfo_.StafInterestDetail.StaffID;
                                    TeacherInfo_.StafReligionInstDetail[i].CreatedAt = DateTime.Now;
                                    TeacherInfo_.StafReligionInstDetail[i].CreatedBy = UserId;
                                    context.StafReligionInstDetails.Add(TeacherInfo_.StafReligionInstDetail[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < TeacherInfo_.StafReligionInstDetail.Count; i++)
                            {
                                if (TeacherInfo_.StafReligionInstDetail[i].StafRelDetID != 0)
                                {
                                    int IsExist_id = TeacherInfo_.StafReligionInstDetail[i].StafRelDetID;
                                    var IsExist_ = context.StafReligionInstDetails.Where(x => x.StafRelDetID == IsExist_id).FirstOrDefault();
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.MadarsaName = TeacherInfo_.StafReligionInstDetail[i].MadarsaName;
                                    IsExist_.ProfessorName = TeacherInfo_.StafReligionInstDetail[i].ProfessorName;
                                    IsExist_.Lessons = TeacherInfo_.StafReligionInstDetail[i].Lessons;
                                    IsExist_.ProfessorName = TeacherInfo_.StafReligionInstDetail[i].ProfessorName;
                                    IsExist_.YearsOfPass = TeacherInfo_.StafReligionInstDetail[i].YearsOfPass;
                                    context.SaveChanges();
                                }
                                else
                                {
                                    if (TeacherInfo_.StafReligionInstDetail.Count != 0)
                                    {
                                        TeacherInfo_.StafReligionInstDetail[i].StaffID = TeacherInfo_.StafInfoID;
                                        TeacherInfo_.StafReligionInstDetail[i].CreatedAt = DateTime.Now;
                                        TeacherInfo_.StafReligionInstDetail[i].CreatedBy = UserId;
                                        context.StafReligionInstDetails.Add(TeacherInfo_.StafReligionInstDetail[i]);
                                        context.SaveChanges();
                                    }
                                }
                            }
                        }

                        if (IsExist_StafTeachingExpertiseDetails == null)
                        {
                            for (int i = 0; i < TeacherInfo_.StafTeachingExpertiseDetail.Count; i++)
                            {
                                if (TeacherInfo_.StafTeachingExpertiseDetail.Count != 0)
                                {
                                    TeacherInfo_.StafTeachingExpertiseDetail[i].StaffID = TeacherInfo_.StafInterestDetail.StaffID;
                                    TeacherInfo_.StafTeachingExpertiseDetail[i].CreatedAt = DateTime.Now;
                                    TeacherInfo_.StafTeachingExpertiseDetail[i].CreatedBy = UserId;
                                    context.StafTeachingExpertiseDetails.Add(TeacherInfo_.StafTeachingExpertiseDetail[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < TeacherInfo_.StafTeachingExpertiseDetail.Count; i++)
                            {
                                if (TeacherInfo_.StafTeachingExpertiseDetail[i].StafTeachDetID != 0)
                                {
                                    int IsExist_id = TeacherInfo_.StafTeachingExpertiseDetail[i].StafTeachDetID;
                                    var IsExist_ = context.StafTeachingExpertiseDetails.Where(x => x.StafTeachDetID == IsExist_id).FirstOrDefault();
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.InstitutionName = TeacherInfo_.StafTeachingExpertiseDetail[i].InstitutionName;
                                    IsExist_.Lesson = TeacherInfo_.StafTeachingExpertiseDetail[i].Lesson;
                                    IsExist_.AnyOtherExperience = TeacherInfo_.StafTeachingExpertiseDetail[i].AnyOtherExperience;
                                    IsExist_.BookName = TeacherInfo_.StafTeachingExpertiseDetail[i].BookName;
                                    IsExist_.YearsOfExperience = TeacherInfo_.StafTeachingExpertiseDetail[i].YearsOfExperience;

                                    context.SaveChanges();
                                }
                                else
                                {
                                    if (TeacherInfo_.StafTeachingExpertiseDetail.Count != 0)
                                    {
                                        TeacherInfo_.StafTeachingExpertiseDetail[i].StaffID = TeacherInfo_.StafInfoID;
                                        TeacherInfo_.StafTeachingExpertiseDetail[i].CreatedAt = DateTime.Now;
                                        TeacherInfo_.StafTeachingExpertiseDetail[i].CreatedBy = UserId;
                                        context.StafTeachingExpertiseDetails.Add(TeacherInfo_.StafTeachingExpertiseDetail[i]);
                                        context.SaveChanges();
                                    }
                                }
                            }
                        }

                        if (IsExist_StafCourseExpertiseDetails == null)
                        {
                            for (int i = 0; i < TeacherInfo_.StafCourseExpertiseDetail.Count; i++)
                            {
                                TeacherInfo_.StafCourseExpertiseDetail[i].StaffID = TeacherInfo_.StafInterestDetail.StaffID;
                                TeacherInfo_.StafCourseExpertiseDetail[i].CreatedAt = DateTime.Now;
                                TeacherInfo_.StafCourseExpertiseDetail[i].CreatedBy = UserId;
                                context.StafCourseExpertiseDetails.Add(TeacherInfo_.StafCourseExpertiseDetail[i]);
                                context.SaveChanges();
                            }
                        }
                        else
                        {
                            for (int i = 0; i < TeacherInfo_.StafCourseExpertiseDetail.Count; i++)
                            {
                                if (TeacherInfo_.StafCourseExpertiseDetail[i].StafExpDetID != 0)
                                {
                                    int IsExist_id = TeacherInfo_.StafCourseExpertiseDetail[i].StafExpDetID;
                                    var IsExist_ = context.StafCourseExpertiseDetails.Where(x => x.StafExpDetID == IsExist_id).FirstOrDefault();
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.ExpertiseLevel = TeacherInfo_.StafCourseExpertiseDetail[i].ExpertiseLevel;
                                    IsExist_.CourseName = TeacherInfo_.StafCourseExpertiseDetail[i].CourseName;
                                    context.SaveChanges();
                                }
                                else
                                {
                                    if (TeacherInfo_.StafCourseExpertiseDetail.Count != 0)
                                    {
                                        TeacherInfo_.StafCourseExpertiseDetail[i].StaffID = TeacherInfo_.StafInfoID;
                                        TeacherInfo_.StafCourseExpertiseDetail[i].CreatedAt = DateTime.Now;
                                        TeacherInfo_.StafCourseExpertiseDetail[i].CreatedBy = UserId;
                                        context.StafCourseExpertiseDetails.Add(TeacherInfo_.StafCourseExpertiseDetail[i]);
                                        context.SaveChanges();
                                    }
                                }
                            }
                        }
                        if (IsExist_StafBookReadDetails == null)
                        {
                            for (int i = 0; i < TeacherInfo_.StafBookReadDetail.Count; i++)
                            {
                                TeacherInfo_.StafBookReadDetail[i].StaffID = TeacherInfo_.StafInterestDetail.StaffID;
                                TeacherInfo_.StafBookReadDetail[i].CreatedAt = DateTime.Now;
                                TeacherInfo_.StafBookReadDetail[i].CreatedBy = UserId;
                                context.StafBookReadDetails.Add(TeacherInfo_.StafBookReadDetail[i]);
                                context.SaveChanges();
                            }
                        }
                        else
                        {
                            for (int i = 0; i < TeacherInfo_.StafBookReadDetail.Count; i++)
                            {
                                if (TeacherInfo_.StafBookReadDetail[i].StafBookDetID != 0)
                                {
                                    int IsExist_id = TeacherInfo_.StafBookReadDetail[i].StafBookDetID;
                                    var IsExist_ = context.StafBookReadDetails.Where(x => x.StafBookDetID == IsExist_id).FirstOrDefault();
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.AnySpecialLesson = TeacherInfo_.StafBookReadDetail[i].AnySpecialLesson;
                                    IsExist_.AuthorName = TeacherInfo_.StafBookReadDetail[i].AuthorName;
                                    IsExist_.BookName = TeacherInfo_.StafBookReadDetail[i].BookName;
                                    IsExist_.ExpertiseLevel = TeacherInfo_.StafBookReadDetail[i].ExpertiseLevel;
                                    context.SaveChanges();
                                }
                                else
                                {
                                    TeacherInfo_.StafBookReadDetail[i].StaffID = TeacherInfo_.StafInfoID;
                                    TeacherInfo_.StafBookReadDetail[i].CreatedAt = DateTime.Now;
                                    TeacherInfo_.StafBookReadDetail[i].CreatedBy = UserId;
                                    context.StafBookReadDetails.Add(TeacherInfo_.StafBookReadDetail[i]);
                                    context.SaveChanges();
                                }
                            }
                        }

                        if (IsExist_StafLanguageExpertDetails == null)
                        {
                            for (int i = 0; i < TeacherInfo_.StafLanguageExpertDetail.Count; i++)
                            {
                                TeacherInfo_.StafLanguageExpertDetail[i].StaffID = TeacherInfo_.StafInterestDetail.StaffID;
                                TeacherInfo_.StafLanguageExpertDetail[i].CreatedAt = DateTime.Now;
                                TeacherInfo_.StafLanguageExpertDetail[i].CreatedBy = UserId;
                                context.StafLanguageExpertDetails.Add(TeacherInfo_.StafLanguageExpertDetail[i]);
                                context.SaveChanges();
                            }
                        }
                        else
                        {
                            for (int i = 0; i < TeacherInfo_.StafLanguageExpertDetail.Count; i++)
                            {
                                if (TeacherInfo_.StafLanguageExpertDetail[i].StafLangDetID != 0)
                                {
                                    int IsExist_id = TeacherInfo_.StafLanguageExpertDetail[i].StafLangDetID;
                                    var IsExist_ = context.StafLanguageExpertDetails.Where(x => x.StafLangDetID == IsExist_id).FirstOrDefault();
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.LanguageName = TeacherInfo_.StafLanguageExpertDetail[i].LanguageName;
                                    IsExist_.ExpertiseLevel = TeacherInfo_.StafLanguageExpertDetail[i].ExpertiseLevel;
                                    context.SaveChanges();
                                }
                                else
                                {
                                    if (TeacherInfo_.StafLanguageExpertDetail.Count != 0)
                                    {
                                        TeacherInfo_.StafLanguageExpertDetail[i].StaffID = TeacherInfo_.StafInfoID;
                                        TeacherInfo_.StafLanguageExpertDetail[i].CreatedAt = DateTime.Now;
                                        TeacherInfo_.StafLanguageExpertDetail[i].CreatedBy = UserId;
                                        context.StafLanguageExpertDetails.Add(TeacherInfo_.StafLanguageExpertDetail[i]);
                                        context.SaveChanges();
                                    }
                                }
                            }
                        }

                        Id = TeacherInfo_.StafInfoID;
                        return ReturnType;
                    }
                }
                else if (TabType == 3)
                {
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        if (TeacherInfo_.StafHealthSafety.IsAnyDisease == "false") { TeacherInfo_.StafHealthSafety.DiseasesName = ""; }
                        if (TeacherInfo_.StafHealthSafety.IsAnyParentDisease == "false") { TeacherInfo_.StafHealthSafety.ParentDiseasesName = ""; }
                        if (TeacherInfo_.StafHealthSafety.IsAnyFamilyDisease == "false") { TeacherInfo_.StafHealthSafety.FamilyDiseaseName = ""; }

                        var IsExist_StafHealthSafeties = context.StafHealthSafeties.Where(x => x.StaffID == TeacherInfo_.StafInfoID).FirstOrDefault();

                        if (IsExist_StafHealthSafeties == null)
                        {
                            TeacherInfo_.StafHealthSafety.CreatedAt = DateTime.Now;
                            TeacherInfo_.StafHealthSafety.CreatedBy = UserId;
                            TeacherInfo_.StafHealthSafety.StaffID = TeacherInfo_.StafInfoID;
                            context.StafHealthSafeties.Add(TeacherInfo_.StafHealthSafety);
                            context.SaveChanges();
                            ReturnType = 1;
                        }
                        else
                        {
                            IsExist_StafHealthSafeties.ModifiedAt = DateTime.Now;
                            IsExist_StafHealthSafeties.ModifiedBy = UserId;
                            IsExist_StafHealthSafeties.IsAnyDisease = TeacherInfo_.StafHealthSafety.IsAnyDisease;
                            IsExist_StafHealthSafeties.DiseasesName = TeacherInfo_.StafHealthSafety.DiseasesName;
                            IsExist_StafHealthSafeties.IsAnyParentDisease = TeacherInfo_.StafHealthSafety.IsAnyParentDisease;
                            IsExist_StafHealthSafeties.ParentDiseasesName = TeacherInfo_.StafHealthSafety.ParentDiseasesName;
                            IsExist_StafHealthSafeties.IsAnyFamilyDisease = TeacherInfo_.StafHealthSafety.IsAnyFamilyDisease;
                            IsExist_StafHealthSafeties.FamilyDiseaseName = TeacherInfo_.StafHealthSafety.FamilyDiseaseName;
                            context.SaveChanges();
                            ReturnType = 2;
                        }

                        Id = TeacherInfo_.StafInfoID;
                        if (ReturnType == 0) { ReturnType = 2; }
                        return ReturnType;
                    }
                }
                else if (TabType == 4)
                {
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var IsExist_StafIntroducers = context.StafIntroducers.Where(x => x.StaffID == TeacherInfo_.StafInfoID).ToList();
                        var IsExist_StafIntroducerComittments = context.StafIntroducerComittments.Where(x => x.StaffID == TeacherInfo_.StafInfoID).FirstOrDefault();

                        if (IsExist_StafIntroducers.Count == 0)
                        {
                            for (int i = 0; i < TeacherInfo_.StafIntroducer.Count; i++)
                            {
                                if (TeacherInfo_.StafIntroducer.Count != 0)
                                {
                                    if (TeacherInfo_.StafIntroducer[i].IntroducerSign != null)
                                    {
                                        byte[] photo = Convert.FromBase64String(TeacherInfo_.StafIntroducer[i].IntroducerSign);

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
                                        TeacherInfo_.StafIntroducer[i].IntroducerSign = base64ImageRepresentation;
                                    }

                                    TeacherInfo_.StafIntroducer[i].CreatedAt = DateTime.Now;
                                    TeacherInfo_.StafIntroducer[i].CreatedBy = UserId;
                                    TeacherInfo_.StafIntroducer[i].StaffID = TeacherInfo_.StafInfoID;
                                    context.StafIntroducers.Add(TeacherInfo_.StafIntroducer[i]);
                                    context.SaveChanges();
                                    ReturnType = 1;
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < TeacherInfo_.StafIntroducer.Count; i++)
                            {
                                if (TeacherInfo_.StafIntroducer[i].IntroducerSign != IsExist_StafIntroducers[i].IntroducerSign && TeacherInfo_.StafIntroducer[i].IntroducerSign != null)
                                {
                                    byte[] photo = Convert.FromBase64String(TeacherInfo_.StafIntroducer[i].IntroducerSign);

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
                                    TeacherInfo_.StafIntroducer[i].IntroducerSign = base64ImageRepresentation;
                                }
                                IsExist_StafIntroducers[i].ModifiedAt = DateTime.Now;
                                IsExist_StafIntroducers[i].ModifiedBy = UserId;
                                IsExist_StafIntroducers[i].GuardianName = TeacherInfo_.StafIntroducer[i].GuardianName;
                                IsExist_StafIntroducers[i].IntroducerName = TeacherInfo_.StafIntroducer[i].IntroducerName;
                                IsExist_StafIntroducers[i].IntroducerNIC = TeacherInfo_.StafIntroducer[i].IntroducerNIC;
                                IsExist_StafIntroducers[i].Address = TeacherInfo_.StafIntroducer[i].Address;
                                IsExist_StafIntroducers[i].IntroducerSign = TeacherInfo_.StafIntroducer[i].IntroducerSign;
                                context.SaveChanges();
                                ReturnType = 2;
                            }
                        }
                        if (IsExist_StafIntroducerComittments == null)
                        {
                            for (int i = 0; i < TeacherInfo_.StafIntroducer.Count; i++)
                            {
                                TeacherInfo_.StafIntroducerComittment[i].StaffID = TeacherInfo_.StafInfoID;
                                TeacherInfo_.StafIntroducerComittment[i].CreatedAt = DateTime.Now;
                                TeacherInfo_.StafIntroducerComittment[i].CreatedBy = UserId;
                                context.StafIntroducerComittments.Add(TeacherInfo_.StafIntroducerComittment[i]);
                                context.SaveChanges();
                            }
                        }
                        else
                        {
                            for (int i = 0; i < TeacherInfo_.StafIntroducerComittment.Count; i++)
                            {
                                context.StafIntroducerComittments.Where(x => x.StaffID == TeacherInfo_.StafInfoID).ToList().ForEach(x =>
                                {
                                    x.ModifiedAt = DateTime.Now;
                                    x.ModifiedBy = UserId;
                                    x.Description = TeacherInfo_.StafIntroducerComittment[i].Description;
                                    x.Main = TeacherInfo_.StafIntroducerComittment[i].Main;
                                    x.Sakna = TeacherInfo_.StafIntroducerComittment[i].Sakna;
                                    x.Wald = TeacherInfo_.StafIntroducerComittment[i].Wald;
                                    x.Zila = TeacherInfo_.StafIntroducerComittment[i].Zila;
                                });
                                context.SaveChanges();
                            }
                        }
                        Id = TeacherInfo_.StafInfoID;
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

        public new string GetStaffCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetStaffCount().FirstOrDefault();
                    var StuId = "Teach-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.SMS_GetAllStaff_Result> GetAllStaff()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllStaff_Result>();
                    List = context.SMS_GetAllStaff().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.TeacherInfo.TeacherInfo GetStaffbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Staffs = (from a in context.Staffs
                                  where a.StaffID == id
                                  select a).FirstOrDefault();
                    var StafInterestDetails = (from a in context.StafInterestDetails
                                               where a.StaffID == id
                                               select a).FirstOrDefault();
                    var StafHealthSafeties = (from a in context.StafHealthSafeties
                                              where a.StaffID == id
                                              select a).FirstOrDefault();

                    var StafIntroducers = (from a in context.StafIntroducers
                                           where a.StaffID == id
                                           select a).ToList();
                    if (StafIntroducers.Count == 0) { StafIntroducers = null; }

                    var StafIntroducerComittments = (from a in context.StafIntroducerComittments
                                                     where a.StaffID == id
                                                     select a).ToList();
                    if (StafIntroducerComittments.Count == 0) { StafIntroducerComittments = null; }

                    var StafEducationalDetails = (from a in context.StafEducationalDetails
                                                  where a.StaffID == id && a.IsDeleted != true
                                                  select a).ToList();
                    if (StafEducationalDetails.Count == 0) { StafEducationalDetails = null; }

                    var StafReligionInstDetails = (from a in context.StafReligionInstDetails
                                                   where a.StaffID == id && a.IsDeleted != true
                                                   select a).ToList();
                    if (StafReligionInstDetails.Count == 0) { StafReligionInstDetails = null; }

                    var StafTeachingExpertiseDetails = (from a in context.StafTeachingExpertiseDetails
                                                        where a.StaffID == id && a.IsDeleted != true
                                                        select a).ToList();
                    if (StafTeachingExpertiseDetails.Count == 0) { StafTeachingExpertiseDetails = null; }
                    var StafLanguageExpertDetails = (from a in context.StafLanguageExpertDetails
                                                     where a.StaffID == id && a.IsDeleted != true
                                                     select a).ToList();
                    if (StafLanguageExpertDetails.Count == 0) { StafLanguageExpertDetails = null; }
                    var StafBookReadDetails = (from a in context.StafBookReadDetails
                                               where a.StaffID == id && a.IsDeleted != true
                                               select a).ToList();
                    if (StafBookReadDetails.Count == 0) { StafBookReadDetails = null; }

                    var StafCourseExpertiseDetails = (from a in context.StafCourseExpertiseDetails
                                                      where a.StaffID == id && a.IsDeleted != true
                                                      select a).ToList();
                    if (StafCourseExpertiseDetails.Count == 0) { StafCourseExpertiseDetails = null; }
                    var model = new BusinessObject.Module.TeacherInfo.TeacherInfo
                    {
                        Staff = Staffs,
                        StafInterestDetail = StafInterestDetails,
                        StafHealthSafety = StafHealthSafeties,
                        StafIntroducer = StafIntroducers,
                        StafIntroducerComittment = StafIntroducerComittments,
                        StafEducationalDetail = StafEducationalDetails,
                        StafReligionInstDetail = StafReligionInstDetails,
                        StafTeachingExpertiseDetail = StafTeachingExpertiseDetails,
                        StafLanguageExpertDetail = StafLanguageExpertDetails,
                        StafBookReadDetail = StafBookReadDetails,
                        StafCourseExpertiseDetail = StafCourseExpertiseDetails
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

        protected bool DeleteTeacherInfo(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.Staffs.Where(x => x.StaffID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    var IsExist_Account = context.Accounts.Where(x => x.Nic == objitem.NIC && x.AccountNumber != null).FirstOrDefault();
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
                throw;
            }
        }

        protected bool StafEducationalDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.StafEducationalDetails.Where(x => x.EduDetID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected bool StafReligionInstDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.StafReligionInstDetails.Where(x => x.StafRelDetID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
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
                throw;
            }
        }

        protected bool GetFetchByNic(string Nic)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.Staffs.Where(x => x.NIC == Nic && x.IsDeleted != true).FirstOrDefault();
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
                throw;
            }
        }

        public new string InporTeacherInfotDataSet(DataSet ds, int UserId, string Culture)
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
                            var StaffCode = ds.Tables[0].Rows[i][0].ToString();
                            string checkNull = Regex.Replace(StaffCode, @"\s+", "");
                            if (checkNull != "" && checkNull != null)
                            {
                                var StaffCodeCheck = context.Staffs.Where(x => x.StaffCode == StaffCode).ToList();
                                if (StaffCodeCheck.Count == 0)
                                {
                                    Entity.Staff EntyObject = new Entity.Staff();
                                    //EntyObject.StdID = 0;
                                    EntyObject.StaffCode = ds.Tables[0].Rows[i][0].ToString();
                                    EntyObject.StaffJamiaCode = ds.Tables[0].Rows[i][1].ToString();
                                    EntyObject.FirstName = ds.Tables[0].Rows[i][2].ToString();
                                    EntyObject.LastName = ds.Tables[0].Rows[i][3].ToString();
                                    EntyObject.FatherName = ds.Tables[0].Rows[i][4].ToString();
                                    EntyObject.MotherName = ds.Tables[0].Rows[i][5].ToString();
                                    EntyObject.GuardianName = ds.Tables[0].Rows[i][6].ToString();
                                    EntyObject.Dob = string.IsNullOrEmpty(ds.Tables[0].Rows[i][7].ToString()) ? (DateTime?)null : Convert.ToDateTime(ds.Tables[0].Rows[i][7].ToString());
                                    EntyObject.CurrentEducation = ds.Tables[0].Rows[i][8].ToString();
                                    EntyObject.LastEducation = ds.Tables[0].Rows[i][9].ToString();
                                    EntyObject.Nationality = ds.Tables[0].Rows[i][10].ToString();
                                    EntyObject.NIC = ds.Tables[0].Rows[i][11].ToString();
                                    EntyObject.GuardianNic = ds.Tables[0].Rows[i][12].ToString();
                                    EntyObject.MaritalStatus = ds.Tables[0].Rows[i][13].ToString();
                                    EntyObject.HomePhone = ds.Tables[0].Rows[i][14].ToString();
                                    EntyObject.Mobile = ds.Tables[0].Rows[i][15].ToString();
                                    EntyObject.GuardianPhone = ds.Tables[0].Rows[i][16].ToString();
                                    EntyObject.EmergencyPhone = ds.Tables[0].Rows[i][17].ToString();
                                    EntyObject.Email = ds.Tables[0].Rows[i][18].ToString();
                                    EntyObject.CurrentAddress = ds.Tables[0].Rows[i][19].ToString();
                                    EntyObject.PermanentAddress = ds.Tables[0].Rows[i][20].ToString();
                                    EntyObject.CreatedAt = DateTime.Now;
                                    EntyObject.CreatedBy = UserId;
                                    EntyObject.IsDeleted = false;
                                    EntyObject.IsActive = true;
                                    EntyObject.StafTypeID = 1;
                                    context.Staffs.Add(EntyObject);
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
                //
            }
        }
    }
}
using BusinessObject.Module.StudentInfo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace DataAccess.Module.StudentInfo
{
    public class StudentInfo : DataAccess.Base
    {
        private int ReturnType;

        protected int UpdateStudentInfos(BusinessObject.Module.StudentInfo.StudentInfo StudentInfo_, int UserId, out int Id)
        {
            try
            {
                int TabType = Convert.ToInt32(StudentInfo_.TabType);
                if (TabType == 1)
                {
                    if (!string.IsNullOrEmpty(StudentInfo_.PictureSrc))
                    {
                        string[] imageUrl;
                        imageUrl = StudentInfo_.PictureSrc.Split(',');
                        string[] imageUrlSplit = imageUrl[0].Split(':', '/', ';');
                        byte[] data = Convert.FromBase64String(imageUrl[1]);
                        var path = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "ProfilePicture/";
                        var fileName = DateTime.Now.ToString("ddMMyyyHmmss") + '.' + imageUrlSplit[2];
                        if (!System.IO.Directory.Exists(path))
                        {
                            System.IO.Directory.CreateDirectory(path);
                        }
                        System.IO.File.WriteAllBytes(path + fileName, data);
                        StudentInfo_.Student.StdProfilePictureURL = "/Files/ProfilePicture/" + fileName;
                    }

                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var IsExist_Students = context.Students.Where(x => x.StdID == StudentInfo_.StdInfoID).FirstOrDefault();
                        var IsExist_NIC = context.Students.Where(x => x.NIC == StudentInfo_.Student.NIC && x.NIC != null).FirstOrDefault();
                        if (IsExist_Students == null)
                        {
                            if (IsExist_NIC != null && StudentInfo_.Student.StdID == 0)
                            {
                                Id = -1;
                                return Id; // for NIC Exist
                            }
                            // for Add
                            StudentInfo_.Student.CreatedAt = DateTime.Now;
                            StudentInfo_.Student.CreatedBy = UserId;
                            StudentInfo_.Student.IsDeleted = false;
                            StudentInfo_.Student.IsActive = true;
                            context.Students.Add(StudentInfo_.Student);
                            context.SaveChanges();
                            Id = StudentInfo_.Student.StdID;
                            ReturnType = 1;
                            return ReturnType;
                        }
                        else
                        {
                            // for Update
                            IsExist_Students.ModifiedAt = DateTime.Now;
                            IsExist_Students.ModifiedBy = UserId;
                            IsExist_Students.Nationality = StudentInfo_.Student.Nationality;
                            IsExist_Students.Name = StudentInfo_.Student.Name;
                            IsExist_Students.FamilyName = StudentInfo_.Student.FamilyName;
                            IsExist_Students.Dob = StudentInfo_.Student.Dob;
                            IsExist_Students.FatherName = StudentInfo_.Student.FatherName;
                            IsExist_Students.MotherName = StudentInfo_.Student.MotherName;
                            IsExist_Students.Bform = StudentInfo_.Student.MotherName;
                            IsExist_Students.MaritalStatus = StudentInfo_.Student.MotherName;
                            IsExist_Students.GuardianName = StudentInfo_.Student.GuardianName;
                            IsExist_Students.LastEducation = StudentInfo_.Student.LastEducation;
                            IsExist_Students.LastInstitutionName = StudentInfo_.Student.LastInstitutionName;
                            IsExist_Students.LastPassMarks = StudentInfo_.Student.LastPassMarks;
                            IsExist_Students.NIC = StudentInfo_.Student.NIC;
                            IsExist_Students.FatherNic = StudentInfo_.Student.FatherNic;
                            IsExist_Students.HomePhone = StudentInfo_.Student.HomePhone;
                            IsExist_Students.Mobile = StudentInfo_.Student.Mobile;
                            IsExist_Students.Bform = StudentInfo_.Student.Bform;
                            IsExist_Students.MaritalStatus = StudentInfo_.Student.MaritalStatus;
                            IsExist_Students.GuardianPhone = StudentInfo_.Student.GuardianPhone;
                            IsExist_Students.EmergencyPhone = StudentInfo_.Student.EmergencyPhone;
                            IsExist_Students.Email = StudentInfo_.Student.Email;
                            IsExist_Students.CurrentAddress = StudentInfo_.Student.CurrentAddress;
                            IsExist_Students.PermanentAddress = StudentInfo_.Student.PermanentAddress;
                            IsExist_Students.StdProfilePictureURL = StudentInfo_.Student.StdProfilePictureURL != null ? StudentInfo_.Student.StdProfilePictureURL : IsExist_Students.StdProfilePictureURL;
                            IsExist_Students.SerialNumber = StudentInfo_.Student.SerialNumber;
                            IsExist_Students.CurrentClass = StudentInfo_.Student.CurrentClass;
                            IsExist_Students.CurrentStatus = StudentInfo_.Student.CurrentStatus;
                            IsExist_Students.ProvinceID = StudentInfo_.Student.ProvinceID;
                            IsExist_Students.CityID = StudentInfo_.Student.CityID;
                            IsExist_Students.StdCode = StudentInfo_.Student.StdCode;
                            IsExist_Students.PlaceofBirth = StudentInfo_.Student.PlaceofBirth;
                            IsExist_Students.AdmissionFee = StudentInfo_.Student.AdmissionFee;
                            IsExist_Students.IdentityMark = StudentInfo_.Student.IdentityMark;
                            IsExist_Students.Remarks = StudentInfo_.Student.Remarks;
                            IsExist_Students.JamiaLeavingDate = StudentInfo_.Student.JamiaLeavingDate;
                            IsExist_Students.AdmissionDate = StudentInfo_.Student.AdmissionDate;
                            context.SaveChanges();
                            Id = StudentInfo_.StdInfoID;
                            ReturnType = 2;
                            return ReturnType;
                            // For Student Update
                        }
                    }
                }
                else if (TabType == 2)
                {
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var IsExist_StdParentDetails = context.StdParentDetails.Where(x => x.StdID == StudentInfo_.StdInfoID).FirstOrDefault();
                        var IsExist_StdFamilyDetails = context.StdFamilyDetails.Where(x => x.StdID == StudentInfo_.StdInfoID).ToList();
                        var IsExist_StdFamilyFamDetails = context.StdFamilyFamDetails.Where(x => x.StdID == StudentInfo_.StdInfoID).ToList();
                        var IsExist_StdFamilyScholarDetails = context.StdFamilyScholarDetails.Where(x => x.StdID == StudentInfo_.StdInfoID).ToList();

                        if (IsExist_StdParentDetails == null)
                        {
                            StudentInfo_.StdParentDetail.StdID = StudentInfo_.StdInfoID;
                            StudentInfo_.StdParentDetail.CreatedAt = DateTime.Now;
                            StudentInfo_.StdParentDetail.CreatedBy = UserId;
                            context.StdParentDetails.Add(StudentInfo_.StdParentDetail);
                            context.SaveChanges();
                            ReturnType = 1;
                        }
                        else
                        {
                            IsExist_StdParentDetails.ModifiedAt = DateTime.Now;
                            IsExist_StdParentDetails.ModifiedBy = UserId;
                            IsExist_StdParentDetails.IsParentAlive = StudentInfo_.StdParentDetail.IsParentAlive;
                            IsExist_StdParentDetails.ParCultureStatus = StudentInfo_.StdParentDetail.ParCultureStatus;
                            IsExist_StdParentDetails.ParEducation = StudentInfo_.StdParentDetail.ParEducation;
                            IsExist_StdParentDetails.ParFinancialStatus = StudentInfo_.StdParentDetail.ParFinancialStatus;
                            IsExist_StdParentDetails.ParProfession = StudentInfo_.StdParentDetail.ParProfession;
                            IsExist_StdParentDetails.TotFamilyMembers = StudentInfo_.StdParentDetail.TotFamilyMembers;
                            IsExist_StdParentDetails.ParReligionStatus = StudentInfo_.StdParentDetail.ParReligionStatus;
                            context.SaveChanges();
                        }
                        if (IsExist_StdFamilyDetails == null)
                        {
                            for (int i = 0; i < StudentInfo_.StdFamilyDetail.Count; i++)
                            {
                                if (StudentInfo_.StdFamilyDetail[i].Relation != null || StudentInfo_.StdFamilyDetail[i].RelativeContact != null || StudentInfo_.StdFamilyDetail[i].RelativeName != null)
                                {
                                    StudentInfo_.StdFamilyDetail[i].StdID = StudentInfo_.StdInfoID;
                                    StudentInfo_.StdFamilyDetail[i].CreatedAt = DateTime.Now;
                                    StudentInfo_.StdFamilyDetail[i].CreatedBy = UserId;
                                    context.StdFamilyDetails.Add(StudentInfo_.StdFamilyDetail[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < StudentInfo_.StdFamilyDetail.Count; i++)
                            {
                                if (StudentInfo_.StdFamilyDetail[i].FamDetID != 0)
                                {
                                    int IsExist_id = StudentInfo_.StdFamilyDetail[i].FamDetID;
                                    var IsExist_ = context.StdFamilyDetails.Where(x => x.FamDetID == IsExist_id).FirstOrDefault();
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.Relation = StudentInfo_.StdFamilyDetail[i].Relation;
                                    IsExist_.RelativeContact = StudentInfo_.StdFamilyDetail[i].RelativeContact;
                                    IsExist_.RelativeName = StudentInfo_.StdFamilyDetail[i].RelativeName;
                                    context.SaveChanges();
                                }
                                else
                                {
                                    if (StudentInfo_.StdFamilyDetail[i].Relation != null || StudentInfo_.StdFamilyDetail[i].RelativeContact != null || StudentInfo_.StdFamilyDetail[i].RelativeName != null)
                                    {
                                        StudentInfo_.StdFamilyDetail[i].StdID = StudentInfo_.StdInfoID;
                                        StudentInfo_.StdFamilyDetail[i].CreatedAt = DateTime.Now;
                                        StudentInfo_.StdFamilyDetail[i].CreatedBy = UserId;
                                        context.StdFamilyDetails.Add(StudentInfo_.StdFamilyDetail[i]);
                                        context.SaveChanges();
                                    }
                                }
                            }
                        }
                        if (IsExist_StdFamilyFamDetails == null)
                        {
                            for (int i = 0; i < StudentInfo_.StdFamilyFamDetail.Count; i++)
                            {
                                if (StudentInfo_.StdFamilyFamDetail[i].FamRelation != null || StudentInfo_.StdFamilyFamDetail[i].FamRelativeContact != null || StudentInfo_.StdFamilyFamDetail[i].FamRelativeName != null)
                                {
                                    StudentInfo_.StdFamilyFamDetail[i].StdID = StudentInfo_.StdInfoID;
                                    StudentInfo_.StdFamilyFamDetail[i].CreatedAt = DateTime.Now;
                                    StudentInfo_.StdFamilyFamDetail[i].CreatedBy = UserId;
                                    context.StdFamilyFamDetails.Add(StudentInfo_.StdFamilyFamDetail[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < StudentInfo_.StdFamilyFamDetail.Count; i++)
                            {
                                if (StudentInfo_.StdFamilyFamDetail[i].FamousDetID != 0)
                                {
                                    int IsExist_id = StudentInfo_.StdFamilyFamDetail[i].FamousDetID;
                                    var IsExist_ = context.StdFamilyFamDetails.Where(x => x.FamousDetID == IsExist_id).FirstOrDefault();
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.FamRelation = StudentInfo_.StdFamilyFamDetail[i].FamRelation;
                                    IsExist_.FamRelativeContact = StudentInfo_.StdFamilyFamDetail[i].FamRelativeContact;
                                    IsExist_.FamRelativeName = StudentInfo_.StdFamilyFamDetail[i].FamRelativeName;
                                    context.SaveChanges();
                                }
                                else
                                {
                                    if (StudentInfo_.StdFamilyFamDetail[i].FamRelation != null || StudentInfo_.StdFamilyFamDetail[i].FamRelativeContact != null || StudentInfo_.StdFamilyFamDetail[i].FamRelativeName != null)
                                    {
                                        StudentInfo_.StdFamilyFamDetail[i].StdID = StudentInfo_.StdInfoID;
                                        StudentInfo_.StdFamilyFamDetail[i].CreatedAt = DateTime.Now;
                                        StudentInfo_.StdFamilyFamDetail[i].CreatedBy = UserId;
                                        context.StdFamilyFamDetails.Add(StudentInfo_.StdFamilyFamDetail[i]);
                                        context.SaveChanges();
                                    }
                                }
                            }
                        }

                        if (IsExist_StdFamilyScholarDetails == null)
                        {
                            for (int i = 0; i < StudentInfo_.StdFamilyScholarDetail.Count; i++)
                            {
                                if (StudentInfo_.StdFamilyScholarDetail[i].ScholarRelation != null || StudentInfo_.StdFamilyScholarDetail[i].ScholarRelativeContact != null || StudentInfo_.StdFamilyScholarDetail[i].ScholarRelativeName != null)
                                {
                                    StudentInfo_.StdFamilyScholarDetail[i].StdID = StudentInfo_.StdInfoID;
                                    StudentInfo_.StdFamilyScholarDetail[i].CreatedAt = DateTime.Now;
                                    StudentInfo_.StdFamilyScholarDetail[i].CreatedBy = UserId;
                                    context.StdFamilyScholarDetails.Add(StudentInfo_.StdFamilyScholarDetail[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < StudentInfo_.StdFamilyScholarDetail.Count; i++)
                            {
                                if (StudentInfo_.StdFamilyScholarDetail[i].ScholarDetailID != 0)
                                {
                                    int IsExist_id = StudentInfo_.StdFamilyScholarDetail[i].ScholarDetailID;
                                    var IsExist_ = context.StdFamilyScholarDetails.Where(x => x.ScholarDetailID == IsExist_id).FirstOrDefault();
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.ScholarRelation = StudentInfo_.StdFamilyScholarDetail[i].ScholarRelation;
                                    IsExist_.ScholarRelativeContact = StudentInfo_.StdFamilyScholarDetail[i].ScholarRelativeContact;
                                    IsExist_.ScholarRelativeName = StudentInfo_.StdFamilyScholarDetail[i].ScholarRelativeName;
                                    context.SaveChanges();
                                }
                                else
                                {
                                    if (StudentInfo_.StdFamilyScholarDetail[i].ScholarRelation != null || StudentInfo_.StdFamilyScholarDetail[i].ScholarRelativeContact != null || StudentInfo_.StdFamilyScholarDetail[i].ScholarRelativeName != null)
                                    {
                                        StudentInfo_.StdFamilyScholarDetail[i].StdID = StudentInfo_.StdInfoID;
                                        StudentInfo_.StdFamilyScholarDetail[i].CreatedAt = DateTime.Now;
                                        StudentInfo_.StdFamilyScholarDetail[i].CreatedBy = UserId;
                                        context.StdFamilyScholarDetails.Add(StudentInfo_.StdFamilyScholarDetail[i]);
                                        context.SaveChanges();
                                    }
                                }
                            }
                        }

                        Id = StudentInfo_.StdInfoID;
                        if (ReturnType == 0) { ReturnType = 2; }
                        return ReturnType;
                    }
                }
                else if (TabType == 3)
                {
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var IsExist_StdEducationalDetails = context.StdEducationalDetails.Where(x => x.StdID == StudentInfo_.StdInfoID).FirstOrDefault();

                        if (IsExist_StdEducationalDetails == null)
                        {// for Add
                            StudentInfo_.StdEducationalDetail.StdID = StudentInfo_.StdInfoID;
                            StudentInfo_.StdEducationalDetail.CreatedAt = DateTime.Now;
                            StudentInfo_.StdEducationalDetail.CreatedBy = UserId;
                            context.StdEducationalDetails.Add(StudentInfo_.StdEducationalDetail);
                            context.SaveChanges();
                            Id = StudentInfo_.StdInfoID;
                            ReturnType = 1;
                            return ReturnType;
                        }
                        else
                        {
                            // for Update
                            IsExist_StdEducationalDetails.ModifiedAt = DateTime.Now;
                            IsExist_StdEducationalDetails.ModifiedBy = UserId;
                            IsExist_StdEducationalDetails.InterstInAnyArticle = StudentInfo_.StdEducationalDetail.InterstInAnyArticle;
                            IsExist_StdEducationalDetails.NamesOfBookRead = StudentInfo_.StdEducationalDetail.NamesOfBookRead;
                            IsExist_StdEducationalDetails.NameOfLanguagesMastered = StudentInfo_.StdEducationalDetail.NameOfLanguagesMastered;
                            IsExist_StdEducationalDetails.MotherTongue = StudentInfo_.StdEducationalDetail.MotherTongue;
                            IsExist_StdEducationalDetails.LevelWantToStudy = StudentInfo_.StdEducationalDetail.LevelWantToStudy;
                            IsExist_StdEducationalDetails.InterestInReadQuran = StudentInfo_.StdEducationalDetail.InterestInReadQuran;
                            IsExist_StdEducationalDetails.InterestInWork = StudentInfo_.StdEducationalDetail.InterestInWork;
                            IsExist_StdEducationalDetails.InterestInComputer = StudentInfo_.StdEducationalDetail.InterestInComputer;
                            IsExist_StdEducationalDetails.ReasonToReligionEduction = StudentInfo_.StdEducationalDetail.ReasonToReligionEduction;
                            IsExist_StdEducationalDetails.ReasonToChoseThisInstitude = StudentInfo_.StdEducationalDetail.ReasonToChoseThisInstitude;
                            IsExist_StdEducationalDetails.IdealPerson = StudentInfo_.StdEducationalDetail.IdealPerson;
                            IsExist_StdEducationalDetails.WhichPersonImitation = StudentInfo_.StdEducationalDetail.WhichPersonImitation;
                            IsExist_StdEducationalDetails.InterstInAnyArticle = StudentInfo_.StdEducationalDetail.InterstInAnyArticle;
                            IsExist_StdEducationalDetails.FamiliarWithIslamicRevolution = StudentInfo_.StdEducationalDetail.FamiliarWithIslamicRevolution;
                            IsExist_StdEducationalDetails.WhatYouLikeToBeInFuture = StudentInfo_.StdEducationalDetail.WhatYouLikeToBeInFuture;
                            context.SaveChanges();
                            Id = StudentInfo_.StdInfoID;
                            ReturnType = 2;
                            return ReturnType;
                            // For Student Update
                        }
                    }
                }
                else if (TabType == 4)
                {
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var IsExist_StdInterestDetails = context.StdInterestDetails.Where(x => x.StdID == StudentInfo_.StdInfoID).FirstOrDefault();
                        var IsExist_StdReligionInstDetails = context.StdReligionInstDetails.Where(x => x.StdID == StudentInfo_.StdInfoID).FirstOrDefault();

                        if (IsExist_StdInterestDetails == null)
                        {// for Add
                            StudentInfo_.StdInterestDetail.StdID = StudentInfo_.StdInfoID;
                            StudentInfo_.StdInterestDetail.CreatedAt = DateTime.Now;
                            StudentInfo_.StdInterestDetail.CreatedBy = UserId;
                            context.StdInterestDetails.Add(StudentInfo_.StdInterestDetail);
                            context.SaveChanges();
                            ReturnType = 1;
                        }
                        else
                        {
                            // for Update
                            IsExist_StdInterestDetails.ModifiedAt = DateTime.Now;
                            IsExist_StdInterestDetails.ModifiedBy = UserId;
                            IsExist_StdInterestDetails.IsExercise = StudentInfo_.StdInterestDetail.IsExercise;
                            IsExist_StdInterestDetails.FavSports = StudentInfo_.StdInterestDetail.FavSports;
                            IsExist_StdInterestDetails.FollowAnyOrganizationParty = StudentInfo_.StdInterestDetail.FollowAnyOrganizationParty;
                            IsExist_StdInterestDetails.Activities = StudentInfo_.StdInterestDetail.Activities;
                            IsExist_StdInterestDetails.AttendNamazJuma = StudentInfo_.StdInterestDetail.AttendNamazJuma;
                            IsExist_StdInterestDetails.DescAboutLife = StudentInfo_.StdInterestDetail.DescAboutLife;
                            context.SaveChanges();
                            ReturnType = 2;
                            // For Student Update
                        }
                        if (IsExist_StdReligionInstDetails == null)
                        {
                            for (int i = 0; i < StudentInfo_.StdReligionInstDetail.Count; i++)
                            {
                                if (StudentInfo_.StdReligionInstDetail[i].MadarsaName != null || StudentInfo_.StdReligionInstDetail[i].YearsOfPass != null)
                                {
                                    StudentInfo_.StdReligionInstDetail[i].StdID = StudentInfo_.StdInfoID;
                                    StudentInfo_.StdReligionInstDetail[i].CreatedAt = DateTime.Now;
                                    StudentInfo_.StdReligionInstDetail[i].CreatedBy = UserId;
                                    context.StdReligionInstDetails.Add(StudentInfo_.StdReligionInstDetail[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < StudentInfo_.StdReligionInstDetail.Count; i++)
                            {
                                if (StudentInfo_.StdReligionInstDetail[i].StdRelDetID != 0)
                                {
                                    int IsExist_id = StudentInfo_.StdReligionInstDetail[i].StdRelDetID;
                                    var IsExist_ = context.StdReligionInstDetails.Where(x => x.StdRelDetID == IsExist_id).FirstOrDefault();
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.MadarsaName = StudentInfo_.StdReligionInstDetail[i].MadarsaName;
                                    IsExist_.YearsOfPass = StudentInfo_.StdReligionInstDetail[i].YearsOfPass;
                                    context.SaveChanges();
                                }
                                else
                                {
                                    if (StudentInfo_.StdReligionInstDetail[i].MadarsaName != null || StudentInfo_.StdReligionInstDetail[i].YearsOfPass != null)
                                    {
                                        StudentInfo_.StdReligionInstDetail[i].StdID = StudentInfo_.StdInfoID;
                                        StudentInfo_.StdReligionInstDetail[i].CreatedAt = DateTime.Now;
                                        StudentInfo_.StdReligionInstDetail[i].CreatedBy = UserId;
                                        context.StdReligionInstDetails.Add(StudentInfo_.StdReligionInstDetail[i]);
                                        context.SaveChanges();
                                    }
                                }

                                context.SaveChanges();
                            }
                        }

                        Id = StudentInfo_.StdInfoID;
                        if (ReturnType == 0) { ReturnType = 2; }
                        return ReturnType;
                    }
                }
                else if (TabType == 5)
                {
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var IsExist_StdForeignTravelDetails = context.StdForeignTravelDetails.Where(x => x.StdID == StudentInfo_.StdInfoID).FirstOrDefault();
                        var IsExist_StdHealthSafeties = context.StdHealthSafeties.Where(x => x.StdID == StudentInfo_.StdInfoID).FirstOrDefault();

                        if (IsExist_StdForeignTravelDetails == null)
                        {
                            // for Add
                            StudentInfo_.StdForeignTravelDetail.CreatedAt = DateTime.Now;
                            StudentInfo_.StdForeignTravelDetail.CreatedBy = UserId;
                            StudentInfo_.StdForeignTravelDetail.StdID = StudentInfo_.StdInfoID;
                            context.StdForeignTravelDetails.Add(StudentInfo_.StdForeignTravelDetail);
                            context.SaveChanges();
                            ReturnType = 1;
                        }
                        else
                        {
                            IsExist_StdForeignTravelDetails.ModifiedAt = DateTime.Now;
                            IsExist_StdForeignTravelDetails.ModifiedBy = UserId;
                            IsExist_StdForeignTravelDetails.AlreadyTraveledCountries = StudentInfo_.StdForeignTravelDetail.AlreadyTraveledCountries;
                            IsExist_StdForeignTravelDetails.NoOfTravelsForHajjUmrah = StudentInfo_.StdForeignTravelDetail.NoOfTravelsForHajjUmrah;
                            context.SaveChanges();
                            ReturnType = 2;
                        }
                        if (IsExist_StdHealthSafeties == null)
                        {
                            // for Add
                            StudentInfo_.StdHealthSafety.CreatedAt = DateTime.Now;
                            StudentInfo_.StdHealthSafety.CreatedBy = UserId;
                            StudentInfo_.StdHealthSafety.StdID = StudentInfo_.StdInfoID;
                            context.StdHealthSafeties.Add(StudentInfo_.StdHealthSafety);
                            context.SaveChanges();
                            ReturnType = 1;
                        }
                        else
                        {
                            IsExist_StdHealthSafeties.ModifiedAt = DateTime.Now;
                            IsExist_StdHealthSafeties.ModifiedBy = UserId;
                            IsExist_StdHealthSafeties.IsSmokeAddict = StudentInfo_.StdHealthSafety.IsSmokeAddict;
                            IsExist_StdHealthSafeties.IsAnyDisease = StudentInfo_.StdHealthSafety.IsAnyDisease;
                            IsExist_StdHealthSafeties.DiseasesName = StudentInfo_.StdHealthSafety.DiseasesName;
                            IsExist_StdHealthSafeties.IsAnyParentDisease = StudentInfo_.StdHealthSafety.IsAnyParentDisease;
                            IsExist_StdHealthSafeties.ParentDiseasesName = StudentInfo_.StdHealthSafety.ParentDiseasesName;
                            IsExist_StdHealthSafeties.IsAnyFamilyDisease = StudentInfo_.StdHealthSafety.IsAnyFamilyDisease;
                            IsExist_StdHealthSafeties.FamilyDiseaseName = StudentInfo_.StdHealthSafety.FamilyDiseaseName;
                            context.SaveChanges();
                            ReturnType = 2;
                        }

                        Id = StudentInfo_.StdInfoID;
                        if (ReturnType == 0) { ReturnType = 2; }
                        return ReturnType;
                    }
                }
                else if (TabType == 6)
                {
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var IsExist_StdIntroducers = context.StdIntroducers.Where(x => x.StdID == StudentInfo_.StdInfoID).ToList();
                        var IsExist_StdIntroducerComittments = context.StdIntroducerComittments.Where(x => x.StdID == StudentInfo_.StdInfoID).FirstOrDefault();

                        if (IsExist_StdIntroducers.Count == 0)
                        {
                            // for Add
                            for (int i = 0; i < StudentInfo_.StdIntroducer.Count; i++)
                            {
                                //if (StudentInfo_.StdIntroducer[i].GuardianName != null && StudentInfo_.StdIntroducer[i].IntroducerName != null && StudentInfo_.StdIntroducer[i].IntroducerNIC != null && StudentInfo_.StdIntroducer[i].Address != null)
                                //{
                                if (StudentInfo_.StdIntroducer[i].IntroducerSign != null)
                                {
                                    byte[] photo = Convert.FromBase64String(StudentInfo_.StdIntroducer[i].IntroducerSign);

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
                                    StudentInfo_.StdIntroducer[i].IntroducerSign = base64ImageRepresentation;
                                }

                                StudentInfo_.StdIntroducer[i].CreatedAt = DateTime.Now;
                                StudentInfo_.StdIntroducer[i].CreatedBy = UserId;
                                StudentInfo_.StdIntroducer[i].StdID = StudentInfo_.StdInfoID;
                                context.StdIntroducers.Add(StudentInfo_.StdIntroducer[i]);
                                context.SaveChanges();
                                ReturnType = 1;
                                // }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < StudentInfo_.StdIntroducer.Count; i++)
                            {
                                if (StudentInfo_.StdIntroducer[i].IntroducerSign != null)
                                {
                                    if (StudentInfo_.StdIntroducer[i].IntroducerSign != IsExist_StdIntroducers[i].IntroducerSign)
                                    {
                                        byte[] photo = Convert.FromBase64String(StudentInfo_.StdIntroducer[i].IntroducerSign);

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
                                        StudentInfo_.StdIntroducer[i].IntroducerSign = base64ImageRepresentation;
                                    }
                                }

                                IsExist_StdIntroducers[i].ModifiedAt = DateTime.Now;
                                IsExist_StdIntroducers[i].ModifiedBy = UserId;
                                IsExist_StdIntroducers[i].GuardianName = StudentInfo_.StdIntroducer[i].GuardianName;
                                IsExist_StdIntroducers[i].IntroducerName = StudentInfo_.StdIntroducer[i].IntroducerName;
                                IsExist_StdIntroducers[i].IntroducerNIC = StudentInfo_.StdIntroducer[i].IntroducerNIC;
                                IsExist_StdIntroducers[i].Address = StudentInfo_.StdIntroducer[i].Address;
                                IsExist_StdIntroducers[i].IntroducerSign = StudentInfo_.StdIntroducer[i].IntroducerSign;
                                context.SaveChanges();
                                ReturnType = 2;
                            }
                        }
                        if (IsExist_StdIntroducerComittments == null)
                        {
                            // for Add
                            for (int i = 0; i < StudentInfo_.StdIntroducer.Count; i++)
                            {
                                StudentInfo_.StdIntroducerComittment[i].StdID = StudentInfo_.StdInfoID;
                                StudentInfo_.StdIntroducerComittment[i].CreatedAt = DateTime.Now;
                                StudentInfo_.StdIntroducerComittment[i].CreatedBy = UserId;
                                context.StdIntroducerComittments.Add(StudentInfo_.StdIntroducerComittment[i]);
                                context.SaveChanges();
                            }
                        }
                        else
                        {
                            for (int i = 0; i < StudentInfo_.StdIntroducerComittment.Count; i++)
                            {
                                context.StdIntroducerComittments.Where(x => x.StdID == StudentInfo_.StdInfoID).ToList().ForEach(x =>
                                {
                                    x.ModifiedAt = DateTime.Now;
                                    x.ModifiedBy = UserId;
                                    x.Description = StudentInfo_.StdIntroducerComittment[i].Description;
                                    x.Main = StudentInfo_.StdIntroducerComittment[i].Main;
                                    x.Sakna = StudentInfo_.StdIntroducerComittment[i].Sakna;
                                    x.Wald = StudentInfo_.StdIntroducerComittment[i].Wald;
                                    x.Zila = StudentInfo_.StdIntroducerComittment[i].Zila;
                                });
                                context.SaveChanges();
                            }
                        }
                        Id = StudentInfo_.StdInfoID;
                        if (ReturnType == 0) { ReturnType = 2; }
                        return ReturnType;
                    }
                }
                else if (TabType == 7)
                {
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var IsExist_StdComittments = context.StdComittments.Where(x => x.StdID == StudentInfo_.StdInfoID).FirstOrDefault();
                        var IsExist_StdParentComittments = context.StdParentComittments.Where(x => x.StdID == StudentInfo_.StdInfoID).FirstOrDefault();
                        var IsExist_StdGuarrentyComittments = context.StdGuarrentyComittments.Where(x => x.StdID == StudentInfo_.StdInfoID).FirstOrDefault();
                        var IsExist_StdAuthorizeContactDetails = context.StdAuthorizeContactDetails.Where(x => x.StdID == StudentInfo_.StdInfoID).FirstOrDefault();

                        if (IsExist_StdComittments == null)
                        {
                            // for Add
                            if (StudentInfo_.StdComittment.TalbaSign != null)
                            {
                                byte[] photo = Convert.FromBase64String(StudentInfo_.StdComittment.TalbaSign);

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
                                StudentInfo_.StdComittment.TalbaSign = base64ImageRepresentation;
                            }

                            StudentInfo_.StdComittment.CreatedAt = DateTime.Now;
                            StudentInfo_.StdComittment.CreatedBy = UserId;
                            StudentInfo_.StdComittment.StdID = StudentInfo_.StdInfoID;
                            context.StdComittments.Add(StudentInfo_.StdComittment);
                            context.SaveChanges();
                            ReturnType = 1;
                        }
                        else
                        {
                            if (StudentInfo_.StdComittment.TalbaSign != null)
                            {
                                byte[] photo = Convert.FromBase64String(StudentInfo_.StdComittment.TalbaSign);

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
                                StudentInfo_.StdComittment.TalbaSign = base64ImageRepresentation;
                            }
                            IsExist_StdComittments.ModifiedAt = DateTime.Now;
                            IsExist_StdComittments.ModifiedBy = UserId;
                            IsExist_StdComittments.Description1 = StudentInfo_.StdComittment.Description1;
                            IsExist_StdComittments.Elaqa = StudentInfo_.StdComittment.Elaqa;
                            IsExist_StdComittments.Main = StudentInfo_.StdComittment.Main;
                            IsExist_StdComittments.Sakin = StudentInfo_.StdComittment.Sakin;
                            IsExist_StdComittments.Wald = StudentInfo_.StdComittment.Wald;
                            IsExist_StdComittments.TalbaSign = StudentInfo_.StdComittment.TalbaSign;

                            if (StudentInfo_.StdComittment.TalbaSign != null)
                            {
                                IsExist_StdComittments.TalbaSign = StudentInfo_.StdComittment.TalbaSign;
                            }
                            context.SaveChanges();
                            ReturnType = 2;
                        }
                        if (IsExist_StdParentComittments == null)
                        {
                            // for Add
                            if (StudentInfo_.StdParentComittment.ParentSign != null)
                            {
                                byte[] photo = Convert.FromBase64String(StudentInfo_.StdParentComittment.ParentSign);

                                // var dir = new
                                // DirectoryInfo(HostingEnvironment.ApplicationPhysicalPath + "Files\\SignatureImages");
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
                                StudentInfo_.StdParentComittment.ParentSign = base64ImageRepresentation;
                            }
                            StudentInfo_.StdParentComittment.CreatedAt = DateTime.Now;
                            StudentInfo_.StdParentComittment.CreatedBy = UserId;
                            StudentInfo_.StdParentComittment.StdID = StudentInfo_.StdInfoID;
                            context.StdParentComittments.Add(StudentInfo_.StdParentComittment);
                            context.SaveChanges();
                        }
                        else
                        {
                            if (StudentInfo_.StdParentComittment.ParentSign != null)
                            {
                                byte[] photo = Convert.FromBase64String(StudentInfo_.StdParentComittment.ParentSign);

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
                                StudentInfo_.StdParentComittment.ParentSign = base64ImageRepresentation;
                            }
                            IsExist_StdParentComittments.ModifiedAt = DateTime.Now;
                            IsExist_StdParentComittments.ModifiedBy = UserId;
                            IsExist_StdParentComittments.Description1 = StudentInfo_.StdParentComittment.Description1;
                            IsExist_StdParentComittments.ParentName = StudentInfo_.StdParentComittment.ParentName;
                            IsExist_StdParentComittments.Main = StudentInfo_.StdParentComittment.Main;
                            IsExist_StdParentComittments.Wald = StudentInfo_.StdParentComittment.Wald;
                            IsExist_StdParentComittments.Description2 = StudentInfo_.StdParentComittment.Description2;
                            IsExist_StdParentComittments.ParentSign = StudentInfo_.StdParentComittment.ParentSign;

                            if (StudentInfo_.StdParentComittment.ParentSign != null)
                            { IsExist_StdParentComittments.ParentSign = StudentInfo_.StdParentComittment.ParentSign; }
                            context.SaveChanges();
                        }
                        if (IsExist_StdGuarrentyComittments == null)
                        {
                            // for Add
                            if (StudentInfo_.StdGuarrentyComittment.GuarentierSign != null)
                            {
                                byte[] photo = Convert.FromBase64String(StudentInfo_.StdGuarrentyComittment.GuarentierSign);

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
                                StudentInfo_.StdGuarrentyComittment.GuarentierSign = base64ImageRepresentation;
                            }
                            StudentInfo_.StdGuarrentyComittment.CreatedAt = DateTime.Now;
                            StudentInfo_.StdGuarrentyComittment.CreatedBy = UserId;
                            StudentInfo_.StdGuarrentyComittment.StdID = StudentInfo_.StdInfoID;
                            context.StdGuarrentyComittments.Add(StudentInfo_.StdGuarrentyComittment);
                            context.SaveChanges();
                        }
                        else
                        {
                            if (StudentInfo_.StdGuarrentyComittment.GuarentierSign != null)
                            {
                                byte[] photo = Convert.FromBase64String(StudentInfo_.StdGuarrentyComittment.GuarentierSign);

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
                                StudentInfo_.StdGuarrentyComittment.GuarentierSign = base64ImageRepresentation;
                            }
                            IsExist_StdGuarrentyComittments.ModifiedAt = DateTime.Now;
                            IsExist_StdGuarrentyComittments.ModifiedBy = UserId;
                            IsExist_StdGuarrentyComittments.Description1 = StudentInfo_.StdGuarrentyComittment.Description1;
                            IsExist_StdGuarrentyComittments.NIC = StudentInfo_.StdGuarrentyComittment.NIC;
                            IsExist_StdGuarrentyComittments.Main = StudentInfo_.StdGuarrentyComittment.Main;
                            IsExist_StdGuarrentyComittments.Wald = StudentInfo_.StdGuarrentyComittment.Wald;
                            IsExist_StdGuarrentyComittments.Description2 = StudentInfo_.StdGuarrentyComittment.Description2;
                            IsExist_StdGuarrentyComittments.GuarentierPropertyValue = StudentInfo_.StdGuarrentyComittment.GuarentierPropertyValue;
                            IsExist_StdGuarrentyComittments.GuarentierSign = StudentInfo_.StdGuarrentyComittment.GuarentierSign;

                            if (StudentInfo_.StdGuarrentyComittment.GuarentierSign != null)
                            {
                                IsExist_StdGuarrentyComittments.GuarentierSign = StudentInfo_.StdGuarrentyComittment.GuarentierSign;
                            }
                        }
                        if (IsExist_StdAuthorizeContactDetails == null)
                        {
                            // for Add
                            for (int i = 0; i < StudentInfo_.StdAuthorizeContactDetail.Count; i++)
                            {
                                StudentInfo_.StdAuthorizeContactDetail[i].CreatedAt = DateTime.Now;
                                StudentInfo_.StdAuthorizeContactDetail[i].CreatedBy = UserId;
                                StudentInfo_.StdAuthorizeContactDetail[i].StdID = StudentInfo_.StdInfoID;
                                context.StdAuthorizeContactDetails.Add(StudentInfo_.StdAuthorizeContactDetail[i]);
                                context.SaveChanges();
                            }
                        }
                        else
                        {
                            for (int i = 0; i < StudentInfo_.StdAuthorizeContactDetail.Count; i++)
                            {
                                context.StdAuthorizeContactDetails.Where(x => x.StdID == StudentInfo_.StdInfoID).ToList().ForEach(x =>
                                {
                                    x.ModifiedAt = DateTime.Now;
                                    x.ModifiedBy = UserId;
                                    x.AuthorizerContact = StudentInfo_.StdAuthorizeContactDetail[i].AuthorizerContact;
                                    x.AuthorizerCurrAddress = StudentInfo_.StdAuthorizeContactDetail[i].AuthorizerCurrAddress;
                                    x.AuthorizerName = StudentInfo_.StdAuthorizeContactDetail[i].AuthorizerName;
                                    x.AuthorizerNIC = StudentInfo_.StdAuthorizeContactDetail[i].AuthorizerNIC;
                                    x.AuthorizerPermAddress = StudentInfo_.StdAuthorizeContactDetail[i].AuthorizerPermAddress;
                                    x.AuthorizerRelation = StudentInfo_.StdAuthorizeContactDetail[i].AuthorizerRelation;
                                });
                                context.SaveChanges();
                            }
                        }
                        Id = StudentInfo_.Student.StdID;
                        if (ReturnType == 0) { ReturnType = 2; }
                        return ReturnType;
                    }
                }
                else if (TabType == 8)
                {
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var obj = context.Students.Where(x => x.StdID == StudentInfo_.StdInfoID).FirstOrDefault();
                        if (obj.isKnowledge != true)
                        {
                            obj.isKnowledge = StudentInfo_.Student.isKnowledge;
                            context.SaveChanges();
                            Id = StudentInfo_.StdInterestDetail.StdID;
                            ReturnType = 1;
                            return ReturnType; // For Add StdInterestDetail
                        }
                        else
                        {
                            Id = StudentInfo_.StdInterestDetail.StdID;
                            ReturnType = 2;
                            return ReturnType; // For Employee Update
                        }
                    }
                }
                else if (TabType == 9)
                {
                    using (var context = new Entity.InventoryManagementEntities())
                    {
                        var IsExist_StdResponsibleAdmissions = context.StdResponsibleAdmissions.Where(x => x.StdID == StudentInfo_.StdInfoID).FirstOrDefault();
                        if (IsExist_StdResponsibleAdmissions == null)
                        {
                            // for Add
                            if (StudentInfo_.StdResponsibleAdmission.AdmisionAdaptedSignature != null)
                            {
                                byte[] photo = Convert.FromBase64String(StudentInfo_.StdResponsibleAdmission.AdmisionAdaptedSignature);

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
                                StudentInfo_.StdResponsibleAdmission.AdmisionAdaptedSignature = base64ImageRepresentation;
                            }
                            if (StudentInfo_.StdResponsibleAdmission.AdmisionNotAdaptedSignature != null)
                            {
                                byte[] photo = Convert.FromBase64String(StudentInfo_.StdResponsibleAdmission.AdmisionNotAdaptedSignature);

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
                                StudentInfo_.StdResponsibleAdmission.AdmisionNotAdaptedSignature = base64ImageRepresentation;
                            }
                            if (StudentInfo_.StdResponsibleAdmission.SignatureEditor != null)
                            {
                                byte[] photo = Convert.FromBase64String(StudentInfo_.StdResponsibleAdmission.SignatureEditor);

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
                                StudentInfo_.StdResponsibleAdmission.SignatureEditor = base64ImageRepresentation;
                            }

                            StudentInfo_.StdResponsibleAdmission.CreatedAt = DateTime.Now;
                            StudentInfo_.StdResponsibleAdmission.CreatedBy = UserId;
                            StudentInfo_.StdResponsibleAdmission.StdID = StudentInfo_.StdInfoID;
                            context.StdResponsibleAdmissions.Add(StudentInfo_.StdResponsibleAdmission);
                            context.SaveChanges();
                            ReturnType = 1;
                        }
                        else
                        {
                            // for Add
                            if (StudentInfo_.StdResponsibleAdmission.AdmisionAdaptedSignature != null)
                            {
                                byte[] photo = Convert.FromBase64String(StudentInfo_.StdResponsibleAdmission.AdmisionAdaptedSignature);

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
                                StudentInfo_.StdResponsibleAdmission.AdmisionAdaptedSignature = base64ImageRepresentation;
                            }

                            if (StudentInfo_.StdResponsibleAdmission.AdmisionNotAdaptedSignature != null)
                            {
                                byte[] photo = Convert.FromBase64String(StudentInfo_.StdResponsibleAdmission.AdmisionNotAdaptedSignature);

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
                                StudentInfo_.StdResponsibleAdmission.AdmisionNotAdaptedSignature = base64ImageRepresentation;
                            }
                            if (StudentInfo_.StdResponsibleAdmission.SignatureEditor != null)
                            {
                                byte[] photo = Convert.FromBase64String(StudentInfo_.StdResponsibleAdmission.SignatureEditor);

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
                                StudentInfo_.StdResponsibleAdmission.SignatureEditor = base64ImageRepresentation;
                            }
                            IsExist_StdResponsibleAdmissions.ModifiedAt = DateTime.Now;
                            IsExist_StdResponsibleAdmissions.ModifiedBy = UserId;
                            IsExist_StdResponsibleAdmissions.AdmisionAdaptedName = StudentInfo_.StdResponsibleAdmission.AdmisionAdaptedName;
                            IsExist_StdResponsibleAdmissions.AdmisionNotAdaptedName = StudentInfo_.StdResponsibleAdmission.AdmisionNotAdaptedName;
                            IsExist_StdResponsibleAdmissions.AdmisionAdaptedDate = StudentInfo_.StdResponsibleAdmission.AdmisionAdaptedDate;
                            IsExist_StdResponsibleAdmissions.AdmisionNotAdaptedDate = StudentInfo_.StdResponsibleAdmission.AdmisionNotAdaptedDate;
                            IsExist_StdResponsibleAdmissions.AdmisionAdaptedFatherName = StudentInfo_.StdResponsibleAdmission.AdmisionAdaptedFatherName;
                            IsExist_StdResponsibleAdmissions.AdmisionNotAdaptedFatherName = StudentInfo_.StdResponsibleAdmission.AdmisionAdaptedFatherName;
                            IsExist_StdResponsibleAdmissions.ReasonNotAdapted1 = StudentInfo_.StdResponsibleAdmission.ReasonNotAdapted1;
                            IsExist_StdResponsibleAdmissions.ReasonNotAdapted2 = StudentInfo_.StdResponsibleAdmission.ReasonNotAdapted2;
                            IsExist_StdResponsibleAdmissions.ReasonNotAdapted3 = StudentInfo_.StdResponsibleAdmission.ReasonNotAdapted3;
                            IsExist_StdResponsibleAdmissions.ReasonNotAdapted4 = StudentInfo_.StdResponsibleAdmission.ReasonNotAdapted4;
                            IsExist_StdResponsibleAdmissions.ReasonNotAdapted5 = StudentInfo_.StdResponsibleAdmission.ReasonNotAdapted5;
                            IsExist_StdResponsibleAdmissions.AdmisionAdaptedSignature = StudentInfo_.StdResponsibleAdmission.AdmisionAdaptedSignature;
                            IsExist_StdResponsibleAdmissions.AdmisionNotAdaptedSignature = StudentInfo_.StdResponsibleAdmission.AdmisionNotAdaptedSignature;
                            IsExist_StdResponsibleAdmissions.SignatureEditor = StudentInfo_.StdResponsibleAdmission.SignatureEditor;

                            if (StudentInfo_.StdResponsibleAdmission.AdmisionAdaptedSignature != null)
                            {
                                IsExist_StdResponsibleAdmissions.AdmisionAdaptedSignature = StudentInfo_.StdResponsibleAdmission.AdmisionAdaptedSignature;
                            }
                            if (StudentInfo_.StdResponsibleAdmission.AdmisionNotAdaptedSignature != null)
                            {
                                IsExist_StdResponsibleAdmissions.AdmisionNotAdaptedSignature = StudentInfo_.StdResponsibleAdmission.AdmisionNotAdaptedSignature;
                            }
                            if (StudentInfo_.StdResponsibleAdmission.SignatureEditor != null)
                            {
                                IsExist_StdResponsibleAdmissions.SignatureEditor = StudentInfo_.StdResponsibleAdmission.SignatureEditor;
                            }
                            context.SaveChanges();
                            ReturnType = 2;
                        }

                        Id = StudentInfo_.Student.StdID;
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
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetStudentCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetStudentCount().FirstOrDefault();
                    var StuId = "STUD-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetAllStudent_Result> GetAllStudent(string GenderType)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GenderTypes = string.Empty;
                    var GenderTypesU = string.Empty;

                    var List = new List<Entity.SMS_GetAllStudent_Result>();

                    if (GenderType == "1")
                    {
                        GenderTypes = "Male";
                        GenderTypesU = "مرد";
                        List = context.SMS_GetAllStudent().Where(x => x.Gender == GenderTypes || x.Gender == GenderTypesU).ToList();
                    }
                    else if (GenderType == "2")
                    {
                        GenderTypes = "Female";
                        GenderTypesU = "عورت";
                        List = context.SMS_GetAllStudent().Where(x => x.Gender == GenderTypes || x.Gender == GenderTypesU).ToList();
                    }
                    else
                    {
                        List = context.SMS_GetAllStudent().ToList();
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

        public BusinessObject.Module.StudentInfo.StudentInfo GetStudentbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //Get Student detail as per student ID
                    var Students = (from a in context.Students
                                    where a.StdID == id
                                    select a).FirstOrDefault();
                    //Get Student detail as per student ID
                    var StdEducationalDetails = (from a in context.StdEducationalDetails
                                                 where a.StdID == id
                                                 select a).FirstOrDefault();
                    //Get Student detail as per student ID
                    var StdParentDetails = (from a in context.StdParentDetails
                                            where a.StdID == id
                                            select a).FirstOrDefault();
                    //Get Student detail as per student ID
                    var StdForeignTravelDetails = (from a in context.StdForeignTravelDetails
                                                   where a.StdID == id
                                                   select a).FirstOrDefault();
                    //Get Student detail as per student ID
                    var StdHealthSafeties = (from a in context.StdHealthSafeties
                                             where a.StdID == id
                                             select a).FirstOrDefault();
                    //Get Student detail as per student ID
                    var StdInterestDetails = (from a in context.StdInterestDetails
                                              where a.StdID == id
                                              select a).FirstOrDefault();
                    //Get Student detail as per student ID
                    var StdComittments = (from a in context.StdComittments
                                          where a.StdID == id
                                          select a).FirstOrDefault();
                    //Get Student detail as per student ID
                    var StdGuarrentyComittments = (from a in context.StdGuarrentyComittments
                                                   where a.StdID == id
                                                   select a).FirstOrDefault();
                    //Get Student detail as per student ID
                    var StdParentComittments = (from a in context.StdParentComittments
                                                where a.StdID == id
                                                select a).FirstOrDefault();
                    //Get Student detail as per student ID
                    var StdAuthorizeContactDetails = (from a in context.StdAuthorizeContactDetails
                                                      where a.StdID == id
                                                      select a).ToList();
                    if (StdAuthorizeContactDetails.Count == 0) { StdAuthorizeContactDetails = null; }
                    //Get Student detail as per student ID
                    var StdReligionInstDetails = (from a in context.StdReligionInstDetails
                                                  where a.StdID == id && a.IsDeleted != true
                                                  select a).ToList();
                    //Get Student detail as per student ID
                    if (StdReligionInstDetails.Count == 0) { StdReligionInstDetails = null; }

                    var StdIntroducers = (from a in context.StdIntroducers
                                          where a.StdID == id
                                          select a).ToList();
                    //Get Student detail as per student ID
                    if (StdIntroducers.Count == 0) { StdIntroducers = null; }

                    var StdIntroducerComittments = (from a in context.StdIntroducerComittments
                                                    where a.StdID == id
                                                    select a).ToList();
                    //Get Student detail as per student ID
                    if (StdIntroducerComittments.Count == 0) { StdIntroducerComittments = null; }

                    var StdFamilyDetails = (from a in context.StdFamilyDetails
                                            where a.StdID == id && a.IsDeleted != true
                                            select a).ToList();
                    //Get Student detail as per student ID
                    if (StdFamilyDetails.Count == 0) { StdFamilyDetails = null; }

                    var StdFamilyFamDetails = (from a in context.StdFamilyFamDetails
                                               where a.StdID == id && a.IsDeleted != true
                                               select a).ToList();
                    //Get Student detail as per student ID
                    if (StdFamilyFamDetails.Count == 0) { StdFamilyFamDetails = null; }

                    var StdFamilyScholarDetails = (from a in context.StdFamilyScholarDetails
                                                   where a.StdID == id && a.IsDeleted != true
                                                   select a).ToList();
                    ////Get Student detail as per StdFamilyScholarDetails ID
                    if (StdFamilyScholarDetails.Count == 0) { StdFamilyScholarDetails = null; }

                    //var StdAuthorizeContactDetails = (from a in context.StdAuthorizeContactDetails
                    //                                  where a.StdID == id
                    //                                  select a).ToList();
                    //Output set to ViewModel
                    //Get Student detail as per student ID
                    var StdResponsibleAdmissions = (from a in context.StdResponsibleAdmissions
                                                    where a.StdID == id
                                                    select a).FirstOrDefault();
                    var model = new BusinessObject.Module.StudentInfo.StudentInfo
                    {
                        Student = Students,
                        StdParentDetail = StdParentDetails,
                        StdEducationalDetail = StdEducationalDetails,
                        StdForeignTravelDetail = StdForeignTravelDetails,
                        StdHealthSafety = StdHealthSafeties,
                        StdInterestDetail = StdInterestDetails,
                        StdComittment = StdComittments,
                        StdGuarrentyComittment = StdGuarrentyComittments,
                        StdAuthorizeContactDetail = StdAuthorizeContactDetails,
                        StdReligionInstDetail = StdReligionInstDetails,
                        StdIntroducer = StdIntroducers,
                        StdIntroducerComittment = StdIntroducerComittments,
                        StdFamilyDetail = StdFamilyDetails,
                        StdFamilyFamDetail = StdFamilyFamDetails,
                        StdFamilyScholarDetail = StdFamilyScholarDetails,
                        StdParentComittment = StdParentComittments,
                        StdResponsibleAdmission = StdResponsibleAdmissions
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

        protected bool DeleteStudentInfo(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.Students.Where(x => x.StdID == Id).FirstOrDefault();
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
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool DeleteStdFamilyDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.StdFamilyDetails.Where(x => x.FamDetID == Id).FirstOrDefault();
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

        protected bool DeleteStdFamilyFamDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.StdFamilyFamDetails.Where(x => x.FamousDetID == Id).FirstOrDefault();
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

        protected bool DeleteStdFamilyScholarDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.StdFamilyScholarDetails.Where(x => x.ScholarDetailID == Id).FirstOrDefault();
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

        protected bool DeleteStdReligionInstDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.StdReligionInstDetails.Where(x => x.StdRelDetID == Id).FirstOrDefault();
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

        protected bool GetFetchByNic(string Nic)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.Students.Where(x => x.NIC == Nic && x.IsDeleted != true).FirstOrDefault();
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
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw new Exception(ex.StackTrace);
            }
        }

        public new string InportDataSet(DataSet ds, int UserId, string Culture)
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
                            var StdCode = ds.Tables[0].Rows[i][0].ToString();
                            string checkNull = Regex.Replace(StdCode, @"\s+", "");
                            if (checkNull != "" && checkNull != null)
                            {
                                var StdCodeCheck = context.Students.Where(x => x.StdCode == StdCode).ToList();

                                if (StdCodeCheck.Count == 0)
                                {
                                    Entity.Student StudentInfo = new Entity.Student();
                                    //StudentInfo.StdID = 0;
                                    StudentInfo.SerialNumber = ds.Tables[0].Rows[i][0].ToString();
                                    StudentInfo.StdCode = ds.Tables[0].Rows[i][1].ToString();
                                    StudentInfo.Name = ds.Tables[0].Rows[i][2].ToString();
                                    StudentInfo.FamilyName = ds.Tables[0].Rows[i][3].ToString();
                                    StudentInfo.FatherName = ds.Tables[0].Rows[i][4].ToString();
                                    StudentInfo.MotherName = ds.Tables[0].Rows[i][5].ToString();
                                    StudentInfo.GuardianName = ds.Tables[0].Rows[i][6].ToString();
                                    StudentInfo.Dob = string.IsNullOrEmpty(ds.Tables[0].Rows[i][7].ToString()) ? (DateTime?)null : Convert.ToDateTime(ds.Tables[0].Rows[i][7].ToString());
                                    StudentInfo.CurrentClass = ds.Tables[0].Rows[i][8].ToString();
                                    StudentInfo.AdmissionFee = ds.Tables[0].Rows[i][9].ToString();
                                    if (ds.Tables[0].Rows[i][10].ToString() == "") { StudentInfo.LastPassMarks = 0; } else { StudentInfo.LastPassMarks = int.Parse(ds.Tables[0].Rows[i][10].ToString()); }
                                    StudentInfo.NIC = ds.Tables[0].Rows[i][11].ToString();
                                    StudentInfo.FatherNic = ds.Tables[0].Rows[i][12].ToString();
                                    StudentInfo.IdentityMark = ds.Tables[0].Rows[i][13].ToString();
                                    StudentInfo.MaritalStatus = ds.Tables[0].Rows[i][14].ToString();
                                    StudentInfo.Nationality = ds.Tables[0].Rows[i][15].ToString();
                                    StudentInfo.HomePhone = ds.Tables[0].Rows[i][16].ToString();
                                    StudentInfo.Mobile = ds.Tables[0].Rows[i][17].ToString();
                                    StudentInfo.GuardianPhone = ds.Tables[0].Rows[i][18].ToString();
                                    StudentInfo.EmergencyPhone = ds.Tables[0].Rows[i][19].ToString();
                                    StudentInfo.Email = ds.Tables[0].Rows[i][20].ToString();
                                    StudentInfo.CurrentAddress = ds.Tables[0].Rows[i][21].ToString();
                                    StudentInfo.PermanentAddress = ds.Tables[0].Rows[i][22].ToString();
                                    StudentInfo.Gender = ds.Tables[0].Rows[i][23].ToString();
                                    StudentInfo.AdmissionDate = string.IsNullOrEmpty(ds.Tables[0].Rows[i][24].ToString()) ? (DateTime?)null : Convert.ToDateTime(ds.Tables[0].Rows[i][24].ToString());
                                    StudentInfo.Bform = ds.Tables[0].Rows[i][25].ToString();
                                    StudentInfo.CreatedAt = DateTime.Now;
                                    StudentInfo.CreatedBy = UserId;
                                    StudentInfo.IsDeleted = false;
                                    StudentInfo.IsActive = true;
                                    context.Students.Add(StudentInfo);
                                    context.SaveChanges();
                                    count += 1;
                                }
                            }
                        }
                    }
                    else
                    {
                        
                        base.ExceptionHandler(this, "try", System.Reflection.MethodBase.GetCurrentMethod().Name);
                        return null;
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

        protected List<Entity.Student> GetAllStudentInfoByExport( string CurrentStatus , int UserID)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    return context.Students.Where(x => x.IsDeleted == false && x.CurrentStatus == CurrentStatus && x.CreatedBy == UserID).ToList();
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

        protected long UpdateStudentLeavesInfo(BusinessObject.Module.StudentInfo.StudentLeavesInfo StudentInfo_, int UserId)
        {
            try
            {

                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(long));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    Int32 StdID = context.Students.Where(x => x.StdCode == StudentInfo_.StudentLeavesInfoMasters.StudentCode && x.StdCode!=null).Select(x => x.StdID).FirstOrDefault();
                    var IsExist_StudentLeavesInfoMasters = context.StudentLeaves.Where(x => x.StudentLeavesID == StudentInfo_.StudentLeavesInfoMasters.StudentLeavesID).FirstOrDefault();
                        if (IsExist_StudentLeavesInfoMasters == null)
                        {
                            if (StudentInfo_.StudentLeavesType == "1")
                            {
                                StudentInfo_.StudentLeavesInfoMasters.StudentLeavesTypes = "ForStudent";
                            }
                            else
                            {
                                StudentInfo_.StudentLeavesInfoMasters.StudentLeavesTypes = "ForAdmission";
                            }
                            StudentInfo_.StudentLeavesInfoMasters.CreatedAt = DateTime.Now;
                            StudentInfo_.StudentLeavesInfoMasters.CreatedBy = UserId;
                            StudentInfo_.StudentLeavesInfoMasters.IsDeleted = false;
                            StudentInfo_.StudentLeavesInfoMasters.StudentID = StdID != 0 ? StdID : 0; 
                            context.StudentLeaves.Add(StudentInfo_.StudentLeavesInfoMasters);
                            context.SaveChanges();
                            OutputId.Value = StudentInfo_.StudentLeavesInfoMasters.StudentLeavesID; 
                        }
                                           
                    else
                    {
                        IsExist_StudentLeavesInfoMasters.StudentCode = StudentInfo_.StudentLeavesInfoMasters.StudentCode;
                        IsExist_StudentLeavesInfoMasters.StudentID = StdID;
                        IsExist_StudentLeavesInfoMasters.DepartureDate = StudentInfo_.StudentLeavesInfoMasters.DepartureDate;
                        IsExist_StudentLeavesInfoMasters.ReturnDate = StudentInfo_.StudentLeavesInfoMasters.ReturnDate;
                        IsExist_StudentLeavesInfoMasters.PermissionName = StudentInfo_.StudentLeavesInfoMasters.PermissionName;
                        IsExist_StudentLeavesInfoMasters.ComeBackDate = StudentInfo_.StudentLeavesInfoMasters.ComeBackDate;
                        IsExist_StudentLeavesInfoMasters.Remarks = StudentInfo_.StudentLeavesInfoMasters.Remarks;
                        if(StudentInfo_.StudentLeavesInfoMasters.StudentLeavesTypes == "1")
                        {
                            IsExist_StudentLeavesInfoMasters.StudentLeavesTypes = "ForStudent";
                        }
                        else
                        {
                            IsExist_StudentLeavesInfoMasters.StudentLeavesTypes = "ForAdmission";
                        }
                        IsExist_StudentLeavesInfoMasters.CardNumber = StudentInfo_.StudentLeavesInfoMasters.CardNumber;
                        IsExist_StudentLeavesInfoMasters.StudentName = StudentInfo_.StudentLeavesInfoMasters.StudentName;
                        IsExist_StudentLeavesInfoMasters.StudentFatherName = StudentInfo_.StudentLeavesInfoMasters.StudentFatherName;
                        IsExist_StudentLeavesInfoMasters.StudentClass = StudentInfo_.StudentLeavesInfoMasters.StudentClass;
                        IsExist_StudentLeavesInfoMasters.StudentCurrentAddress = StudentInfo_.StudentLeavesInfoMasters.StudentCurrentAddress;
                        IsExist_StudentLeavesInfoMasters.DateLeaveFrom = StudentInfo_.StudentLeavesInfoMasters.DateLeaveFrom;
                        IsExist_StudentLeavesInfoMasters.DateLeaveTo = StudentInfo_.StudentLeavesInfoMasters.DateLeaveTo;
                        IsExist_StudentLeavesInfoMasters.ModifiedAt = DateTime.Now;
                        IsExist_StudentLeavesInfoMasters.ModifiedBy = UserId;
                        context.SaveChanges();
                        OutputId.Value = StudentInfo_.StudentLeavesInfoMasters.StudentLeavesID;
                    }

                    var IsExist_StudentLeavesInfoDeatils = context.StudentLeavesInfoDetails.Where(x => x.StudentLeavesID == (long)OutputId.Value && x.IsDeleted == false).ToList();
                    if (IsExist_StudentLeavesInfoDeatils.Count == 0)
                    {
                        for (int i = 0; i < StudentInfo_.StudentLeavesInfoDetails.Count; i++)
                        {
                            StudentInfo_.StudentLeavesInfoDetails[i].StudentLeavesID = (long)OutputId.Value;
                            StudentInfo_.StudentLeavesInfoDetails[i].CreatedAt = DateTime.Now;
                            StudentInfo_.StudentLeavesInfoDetails[i].CreatedBy = UserId;
                            StudentInfo_.StudentLeavesInfoDetails[i].IsDeleted = false;
                            context.StudentLeavesInfoDetails.Add(StudentInfo_.StudentLeavesInfoDetails[i]);
                            context.SaveChanges();
                        }
                    }
                    else
                    {
                        for (int i = 0; i < StudentInfo_.StudentLeavesInfoDetails.Count; i++)
                        {
                            if (StudentInfo_.StudentLeavesInfoDetails[i].StudentLeavesDetailID != 0)
                            {
                                long IsExist_id = StudentInfo_.StudentLeavesInfoDetails[i].StudentLeavesDetailID;
                                var IsExist_ = context.StudentLeavesInfoDetails.Where(x => x.StudentLeavesDetailID == IsExist_id && x.IsDeleted == false).FirstOrDefault();
                                if (IsExist_ != null)
                                {
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.IsDeleted = false;
                                    IsExist_.StudentRelationShip = StudentInfo_.StudentLeavesInfoDetails[i].StudentRelationShip;
                                    IsExist_.StudentRelationShipName = StudentInfo_.StudentLeavesInfoDetails[i].StudentRelationShipName;
                                    IsExist_.StudentRelationShipFatherName = StudentInfo_.StudentLeavesInfoDetails[i].StudentRelationShipFatherName;
                                    IsExist_.StudentRelationShipCityName = StudentInfo_.StudentLeavesInfoDetails[i].StudentRelationShipCityName;

                                    context.SaveChanges();
                                }
                                else
                                {
                                    //StudentInfo_.StudentLeavesInfoDetails[i].StudentLeavesInfoID = (int)OutputId.Value;
                                    //StudentInfo_.StudentLeavesInfoDetails[i].CreatedAt = DateTime.Now;
                                    //StudentInfo_.StudentLeavesInfoDetails[i].CreatedBy = UserId;
                                    //StudentInfo_.StudentLeavesInfoDetails[i].IsDeleted = false;
                                    //context.StudentLeavesInfoDetails.Add(StudentInfo_.StudentLeavesInfoDetails[i]);
                                    //context.SaveChanges();
                                }
                            }
                            else
                            {
                                {
                                    StudentInfo_.StudentLeavesInfoDetails[i].StudentLeavesID = (long)OutputId.Value;
                                    StudentInfo_.StudentLeavesInfoDetails[i].CreatedAt = DateTime.Now;
                                    StudentInfo_.StudentLeavesInfoDetails[i].CreatedBy = UserId;
                                    StudentInfo_.StudentLeavesInfoDetails[i].IsDeleted = false;
                                    context.StudentLeavesInfoDetails.Add(StudentInfo_.StudentLeavesInfoDetails[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                    }

                    var IsExist_StudentLeavesInfoItemDeatils = context.StudentLeavesItemDeatils.Where(x => x.StudentLeavesID == (long)OutputId.Value && x.IsDeleted == false).ToList();
                    if (IsExist_StudentLeavesInfoItemDeatils.Count == 0)
                    {
                        for (int i = 0; i < StudentInfo_.StudentLeavesInfoItemDeatils.Count; i++)
                        {
                            StudentInfo_.StudentLeavesInfoItemDeatils[i].StudentLeavesID = (long)OutputId.Value;
                            StudentInfo_.StudentLeavesInfoItemDeatils[i].CreatedAt = DateTime.Now;
                            StudentInfo_.StudentLeavesInfoItemDeatils[i].CreatedBy = UserId;
                            StudentInfo_.StudentLeavesInfoItemDeatils[i].IsDeleted = false;
                            context.StudentLeavesItemDeatils.Add(StudentInfo_.StudentLeavesInfoItemDeatils[i]);
                            context.SaveChanges();
                        }
                    }
                    else
                    {
                        for (int i = 0; i < StudentInfo_.StudentLeavesInfoItemDeatils.Count; i++)
                        {
                            if (StudentInfo_.StudentLeavesInfoItemDeatils[i].StudentLeavesItemDetailID != 0)
                            {
                                long IsExist_id = StudentInfo_.StudentLeavesInfoItemDeatils[i].StudentLeavesItemDetailID;
                                var IsExist_ = context.StudentLeavesItemDeatils.Where(x => x.StudentLeavesItemDetailID == IsExist_id && x.IsDeleted == false).FirstOrDefault();
                                if (IsExist_ != null)
                                {
                                    IsExist_.ModifiedAt = DateTime.Now;
                                    IsExist_.ModifiedBy = UserId;
                                    IsExist_.IsDeleted = false;
                                    IsExist_.StudentLeavesItemName = StudentInfo_.StudentLeavesInfoItemDeatils[i].StudentLeavesItemName;
                                    IsExist_.StudentLeavesQuantity = StudentInfo_.StudentLeavesInfoItemDeatils[i].StudentLeavesQuantity;
                                    IsExist_.IsGoodTrust = StudentInfo_.StudentLeavesInfoItemDeatils[i].IsGoodTrust;
                                    IsExist_.IsEquipmentIncluded = StudentInfo_.StudentLeavesInfoItemDeatils[i].IsEquipmentIncluded;
                                    context.SaveChanges();
                                }
                                else
                                {
                                    //StudentInfo_.StudentLeavesInfoItemDeatils[i].StudentLeavesInfoID = (int)OutputId.Value;
                                    //StudentInfo_.StudentLeavesInfoItemDeatils[i].CreatedAt = DateTime.Now;
                                    //StudentInfo_.StudentLeavesInfoItemDeatils[i].CreatedBy = UserId;
                                    //StudentInfo_.StudentLeavesInfoItemDeatils[i].IsDeleted = false;
                                    //context.StudentLeavesInfoItemDeatils.Add(StudentInfo_.StudentLeavesInfoItemDeatils[i]);
                                    //context.SaveChanges();
                                }
                            }
                            else
                            {
                                {
                                    StudentInfo_.StudentLeavesInfoItemDeatils[i].StudentLeavesID = (long)OutputId.Value;
                                    StudentInfo_.StudentLeavesInfoItemDeatils[i].CreatedAt = DateTime.Now;
                                    StudentInfo_.StudentLeavesInfoItemDeatils[i].CreatedBy = UserId;
                                    StudentInfo_.StudentLeavesInfoItemDeatils[i].IsDeleted = false;
                                    context.StudentLeavesItemDeatils.Add(StudentInfo_.StudentLeavesInfoItemDeatils[i]);
                                    context.SaveChanges();
                                }
                            }
                        }
                    }

                }
                return (long)OutputId.Value;
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }

        }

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

        protected bool DeleteStdLeavesInfoItemDeatil(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.StudentLeavesItemDeatils.Where(x => x.StudentLeavesItemDetailID == Id).FirstOrDefault();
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

        protected bool DeleteStdLeavesInfoDetail(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.StudentLeavesInfoDetails.Where(x => x.StudentLeavesDetailID == Id).FirstOrDefault();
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

        public BusinessObject.Module.StudentInfo.StudentLeavesInfo GetStudentLeavesInfoDetailsbyId(long? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var StudentLeavesInfoMasters = (from a in context.StudentLeaves
                                            where a.StudentLeavesID == id && a.IsDeleted == false
                                            select a).FirstOrDefault();

                    var StudentLeavesInfoDetails = (from a in context.StudentLeavesInfoDetails
                                            where a.StudentLeavesID == id && a.IsDeleted == false
                                            select a).ToList();
                    if (StudentLeavesInfoDetails.Count == 0) { StudentLeavesInfoDetails = null; }

                    var StudentLeavesInfoItemDeatils = (from a in context.StudentLeavesItemDeatils
                                                where a.StudentLeavesID == id && a.IsDeleted == false
                                                select a).ToList();
                    if (StudentLeavesInfoItemDeatils.Count == 0) { StudentLeavesInfoItemDeatils = null; }



                    var model = new BusinessObject.Module.StudentInfo.StudentLeavesInfo
                    {
                        StudentLeavesInfoMasters = StudentLeavesInfoMasters,
                        StudentLeavesInfoDetails = StudentLeavesInfoDetails,
                        StudentLeavesInfoItemDeatils = StudentLeavesInfoItemDeatils,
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
        #endregion

        #region Student Contact / Message Details
        protected int UpdateStudentContMsgInfo(BusinessObject.Module.StudentInfo.StudentContactMessageInfo StudentContMsgInfo_, int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    Int32 StdID = context.Students.Where(x => x.StdCode == StudentContMsgInfo_.StudentCode).Select(x => x.StdID).FirstOrDefault();

                    if (StudentContMsgInfo_.StudentContMsgID == 0)
                    {
                        var StudentContactMessage = new Entity.StudentContactMessage
                        {
                            StudentContMsgCode = StudentContMsgInfo_.StudentContMsgCode,
                            StudentContMsgType = StudentContMsgInfo_.StudentContMsgType,
                            StudentID = StdID,
                            StudentCode = StudentContMsgInfo_.StudentCode,
                            ContactDate = StudentContMsgInfo_.ContactDate,
                            ContactDuration = StudentContMsgInfo_.ContactDuration,
                            ContactPermission = StudentContMsgInfo_.ContactPermission,
                            ContactNoSendMessage = StudentContMsgInfo_.ContactNoSendMessage,
                            RelativeTo = StudentContMsgInfo_.RelativeTo,
                            MessageDetails = StudentContMsgInfo_.MessageDetails,
                            AnswerDetails = StudentContMsgInfo_.AnswerDetails,
                            Gender = StudentContMsgInfo_.Gender,
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            CreatedBy = UserId,
                        };
                        context.StudentContactMessages.Add(StudentContactMessage);
                        context.SaveChanges();
                        return 1; // For Add 

                    }
                    else
                    {
                        var obj = context.StudentContactMessages.Where(x => x.StudentContMsgID == StudentContMsgInfo_.StudentContMsgID).FirstOrDefault();
                        obj.StudentCode = StudentContMsgInfo_.StudentCode;
                        obj.StudentID = StdID;
                        obj.ContactDate = StudentContMsgInfo_.ContactDate;
                        obj.ContactDuration = StudentContMsgInfo_.ContactDuration;
                        obj.ContactPermission = StudentContMsgInfo_.ContactPermission;
                        obj.ContactNoSendMessage = StudentContMsgInfo_.ContactNoSendMessage;
                        obj.RelativeTo = StudentContMsgInfo_.RelativeTo;
                        obj.MessageDetails = StudentContMsgInfo_.MessageDetails;
                        obj.AnswerDetails = StudentContMsgInfo_.AnswerDetails;
                        obj.ModifiedAt = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();

                        return 2; // For  Update
                    }

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }

        }

        public new string GetStudentContactMessageCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetStudentContactMessageRecordCount().FirstOrDefault();
                    var StuId = "SCM-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public new List<Entity.SMS_GetAllStudentContactMessage_Result> GetAllStudentContactMessage(string GenderType)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GenderTypes = string.Empty;
                    var GenderTypesU = string.Empty;

                    var List = new List<Entity.SMS_GetAllStudentContactMessage_Result>();

                    if (GenderType == "1")
                    {
                        GenderTypes = "Male";
                        GenderTypesU = "مرد";
                        List = context.SMS_GetAllStudentContactMessage().Where(x => x.Gender == GenderTypes || x.Gender == GenderTypesU).ToList();
                    }
                    else if (GenderType == "2")
                    {
                        GenderTypes = "Female";
                        GenderTypesU = "عورت";
                        List = context.SMS_GetAllStudentContactMessage().Where(x => x.Gender == GenderTypes || x.Gender == GenderTypesU).ToList();
                    }
                    else
                    {
                        List = context.SMS_GetAllStudentContactMessage().ToList();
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

        public Entity.StudentContactMessage GetStudentContactMessagebyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.StudentContactMessages.Where(x => x.StudentContMsgID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteStudentContactMessage(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objStdContMsg = context.StudentContactMessages.Where(x => x.StudentContMsgID == Id).FirstOrDefault();
                    objStdContMsg.IsDeleted = true;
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

        public String changeToWords(String numb, bool isCurrency)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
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

        #region Class Master Info

        protected int ClassMasterCollectionUpdateDetail(Entity.StudentClassMasterCollection objClassMasterCollection_, int UserId, out long id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (objClassMasterCollection_.ClassMasterID == 0)
                    {

                        objClassMasterCollection_.CreatedAt = DateTime.Now;
                        objClassMasterCollection_.CreatedBy = UserId;
                        objClassMasterCollection_.IsDeleted = false;
                        context.StudentClassMasterCollections.Add(objClassMasterCollection_);
                        context.SaveChanges();
                        id = objClassMasterCollection_.ClassMasterID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.StudentClassMasterCollections.Where(x => x.ClassMasterID == objClassMasterCollection_.ClassMasterID).FirstOrDefault();
                        obj.Class = objClassMasterCollection_.Class;
                        obj.StudCode = objClassMasterCollection_.StudCode;
                        obj.ClassApplicableFromDate = objClassMasterCollection_.ClassApplicableFromDate;
                        obj.ClassApplicableToDate = objClassMasterCollection_.ClassApplicableToDate;
                        obj.ModifiedAt = DateTime.Now;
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
        
        public new string GetStudentClassMasterCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetStudentClassMasterCount().FirstOrDefault();
                    var StuId = "SCMC-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public List<Entity.SMS_GetAllStudentClassMasterDetails_Result> GetAllStudentClassMasterDetail()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.SMS_GetAllStudentClassMasterDetails_Result>();
                    List = context.SMS_GetAllStudentClassMasterDetails().ToList();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.StudentClassMasterCollection GetStudentClassMasterDetailbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.StudentClassMasterCollections.Where(x => x.ClassMasterID == id).FirstOrDefault();

                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteStudentClassMasterCollection(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objStdClassMsg = context.StudentClassMasterCollections.Where(x => x.ClassMasterID == Id).FirstOrDefault();
                    objStdClassMsg.IsDeleted = true;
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

        #region Student Fund Deposit
        protected int UpdateStudentFundDepositInfo(BusinessObject.Module.StudentInfo.StudentFundDeposit StudentFundDepositInfo_, int UserId ,out string RequestNumber)
        {
            try
            {
                RequestNumber = "";
                string path = "";
                var Filepath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var StdINFO = context.Students.Where(x => x.StdCode == StudentFundDepositInfo_.StudentCode).FirstOrDefault();

                    if (StudentFundDepositInfo_.StudentFundDepositID == 0)
                    {
                        var StudentFundDeposit = new Entity.StudentFundDeposit
                        {
                            StudentFundDepositCode = StudentFundDepositInfo_.StudentFundDepositCode,
                            StudentID = StdINFO.StdID,
                            StudentCode = StudentFundDepositInfo_.StudentCode,
                            StudentName = StdINFO.Name,
                            DateOfRemittance = StudentFundDepositInfo_.DateOfRemittance,
                            StudentFundDepositAmount = StudentFundDepositInfo_.StudentFundDepositAmount,
                            StudentFundDepositTransID = StudentFundDepositInfo_.StudentFundDepositTransID,
                            ResponseName = StudentFundDepositInfo_.ResponseName,
                            DateOfEnrollment = StudentFundDepositInfo_.DateOfEnrollment,
                            DateOfReceive = StudentFundDepositInfo_.DateOfReceive,
                            ReceiptNo = StudentFundDepositInfo_.ReceiptNo,
                            CashSenderName = StudentFundDepositInfo_.CashSenderName,
                            CashSenderMobileNo = StudentFundDepositInfo_.CashSenderMobileNo,
                            Notes = StudentFundDepositInfo_.Notes,
                            Gender = StudentFundDepositInfo_.Gender,
                            RecoveryEntry = StudentFundDepositInfo_.RecoveryEntry,
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            CreatedBy = UserId,
                        };
                        context.StudentFundDeposits.Add(StudentFundDeposit);
                        context.SaveChanges();
                        OutputId.Value = StudentFundDeposit.StudentFundDepositID;
                       // return 1; // For Add 

                    }
                    else
                    {
                        var obj = context.StudentFundDeposits.Where(x => x.StudentFundDepositID == StudentFundDepositInfo_.StudentFundDepositID).FirstOrDefault();
                        obj.StudentCode = StudentFundDepositInfo_.StudentCode;
                        obj.StudentName = StdINFO.Name;
                        obj.StudentID = StdINFO.StdID;
                        obj.DateOfRemittance = StudentFundDepositInfo_.DateOfRemittance;
                        obj.StudentFundDepositAmount = StudentFundDepositInfo_.StudentFundDepositAmount;
                        obj.StudentFundDepositTransID = StudentFundDepositInfo_.StudentFundDepositTransID;
                        obj.ResponseName = StudentFundDepositInfo_.ResponseName;
                        obj.DateOfEnrollment = StudentFundDepositInfo_.DateOfEnrollment;
                        obj.DateOfReceive = StudentFundDepositInfo_.DateOfReceive;
                        obj.ReceiptNo = StudentFundDepositInfo_.ReceiptNo;
                        obj.CashSenderName = StudentFundDepositInfo_.CashSenderName;
                        obj.CashSenderMobileNo = StudentFundDepositInfo_.CashSenderMobileNo;
                        obj.Notes = StudentFundDepositInfo_.Notes;
                        obj.RecoveryEntry = StudentFundDepositInfo_.RecoveryEntry;
                        obj.ModifiedAt = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        OutputId.Value = obj.StudentFundDepositID;
                        //return 2; // For  Update
                    }               
                var IsExist_StudentFundDepositItemDeatils = context.StudentFundDepositItemDeatils.Where(x => x.StudentFundDepositID == (int)OutputId.Value && x.IsDeleted == false).ToList();
                if (IsExist_StudentFundDepositItemDeatils.Count == 0)
                {
                    for (int i = 0; i < StudentFundDepositInfo_.StudentFundDepositItemDeatils.Count; i++)
                    {
                        Entity.StudentFundDepositItemDeatil dbx = new Entity.StudentFundDepositItemDeatil();
                        dbx.StudentFundDepositID = (int)OutputId.Value;
                        dbx.CreatedAt = DateTime.Now;
                        dbx.CreatedBy = UserId;
                        dbx.IsDeleted = false;
                        dbx.StudentFundDepositItemName = StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].StudentFundDepositItemName;                       
                        //dbx.StudentFundDepositWherSafeURL = StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].WhereToSafeURL;
                        if (StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].WhereToSafeURL != null && StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].WhereToSafeURL.ContentLength > 0)
                        {
                            // Handle file upload
                            var fileName = StudentFundDepositInfo_.StudentFundDepositCode + "-" + Path.GetFileName(StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].WhereToSafeURL.FileName);
                            path = Filepath + fileName;
                            StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].WhereToSafeURL.SaveAs(path);
                        }

                        dbx.StudentFundDepositWherSafeURL = path;
                        context.StudentFundDepositItemDeatils.Add(dbx);
                        context.SaveChanges();
                    }
                }
                else
                {
                    for (int i = 0; i < StudentFundDepositInfo_.StudentFundDepositItemDeatils.Count; i++)
                    {
                        if (StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].StudentFundDepositItemDetailID != 0)
                        {
                            int IsExist_id = StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].StudentFundDepositItemDetailID;
                            var IsExist_ = context.StudentFundDepositItemDeatils.Where(x => x.StudentFundDepositItemDetailID == IsExist_id && x.IsDeleted == false).FirstOrDefault();
                            if (IsExist_ != null)
                            {
                                IsExist_.ModifiedAt = DateTime.Now;
                                IsExist_.ModifiedBy = UserId;
                                IsExist_.IsDeleted = false;
                                IsExist_.StudentFundDepositItemName = StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].StudentFundDepositItemName;                                
                                if (StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].WhereToSafeURL != null && StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].WhereToSafeURL.ContentLength > 0)
                                {
                                    // Handle file upload
                                    var fileName = StudentFundDepositInfo_.StudentFundDepositCode + "-" + Path.GetFileName(StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].WhereToSafeURL.FileName);
                                    path = Filepath + fileName;
                                    StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].WhereToSafeURL.SaveAs(path);
                                }

                                IsExist_.StudentFundDepositWherSafeURL = path;
                                //IsExist_.StudentFundDepositWherSafeURL = StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].StudentFundDepositWherSafeURL;

                                context.SaveChanges();
                            }
                            else
                            {

                                //StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].GuestInfoID = (int)OutputId.Value;
                                //StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].CreatedAt = DateTime.Now;
                                //StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].CreatedBy = UserId;
                                //StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].IsDeleted = false;
                                //context.StudentFundDepositItemDeatils.Add(StudentFundDepositInfo_.StudentFundDepositItemDeatils[i]);
                                //context.SaveChanges();
                            }
                        }
                        else
                        {
                            {
                                Entity.StudentFundDepositItemDeatil dbx = new Entity.StudentFundDepositItemDeatil();
                                dbx.StudentFundDepositID = (int)OutputId.Value;
                                dbx.CreatedAt = DateTime.Now;
                                dbx.CreatedBy = UserId;
                                dbx.IsDeleted = false;
                                dbx.StudentFundDepositItemName = StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].StudentFundDepositItemName;                                
                                //dbx.StudentFundDepositWherSafeURL = StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].WhereToSafeURL;
                                if (StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].WhereToSafeURL != null && StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].WhereToSafeURL.ContentLength > 0)
                                {
                                    // Handle file upload
                                    var fileName = StudentFundDepositInfo_.StudentFundDepositCode + "-" + Path.GetFileName(StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].WhereToSafeURL.FileName);
                                    path = Filepath + fileName;
                                    StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].WhereToSafeURL.SaveAs(path);
                                }

                                dbx.StudentFundDepositWherSafeURL = path;
                                context.StudentFundDepositItemDeatils.Add(dbx);
                                context.SaveChanges();
                                //StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].StudentFundDepositID = (int)OutputId.Value;
                                //StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].CreatedAt = DateTime.Now;
                                //StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].CreatedBy = UserId;
                                //StudentFundDepositInfo_.StudentFundDepositItemDeatils[i].IsDeleted = false;
                                //context.StudentFundDepositItemDeatils.Add(StudentFundDepositInfo_.StudentFundDepositItemDeatils[i]);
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
                throw;
            }

        }

        public new string GetStudentFundDepositCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.SMS_GetStudentFundDepositCount().FirstOrDefault();
                    var StuId = "SFD-" + List;
                    return StuId;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return string.Empty;
            }
        }

        public new List<Entity.SMS_GetAllStudentFundDeposit_Result> GetAllStudentFundDeposit(string GenderType)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GenderTypes = string.Empty;
                    var GenderTypesU = string.Empty;

                    var List = new List<Entity.SMS_GetAllStudentFundDeposit_Result>();

                    if (GenderType == "1")
                    {
                        GenderTypes = "Male";
                        GenderTypesU = "مرد";
                        List = context.SMS_GetAllStudentFundDeposit().Where(x => x.Gender == GenderTypes || x.Gender == GenderTypesU).ToList();
                    }
                    else if (GenderType == "2")
                    {
                        GenderTypes = "Female";
                        GenderTypesU = "عورت";
                        List = context.SMS_GetAllStudentFundDeposit().Where(x => x.Gender == GenderTypes || x.Gender == GenderTypesU).ToList();
                    }
                    else
                    {
                        List = context.SMS_GetAllStudentFundDeposit().ToList();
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

        public Entity.StudentFundDeposit GetStudentFundDepositbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.StudentFundDeposits.Where(x => x.StudentFundDepositID == id).FirstOrDefault();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.Module.StudentInfo.StudentFundDeposit GetStudentFundDepositDetailsbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var StudentFundDeposit = (from a in context.StudentFundDeposits
                                               where a.StudentFundDepositID == id && a.IsDeleted == false
                                               select a).FirstOrDefault();



                    var StudentFundDepositItemDeatils = (from a in context.StudentFundDepositItemDeatils
                                                         where a.StudentFundDepositID == id && a.IsDeleted == false
                                                         select a).ToList();
                    if (StudentFundDepositItemDeatils.Count == 0) { StudentFundDepositItemDeatils = null; }



                    var model = new BusinessObject.Module.StudentInfo.StudentFundDeposit
                    {
                        StudentFundDepositID = StudentFundDeposit.StudentFundDepositID,
                        StudentFundDepositCode = StudentFundDeposit.StudentFundDepositCode,
                        StudentID = StudentFundDeposit.StudentID,
                        StudentCode = StudentFundDeposit.StudentCode,
                        DateOfRemittance = StudentFundDeposit.DateOfRemittance,
                        StudentFundDepositAmount = StudentFundDeposit.StudentFundDepositAmount,
                        StudentFundDepositTransID = StudentFundDeposit.StudentFundDepositTransID,
                        ResponseName = StudentFundDeposit.ResponseName,
                        DateOfEnrollment = StudentFundDeposit.DateOfEnrollment,
                        DateOfReceive = StudentFundDeposit.DateOfReceive,
                        Notes = StudentFundDeposit.Notes,
                        IsDeleted = StudentFundDeposit.IsDeleted,
                        CreatedAt = StudentFundDeposit.CreatedAt,
                        ModifiedAt = StudentFundDeposit.ModifiedAt,
                        CreatedBy = StudentFundDeposit.CreatedBy,
                        ModifiedBy = StudentFundDeposit.ModifiedBy,
                        StudentName = StudentFundDeposit.StudentName,
                        ReceiptNo = StudentFundDeposit.ReceiptNo,
                        CashSenderName = StudentFundDeposit.CashSenderName,
                        CashSenderMobileNo = StudentFundDeposit.CashSenderMobileNo,
                        RecoveryEntry = StudentFundDeposit.RecoveryEntry,
                        StudentFundDepositItemDeatils = StudentFundDepositItemDeatils != null ?
                        StudentFundDepositItemDeatils.AsEnumerable().Select(x => new ViewModelStudentFundDepositItemDeatil
                        {
                            StudentFundDepositID = x.StudentFundDepositID < 0 ? 0 : x.StudentFundDepositID,
                            StudentFundDepositItemDetailID = x.StudentFundDepositItemDetailID < 0 ? 0 : x.StudentFundDepositItemDetailID,
                            StudentFundDepositItemName = x.StudentFundDepositItemName ?? "",
                            StudentFundDepositWherSafeURL = x.StudentFundDepositWherSafeURL ?? ""
                        }).ToList()
                        : null ,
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


        protected bool DeleteStudentFundDeposit(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objStdContMsg = context.StudentFundDeposits.Where(x => x.StudentFundDepositID == Id).FirstOrDefault();
                    objStdContMsg.IsDeleted = true;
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

    }
}
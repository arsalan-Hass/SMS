using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject
{
    public class ApplicationInfo
    {
        private static readonly Lazy<ApplicationInfo> _instance = new Lazy<ApplicationInfo>(() => new ApplicationInfo());
        public static string RepFullName { get; set; }
        public static string RepContactLine1 { get; set; }
        public static string RepContactLine2 { get; set; }
        public static string RepContactLine3 { get; set; }
        public static string RepContactLine4 { get; set; }
        public static string RepSpanishFullName { get; set; }
        public static string RepPhone { get; set; }
        public static string RepEmail { get; set; }
        public static string RepShortName { get; set; }
        public static string RepFaxNumber { get; set; } 
        public static int RepPriorityDays { get; set; }
        public static int RepSelfSelectedDays { get; set; }
        public static string RepClientWebsite { get; set; }
        public static string RepPortalWebsite { get; set; }
        public static bool RepD2DFeature { get; set; }
        public static string RepCreditCheckOption { get; set; }
        public static string RepPaymentOption { get; set; }
        public static string RepEDIType { get; set; }

        public static ApplicationInfo Instance
        {
            get { return _instance.Value; }
        }

        //public ApplicationInfo()
        //{
        //    try
        //    {
        //        using (var db = new Entity.InventoryManagementEntities())
        //        {
        //            var RepInformation = db.CompanyInformations.FirstOrDefault();
        //            RepFullName = RepInformation.RepFullName; 
        //            RepContactLine1 = RepInformation.RepContactLine1;
        //            RepContactLine2 = RepInformation.RepContactLine2;
        //            RepContactLine3 = RepInformation.RepContactLine3;
        //            RepContactLine4 = RepInformation.RepContactLine4;
        //            RepSpanishFullName = RepInformation.RepSpanishFullName;
        //            RepPhone = RepInformation.RepPhone;
        //            RepEmail = RepInformation.RepEmail;
        //            RepShortName = RepInformation.RepName;
        //            RepFaxNumber = RepInformation.RepFaxNumber;
        //            RepPriorityDays = Convert.ToInt32(RepInformation.RepPriorityDays);
        //            RepSelfSelectedDays = Convert.ToInt32(RepInformation.RepSelfSelectedDays);
        //            RepClientWebsite = RepInformation.RepClientWebsite;
        //            RepPortalWebsite = RepInformation.RepPortalWebsite;
        //            RepEDIType = RepInformation.RepEDIType;
        //            RepPaymentOption = RepInformation.RepPaymentOption;
        //            RepCreditCheckOption = RepInformation.RepCreditCheckOption;
        //            RepD2DFeature = (bool)RepInformation.RepD2DFeature;
        //        }

        //    }
        //    catch (Exception e)
        //    {


        //    }

        //}
    }
}

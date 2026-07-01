using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Supplier
{
   public sealed class Supplier : DataAccess.Module.Supplier.Supplier
    {
        public new int UpdateSupplier(BusinessObject.Module.Supplier.Supplier supplier_, int UserId)
        {
            try
            {
                return base.UpdateSupplier(supplier_, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteSupplier(int Id)
        {
            try
            {
                return base.DeleteSupplier(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.Supplier> GetAllSupplier()
        {
            try
            {
                return base.GetAllSupplier();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.Supplier GetSupplierbyId(int? id)
        {
            try
            {
                return base.GetSupplierbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public new string SupplierStatusChange(List<BusinessObject.CommonID> myDeserializedObjList, string type_, int id)
        {
            string message = type_ == "Change Status" ? "You can not change status of your own user" : "You can not delete your own user";
            if (type_ == "send credentials")
            {
                foreach (var item in myDeserializedObjList)
                {
                   // var check = EmailCredentials(item.Id);
                    return "true";
                }
                return "true";
            }
            else
            {

              //  Entity.User user__ = (Entity.User)System.Web.HttpContext.Current.Session[Resources.AdminSessionUsers];
                foreach (var item in myDeserializedObjList)
                {
                    if (Convert.ToInt32(item.Id) == id)
                    {
                        return message;
                        break;
                    }

                }
                base.SupplierStatusChange(myDeserializedObjList, type_,id);
                return "true";
            }

        }
        public new string GetSupplierCount()
        {
            try
            {
                return base.GetSupplierCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.Supplier> GetSupplierbyServices(string Name)
        {
            try
            {
                return base.GetSupplierbyServices(Name);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.Supplier> GetSupplierbyEditable(string MergeOrderID)
        {
            try
            {
                return base.GetSupplierbyEditable(MergeOrderID);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.OrderReceipt SupplierDetailReport(string type, string SearchClause, string Culture, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            try
            {
                int counter = 1;
                int count = 0;
                int ItemCount1 = 0;
                string path_ = "";
                string OrderDateII = "";
                string path_Header = "";
                string header_ = "";
                string header_1 = "";
                string footer_ = "";
                string path_Footer = "";
                string IssueDate = "";
                string DepartmentTittle = "";
                int DepartmentId = 0;
                var textAlignTotal = "";
                var DepartmentTittle1 = "";
                var htmlDocument = new HtmlDocument();

                var List = base.ReportSupplier(type, SearchClause).ToList();
                var myString = "";
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                DepartmentId = objSearch.Department;
                if (DepartmentId > 0)
                {
                    DepartmentTittle1 = GetAllDepartments().Where(p => p.DepartmentId == DepartmentId).Select(p => p.Title).FirstOrDefault();
                }
                else
                {
                    DepartmentTittle1 = "ALL";
                }
                if (Culture == "en-US")
                {
                    path_ = FolderPath + "OrderPrintTemplete/SupplierDetailList.html";
                    textAlignTotal = "text-align:right;";
                }


                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/SupplierDetailList_Urdu.html";
                    path_Header = FolderPath + "OrderPrintTemplete/SupplierDetailListHeader_Urdu.html";
                    textAlignTotal = "text-align:left;";

                    System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    header_ = header.ReadToEnd();

                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                myString = myString.Replace("{IssuedCurrentdate}", DateTime.Now.ToShortDateString());
                IssueDate = DateTime.Now.ToShortDateString();
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";

                    foreach (var entry in List)
                    {

                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"6%\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.SupplierCode + "</td> ";
                        innerHtml += "<td  width=\"7.0%\" style=\"text-align:center;\">" + entry.CompanyName + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.ContactNumber1 + "</td> ";
                        innerHtml += "<td  width=\"8.0%\" style=\"text-align:center;\">" + entry.ContactNumber2 + "</td> ";
                        innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\">" + entry.ContactPerson + "</td> ";
                        innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\">" + entry.Address + "</td> ";
                        innerHtml += "<td  width=\"10.0%\" style=\"text-align:center;\">" + entry.SupplierTypes + "</td> ";

                        innerHtml += "</tr>";

                        if (count == 10)
                        {
                            innerHtml += "<tr style='page-break-inside: avoid'>";
                            innerHtml += "</tr>";
                            ItemCount1 = 0;

                        }
                        counter++;
                        ItemCount1++;
                        count = ItemCount1;
                    }
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "IssuanceItemPrint";
                string ReportNo = " RPTSUPP ";
                objPdf.HtmlToPDFSupplierDetailReport("RPTSUPP", myString, PathFolder, ReportNo, IssueDate, header_, footer_, header_1, objSearch);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTSUPP";
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

    }
}

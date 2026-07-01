using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;
using BusinessObject.Module.Settings;

namespace BusinessLogic.Module.Settings
{
    public class TopProducts : DataAccess.Base
    {

        //public int UpdateResiCommStatus(bool isOn, int productTypeId)
        //{
        //    try
        //    {
        //        Entity.Setting setting = null;
        //        using (var context = new Entity.InventoryManagementEntities())
        //        {
        //            setting = context.Settings.FirstOrDefault();
        //            if (productTypeId == 1)
        //            {
        //                setting.IsTop4ResidentialPlan = isOn;
        //            }
        //            else
        //            {
        //                setting.IsTop4CommercialPlan = isOn;
        //            }
        //            return context.SaveChanges();
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}

        //public string GetFeaturedProductHtml(List<GetProductsByUtilityId_Result> productList)
        //{
        //    string html = string.Empty;
        //    if (productList.Count > 0)
        //    {
        //        int sortingOrder = 1;
        //        foreach (var item in productList)
        //        {
        //            double roundedPrice = Math.Round(Convert.ToDouble(item.Price),1);
        //            html += "<div class='col-sm-3 planboxmain ' data-id='" + item.ProductId + "' data-count='"+productList.Count+"'>";
        //            html += "<div class='plannumber' data-sort='" + sortingOrder + "'>" + sortingOrder + "</div>";
        //            html += "<div class='planbox'>";
        //            html += "<p class='plancode'>" + item.ProductCode + "</p>";
        //            html += "<p class='planname'>" + item.Title + "</p>";
        //            html += "<p class='planduration'>" + item.Terms + " months</p>";
        //            html += "<p class='planprice'>" + roundedPrice + " &cent;</p>";
        //            html += "<p class='planunit'>per kWh</p>";
        //            //html += "<p class='planprovider'><img src = '/images/service-provider1.jpg' width='100%'></p>";
        //            html += "<p class='plandescription'>" + (!string.IsNullOrEmpty(item.Description) ? item.Description : "") + "</p>";
        //            html += "</div><span class='closeicon webprductsicon webprductsiconenroll' style='cursor: pointer' onclick='removeProduct(this); '><img src='/images/close.svg'></span>";
        //            html += "</div>";
        //            sortingOrder++;
        //        }
                
        //        if (productList.Count < 4) // Add placeholder
        //        {
        //            html += "<div class='col-sm-3  place-holder'>";
        //            html += "<div class='plannumber' data-sort='" + (productList.Count + 1) + "'>" + (productList.Count + 1) + "</div>";
        //            html += "<div class='planboxmain1'></div>";
        //            html += "</div>";
        //        }
        //        else 
        //        {
        //            html += "<div class='col-sm-3 place-holder' style='display:none;'>";
        //            html += "<div class='plannumber' data-sort=''></div>";
        //            html += "<div class='planboxmain1'></div>";
        //            html += "</div>";
        //        }

        //    }
        //    else
        //    {
        //        html += "<div class='col-sm-3 place-holder' style='display:none;'>";
        //        html += "<div class='plannumber' data-sort='1'>1</div>";
        //        html += "<div class='planboxmain1'></div>";
        //        html += "</div>";
        //    }

        //    return html;
        //}

        //public List<GetUtilitiesForTopProduct_Result> GetUtilitiesWithCount(int productTypeId)
        //{
        //    try
        //    {
        //        return base.GetUtilitiesForTopProduct(productTypeId).ToList();
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}

        //public bool? GetResiCommStatus(int productTypeId)
        //{
        //    try
        //    {
        //        Entity.Setting setting = null;
        //        using (var context = new Entity.InventoryManagementEntities())
        //        {
        //            setting = context.Settings.FirstOrDefault();
        //            if (productTypeId == 1)
        //            {
        //                return setting.IsTop4ResidentialPlan;
        //            }
        //            else
        //            {
        //                return setting.IsTop4CommercialPlan;
        //            }

        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}
        //public List<Entity.GetProductsByUtilityId_Result> GetUtilityProducts(int utilityId, int productTypeId)
        //{
        //    try
        //    {
        //        return base.GetProductsByUtilityId(utilityId, productTypeId).ToList();
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}
    }
}

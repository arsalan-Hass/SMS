using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace REPPortal
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            //FillREPInformation
            BusinessObject.ApplicationInfo s = new BusinessObject.ApplicationInfo();

            //ViewEngines.Engines.Clear();
            //ViewEngines.Engines.Add(new MultiLanguageViewEngine());
        }

        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            HttpContext context = HttpContext.Current;
            var languageSession = "en-US";
            if (context.Session != null && context != null)
            {
                languageSession = context.Session["Lang"] != null ? context.Session["Lang"].ToString() : "en-US";
                context.Session["Lang"] = languageSession;
            }
            var cultureInfo = new System.Globalization.CultureInfo(languageSession);
            System.Threading.Thread.CurrentThread.CurrentUICulture = cultureInfo;
            System.Threading.Thread.CurrentThread.CurrentCulture = cultureInfo;
        }
    }
}
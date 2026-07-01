using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace REPPortal
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                   name: "LocalizedDefault",
                   url: "{lang}/{controller}/{action}",
                   defaults: new { controller = "Login", action = "Index" },
                   constraints: new { lang = "es-es|fr-fr|en-us|ur-pk" }
               );
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Login", action = "Index", id = UrlParameter.Optional }
            );
            routes.MapRoute(
               name: "BrokerAdd",
               url: "{controller}/{action}/{Cid}",
               defaults: new { controller = "Broker", action = "Add", Cid = UrlParameter.Optional }
           );
            routes.MapRoute(
               name: "BrokerEdit",
               url: "{controller}/{action}/{Cid}/{Bid}",
               defaults: new { controller = "Broker", action = "Edit", Cid = UrlParameter.Optional, Bid = UrlParameter.Optional }
           );
            routes.MapRoute(
              name: "BrokerDuplicate",
              url: "{controller}/{action}/{Cid}/{Bid}",
              defaults: new { controller = "Broker", action = "Dublicate", Cid = UrlParameter.Optional, Bid = UrlParameter.Optional }
          );

        }
    }
}

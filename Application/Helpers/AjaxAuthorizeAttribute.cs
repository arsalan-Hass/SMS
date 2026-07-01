using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace REPPortal.Helpers
{
    //public class AjaxAuthorizeAttribute : AuthorizeAttribute
    //{
    //    private readonly string[] roles;

    //    public AjaxAuthorizeAttribute(params string[] roles)
    //    {
    //        this.roles = roles;
    //    }

    //    protected override bool AuthorizeCore(HttpContextBase httpContext)
    //    {
    //        Entity.User user = (Entity.User)httpContext.Session[Resources.AdminSessionUsers];
    //        if (user == null)
    //        {
    //            return false;
    //        }
    //        // if (roles[0] == user.Role.RoleName) { return true; }
    //        //if (user.Role.RoleName == "Administrator") { return true; }
    //        if (roles.Contains(user.Role.RoleName))
    //        {
    //            return true;
    //        }

    //        return false;
    //    }

    //    protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
    //    {
    //        Entity.User user = (Entity.User)filterContext.HttpContext.Session[Resources.AdminSessionUsers];
    //        if (user == null)
    //        {
    //            filterContext.Result = new RedirectToRouteResult(
    //             new RouteValueDictionary
    //             {
    //                { "action", "Index" },
    //                { "controller", "Login" }
    //             });
    //        }
    //        else
    //        {
    //            filterContext.Result = new ViewResult
    //            {
    //                ViewName = "~/Views/Shared/_UnthorizedLayout.cshtml"
    //            };
    //        }
    //    }
    //}

    public class AjaxAuthorizeAttribute : AuthorizeAttribute
    {
        private readonly string[] roles;
        private readonly string actionName;
        public AjaxAuthorizeAttribute(string actionName = null, params string[] roles)
        {
            this.roles = roles;
            this.actionName = actionName;
        }
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            bool authorize = false;

            Entity.User _list = (Entity.User)httpContext.Session[Resources.AdminSessionUsers];

            if (_list == null)
            {
                return false;

            }

            List<Entity.GetMenuByPrivilages_Result> _AdminPrivilages = (List<Entity.GetMenuByPrivilages_Result>)httpContext.Session[Resources.AdminPrivilages];

            var request = httpContext.Request;
            //  var currentUser = httpContext.User.Identity.Name;
            string controller = request.RequestContext.RouteData.Values["controller"].ToString();
            string action = actionName;
            if (action == null)
            {
                action = request.RequestContext.RouteData.Values["action"].ToString();

            }

            var targetLink = "";
            if (action.ToLower() == "")
            {
                targetLink = controller.ToLower();
            }
            else
            {
                targetLink = controller.ToLower() + "/" + action.ToLower();

            }

            if (action.ToLower() == "productapprovedlevel")
            {
                authorize = true;

            }
            else
            {
                var WritePermission = _AdminPrivilages.Where(x => x.TargetLink.ToLower() == targetLink).Select(x => x.WritePermission).FirstOrDefault();
                if (WritePermission == null)
                {
                    return false;
                }

                authorize = (bool)WritePermission;

            }

            if (authorize)
            {

                if (roles.Length == 0)
                {
                    authorize = true;
                }
                else
                {
                    authorize = false;

                    foreach (var item in roles)
                    {
                        if (!String.IsNullOrEmpty(item))
                        {
                            if (_list.Role.RoleName.ToLower() == item.ToLower())
                            {
                                authorize = true;
                            }

                        }

                    }
                }

            }

            return authorize;

        }
        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {

            List<Entity.GetMenuByPrivilages_Result> _list = (List<Entity.GetMenuByPrivilages_Result>)filterContext.HttpContext.Session[Resources.AdminPrivilages];
            if (_list == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                 new RouteValueDictionary
                 {
                    { "action", "Index" },
                    { "controller", "Login" }

                 });
            }
            else
            {
                filterContext.Result = new ViewResult
                {
                    ViewName = "~/Views/Shared/_UnthorizedLayout.cshtml"

                };

            }

        }
    }

}
using System;
using System.Web.Mvc;

namespace FutsalReservationClient.Filters
{
    public class AuthAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var user = filterContext.HttpContext.Session["Username"];
            if (user == null)
            {
                filterContext.Result = new RedirectResult("/Auth/Login");
            }

            base.OnActionExecuting(filterContext);
        }
    }

    public class AdminOnlyAttribute : AuthAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var role = filterContext.HttpContext.Session["Role"]?.ToString();

             if (role == null || role.ToLower() != "admin")
            {
                filterContext.Result = new RedirectResult("/Home/AccessDenied");
            }
            else
            {
                base.OnActionExecuting(filterContext);
            }
        }
    }
}
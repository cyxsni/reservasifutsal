using System.Web.Mvc;
using System.Web.Routing;

namespace FutsalReservationClient
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "AccessDenied",
                url: "Home/AccessDenied",
                defaults: new { controller = "Home", action = "AccessDenied" }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new
                {
                    controller = "Auth",
                    action = "Login",
                    id = UrlParameter.Optional
                }
            );
        }
    }
}
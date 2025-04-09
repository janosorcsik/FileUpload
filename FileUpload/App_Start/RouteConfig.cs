using System.Web.Mvc;
using System.Web.Routing;

namespace FileUpload
{
    /// <summary>
    /// Route config
    /// </summary>
    public static class RouteConfig
    {
        /// <summary>
        /// Route-ok regisztrálása
        /// </summary>
        /// <param name="routes">Útvonalak</param>
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                "Default",
                "{controller}/{action}/{id}",
                new {controller = "Home", action = "Index", id = UrlParameter.Optional}
            );
        }
    }
}

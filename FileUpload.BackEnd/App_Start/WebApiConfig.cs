using System.Web.Http;
using System.Web.Http.Cors;

namespace FileUpload.BackEnd
{
    /// <summary>
    /// WebApi config
    /// </summary>
    public static class WebApiConfig
    {
        /// <summary>
        /// Http konfiguráció regisztrálása
        /// </summary>
        /// <param name="config">Filterek</param>
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services

            // Csak JSON-t szolgáltatunk
            config.Formatters.Remove(config.Formatters.XmlFormatter);

            // Cross-Origin kérések engedélyezése
            var cors = new EnableCorsAttribute("*", "*", "*");
            config.EnableCors(cors);

            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
        }
    }
}

using System.Web;
using System.Web.Http;

namespace FileUpload.BackEnd
{
    /// <summary>
    /// WebApi alkalmazás osztály definíciója
    /// </summary>
    public class WebApiApplication : HttpApplication
    {
        /// <summary>
        /// WebApi alkalmazás indítása
        /// </summary>
        protected void Application_Start()
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }
    }
}

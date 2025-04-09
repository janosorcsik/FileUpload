using System.Net;
using System.Web;
using System.Web.Mvc;

namespace FileUpload.Attributes
{
    /// <summary>
    /// Csak AJAX kérést engedélyező attribútum definíciója
    /// </summary>
    public class AjaxOnlyAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// OnActionExecuting felüldefiníálása
        /// </summary>
        /// <param name="filterContext">Filtercontext</param>
        /// <exception cref="HttpException">Ha nem AJAX kérés volt</exception>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (!filterContext.HttpContext.Request.IsAjaxRequest())
            {
                throw new HttpException(
                    (int) HttpStatusCode.BadRequest,
                    "Csak AJAX kérések engedélyezettek az actionre.");
            }
        }
    }
}

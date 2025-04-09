using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace FileUpload.BackEnd.ActionResults
{
    /// <summary>
    /// Saját fájlletöltést tartalmazó ActionResult definíciója
    /// </summary>
    public class FileResult : IHttpActionResult
    {
        private readonly string _path;

        /// <summary>
        /// Paraméteres konstruktor
        /// </summary>
        /// <param name="path">Elérési út</param>
        public FileResult(string path)
        {
            _path = path ?? throw new ArgumentNullException(nameof(path));
        }

        /// <summary>
        /// Response összeállítása
        /// </summary>
        /// <param name="cancellationToken">CancellationToken</param>
        /// <returns>Letölthető fájltartalom</returns>
        public Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(File.OpenRead(_path))
            };

            var contentType = MimeMapping.GetMimeMapping(Path.GetExtension(_path));
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(contentType);

            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = Path.GetFileName(_path)
            };

            return Task.FromResult(response);
        }
    }
}
